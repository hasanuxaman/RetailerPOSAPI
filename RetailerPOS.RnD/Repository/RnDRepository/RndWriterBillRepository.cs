using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.RnD.Repository.RnDRepository
{
    public class RndWriterBillRepository : IRndWriterBillRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        public RndWriterBillRepository(ALFGRPDB dbContext, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;
        }
        /// <summary>
        /// There WorkOrderBill Request List
        /// there Apply Flow for Payment Request and payment Flow code "F111"
        /// </summary>
        /// <param name="WorkOrderBill"></param>
        /// <paeam name="Flowcode==F111"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateWorkOrderBill(string flowCode, TblWorkOrderSubTask workOrderBill)
        {
            MessageResponseModel mes = new MessageResponseModel();

            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {

                    // Fetch the payment flow based on FlowCode="F111"
                    var paymentFlow = await _dbContext.TblFlowHeader
                        .FirstOrDefaultAsync(fh => fh.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && fh.IsActive == true);

                    if (paymentFlow == null)
                    {
                        mes.success = false;
                        mes.statuscode = 404;
                        mes.message = "Flow not found or inactive.";
                        return mes;
                    }

                    // Get the initial step for the flow
                    var initialStep = await _dbContext.TblFlowStepsListRow
                        .Where(s => s.IntFlowHeaderId == paymentFlow.IntFlowHeaderId && s.IsActive == true)
                        .OrderBy(s => s.IntFlowStatusLevel)
                        .FirstOrDefaultAsync();

                    if (initialStep == null)
                    {
                        mes.success = false;
                        mes.statuscode = 404;
                        mes.message = "No steps found for this flow.";
                        return mes;
                    }

                    var ss = await (from i in _dbContext.TblFlowStepsListRow
                                    join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                    where i.IntFlowStepsListRowId == initialStep.IntFlowStepsListRowId && i.IsActive == true
                                    select s.StrFlowStatusName).FirstOrDefaultAsync();


                    var writerBill = new TblBillGenerationFlow
                    {
                        IntFlowHeaderId = paymentFlow.IntFlowHeaderId,
                        IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                        StrStatus = ss,
                        IntUpdatedBy = (long)workOrderBill.IntUpdatedBy,
                        IntCreatedBy = workOrderBill.IntUpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsCancel = false,
                        IsComplete = false,
                        IsActive = true,
                        IntWorkOrderSubTaskId = workOrderBill.IntWorkOrderSubTaskId,
                        StrWorkOrderNo = workOrderBill.StrWorkOrderNo,
                        IntWriterUserId = workOrderBill.IntSubTaskAssigneeUserId
                    };

                    _dbContext.TblBillGenerationFlow.Add(writerBill);
                    await _dbContext.SaveChangesAsync();

                    var historyEntry = new TblBillGenerationFlowHistory
                    {
                        IntBillGenerationFlowId = writerBill.IntBillGenerationFlowId,
                        IntFlowStepId = initialStep.IntFlowStepsListRowId,
                        StrAction = ss,
                        IntCreatedBy = workOrderBill.IntUpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    _dbContext.TblBillGenerationFlowHistory.Add(historyEntry);
                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = $"Writer Bill Generated Process successfully.";
                    return mes;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Error writer bill generated process: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Payment Request Approval Process there are three actions: Approve, Reject, Cancel
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> WriterBillApprovalProcess(tblGenerationWriterBillApprovalProcessDto writerPayment)
        {
            var mes = new MessageResponseModel();

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _dbContext.TblBillGenerationFlow.FirstOrDefaultAsync(fi => fi.IntBillGenerationFlowId == writerPayment.Id && fi.IsActive);

                if (flowInstance == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow instance not found or inactive.";
                    return mes;
                }

                var currentStep = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == flowInstance.IntCurrentStepId);

                if (currentStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Current step not found.";
                    return mes;
                }

                if (!await HasPermissionForAction(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId, writerPayment.updatedBy))
                {
                    mes.success = false;
                    mes.statuscode = 403;
                    mes.message = "You do not have permission to perform this action.";
                    return mes;
                }

                switch (writerPayment.action.ToLower())
                {
                    case "approve":
                        if (flowInstance.IsComplete == true)
                        {
                            mes.success = false;
                            mes.statuscode = 400;
                            mes.message = "This is the final step. You can't approve.";
                            return mes;
                        }
                        else
                        {
                            mes = await ApproveStep(flowInstance, currentStep, writerPayment, flowInstance.IntBillGenerationFlowId);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, writerPayment.updatedBy, writerPayment.comment, flowInstance.IntBillGenerationFlowId);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, writerPayment.updatedBy, writerPayment.comment);
                        break;
                    default:
                        mes.success = false;
                        mes.statuscode = 400;
                        mes.message = "Invalid action.";
                        break;
                }

                if (mes.success)
                {
                    await transaction.CommitAsync();
                }
                else
                {
                    await transaction.RollbackAsync();
                }

                return mes;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// There Chack Approval Process User Permission for Action Like Approve, Reject, Cancel
        /// </summary>
        /// <param name="flowHeaderId "></param>
        /// <param name="flowCode=F099"></param>
        /// <param name="stepId"></param>
        /// <param name="actorId"></param>
        /// <returns></returns>
        private async Task<bool> HasPermissionForAction(long flowHeaderId, long stepId, long actorId)
        {
            var userSteps = await _dbContext.TblFlowUserStepsRow.Where(us => us.IntFlowHeaderId == flowHeaderId && us.IsActive == true).AsNoTracking().ToListAsync();

            if (userSteps == null || !userSteps.Any())
                return false;

            foreach (var step in userSteps)
            {
                if (step.IntFlowStepsListRowId != stepId)
                    continue;

                if (step.StrAssignType == "user" && step.IntAssignId == actorId)
                {
                    return true;
                }

                if (step.StrAssignType == "role")
                {
                    var isInRole = await _dbContext.TblUserInfo.AsNoTracking().AnyAsync(role => role.IntUserRoleId == step.IntAssignId && role.IsActive == true);

                    if (isInRole)
                    {
                        return true;
                    }
                }

                if (step.StrAssignType == "group")
                {
                    var isInGroup = await _dbContext.TblUserGroupRow.AsNoTracking().AnyAsync(group => group.IntUserGroupHeaderId == step.IntAssignId && group.IsActive == true && group.IntUserId == actorId);
                    if (isInGroup)
                    {
                        return true;
                    }
                }
            }
            return false;

        }

        /// <summary>
        /// Approve a step in the approval flow
        /// </summary>
        /// <param name="flowInstance"></param>
        /// <param name="currentStep"></param>
        /// <param name="actorId"></param>
        /// <param name="comments"></param>
        /// <param name="bookCode"></param>
        /// <returns></returns>
        private async Task<MessageResponseModel> ApproveStep(TblBillGenerationFlow flowInstance, TblFlowStepsListRow currentStep, tblGenerationWriterBillApprovalProcessDto writerPayment, long WriterPaymentFlowId)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

            if (currentStep1 == null)
            {
                // Reset to the first step if current step is not found
                var firstStep = await _dbContext.TblFlowStepsListRow
                    .Where(s => s.IntFlowHeaderId == flowInstance.IntFlowHeaderId && s.IsActive == true)
                    .OrderBy(s => s.IntFlowStatusLevel)
                    .FirstOrDefaultAsync();

                if (firstStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "No active steps found for this flow.";
                    return mes;
                }

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, WriterPaymentFlowId, writerPayment.updatedBy, currentStep.IntFlowStepsListRowId);

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Sent to initial stage due to system update";
            }
            else
            {
                var nextStep = await _dbContext.TblFlowStepsRowRelation
               .Where(r => r.IntFlowHeaderId == flowInstance.IntFlowHeaderId &&
                           r.IntCurrentFlowStepsListRowId == currentStep.IntFlowStepsListRowId && r.IsActive == true).Select(r => new
                           {
                               r.IntNextFlowStepsListRowId,
                               r.IsFinalLevel
                           }).FirstOrDefaultAsync();



                if (nextStep == null || nextStep.IsFinalLevel == true)
                {
                    if (nextStep == null && currentStep.IsFinalLevel == true)
                    {
                        flowInstance.IntUpdatedBy = writerPayment.updatedBy;
                        flowInstance.StrStatus = "Completed";

                        flowInstance.DteUpdatedDate = DateTime.Now;
                        flowInstance.IsComplete = true;

                        var flowHistory = await _dbContext.TblBillGenerationFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntBillGenerationFlowHistoryId)
                                .FirstOrDefaultAsync();

                        flowHistory.StrComment = writerPayment.comment;
                        flowHistory.StrActionType = "approve";
                        flowHistory.StrNextAction = "Completed";
                        flowHistory.IntUpdatedBy = writerPayment.updatedBy;
                        flowHistory.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBillGenerationFlowHistory.Update(flowHistory);

                        #region Writer Bill Generation final step and save this bill in transaction table

                        var workOrder = await _dbContext.TblWorkOrderSubTask
                        .Where(w => w.StrWorkOrderNo == flowInstance.StrWorkOrderNo && w.IsActive == true && w.IsBillGenerate == false)
                        .FirstOrDefaultAsync();

                        if (workOrder == null)
                        {
                            return new MessageResponseModel
                            {
                                success = false,
                                message = "Work order not found or already bill generated.",
                                statuscode = 404,
                                data = null
                            };
                        }

                        var writerBillGenaratedSBU = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == workOrder.StrBookCode && b.IsActive == true).FirstOrDefaultAsync();

                        char prefix = workOrder.StrBookCode[0];
                        string GenerationBillNo = await BillGenerateNo(prefix);

                        TblWriterBillGeneration newBill = new TblWriterBillGeneration
                        {
                            StrWriterBillGenerationNo = GenerationBillNo,
                            StrWorkOrderNo = flowInstance.StrWorkOrderNo,
                            StrBookCode = workOrder.StrBookCode,
                            NumAcceptedWork = flowInstance.NumAcceptedWork,
                            NumBillAmountMin = flowInstance.NumBillAmountMin,
                            NumBillAmountMax = flowInstance.NumBillAmountMax,
                            NumAdvisedAmount = (decimal)flowInstance.NumAdvisedAmount,                         
                            IntUpdatedBy = flowInstance.IntCreatedBy,
                            IntCreatedBy = flowInstance.IntCreatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IntWriterUserId = flowInstance.IntWriterUserId,
                            StrComment = flowInstance.StrComment
                        };
                        _dbContext.TblWriterBillGeneration.Add(newBill);
                        await _dbContext.SaveChangesAsync();

                        TblWriterBillGenerationLog log = new TblWriterBillGenerationLog
                        {
                            IntWriterBillGenerationId = newBill.IntWriterBillGenerationId,
                            StrWriterBillGenerationNo = newBill.StrWriterBillGenerationNo,
                            StrWorkOrderNo = newBill.StrWorkOrderNo,
                            StrBookCode = newBill.StrBookCode,
                            NumAcceptedWork = newBill.NumAcceptedWork,
                            NumBillAmountMin = newBill.NumBillAmountMin,
                            NumBillAmountMax = newBill.NumBillAmountMax,
                            NumAdvisedAmount = newBill.NumAdvisedAmount,
                            StrComment = newBill.StrComment,
                            IntUpdatedBy = newBill.IntUpdatedBy,
                            IntCreatedBy = newBill.IntCreatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                        };
                        _dbContext.TblWriterBillGenerationLog.Add(log);

                        workOrder.IsBillGenerate = true;
                        workOrder.IntUpdatedBy = flowInstance.IntCreatedBy;
                        workOrder.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblWorkOrderSubTask.Update(workOrder);

                        TblWriterTransaction trns = new TblWriterTransaction
                        {
                            StrWriterTransactionNo = GenerateTransactionNo(writerBillGenaratedSBU.IntBusinessUnitId),
                            IntWriterId = (long)newBill.IntWriterUserId,
                            StrWriterBillNo = newBill.StrWriterBillGenerationNo,
                            StrTransactionType = "bill",
                            NumBillAmount = newBill.NumAdvisedAmount,
                            DteTransactionDate = DateTime.Now,
                            StrDescription = "Writer Bill Generation",
                            IntUpdatedBy = (long)newBill.IntUpdatedBy,
                            IntCreatedBy = newBill.IntUpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IntBusinessUnitId = writerBillGenaratedSBU.IntBusinessUnitId
                        };
                        _dbContext.TblWriterTransaction.Add(trns);
                        await _dbContext.SaveChangesAsync();

                        TblWriterTransactionLog trnsLog = new TblWriterTransactionLog
                        {
                            IntWriterTransactionId = trns.IntWriterTransactionId,
                            StrWriterTransactionNo = trns.StrWriterTransactionNo,
                            IntWriterId = trns.IntWriterId,
                            StrWriterBillNo = trns.StrWriterBillNo,
                            StrTransactionType = trns.StrTransactionType,
                            NumBillAmount = trns.NumBillAmount,
                            DteTransactionDate = trns.DteTransactionDate,
                            StrDescription = trns.StrDescription,
                            IntUpdatedBy = trns.IntUpdatedBy,
                            IntCreatedBy = trns.IntCreatedBy,
                            DteUpdatedDate = trns.DteUpdatedDate,
                            DteCreatedDate = trns.DteCreatedDate,
                            IsActive = trns.IsActive,
                            IntBusinessUnitId = trns.IntBusinessUnitId
                        };

                        _dbContext.TblWriterTransactionLog.Add(trnsLog);


                        int savedChanges = await _dbContext.SaveChangesAsync();

                        if (savedChanges > 0)
                        {
                            var writer = await _dbContext.TblUserInfo.Where(u => u.IntUserId == flowInstance.IntWriterUserId && u.IsActive == true).FirstOrDefaultAsync();

                            LogModel Userlog = new LogModel
                            {
                                Message = $" Generated new bill for {newBill.StrWorkOrderNo} and writer is {writer.StrUserFullName} [{writer.StrEmployeeId}] ",
                                JsonPayload = System.Text.Json.JsonSerializer.Serialize(trns),
                                ActionType = "Pasting order complete",
                                UpdatedBy = trns.IntUpdatedBy,
                            };

                            await _userLogService.CreateLog(Userlog);

                            return new MessageResponseModel
                            {
                                success = true,
                                message = "Writer bill generated successfully.",
                                statuscode = 201,
                                data = newBill.StrWriterBillGenerationNo
                            };
                        }
                        else
                        {
                            return new MessageResponseModel
                            {
                                success = false,
                                message = "Failed to save writer bill. No changes were saved to the database.",
                                statuscode = 400,
                                data = null
                            };
                        }

                        #endregion
                    }
                    else
                    {
                        var ss = await (from i in _dbContext.TblFlowStepsListRow
                                        join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                        where i.IntFlowStepsListRowId == nextStep.IntNextFlowStepsListRowId && i.IsActive == true
                                        select s.StrFlowStatusName).FirstOrDefaultAsync();

                        // This is the final step

                        flowInstance.StrStatus = ss;                        
                        flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId;
                        mes.message = "Final approval reached.";

                        var isPresent = await _dbContext.TblBillGenerationFlowHistory
                            .AnyAsync(h => h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId &&
                                                              h.IntFlowStepId == nextStep.IntNextFlowStepsListRowId && h.IsActive == true && h.StrActionType != "reject");
                        if (!isPresent)
                        {
                            flowInstance.IntUpdatedBy = writerPayment.updatedBy;

                            if(flowInstance.IsBillGenerate == false)
                            {
                                flowInstance.NumAcceptedWork = writerPayment.AcceptedWork;
                                flowInstance.NumBillAmountMax = writerPayment.BillAmountMax;
                                flowInstance.NumBillAmountMin = writerPayment.BillAmountMin;
                                flowInstance.NumAdvisedAmount = writerPayment.AdvisedAmount;
                                flowInstance.IsBillGenerate = true;
                                flowInstance.IsBillStart = true;
                                flowInstance.StrComment = writerPayment.comment;
                            }                            
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblBillGenerationFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntBillGenerationFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = writerPayment.comment;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = writerPayment.updatedBy;
                            flowHistory.DteUpdatedDate = DateTime.Now;
                            flowHistory.NumAdvisedAmount = flowInstance.NumAdvisedAmount;

                            _dbContext.TblBillGenerationFlowHistory.Update(flowHistory);

                            var historyEntry = new TblBillGenerationFlowHistory
                            {
                                IntBillGenerationFlowId = flowInstance.IntBillGenerationFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = writerPayment.updatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                                //StrComments = comments
                            };


                            _dbContext.TblBillGenerationFlowHistory.Add(historyEntry);
                            await _dbContext.SaveChangesAsync();
                        }
                    }
                }
                else
                {
                    if (nextStep != null)
                    {
                        var ss = await (from i in _dbContext.TblFlowStepsListRow
                                        join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                        where i.IntFlowStepsListRowId == nextStep.IntNextFlowStepsListRowId && i.IsActive == true
                                        select s.StrFlowStatusName).FirstOrDefaultAsync();
                        if (ss != null)
                        {

                            flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId;                           
                            flowInstance.StrStatus = ss;

                            if (flowInstance.IsBillGenerate == false)
                            {
                                flowInstance.NumAcceptedWork = writerPayment.AcceptedWork;
                                flowInstance.NumBillAmountMax = writerPayment.BillAmountMax;
                                flowInstance.NumBillAmountMin = writerPayment.BillAmountMin;
                                flowInstance.NumAdvisedAmount = writerPayment.AdvisedAmount;
                                flowInstance.IsBillGenerate = true;
                                flowInstance.IsBillStart = true;
                            }
                            flowInstance.IntUpdatedBy = writerPayment.updatedBy;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblBillGenerationFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntBillGenerationFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = writerPayment.comment ?? "";
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = writerPayment.updatedBy;
                            flowHistory.DteUpdatedDate = DateTime.Now;
                            flowHistory.NumAdvisedAmount = flowInstance.NumAdvisedAmount;

                            _dbContext.TblBillGenerationFlowHistory.Update(flowHistory);



                            var historyEntry = new TblBillGenerationFlowHistory
                            {
                                IntBillGenerationFlowId = flowInstance.IntBillGenerationFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = writerPayment.updatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                            };

                            _dbContext.TblBillGenerationFlowHistory.Add(historyEntry);
                            await _dbContext.SaveChangesAsync();

                            mes.message = $"Moved to next step: {ss}";
                        }
                    }
                }
                mes.success = true;
                mes.statuscode = 200;
            }
            return mes;
        }

        /// <summary>
        /// if the current step is not found, reset to the first step
        /// </summary>
        /// <param name="flowInstance"></param>
        /// <param name="firstStep"></param>
        /// <param name="bookCode"></param>
        /// <param name="actorId"></param>
        /// <param name="currentStep"></param>
        /// <returns></returns>
        private async Task CreateResetFlowHistoryEntry(TblBillGenerationFlow flowInstance, TblFlowStepsListRow firstStep, long WriterPaymentFlowId, long actorId, long currentStep)
        {
            var ss = await (from i in _dbContext.TblFlowStepsListRow
                            join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblBillGenerationFlowHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive == true)
                            .OrderByDescending(h => h.IntBillGenerationFlowHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComment = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBillGenerationFlowHistory.Update(flowHistory);

            var historyEntry = new TblBillGenerationFlowHistory
            {
                IntBillGenerationFlowId = flowInstance.IntBillGenerationFlowId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrAction = ss,
                //IntUpdatedBy = updatedBy,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _dbContext.TblBillGenerationFlowHistory.Add(historyEntry);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Reject Approval Flow
        /// </summary>
        /// <param name="flowInstance"></param>
        /// <param name="currentStep"></param>
        /// <param name="actorId"></param>
        /// <param name="comments"></param>
        /// <param name="bookCode"></param>
        /// <returns></returns>
        private async Task<MessageResponseModel> RejectStep(TblBillGenerationFlow flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments, long WriterPaymentFlowId)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true);

            if (currentStep1 == null)
            {
                // Reset to the first step if current step is not found
                var firstStep = await _dbContext.TblFlowStepsListRow
                    .Where(s => s.IntFlowHeaderId == flowInstance.IntFlowHeaderId && s.IsActive == true)
                    .OrderBy(s => s.IntFlowStatusLevel)
                    .FirstOrDefaultAsync();

                if (firstStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "No active steps found for this flow.";
                    return mes;
                }
                //currentStep1 = firstStep;
                //flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
                //flowInstance.StrStatus = "Reset to First Step";
                //flowInstance.IntUpdatedBy = actorId;
                //flowInstance.DteUpdatedDate = DateTime.Now;

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, WriterPaymentFlowId, actorId, currentStep.IntFlowStepsListRowId);

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Sent to initial stage due to system update";
            }
            else
            {
                var previousStep = await _dbContext.TblFlowStepsRowRelation
                .Where(r => r.IntFlowHeaderId == flowInstance.IntFlowHeaderId && r.IntNextFlowStepsListRowId == currentStep.IntFlowStepsListRowId && r.IsActive == true)
                .FirstOrDefaultAsync();

                if (previousStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "Cannot reject from the initial step.";
                    return mes;
                }

                var ss = await (from i in _dbContext.TblFlowStatus
                                join s in _dbContext.TblFlowStepsListRow on i.IntFlowStatusId equals s.IntFlowStatusId
                                where s.IntFlowStepsListRowId == previousStep.IntCurrentFlowStepsListRowId && i.IsActive == true
                                select i.StrFlowStatusName).FirstOrDefaultAsync();

                flowInstance.IntCurrentStepId = previousStep.IntCurrentFlowStepsListRowId;
                flowInstance.StrStatus = ss;
                flowInstance.IntUpdatedBy = actorId;
                flowInstance.DteUpdatedDate = DateTime.Now;
                flowInstance.IsBillGenerate=false;

                var flowHistory = _dbContext.TblBillGenerationFlowHistory
                                   .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                   && h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive == true)
                                   .OrderByDescending(h => h.IntBillGenerationFlowHistoryId)
                                   .FirstOrDefault();

                flowHistory.StrComment = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _dbContext.TblBillGenerationFlowHistory.Update(flowHistory);

                var historyEntry = new TblBillGenerationFlowHistory
                {
                    IntBillGenerationFlowId = flowInstance.IntBillGenerationFlowId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrAction = ss,
                    //StrActionType = "Reject",
                    //IntUpdatedBy = actorId,
                    IntCreatedBy = actorId,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsCancel = false,
                    IsActive = true
                    //StrComments = comments
                };

                _dbContext.TblBillGenerationFlowHistory.Add(historyEntry);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected {ss}";
            }
            return mes;
        }

        /// <summary>
        /// Cancel Approval Flow
        /// </summary>
        /// <param name="flowInstance"></param>
        /// <param name="currentStep"></param>
        /// <param name="actorId"></param>
        /// <param name="comments"></param>
        /// <returns></returns>
        private async Task<MessageResponseModel> CancelFlow(TblBillGenerationFlow flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblBillGenerationFlowHistory
                .Where(h => h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId)
                .OrderByDescending(s => s.IntBillGenerationFlowHistoryId)
                .ToListAsync();

            bool isFirstMatchUpdated = false;

            foreach (var item in flowHistory)
            {
                if (!isFirstMatchUpdated && item.IntFlowStepId == currentStep.IntFlowStepsListRowId)
                {
                    item.StrComment = comments;
                    item.StrActionType = "cancel";
                    item.StrNextAction = "Canceled";
                    item.IntUpdatedBy = actorId;
                    item.IsCancel = true;
                    item.DteUpdatedDate = DateTime.Now;
                    isFirstMatchUpdated = true;
                }
                else
                {
                    item.IsCancel = true;
                }
            }

            _dbContext.TblBillGenerationFlowHistory.UpdateRange(flowHistory);
            await _dbContext.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }

        #region Writer Bill Approval Flow all Get Methods are here

        /// <summary>
        /// writer bill waiting Approval Flow 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetWriterGeneratedBillFlowDto>> GetWriterBillGeneration(long userId, string flowCode)
        {
            try
            {
                var flowUserStepsList = await (from ufs in _dbContext.TblFlowUserStepsRow
                                               join fh in _dbContext.TblFlowHeader on ufs.IntFlowHeaderId equals fh.IntFlowHeaderId
                                               where
                                                   fh.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower()

                                                   && fh.IsActive == true
                                                   && ufs.IsActive == true
                                                   && (
                                                       (ufs.StrAssignType == "user" && ufs.IntAssignId == userId)
                                                       || (ufs.StrAssignType == "group" && _dbContext.TblUserGroupRow.Any(gr =>
                                                           gr.IntUserGroupHeaderId == ufs.IntAssignId && gr.IntUserId == userId && gr.IsActive == true))
                                                       || (ufs.StrAssignType == "role" && _dbContext.TblUserInfo.Any(ur =>
                                                           ur.IntUserRoleId == ufs.IntAssignId && ur.IntUserId == userId && ur.IsActive == true))
                                                   )
                                               group ufs by new
                                               {
                                                   ufs.IntFlowHeaderId,
                                                   ufs.IntFlowStepsListRowId,
                                                   ufs.IsFinalLevel,
                                                   ufs.IsUpdate,
                                                   ufs.IsApprove,
                                                   ufs.IsReject,
                                                   ufs.IsCancel,
                                                   ufs.StrAssignType
                                               } into grouped
                                               select new TblFlowUserStepsRow
                                               {
                                                   IntFlowHeaderId = grouped.Key.IntFlowHeaderId,
                                                   IntFlowStepsListRowId = grouped.Key.IntFlowStepsListRowId,
                                                   IsFinalLevel = grouped.Key.IsFinalLevel,
                                                   IsUpdate = grouped.Key.IsUpdate,
                                                   IsApprove = grouped.Key.IsApprove,
                                                   IsReject = grouped.Key.IsReject,
                                                   IsCancel = grouped.Key.IsCancel,
                                                   StrAssignType = grouped.Key.StrAssignType
                                               }).AsNoTracking().ToListAsync();

                var userInfo = await (from u in _dbContext.TblUserInfo
                                      join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into section
                                      from s in section.DefaultIfEmpty()
                                      join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into position
                                      from p in position.DefaultIfEmpty()
                                      join sysu in _dbContext.TblSystemUserRolePermission on u.IntUserId equals sysu.IntUserId into sysuser
                                      from sysu in sysuser.DefaultIfEmpty()
                                      join sys in _dbContext.TblSystemRoleName on sysu.IntSysRoleId equals sys.IntSysRoleId into sysrole
                                      from sys in sysrole.DefaultIfEmpty()
                                      where u.IntUserId == userId && u.IsActive == true && s.IsActive == true && p.IsActive == true && sys.IsActive == true && sysu.IsActive == true
                                      select new
                                      {
                                          u.IntUserId,
                                          u.IntBusinessUnitId,
                                          u.IntSectionId,
                                          s.StrSectionName,
                                          u.IntUserPositionId,
                                          p.StrPositionName,
                                          sysu.IntSysRoleId,
                                      }).AsNoTracking().FirstOrDefaultAsync();


                if (userInfo == null && flowUserStepsList.Any(a => a.StrAssignType == "group" && a.IntAssignId == userInfo.IntUserId))
                {
                    return new List<tblGetWriterGeneratedBillFlowDto>();
                }

                //IntSysRoleId == 3 for Manager 

                var currentApprove = (from fus in flowUserStepsList
                                      join fi in _dbContext.TblBillGenerationFlow on fus.IntFlowHeaderId equals fi.IntFlowHeaderId into flow
                                      from fi in flow.DefaultIfEmpty()
                                      join subTask in _dbContext.TblWorkOrderSubTask on fi.IntWorkOrderSubTaskId equals subTask.IntWorkOrderSubTaskId into subTasks
                                      from subTask in subTasks.DefaultIfEmpty()
                                      join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode into books
                                      from b in books.DefaultIfEmpty()
                                      join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId into assignees
                                      from assignee in assignees.DefaultIfEmpty()
                                      join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                      from unit in units.DefaultIfEmpty()
                                      join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                      from subtasklist in subtasklists.DefaultIfEmpty()
                                      join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                      from bu in buGroup.DefaultIfEmpty()
                                      join fs in _dbContext.TblFlowStepsListRow on fi.IntCurrentStepId equals fs.IntFlowStepsListRowId into fsGroup
                                      from fs in fsGroup.DefaultIfEmpty()
                                      where
                                      (
                                      fus.StrAssignType == "user"
                                          ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                          : fus.StrAssignType == "group"
                                              ? (userInfo.IntSysRoleId == 3
                                                  ? (b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                                   : false)
                                              : fus.StrAssignType == "role"
                                                  ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                                  : false)
                                      && fi.IsActive == true
                                      && fi.IsCancel == false
                                      && fi.IsComplete == false
                                      orderby fi.DteUpdatedDate descending
                                      select new
                                      {
                                          fi,
                                          b,
                                          subTask,
                                          bu,
                                          subtasklist,
                                          assignee,
                                          fs,
                                          fus
                                      }).ToList();


                // Load agreement details into memory
                var agreementDetails = await (from au in _dbContext.TblAgreementUserRow
                                              join ah in _dbContext.TblAgreementDetailsRow on au.IntAgreementHeaderId equals ah.IntAgreementHeaderId
                                              where au.IsActive == true && ah.IsActive == true
                                              select new
                                              {
                                                  au.IntUserId,
                                                  ah.IntBusinessUnitId,
                                                  ah.IntRnDsectionId,
                                                  ah.IntBookClassId,
                                                  ah.IntBookCategoryId,
                                                  ah.IntBookTypeId,
                                                  ah.IntBookPlanSubTaskId,
                                                  ah.NumMinAmount,
                                                  ah.NumMaxAmount
                                              }).ToListAsync();


                var result = currentApprove.Select(bill => new tblGetWriterGeneratedBillFlowDto
                {
                    BillGenerationFlowId = bill.fi.IntBillGenerationFlowId,
                    WorkOrderSubTaskId = bill.fi.IntWorkOrderSubTaskId,
                    WorkOrderNo = bill.fi.StrWorkOrderNo,
                    WorkOrderSubTaskName = bill.subtasklist.StrBookPlanSubTaskName,
                    BookCode = bill.subTask.StrBookCode,
                    BookNameEnglish = bill.b.StrBookNameEnglish,
                    SubTaskAssigneeUserId = (long)bill.subTask.IntSubTaskAssigneeUserId,
                    AssigneeUserName = bill.assignee.StrUserFullName,
                    WorkOrderStartTime = bill.subTask.DteSubTaskStartTime,
                    WorkOrderEndTime = bill.subTask.DteSubTaskEndTime,
                    BookPlanUnitId = bill.subTask.IntBookPlanUnitId,
                    BookPlanUnitName = bill.bu.StrBookPlanUnitName,
                    Comment = bill.fi.StrComment,

                    AcceptedWork = (bill.fi.IsBillGenerate == false)?bill.fi.IsBillStart==false?null:bill.fi.NumAcceptedWork: bill.fi.NumAcceptedWork,
                    BillAmountMax = (bill.fi.IsBillGenerate == false && bill.fi.IsBillStart == false) ? (decimal)agreementDetails
                                .Where(ad => ad.IntUserId == bill.subTask.IntSubTaskAssigneeUserId &&
                                              ad.IntBusinessUnitId == bill.b.IntBusinessUnitId &&
                                              ad.IntRnDsectionId == bill.b.IntRnDsectionId &&
                                              ad.IntBookClassId == bill.b.IntBookClassId &&
                                              ad.IntBookCategoryId == bill.b.IntBookCategoryId &&
                                              ad.IntBookTypeId == bill.b.IntBookTypeId &&
                                              ad.IntBookPlanSubTaskId == bill.subTask.IntBookPlanSubTaskId)
                                .Select(ad => (decimal)ad.NumMinAmount)  // Cast to decimal?
                                .FirstOrDefault() : bill.fi.NumBillAmountMax,

                    BillAmountMin = (bill.fi.IsBillGenerate == false && bill.fi.IsBillStart == false) ? (decimal)agreementDetails
                                .Where(ad => ad.IntUserId == bill.subTask.IntSubTaskAssigneeUserId &&
                                              ad.IntBusinessUnitId == bill.b.IntBusinessUnitId &&
                                              ad.IntRnDsectionId == bill.b.IntRnDsectionId &&
                                              ad.IntBookClassId == bill.b.IntBookClassId &&
                                              ad.IntBookCategoryId == bill.b.IntBookCategoryId &&
                                              ad.IntBookTypeId == bill.b.IntBookTypeId &&
                                              ad.IntBookPlanSubTaskId == bill.subTask.IntBookPlanSubTaskId)
                                .Select(ad => (decimal)ad.NumMinAmount)  // Cast to decimal?
                                .FirstOrDefault() : bill.fi.NumBillAmountMin,

                    AdvisedAmount = (bill.fi.IsBillGenerate == false) ? bill.fi.IsBillStart == false ? null : bill.fi.NumAdvisedAmount : bill.fi.NumAdvisedAmount,

                    FlowHeaderId = bill.fi.IntFlowHeaderId,
                    CurrentStepId = bill.fi.IntCurrentStepId,
                    Status = bill.fi.StrStatus,
                    StatusLevel = bill.fs.IntFlowStatusLevel,
                    IsFinalLevel = bill.fus.IsFinalLevel,
                    IsUpdate = bill.fus.IsUpdate,
                    IsApprove = bill.fus.IsApprove,
                    IsReject = bill.fus.IsReject,
                    IsCancel = bill.fus.IsCancel,
                    IsBillGenerate = bill.fi.IsBillGenerate,
                    IsBillStart = bill.fi.IsBillStart,
                }).ToList();

                return result.GroupBy(x => x.BillGenerationFlowId).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get writer bill Approval History
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetWriterGeneratedBillFlowDto>> GetWriterBillGenerationHistory(long userId, string flowCode)
        {
            try
            {             
                var flowUserStepsList = await (from ufs in _dbContext.TblFlowUserStepsRow
                                               join fh in _dbContext.TblFlowHeader
                                                   on ufs.IntFlowHeaderId equals fh.IntFlowHeaderId
                                               where
                                                   //fh.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower()
                                                   flowCode.Contains(fh.StrFlowCode)
                                                   && fh.IsActive == true
                                                   && ufs.IsActive == true
                                                   && (
                                                       (ufs.StrAssignType == "user" && ufs.IntAssignId == userId)
                                                       || (ufs.StrAssignType == "group" && _dbContext.TblUserGroupRow.Any(gr =>
                                                           gr.IntUserGroupHeaderId == ufs.IntAssignId && gr.IntUserId == userId && gr.IsActive == true))
                                                       || (ufs.StrAssignType == "role" && _dbContext.TblUserInfo.Any(ur =>
                                                           ur.IntUserRoleId == ufs.IntAssignId && ur.IntUserId == userId && ur.IsActive == true))
                                                   )
                                               group ufs by new
                                               {
                                                   ufs.IntFlowHeaderId,
                                                   ufs.IntFlowStepsListRowId,
                                                   ufs.IsFinalLevel,
                                                   ufs.IsUpdate,
                                                   ufs.IsApprove,
                                                   ufs.IsReject,
                                                   ufs.IsCancel,
                                                   ufs.StrAssignType
                                               } into grouped
                                               select new TblFlowUserStepsRow
                                               {
                                                   IntFlowHeaderId = grouped.Key.IntFlowHeaderId,
                                                   IntFlowStepsListRowId = grouped.Key.IntFlowStepsListRowId,
                                                   IsFinalLevel = grouped.Key.IsFinalLevel,
                                                   IsUpdate = grouped.Key.IsUpdate,
                                                   IsApprove = grouped.Key.IsApprove,
                                                   IsReject = grouped.Key.IsReject,
                                                   IsCancel = grouped.Key.IsCancel,
                                                   StrAssignType = grouped.Key.StrAssignType
                                               }).AsNoTracking().ToListAsync();

                List<tblGetWriterGeneratedBillFlowDto> currentApprove = new List<tblGetWriterGeneratedBillFlowDto>();

                currentApprove = (from fus in flowUserStepsList
                                      join fh in _dbContext.TblBillGenerationFlowHistory on fus.IntFlowStepsListRowId equals fh.IntFlowStepId
                                      join fi in _dbContext.TblBillGenerationFlow on fh.IntBillGenerationFlowId equals fi.IntBillGenerationFlowId
                                      join subTask in _dbContext.TblWorkOrderSubTask on fi.IntWorkOrderSubTaskId equals subTask.IntWorkOrderSubTaskId into subTasks
                                      from subTask in subTasks.DefaultIfEmpty()
                                      join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode into books
                                      from b in books.DefaultIfEmpty()
                                      join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId into assignees
                                      from assignee in assignees.DefaultIfEmpty()
                                      join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                      from unit in units.DefaultIfEmpty()
                                      join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                      from subtasklist in subtasklists.DefaultIfEmpty()
                                      join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                      from bu in buGroup.DefaultIfEmpty()
                                      join fs in _dbContext.TblFlowStepsListRow on fi.IntCurrentStepId equals fs.IntFlowStepsListRowId into fsGroup
                                      from fs in fsGroup.DefaultIfEmpty()
                                      where fi.IsActive == true
                                            && (b == null || b.IsActive == true)
                                            && fh.IsActive == true
                                            && fh.IntUpdatedBy == userId
                                      orderby fh.DteUpdatedDate descending
                                      group new { fi, b, subTask, subtasklist, assignee, bu } by fi.IntBillGenerationFlowId into grouped
                                      select new tblGetWriterGeneratedBillFlowDto
                                      {
                                          BillGenerationFlowId = grouped.Key,
                                          WorkOrderSubTaskId = grouped.FirstOrDefault().fi.IntWorkOrderSubTaskId,
                                          WorkOrderNo = grouped.FirstOrDefault().fi.StrWorkOrderNo,
                                          WorkOrderSubTaskName = grouped.FirstOrDefault().subtasklist?.StrBookPlanSubTaskName,
                                          BookCode = grouped.First().subTask.StrBookCode,
                                          BookNameEnglish = grouped.FirstOrDefault().b?.StrBookNameEnglish,
                                          SubTaskAssigneeUserId = grouped.FirstOrDefault().subTask?.IntSubTaskAssigneeUserId ?? 0,
                                          AssigneeUserName = grouped.FirstOrDefault().assignee?.StrUserFullName,
                                          WorkOrderStartTime = (DateTime)(grouped.FirstOrDefault().subTask?.DteSubTaskStartTime),
                                          WorkOrderEndTime = (DateTime)(grouped.FirstOrDefault().subTask?.DteSubTaskEndTime),
                                          BookPlanUnitId = grouped.FirstOrDefault().subTask?.IntBookPlanUnitId,
                                          BookPlanUnitName = grouped.FirstOrDefault().bu?.StrBookPlanUnitName,
                                          Comment = grouped.FirstOrDefault().fi.StrComment,
                                          Status = grouped.FirstOrDefault().fi.StrStatus,
                                          AcceptedWork = grouped.FirstOrDefault().fi.NumAcceptedWork,
                                          BillAmountMax = grouped.FirstOrDefault().fi.NumBillAmountMax,
                                          BillAmountMin = grouped.FirstOrDefault().fi.NumBillAmountMin,
                                          AdvisedAmount = grouped.FirstOrDefault().fi.NumAdvisedAmount,
                                      }).ToList();

                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Get writer bill Log By
        /// </summary>
        /// <param name="billGenerationFlowId"></param>
        /// <returns></returns>
        public async Task<List<tblApprovalLogDto>> GetWriterBillApprovalLog(long billGenerationFlowId,string? workOrderNo)
        {
            //Get the flow header id for this instance

            var flowInstance = await _dbContext.TblBillGenerationFlow
                .Where(fi => (fi.IntBillGenerationFlowId == billGenerationFlowId || fi.StrWorkOrderNo == workOrderNo) && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete,fi.IntBillGenerationFlowId })
                .FirstOrDefaultAsync();

            //Get all history entries

            var historyEntries = await _dbContext.TblBillGenerationFlowHistory
                .Where(h => h.IntBillGenerationFlowId == flowInstance.IntBillGenerationFlowId && h.IsActive)
                .OrderByDescending(h => h.DteCreatedDate)
                .Select(h => new
                {
                    h.IntBillGenerationFlowHistoryId,
                    h.IntFlowStepId,
                    h.StrAction,
                    h.StrActionType,
                    h.StrNextAction,
                    h.StrComment,
                    h.IntUpdatedBy,
                    h.DteCreatedDate,
                    h.DteUpdatedDate,
                }).ToListAsync();

            //Get user information
            var userIds = historyEntries.Select(h => h.IntUpdatedBy).Distinct().ToList();

            var users = await _dbContext.TblUserInfo
                .Where(u => userIds.Contains(u.IntUserId))
                .ToDictionaryAsync(u => u.IntUserId, u => u.StrUserFullName);

            var approvalLogs = new List<tblApprovalLogDto>();
            for (int i = 0; i < historyEntries.Count; i++)
            {
                var currentEntry = historyEntries[i];

                var duration = currentEntry.StrActionType == null ? DateTime.Now - currentEntry.DteCreatedDate : (currentEntry.DteUpdatedDate - currentEntry.DteCreatedDate);

                approvalLogs.Add(new tblApprovalLogDto
                {
                    Id = historyEntries.Count - i,
                    ReviewedBy = users.TryGetValue(currentEntry.IntUpdatedBy, out var name) ? name : "TBD",
                    ReviewedDate = (DateTime)currentEntry.DteUpdatedDate,
                    ProcessingTime = FormatDuration((TimeSpan)duration),
                    CurrentStatus = currentEntry.StrAction,
                    NextStatus = currentEntry.StrActionType == null ? "Pending" : currentEntry.StrNextAction,
                    Remarks = currentEntry.StrComment ?? "TBD"
                });
            }
            return approvalLogs;
        }

        /// <summary>
        /// Time duration formatter for approval log
        /// </summary>
        /// <param name="duration"></param>
        /// <returns></returns>
        private string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalDays >= 1)
                return $"{duration.Days}D : {duration.Hours}H";
            else if (duration.TotalHours >= 1)
                return $"{duration.Hours}H : {duration.Minutes}M";
            else
                return $"{duration.Minutes}M : {duration.Seconds}S";
        }

        /// <summary>
        /// All writer bill Status Which Are In Approval Flow
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetAllBookStatusDto>> GetAllWriterGeneratedBill()
        {
            try
            {
                List<tblGetAllBookStatusDto> res = new List<tblGetAllBookStatusDto>();

                res = await (from i in _dbContext.TblFlowInstance
                             join b in _dbContext.TblBookInfoBuffer on i.IntBookBufferId equals b.IntBookBufferId
                             where i.IsActive == true && b.IsActive == true && i.IsComplete == false
                             orderby i.DteUpdatedDate descending
                             select new tblGetAllBookStatusDto
                             {
                                 BookInstanceId = i.IntFlowInstanceId,
                                 BookCode = i.StrBookCode,
                                 BookMode = _dbContext.TblBookMode.Where(n => n.IntBookModeId == b.IntBookModeId && n.IsActive == true).Select(n => n.StrBookModeName).FirstOrDefault(),
                                 BookName = b.StrBookNameEnglish,
                                 ProjectSeries = _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == b.IntProjectSeriesId && n.IsActive == true).Select(n => n.StrProjectSeriesName).FirstOrDefault(),
                                 BookClass = _dbContext.TblBookClass.Where(n => n.IntBookClassId == b.IntBookClassId && n.IsActive == true).Select(n => n.StrBookClassName).FirstOrDefault(),
                                 BookType = _dbContext.TblBookType.Where(n => n.IntBookTypeId == b.IntBookTypeId && n.IsActive == true).Select(n => n.StrBookTypeName).FirstOrDefault(),
                                 Edition = _dbContext.TblYear.Where(n => n.IntYearId == b.IntEditionYearId && n.IsActive == true).Select(n => n.StrYearNameEnglish).FirstOrDefault(),
                                 Subject = _dbContext.TblSubject.Where(n => n.IntSubjectId == b.IntSubjectId && n.IsActive == true).Select(n => n.StrSubjectName).FirstOrDefault(),
                                 Paper = _dbContext.TblPaper.Where(n => n.IntPaperId == b.IntPaperId && n.IsActive == true).Select(n => n.StrPaperName).FirstOrDefault(),
                                 Status = i.StrStatus
                             }).ToListAsync();

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private async Task<string> BillGenerateNo(char prefix)
        {
            string bill = "WB";
            string currentDate = DateTime.Now.ToString("yyMM");

            // Get the last bill number
            var lastBill = await _dbContext.TblWriterBillGeneration
                .OrderByDescending(b => b.IntWriterBillGenerationId)
                .FirstOrDefaultAsync();

            int sequenceNumber = 1;

            if (lastBill != null)
            {

                string lastSequence = lastBill.StrWriterBillGenerationNo.Substring(lastBill.StrWriterBillGenerationNo.Length - 3);
                sequenceNumber = int.Parse(lastSequence) + 1;
            }

            string formattedSequence = sequenceNumber.ToString("D3");

            string billNumber = $"{prefix}{bill}{currentDate}{formattedSequence}";

            return billNumber;
        }
        private string GenerateTransactionNo(long businessUnitId)
        {
            // Get the company prefix fist character

            var companyPrefix = _dbContext.TblBusinessUnit
                .Where(b => b.IntBusinessUnitId == businessUnitId && b.IsActive == true)
                .Select(b => b.StrCompanyName)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(companyPrefix))
            {
                throw new InvalidOperationException("Business unit not found or inactive.");
            }

            var prefixCompany = companyPrefix[0];

            string prefix = $"{prefixCompany}WT";
            string currentDate = DateTime.Now.ToString("yyMM");


            string uniqueDigits = (DateTime.Now.Ticks % 100000).ToString("D5");

            return $"{prefix}{currentDate}{uniqueDigits}";
        }
        #endregion
    }
}
