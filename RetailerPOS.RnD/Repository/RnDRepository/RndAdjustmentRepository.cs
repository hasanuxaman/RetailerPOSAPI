using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.AdjustmentDto;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.IUserLogRepository;

using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.RnD.Repository.RnDRepository
{
    public class RndAdjustmentRepository : IRndAdjustmentRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        public RndAdjustmentRepository(ALFGRPDB dbContext, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;

        }

        public async Task<MessageResponseModel> CreateRndAdjustment(tblCreateAdjustmentDto adjustment)
        {
            MessageResponseModel mes = new MessageResponseModel();

            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var IsExist = await _dbContext.TblAdjustmentFlow.AnyAsync(fi => fi.IntAdjustmentId == adjustment.AdjustmentId && fi.StrAdjustmentType.Trim().ToLower() == adjustment.AdjustmentType.Trim().ToLower() && fi.IsActive == true);

                    if (IsExist)
                    {
                        mes.success = false;
                        mes.statuscode = 400;
                        mes.message = "Request already exists.";
                        return mes;
                    }

                    // Fetch the adjustment flow based on FlowCode="F103" for Task and FlowCode="F104" for SubTask
                    var adjustmentFlow = await _dbContext.TblFlowHeader.FirstOrDefaultAsync(fh => fh.StrFlowCode.Trim().ToLower() == adjustment.FlowCode.Trim().ToLower() && fh.IsActive == true);

                    if (adjustmentFlow == null)
                    {
                        mes.success = false;
                        mes.statuscode = 404;
                        mes.message = "Flow not found or inactive.";
                        return mes;
                    }

                    // Get the initial step for the flow
                    var initialStep = await _dbContext.TblFlowStepsListRow
                        .Where(s => s.IntFlowHeaderId == adjustmentFlow.IntFlowHeaderId && s.IsActive == true)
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

                    var allAdjustmentFlow = new TblAdjustmentFlow
                    {
                        IntFlowHeaderId = adjustmentFlow.IntFlowHeaderId,
                        IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                        StrStatus = ss,
                        IntAdjustmentId = adjustment.AdjustmentId,
                        StrAdjustmentType = adjustment.AdjustmentType,
                        StrComment = adjustment.Comment,
                        IntCreatedBy = adjustment.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        IntUpdatedBy = adjustment.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        IsCancel = false,
                        IsActive = true,
                        IsComplete = false,

                    };

                    _dbContext.TblAdjustmentFlow.Add(allAdjustmentFlow);
                    await _dbContext.SaveChangesAsync();


                    if (adjustment.AdjustmentTask != null)
                    {
                        var adjustmentValues = adjustment.AdjustmentTask.Select(task => new TblAdjustmentValue
                        {
                            IntAdjustmentFlowId = allAdjustmentFlow.IntAdjustmentFlowId,
                            StrAdjustmentKey = task.AdjustmentKey,
                            StrAdjustmentValue = task.AdjustmentValue,
                            IntUpdatedBy = adjustment.UpdatedBy,
                            IntCreatedBy = adjustment.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                        }).ToList();

                        _dbContext.TblAdjustmentValue.AddRange(adjustmentValues);
                        await _dbContext.SaveChangesAsync();
                    }


                    var historyEntry = new TblAdjustmentFlowHistory
                    {
                        IntAdjustmentFlowId = allAdjustmentFlow.IntAdjustmentFlowId,
                        IntFlowStepId = initialStep.IntFlowStepsListRowId,
                        StrAction = ss,
                        IntCreatedBy = adjustment.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                    };

                    _dbContext.TblAdjustmentFlowHistory.Add(historyEntry);
                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = $"Request created successfully.";
                    return mes;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Error creating request: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// There provide RND  Approval Process there are three actions: Approve, Reject, Cancel
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> AdjustmentRequestApprovalProcess(tblAdjustmentApprovalProcessDto adjustmentProcess)
        {
            var mes = new MessageResponseModel();

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {

                var flowInstance = await _dbContext.TblAdjustmentFlow.FirstOrDefaultAsync(fi => fi.IntAdjustmentFlowId == adjustmentProcess.Id && fi.IsActive == true);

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

                if (!await HasPermissionForAction(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId, adjustmentProcess.updatedBy))
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "You don't have permission to perform this action.";
                    return mes;
                }

                switch (adjustmentProcess.action.ToLower())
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
                            mes = await ApproveStep(flowInstance, currentStep, adjustmentProcess);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, adjustmentProcess);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, adjustmentProcess);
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
        private async Task<MessageResponseModel> ApproveStep(TblAdjustmentFlow flowInstance, TblFlowStepsListRow currentStep, tblAdjustmentApprovalProcessDto adjustmentProcess)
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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, flowInstance.IntAdjustmentFlowId, adjustmentProcess.updatedBy, currentStep.IntFlowStepsListRowId);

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
                        flowInstance.IntUpdatedBy = adjustmentProcess.updatedBy;
                        flowInstance.StrStatus = "Completed";
                        flowInstance.DteUpdatedDate = DateTime.Now;
                        flowInstance.IsComplete = true;

                        var flowHistory = await _dbContext.TblAdjustmentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntAdjustmentFlowHistoryId)
                                .FirstOrDefaultAsync();

                        flowHistory.StrComment = adjustmentProcess.comments;
                        flowHistory.StrActionType = "approve";
                        flowHistory.StrNextAction = "Completed";
                        flowHistory.IntUpdatedBy = adjustmentProcess.updatedBy;
                        flowHistory.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblAdjustmentFlowHistory.Update(flowHistory);

                        #region Adjustment Request

                        if (adjustmentProcess.AdjustmentType == "task")
                        {
                            var task = await _dbContext.TblBookPlanRow.FirstOrDefaultAsync(t => t.IntBookPlanRowId == flowInstance.IntAdjustmentId && t.IsActive == true);
                            if (task != null)
                            {
                                var adjustmentValues = await _dbContext.TblAdjustmentValue.FirstOrDefaultAsync(v => v.IntAdjustmentFlowId == task.IntBookPlanRowId && v.IsActive == true);

                                if (adjustmentValues != null)
                                {
                                    if (DateTime.TryParse(adjustmentValues.StrAdjustmentValue, out DateTime parsedDateTime))
                                    {
                                        task.IntUpdatedBy = adjustmentProcess.updatedBy;
                                        task.DteUpdatedDate = DateTime.Now;
                                        task.DteBookPlanEndTime = parsedDateTime;

                                        _dbContext.TblBookPlanRow.Update(task);

                                        await _dbContext.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        throw new Exception($"The value '{adjustmentValues.StrAdjustmentValue}' cannot be converted to a DateTime.");
                                    }
                                }
                            }
                        }
                        else if (adjustmentProcess.AdjustmentType == "subtask")
                        {
                            var subTask = await _dbContext.TblBookPlanRowSubTask.FirstOrDefaultAsync(s => s.IntBookPlanSubTaskId == flowInstance.IntAdjustmentId && s.IsActive == true);

                            if (subTask != null)
                            {
                                var adjustmentValues = await _dbContext.TblAdjustmentValue.FirstOrDefaultAsync(v => v.IntAdjustmentFlowId == subTask.IntBookPlanSubTaskId && v.IsActive == true);

                                if (adjustmentValues != null)
                                {
                                    if (DateTime.TryParse(adjustmentValues.StrAdjustmentValue, out DateTime parsedDateTime))
                                    {
                                        subTask.IntUpdatedBy = adjustmentProcess.updatedBy;
                                        subTask.DteUpdatedDate = DateTime.Now;
                                        subTask.DteSubTaskEndTime = parsedDateTime;

                                        _dbContext.TblBookPlanRowSubTask.Update(subTask);

                                        await _dbContext.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        throw new Exception($"The value '{adjustmentValues.StrAdjustmentValue}' cannot be converted to a DateTime.");
                                    }
                                }
                            }

                        }
                        else if (adjustmentProcess.AdjustmentType == "workorder")
                        {
                            var workOrder = await _dbContext.TblWorkOrderSubTask.FirstOrDefaultAsync(w => w.IntWorkOrderSubTaskId == flowInstance.IntAdjustmentId && w.IsActive == true);
                            if (workOrder != null)
                            {
                                var adjustmentValues = await _dbContext.TblAdjustmentValue.FirstOrDefaultAsync(v => v.IntAdjustmentFlowId == workOrder.IntWorkOrderSubTaskId && v.IsActive == true);

                                if (adjustmentValues != null)
                                {
                                    if (DateTime.TryParse(adjustmentValues.StrAdjustmentValue, out DateTime parsedDateTime))
                                    {
                                        workOrder.IntUpdatedBy = adjustmentProcess.updatedBy;
                                        workOrder.DteUpdatedDate = DateTime.Now;
                                        workOrder.DteSubTaskEndTime = parsedDateTime;

                                        _dbContext.TblWorkOrderSubTask.Update(workOrder);

                                        await _dbContext.SaveChangesAsync();
                                    }
                                    else
                                    {
                                        throw new Exception($"The value '{adjustmentValues.StrAdjustmentValue}' cannot be converted to a DateTime.");
                                    }
                                }
                            }
                        }

                        #endregion

                        mes.message = "Final approval reached. Adjustment completed.";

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

                        var isPresent = await _dbContext.TblAdjustmentFlowHistory
                            .AnyAsync(h => h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId &&
                                                              h.IntFlowStepId == nextStep.IntNextFlowStepsListRowId && h.IsActive == true && h.StrActionType != "reject");
                        if (!isPresent)
                        {
                            flowInstance.IntUpdatedBy = adjustmentProcess.updatedBy;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblAdjustmentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntAdjustmentFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = adjustmentProcess.comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = adjustmentProcess.updatedBy;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblAdjustmentFlowHistory.Update(flowHistory);

                            var historyEntry = new TblAdjustmentFlowHistory
                            {
                                IntAdjustmentFlowId = flowInstance.IntAdjustmentFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = adjustmentProcess.updatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                                //StrComments = comments
                            };

                            _dbContext.TblAdjustmentFlowHistory.Add(historyEntry);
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
                            flowInstance.IntUpdatedBy = adjustmentProcess.updatedBy;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblAdjustmentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntAdjustmentFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = adjustmentProcess.comments ?? "";
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = adjustmentProcess.updatedBy;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblAdjustmentFlowHistory.Update(flowHistory);



                            var historyEntry = new TblAdjustmentFlowHistory
                            {
                                IntAdjustmentFlowId = flowInstance.IntAdjustmentFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = adjustmentProcess.updatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                            };

                            _dbContext.TblAdjustmentFlowHistory.Add(historyEntry);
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
        private async Task CreateResetFlowHistoryEntry(TblAdjustmentFlow flowInstance, TblFlowStepsListRow firstStep, long WriterPaymentFlowId, long actorId, long currentStep)
        {
            var ss = await (from i in _dbContext.TblFlowStepsListRow
                            join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblAdjustmentFlowHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId && h.IsActive == true)
                            .OrderByDescending(h => h.IntAdjustmentFlowHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComment = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _dbContext.TblAdjustmentFlowHistory.Update(flowHistory);

            var historyEntry = new TblAdjustmentFlowHistory
            {
                IntAdjustmentFlowId = flowInstance.IntAdjustmentFlowId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrAction = ss,
                //IntUpdatedBy = updatedBy,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _dbContext.TblAdjustmentFlowHistory.Add(historyEntry);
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
        private async Task<MessageResponseModel> RejectStep(TblAdjustmentFlow flowInstance, TblFlowStepsListRow currentStep, tblAdjustmentApprovalProcessDto adjustmentProcess)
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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, flowInstance.IntAdjustmentFlowId, adjustmentProcess.updatedBy, currentStep.IntFlowStepsListRowId);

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
                flowInstance.IntUpdatedBy = adjustmentProcess.updatedBy;
                flowInstance.DteUpdatedDate = DateTime.Now;

                var flowHistory = _dbContext.TblAdjustmentFlowHistory
                                   .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                   && h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId && h.IsActive == true)
                                   .OrderByDescending(h => h.IntAdjustmentFlowHistoryId)
                                   .FirstOrDefault();

                flowHistory.StrComment = adjustmentProcess.comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = adjustmentProcess.updatedBy;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _dbContext.TblAdjustmentFlowHistory.Update(flowHistory);

                var historyEntry = new TblAdjustmentFlowHistory
                {
                    IntAdjustmentFlowId = flowInstance.IntAdjustmentFlowId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrAction = ss,
                    //StrActionType = "Reject",
                    //IntUpdatedBy = actorId,
                    IntCreatedBy = adjustmentProcess.updatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsCancel = false,
                    IsActive = true
                    //StrComments = comments
                };

                _dbContext.TblAdjustmentFlowHistory.Add(historyEntry);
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
        private async Task<MessageResponseModel> CancelFlow(TblAdjustmentFlow flowInstance, TblFlowStepsListRow currentStep, tblAdjustmentApprovalProcessDto adjustmentProcess)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = adjustmentProcess.updatedBy;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblAdjustmentFlowHistory
                .Where(h => h.IntAdjustmentFlowId == flowInstance.IntAdjustmentFlowId)
                .OrderByDescending(s => s.IntAdjustmentFlowHistoryId)
                .ToListAsync();

            bool isFirstMatchUpdated = false;

            foreach (var item in flowHistory)
            {
                if (!isFirstMatchUpdated && item.IntFlowStepId == currentStep.IntFlowStepsListRowId)
                {
                    item.StrComment = adjustmentProcess.comments;
                    item.StrActionType = "cancel";
                    item.StrNextAction = "Canceled";
                    item.IntUpdatedBy = adjustmentProcess.updatedBy;
                    item.IsCancel = true;
                    item.DteUpdatedDate = DateTime.Now;
                    isFirstMatchUpdated = true;
                }
                else
                {
                    item.IsCancel = true;
                }
            }

            _dbContext.TblAdjustmentFlowHistory.UpdateRange(flowHistory);
            await _dbContext.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }


        /// <summary>
        /// Get RndAdjustmen Request List Which are already created
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="businessUnitId"></param>
        /// <param name="flowCode"></param>
        /// <param name="adjustmentType"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<IEnumerable<dynamic>> GetRndAdjustmentRequest(long userId, long? businessUnitId, string? flowCode, string? adjustmentType)
        {
            try
            {
                var flowId = await _dbContext.TblFlowHeader.Where(n => n.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

                var userStepsQuery = _dbContext.TblFlowUserStepsRow
                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && u.IntFlowHeaderId == flowId && u.IsActive == true)
                    .Select(u => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = u.IntFlowHeaderId,
                        IntFlowStepsListRowId = u.IntFlowStepsListRowId,
                        IsFinalLevel = u.IsFinalLevel,
                        IsUpdate = u.IsUpdate,
                        IsApprove = u.IsApprove,
                        IsReject = u.IsReject,
                        IsCancel = u.IsCancel,
                        StrAssignType = u.StrAssignType
                    });

                var groupStepsQuery = _dbContext.TblUserGroupHeader
                    .Join(_dbContext.TblUserGroupRow, gh => gh.IntUserGroupHeaderId, gr => gr.IntUserGroupHeaderId, (gh, gr) => new { gh, gr })
                    .Where(x => x.gr.IntUserId == userId && x.gr.IsActive == true && x.gh.IsActive == true)
                    .Join(_dbContext.TblFlowUserStepsRow, ug => ug.gh.IntUserGroupHeaderId, ugs => ugs.IntAssignId, (ug, ugs) => new { ug, ugs })
                    .Where(x => x.ugs.StrAssignType == "group" && x.ugs.IsActive == true && x.ugs.IntFlowHeaderId == flowId)
                    .Select(x => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = x.ugs.IntFlowHeaderId,
                        IntFlowStepsListRowId = x.ugs.IntFlowStepsListRowId,
                        IsFinalLevel = x.ugs.IsFinalLevel,
                        IsUpdate = x.ugs.IsUpdate,
                        IsApprove = x.ugs.IsApprove,
                        IsReject = x.ugs.IsReject,
                        IsCancel = x.ugs.IsCancel,
                        StrAssignType = x.ugs.StrAssignType
                    });

                var roleStepsQuery = _dbContext.TblUserInfo
                    .Join(_dbContext.TblRoleHeader, ur => ur.IntUserRoleId, r => r.IntRoleHeaderId, (ur, r) => new { ur, r })
                    .Where(x => x.ur.IntUserId == userId && x.ur.IsActive == true)
                    .Join(_dbContext.TblFlowUserStepsRow, ur => ur.r.IntRoleHeaderId, urs => urs.IntAssignId, (ur, urs) => new { ur, urs })
                    .Where(x => x.urs.StrAssignType == "role" && x.urs.IsActive == true && x.urs.IntFlowHeaderId == flowId)
                    .Select(x => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = x.urs.IntFlowHeaderId,
                        IntFlowStepsListRowId = x.urs.IntFlowStepsListRowId,
                        IsFinalLevel = x.urs.IsFinalLevel,
                        IsUpdate = x.urs.IsUpdate,
                        IsApprove = x.urs.IsApprove,
                        IsReject = x.urs.IsReject,
                        IsCancel = x.urs.IsCancel,
                        StrAssignType = x.urs.StrAssignType
                    });

                var flowUserStepsList = await userStepsQuery
                    .Concat(groupStepsQuery)
                    .Concat(roleStepsQuery)
                    .ToListAsync();

                IEnumerable<dynamic> currentApprove = new List<dynamic>();

                if (flowUserStepsList != null)
                {
                    if (adjustmentType == "task")
                    {
                        currentApprove = GetAdjustmentBookPlanTask(flowUserStepsList, userId, businessUnitId, flowCode, adjustmentType);
                    }
                    else if (adjustmentType == "subtask") //there also get workorder
                    {
                        currentApprove = GetAdjustmentBookSubTask(flowUserStepsList, userId, businessUnitId, flowCode, adjustmentType);
                    }
                    else
                    {
                        currentApprove = new List<dynamic>();
                    }
                }

                return currentApprove;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private IEnumerable<dynamic> GetAdjustmentBookPlanTask(List<TblFlowUserStepsRow> flowUserStepsList, long userId, long? businessUnitId, string? flowCode, string? adjustmentType)
        {

            var userInfo = (from u in _dbContext.TblUserInfo
                            where u.IntUserId == userId && u.IsActive == true
                            join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into section
                            from s in section.DefaultIfEmpty()
                            join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into position
                            from p in position.DefaultIfEmpty()
                            join sysu in _dbContext.TblSystemUserRolePermission on u.IntUserId equals sysu.IntUserId into sysuser
                            from sysu in sysuser.DefaultIfEmpty()
                            join sys in _dbContext.TblSystemRoleName on sysu.IntSysRoleId equals sys.IntSysRoleId into sysrole
                            from sys in sysrole.DefaultIfEmpty()
                            where s.IsActive == true && p.IsActive == true && sys.IsActive == true && sysu.IsActive == true
                            select new
                            {
                                u.IntUserId,
                                u.IntBusinessUnitId,
                                u.IntSectionId,
                                s.StrSectionName,
                                u.IntUserPositionId,
                                p.StrPositionName,
                                sysu.IntSysRoleId,
                            }).AsNoTracking().FirstOrDefault();

            if (userInfo == null && flowUserStepsList.Any(a => a.StrAssignType == "group" && a.IntAssignId == userInfo.IntUserId))
            {
                return new List<tblGetRndAdjustmentRequestDto>();
            }

            var query = (from fus in flowUserStepsList
                         join fi in _dbContext.TblAdjustmentFlow on fus.IntFlowHeaderId equals fi.IntFlowHeaderId
                         where fi.StrAdjustmentType == adjustmentType
                         join bp in _dbContext.TblBookPlanRow on fi.IntAdjustmentId equals bp.IntBookPlanRowId
                         join b in _dbContext.TblBookInfo on bp.StrBookCode equals b.StrBookCode
                         where (
                            fus.StrAssignType == "user"
                                ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                : fus.StrAssignType == "group"
                                    ? (userInfo.IntSysRoleId == 3
                                        ? (b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                            //: (userInfo.IntSysRoleId == 4 && bs.IntSectionId == userInfo.IntSectionId)
                                            //    ? b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                            : false)
                                    : fus.StrAssignType == "role"
                                        ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                        : false) &&
                         fi.IsActive == true && fi.IsCancel == false && fi.IsComplete == false
                         select new
                         {
                             AdjustmentFlowId = fi.IntAdjustmentFlowId,
                             AdjustmentId = fi.IntAdjustmentId,
                             FlowHeaderId = fi.IntFlowHeaderId,
                             CurrentStepId = fi.IntCurrentStepId,
                             AdjustmentStatus = fi.StrStatus,
                             AdjustmentType = fi.StrAdjustmentType,
                             IsComplete = fi.IsComplete,
                             Comment = fi.StrComment,
                             StatusLevel = _dbContext.TblFlowStepsListRow
                                 .Where(n => n.IntFlowStepsListRowId == fi.IntCurrentStepId && n.IsActive == true)
                                 .Select(n => n.IntFlowStatusLevel)
                                 .FirstOrDefault(),
                             IsFinalLevel = fus.IsFinalLevel,
                             IsUpdate = fus.IsUpdate,
                             IsApprove = fus.IsApprove,
                             IsReject = fus.IsReject,
                             IsCancel = fus.IsCancel,
                             AdjustmentData = (from task in _dbContext.TblBookPlanTask
                                               where bp.IntBookPlanTaskId == task.IntBookPlanTaskId
                                               join u in _dbContext.TblUserInfo on bp.IntAssigneeUserId equals u.IntUserId
                                               join adv in _dbContext.TblAdjustmentValue on fi.IntAdjustmentFlowId equals adv.IntAdjustmentFlowId
                                               where u.IsActive == true
                                               select new tblGetAdjustmentTaskDto
                                               {
                                                   BookCode = bp.StrBookCode,
                                                   BookPlanTaskId = bp.IntBookPlanRowId,
                                                   BookPlanTaskName = task.StrBookPlanTaskName,
                                                   AssigneeUserId = bp.IntAssigneeUserId,
                                                   AssigneeUserName = u.StrUserFullName,
                                                   BookPlanStartTime = bp.DteBookPlanStartTime,
                                                   BookPlanEndTime = bp.DteBookPlanEndTime,
                                                   AdjustnemtDateTime = adv.StrAdjustmentValue,
                                               }).FirstOrDefault()
                         }).ToList();

            return query.Select(item => new tblGetRndAdjustmentRequestDto
            {
                AdjustmentFlowId = item.AdjustmentFlowId,
                AdjustmentId = item.AdjustmentId,
                FlowHeaderId = item.FlowHeaderId,
                CurrentStepId = item.CurrentStepId,
                AdjustmentStatus = item.AdjustmentStatus,
                AdjustmentType = item.AdjustmentType,
                AdjustmentData = item.AdjustmentData,
                IsComplete = item.IsComplete,
                Comment = item.Comment,
                StatusLevel = item.StatusLevel,
                IsFinalLevel = item.IsFinalLevel,
                IsUpdate = item.IsUpdate,
                IsApprove = item.IsApprove,
                IsReject = item.IsReject,
                IsCancel = item.IsCancel
            }).ToList();
        }

        private IEnumerable<dynamic> GetAdjustmentBookSubTask(List<TblFlowUserStepsRow> flowUserStepsList, long userId, long? businessUnitId, string? flowCode, string? adjustmentType)
        {
            try
            {
                var userInfo = (from u in _dbContext.TblUserInfo
                                where u.IntUserId == userId && u.IsActive == true
                                join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into section
                                from s in section.DefaultIfEmpty()
                                join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into position
                                from p in position.DefaultIfEmpty()
                                join sysu in _dbContext.TblSystemUserRolePermission on u.IntUserId equals sysu.IntUserId into sysuser
                                from sysu in sysuser.DefaultIfEmpty()
                                join sys in _dbContext.TblSystemRoleName on sysu.IntSysRoleId equals sys.IntSysRoleId into sysrole
                                from sys in sysrole.DefaultIfEmpty()
                                where s.IsActive == true && p.IsActive == true && sys.IsActive == true && sysu.IsActive == true
                                select new
                                {
                                    u.IntUserId,
                                    u.IntBusinessUnitId,
                                    u.IntSectionId,
                                    s.StrSectionName,
                                    u.IntUserPositionId,
                                    p.StrPositionName,
                                    sysu.IntSysRoleId,
                                }).AsNoTracking().FirstOrDefault();

                if (userInfo == null && flowUserStepsList.Any(a => a.StrAssignType == "group" && a.IntAssignId == userInfo.IntUserId))
                {
                    return new List<tblGetRndAdjustmentRequestDto>();
                }

                var query = (from fus in flowUserStepsList
                             join fi in _dbContext.TblAdjustmentFlow on fus.IntFlowHeaderId equals fi.IntFlowHeaderId
                             where fi.StrAdjustmentType == "subtask"
                             join bp in _dbContext.TblBookPlanRowSubTask on fi.IntAdjustmentId equals bp.IntBookPlanRowSubTaskId
                             join b in _dbContext.TblBookInfo on bp.StrBookCode equals b.StrBookCode
                             join bs in _dbContext.TblRnDsection on b.IntRnDsectionId equals bs.IntRnDsectionId into rndsection
                             from bs in rndsection.DefaultIfEmpty()
                             join us in _dbContext.TblSection on bs.IntSectionId equals us.IntSectionId into usersection
                             from us in usersection.DefaultIfEmpty()
                             where (
                                fus.StrAssignType == "user"
                                    ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                    : fus.StrAssignType == "group"
                                        ? (userInfo.IntSysRoleId == 3
                                            ? (b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                                : (userInfo.IntSysRoleId == 4 && bs.IntSectionId == userInfo.IntSectionId)
                                                    ? b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                                : false)
                                        : fus.StrAssignType == "role"
                                            ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                            : false) &&
                             fi.IsActive == true && fi.IsCancel == false && fi.IsComplete == false
                             select new
                             {
                                 AdjustmentFlowId = fi.IntAdjustmentFlowId,
                                 AdjustmentId = fi.IntAdjustmentId,
                                 FlowHeaderId = fi.IntFlowHeaderId,
                                 CurrentStepId = fi.IntCurrentStepId,
                                 AdjustmentStatus = fi.StrStatus,
                                 AdjustmentType = fi.StrAdjustmentType,
                                 IsComplete = fi.IsComplete,
                                 Comment = fi.StrComment,
                                 StatusLevel = _dbContext.TblFlowStepsListRow
                                     .Where(n => n.IntFlowStepsListRowId == fi.IntCurrentStepId && n.IsActive == true)
                                     .Select(n => n.IntFlowStatusLevel)
                                     .FirstOrDefault(),
                                 IsFinalLevel = fus.IsFinalLevel,
                                 IsUpdate = fus.IsUpdate,
                                 IsApprove = fus.IsApprove,
                                 IsReject = fus.IsReject,
                                 IsCancel = fus.IsCancel,
                                 AdjustmentData = (from task in _dbContext.TblBookPlanSubTask
                                                   where bp.IntBookPlanSubTaskId == task.IntBookPlanSubTaskId
                                                   join u in _dbContext.TblUserInfo on bp.IntSubTaskAssigneeUserId equals u.IntUserId
                                                   join adv in _dbContext.TblAdjustmentValue on fi.IntAdjustmentFlowId equals adv.IntAdjustmentFlowId
                                                   where u.IsActive == true
                                                   select new tblGetAdjustmentSubTaskDto
                                                   {
                                                       BookCode = bp.StrBookCode,
                                                       BookPlanSubTaskId = bp.IntBookPlanRowSubTaskId,
                                                       BookPlanSubTaskName= task.StrBookPlanSubTaskName,
                                                       SubTaskAssigneeUserId = bp.IntSubTaskAssigneeUserId,
                                                       SubTaskAssigneeUserName = u.StrUserFullName,
                                                       AssignAmount = bp.NumAssignAmount,
                                                       SubTaskStartTime = bp.DteSubTaskStartTime,
                                                       SubTaskEndTime = bp.DteSubTaskEndTime,
                                                       AdjustnemtDateTime = adv.StrAdjustmentValue,
                                                   }).FirstOrDefault()
                             }).ToList();



                var Workorderquery = (from fus in flowUserStepsList
                                      join fi in _dbContext.TblAdjustmentFlow on fus.IntFlowHeaderId equals fi.IntFlowHeaderId
                                      where fi.StrAdjustmentType == "workorder"
                                      join bp in _dbContext.TblWorkOrderSubTask on fi.IntAdjustmentId equals bp.IntWorkOrderSubTaskId
                                      join b in _dbContext.TblBookInfo on bp.StrBookCode equals b.StrBookCode
                                      join bs in _dbContext.TblRnDsection on b.IntRnDsectionId equals bs.IntRnDsectionId into rndsection
                                      from bs in rndsection.DefaultIfEmpty()
                                      join us in _dbContext.TblSection on bs.IntSectionId equals us.IntSectionId into usersection
                                      from us in usersection.DefaultIfEmpty()
                                      where (
                                         fus.StrAssignType == "user"
                                             ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                             : fus.StrAssignType == "group"
                                                 ? (userInfo.IntSysRoleId == 3
                                                     ? (b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                                         : (userInfo.IntSysRoleId == 4 && bs.IntSectionId == userInfo.IntSectionId)
                                                             ? b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                                         : false)
                                                 : fus.StrAssignType == "role"
                                                     ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                                     : false) &&
                                      fi.IsActive == true && fi.IsCancel == false && fi.IsComplete == false
                                      select new
                                      {
                                          AdjustmentFlowId = fi.IntAdjustmentFlowId,
                                          AdjustmentId = fi.IntAdjustmentId,
                                          FlowHeaderId = fi.IntFlowHeaderId,
                                          CurrentStepId = fi.IntCurrentStepId,
                                          AdjustmentStatus = fi.StrStatus,
                                          AdjustmentType = fi.StrAdjustmentType,
                                          IsComplete = fi.IsComplete,
                                          Comment = fi.StrComment,
                                          StatusLevel = _dbContext.TblFlowStepsListRow
                                              .Where(n => n.IntFlowStepsListRowId == fi.IntCurrentStepId && n.IsActive == true)
                                              .Select(n => n.IntFlowStatusLevel)
                                              .FirstOrDefault(),
                                          IsFinalLevel = fus.IsFinalLevel,
                                          IsUpdate = fus.IsUpdate,
                                          IsApprove = fus.IsApprove,
                                          IsReject = fus.IsReject,
                                          IsCancel = fus.IsCancel,
                                          AdjustmentData = (from task in _dbContext.TblBookPlanSubTask
                                                            where bp.IntWorkOrderSubTaskId == task.IntBookPlanSubTaskId
                                                            join u in _dbContext.TblUserInfo on bp.IntSubTaskAssigneeUserId equals u.IntUserId
                                                            join adv in _dbContext.TblAdjustmentValue on fi.IntAdjustmentFlowId equals adv.IntAdjustmentFlowId
                                                            where u.IsActive == true
                                                            select new tblGetAdjustmentSubTaskDto
                                                            {
                                                                BookCode = bp.StrBookCode,
                                                                BookPlanSubTaskId = bp.IntWorkOrderSubTaskId,
                                                                BookPlanSubTaskName = task.StrBookPlanSubTaskName,
                                                                SubTaskAssigneeUserId = (long)bp.IntSubTaskAssigneeUserId,
                                                                SubTaskAssigneeUserName = u.StrUserFullName,
                                                                AssignAmount = bp.NumAssignAmount,
                                                                SubTaskStartTime = bp.DteSubTaskStartTime,
                                                                SubTaskEndTime = bp.DteSubTaskEndTime,
                                                                AdjustnemtDateTime = adv.StrAdjustmentValue,
                                                            }).FirstOrDefault()
                                      }).ToList();


                Workorderquery.Select(item => new tblGetRndAdjustmentRequestDto
                {
                    AdjustmentFlowId = item.AdjustmentFlowId,
                    AdjustmentId = item.AdjustmentId,
                    FlowHeaderId = item.FlowHeaderId,
                    CurrentStepId = item.CurrentStepId,
                    AdjustmentStatus = item.AdjustmentStatus,
                    AdjustmentType = item.AdjustmentType,
                    AdjustmentData = item.AdjustmentData,
                    IsComplete = item.IsComplete,
                    Comment = item.Comment,
                    StatusLevel = item.StatusLevel,
                    IsFinalLevel = item.IsFinalLevel,
                    IsUpdate = item.IsUpdate,
                    IsApprove = item.IsApprove,
                    IsReject = item.IsReject,
                    IsCancel = item.IsCancel
                }).ToList();

                query.Select(item => new tblGetRndAdjustmentRequestDto
                {
                    AdjustmentFlowId = item.AdjustmentFlowId,
                    AdjustmentId = item.AdjustmentId,
                    FlowHeaderId = item.FlowHeaderId,
                    CurrentStepId = item.CurrentStepId,
                    AdjustmentStatus = item.AdjustmentStatus,
                    AdjustmentType = item.AdjustmentType,
                    AdjustmentData = item.AdjustmentData,
                    IsComplete = item.IsComplete,
                    Comment = item.Comment,
                    StatusLevel = item.StatusLevel,
                    IsFinalLevel = item.IsFinalLevel,
                    IsUpdate = item.IsUpdate,
                    IsApprove = item.IsApprove,
                    IsReject = item.IsReject,
                    IsCancel = item.IsCancel
                }).ToList();

                return query.Concat(Workorderquery).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<tblApprovalLogDto>> GetAdjustmentLog(long adjustmentFlowId, string adjustmentType)
        {
            //Get the flow header id for this instance

            var flowInstance = await _dbContext.TblAdjustmentFlow
                .Where(fi => fi.IntAdjustmentFlowId == adjustmentFlowId && fi.StrAdjustmentType == adjustmentType && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            //Get all history entries
            var historyEntries = await _dbContext.TblAdjustmentFlowHistory
                .Where(h => h.IntAdjustmentFlowId == adjustmentFlowId && h.IsActive)
                .OrderByDescending(h => h.DteCreatedDate)
                .Select(h => new
                {
                    h.IntAdjustmentFlowHistoryId,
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

        ///// <summary>
        ///// Get RndAdjustmen Request when Any action are perform Approval History
        ///// </summary>
        ///// <param name="userId"></param>
        ///// <param name="flowCode"></param>
        ///// <param name="adjustmentType"></param>
        ///// <returns></returns>
        ///// <exception cref="Exception"></exception>

        //public async Task<List<tblGetBookPaymentRequestHistoryDto>> GetRndAdjustmentRequestHistory(long userId, string flowCode, string? adjustmentType)
        //{
        //    try
        //    {
        //        var flowId = await _dbContext.TblFlowHeader.Where(n => n.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

        //        var user = await _dbContext.TblFlowUserStepsRow
        //                            .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && u.IntFlowHeaderId == flowId && u.IsActive == true)
        //                            .Select(u => new
        //                            {
        //                                u.IntFlowHeaderId,
        //                                u.IntFlowStepsListRowId,
        //                                u.IsApprove,
        //                                u.IsReject,
        //                                u.IsCancel
        //                            }).ToListAsync();

        //        var userGroup = await (from gh in _dbContext.TblUserGroupHeader
        //                               join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
        //                               where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
        //                               select new
        //                               {
        //                                   gh.IntUserGroupHeaderId,
        //                                   gh.StrUserGroupName
        //                               }).ToListAsync();

        //        var userGroupStep = (from ug in userGroup
        //                             join ugs in _dbContext.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
        //                             where ugs.StrAssignType == "group" && ugs.IsActive == true && ugs.IntFlowHeaderId == flowId
        //                             select new
        //                             {
        //                                 ugs.IntFlowHeaderId,
        //                                 ugs.IntFlowStepsListRowId,
        //                                 ugs.IsApprove,
        //                                 ugs.IsReject,
        //                                 ugs.IsCancel
        //                             }).ToList();

        //        var userRole = await (from ur in _dbContext.TblUserInfo
        //                              join r in _dbContext.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
        //                              where ur.IntUserId == userId && ur.IsActive == true
        //                              select new
        //                              {
        //                                  ur.IntUserRoleId,
        //                                  r.StrRoleName
        //                              }).ToListAsync();


        //        var userRoleStep = (from ur in userRole
        //                            join urs in _dbContext.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
        //                            where urs.StrAssignType == "role" && urs.IsActive == true && urs.IntFlowHeaderId == flowId
        //                            select new
        //                            {
        //                                urs.IntFlowHeaderId,
        //                                urs.IntFlowStepsListRowId,
        //                                urs.IsApprove,
        //                                urs.IsReject,
        //                                urs.IsCancel
        //                            }).ToList();



        //        var flowUserStepsList = new List<TblFlowUserStepsRow>();

        //        if (user != null)
        //        {
        //            foreach (var userStep in user)
        //            {
        //                flowUserStepsList.Add(new TblFlowUserStepsRow
        //                {
        //                    IntFlowHeaderId = userStep.IntFlowHeaderId,
        //                    IntFlowStepsListRowId = userStep.IntFlowStepsListRowId,
        //                    IsApprove = userStep.IsApprove,
        //                    IsReject = userStep.IsReject,
        //                    IsCancel = userStep.IsCancel
        //                });
        //            }
        //        }

        //        foreach (var groupStep in userGroupStep)
        //        {
        //            flowUserStepsList.Add(new TblFlowUserStepsRow
        //            {
        //                IntFlowHeaderId = groupStep.IntFlowHeaderId,
        //                IntFlowStepsListRowId = groupStep.IntFlowStepsListRowId,
        //                IsApprove = groupStep.IsApprove,
        //                IsReject = groupStep.IsReject,
        //                IsCancel = groupStep.IsCancel
        //            });
        //        }

        //        foreach (var roleStep in userRoleStep)
        //        {
        //            flowUserStepsList.Add(new TblFlowUserStepsRow
        //            {
        //                IntFlowHeaderId = roleStep.IntFlowHeaderId,
        //                IntFlowStepsListRowId = roleStep.IntFlowStepsListRowId,
        //                IsApprove = roleStep.IsApprove,
        //                IsReject = roleStep.IsReject,
        //                IsCancel = roleStep.IsCancel
        //            });
        //        }

        //        List<tblGetBookPaymentRequestHistoryDto> currentApprove = new List<tblGetBookPaymentRequestHistoryDto>();

        //        currentApprove = (from fus in flowUserStepsList
        //                          join fh in _dbContext.TblWriterPaymentFlowHistory on fus.IntFlowStepsListRowId equals fh.IntFlowStepId
        //                          join fi in _dbContext.TblWriterPaymentFlow on fh.IntWriterPaymentFlowId equals fi.IntWriterPaymentFlowId
        //                          join u in _dbContext.TblUserInfo on fi.IntWriterUserId equals u.IntUserId
        //                          where fi.IsActive == true && fh.IsActive == true && fh.IntUpdatedBy == userId
        //                          orderby fh.DteUpdatedDate descending
        //                          group new { fi, u } by fi.IntWriterPaymentFlowId into grouped
        //                          select new tblGetBookPaymentRequestHistoryDto
        //                          {
        //                              PaymentRequestId = grouped.Key,
        //                              PaymentRequestNo = grouped.First().fi.StrWriterPaymentRequestNo,
        //                              WriterEmployeeId = grouped.First().u.StrEmployeeId,
        //                              WriterName = grouped.First().u.StrUserFullName,
        //                              SubjectName = _dbContext.TblSubject
        //                                              .Where(n => n.IntSubjectId == grouped.First().fi.IntSubjectId && n.IsActive == true)
        //                                              .Select(n => n.StrSubjectName)
        //                                              .FirstOrDefault(),
        //                              ProposedAmount = grouped.First().fi.NumProposedAmount ?? 0m,
        //                              ApprovedAmount = grouped.First().fi.NumApprovedAmount ?? 0m,
        //                              FlowHeaderId = grouped.First().fi.IntFlowHeaderId,
        //                              PaymentStatus = grouped.First().fi.StrStatus,
        //                          }).ToList();

        //        return currentApprove;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

    }
}
