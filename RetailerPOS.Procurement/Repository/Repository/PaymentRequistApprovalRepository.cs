using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class PaymentRequistApprovalRepository : IPaymentRequistApprovalRepository
    {
        private ALFGRPDB _Context;
        private readonly ILogger<PaymentRequistApprovalRepository> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public PaymentRequistApprovalRepository(ALFGRPDB dbContext, ILogger<PaymentRequistApprovalRepository> logger, IServiceScopeFactory scopeFactory)
        {
            _Context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        public async Task<MessageResponseModel> ApprovalProcessPaymentRequistInfo(tblApprovalProcessDto Info)
        {
            var mes = new MessageResponseModel();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _Context.TblPaymentRequistFlowInstance
                    .FirstOrDefaultAsync(fi => fi.IntFlowInstanceId == Info.Id && fi.IsActive);

                if (flowInstance == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow instance not found or inactive.";
                    return mes;
                }

                var currentStep = await _Context.TblFlowStepsListRow
                    .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == flowInstance.IntCurrentStepId);

                if (currentStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Current step not found.";
                    return mes;
                }

                if (!await HasPermissionForAction(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId, Info.updatedBy))
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "You don't have permission to perform this action.";
                    return mes;
                }

                switch (Info.action.ToLower())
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
                            mes = await ApproveStep(flowInstance, currentStep, Info.updatedBy, Info.comments);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, Info.updatedBy, Info.comments);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, Info.updatedBy, Info.comments);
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










        public async Task<MessageResponseModel> CreatePaymentRequistApprovalFlow(string flowCode, TblBillPaymentRequest Info)
        {
            var mes = new MessageResponseModel();

            try
            {

                var flowHeader = await _Context.TblFlowHeader
                    .FirstOrDefaultAsync(fh => fh.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && fh.IsActive == true);

                if (flowHeader == null)
                    return SetErrorResponse(404, "Flow not found or inactive.");


                var initialStep = await _Context.TblFlowStepsListRow
                    .Where(s => s.IntFlowHeaderId == flowHeader.IntFlowHeaderId && s.IsActive == true)
                    .OrderBy(s => s.IntFlowStatusLevel)
                    .FirstOrDefaultAsync();

                if (initialStep == null)
                    return SetErrorResponse(404, "No steps found for this flow.");


                var ss = await (from i in _Context.TblFlowStepsListRow
                                join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                where i.IntFlowStepsListRowId == initialStep.IntFlowStepsListRowId && i.IsActive == true
                                select s.StrFlowStatusName).FirstOrDefaultAsync();

                // Create flow instance
                var flowInstance = new TblPaymentRequistFlowInstance
                {
                    IntFlowHeaderId = flowHeader.IntFlowHeaderId,
                    IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                    StrPaymentRequistCode = Info.PaymentRequistCode,
                    StrStatus = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteCreatedDate = DateTime.Now,
                    IntUpdatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true,
                    IsCancel = false,
                    IsComplete = false,
                    IntPaymentIdbufferId = Info.PayReqId
                };
                var historyEntry = new TblPaymentRequistFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = initialStep.IntFlowStepsListRowId,
                    StrPaymentRequistCode = Info.PaymentRequistCode,
                    StrAction = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };
                _Context.TblPaymentRequistFlowInstance.Add(flowInstance);
                await _Context.SaveChangesAsync();
                _Context.TblPaymentRequistFlowInstanceHistory.Add(historyEntry);
                await _Context.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 201;
                mes.message = "Flow instance created successfully";
                return mes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vendor approval flow");
                throw;
            }
        }



        private MessageResponseModel SetErrorResponse(int statusCode, string message)
        {
            return new MessageResponseModel
            {
                success = false,
                statuscode = statusCode,
                message = message
            };
        }


        private async Task<bool> HasPermissionForAction(long flowHeaderId, long stepId, long actorId)
        {
            var userSteps = await _Context.TblFlowUserStepsRow.Where(us => us.IntFlowHeaderId == flowHeaderId && us.IsActive == true).AsNoTracking().ToListAsync();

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
                    var isInRole = await _Context.TblUserInfo.AsNoTracking().AnyAsync(role => role.IntUserRoleId == step.IntAssignId && role.IsActive == true);

                    if (isInRole)
                    {
                        return true;
                    }
                }

                if (step.StrAssignType == "group")
                {
                    var isInGroup = await _Context.TblUserGroupRow.AsNoTracking().AnyAsync(group => group.IntUserGroupHeaderId == step.IntAssignId && group.IsActive == true && group.IntUserId == actorId);
                    if (isInGroup)
                    {
                        return true;
                    }
                }
            }
            return false;

        }


        private async Task<MessageResponseModel> ApproveStep(TblPaymentRequistFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments)
        {
            var response = new MessageResponseModel();

            // Validate current step
            var currentStepEntity = await _Context.TblFlowStepsListRow
                .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

            if (currentStepEntity == null)
            {
                return await ResetToFirstStep(flowInstance, actorId, currentStep.IntFlowStepsListRowId);
            }

            // Get next step
            var nextStep = await GetNextStep(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId);
            if (nextStep == null && currentStepEntity.IsFinalLevel == true)
            {
                return await HandleFinalStep(flowInstance, currentStep, actorId, comments, nextStep);
            }

            return await MoveToNextStep(flowInstance, currentStep, nextStep.Value, actorId, comments);
        }

        private async Task<MessageResponseModel> ResetToFirstStep(TblPaymentRequistFlowInstance flowInstance, long actorId, long currentStepId)
        {
            var firstStep = await _Context.TblFlowStepsListRow
                .Where(s => s.IntFlowHeaderId == flowInstance.IntFlowHeaderId && s.IsActive == true)
                .OrderBy(s => s.IntFlowStatusLevel)
                .FirstOrDefaultAsync();

            if (firstStep == null)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "No active steps found for this flow."
                };
            }

            await CreateResetFlowHistoryEntry(flowInstance, firstStep, actorId, currentStepId);

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sent to initial stage due to system update."
            };
        }

        private async Task<(long? IntNextFlowStepsListRowId, bool? IsFinalLevel)?> GetNextStep(long flowHeaderId, long currentStepId)
        {
            var result = await _Context.TblFlowStepsRowRelation
                .Where(r => r.IntFlowHeaderId == flowHeaderId && r.IntCurrentFlowStepsListRowId == currentStepId && r.IsActive == true)
                .Select(r => new { r.IntNextFlowStepsListRowId, r.IsFinalLevel })
                .FirstOrDefaultAsync();

            if (result == null)
                return null;

            return (result.IntNextFlowStepsListRowId, result.IsFinalLevel);
        }
        private async Task<MessageResponseModel> HandleFinalStep(
    TblPaymentRequistFlowInstance flowInstance,
    TblFlowStepsListRow currentStep,
    long actorId,
    string? comments,
    (long? IntNextFlowStepsListRowId, bool? IsFinalLevel)? nextStep)
        {
            
            if (!nextStep.HasValue && currentStep.IsFinalLevel == true)
            {
               
                flowInstance.IntUpdatedBy = actorId;
                flowInstance.StrStatus = "Completed";
                flowInstance.DteUpdatedDate = DateTime.Now;
                flowInstance.IsComplete = true;

                await UpdateFlowHistory(flowInstance, currentStep, actorId, comments, "Completed");
                await FinalizeRequisition(flowInstance);

                return new MessageResponseModel
                {
                    success = true,
                    statuscode = 200,
                    message = "Final approval reached. Flow completed."
                };
            }

            return new MessageResponseModel
            {
                success = false,
                statuscode = 400,
                message = "No valid next step found."
            };
        }

        private async Task<MessageResponseModel> MoveToNextStep(
    TblPaymentRequistFlowInstance flowInstance,
    TblFlowStepsListRow currentStep,
    (long? IntNextFlowStepsListRowId, bool? IsFinalLevel) nextStep,
    long actorId,
    string? comments
   )
        {

            if (!nextStep.IntNextFlowStepsListRowId.HasValue)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "Next step ID is not valid."
                };
            }


            var nextStatus = await GetFlowStatusName(nextStep.IntNextFlowStepsListRowId.Value);
            if (string.IsNullOrEmpty(nextStatus))
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "Next step status not found."
                };
            }


            flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId.Value;
            flowInstance.StrStatus = nextStatus;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;


            await UpdateFlowHistory(flowInstance, currentStep, actorId, comments, nextStatus);


            await AddFlowHistoryEntry(flowInstance, nextStep.IntNextFlowStepsListRowId.Value, nextStatus, actorId);


           
            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = $"Moved to next step: {nextStatus}."
            };
        }

        private async Task<string?> GetFlowStatusName(long nextStepId)
        {
            return await (from step in _Context.TblFlowStepsListRow
                          join status in _Context.TblFlowStatus on step.IntFlowStatusId equals status.IntFlowStatusId
                          where step.IntFlowStepsListRowId == nextStepId && step.IsActive == true
                          select status.StrFlowStatusName).FirstOrDefaultAsync();
        }

        private async Task UpdateFlowHistory(TblPaymentRequistFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments, string nextAction)
        {
            var flowHistory = await _Context.TblPaymentRequistFlowInstanceHistory
                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId && h.IsActive)
                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                .FirstOrDefaultAsync();

            if (flowHistory != null)
            {
                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "approve";
                flowHistory.StrNextAction = nextAction;
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;
                _Context.TblPaymentRequistFlowInstanceHistory.Update(flowHistory);
                await _Context.SaveChangesAsync();
            }
        }

        private async Task AddFlowHistoryEntry(TblPaymentRequistFlowInstance flowInstance, long stepId, string action, long actorId)
        {
            var historyEntry = new TblPaymentRequistFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = stepId,
                StrPaymentRequistCode = flowInstance.StrPaymentRequistCode,
                StrAction = action,
                //IntUpdatedBy = actorId,
                //IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblPaymentRequistFlowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }

        //private async Task UpdateRequisitionWithCSFlag(long requisitionId)
        //{
        //    var requisition = await _Context.TblRequisition.FirstOrDefaultAsync(r => r.IntRequisitionId == requisitionId && r.IsActive == true);
        //    if (requisition != null)
        //    {
        //        requisition.IsCs = true;
        //        _Context.TblRequisition.Update(requisition);
        //        await _Context.SaveChangesAsync();
        //    }
        //}

        private async Task FinalizeRequisition(TblPaymentRequistFlowInstance flowInstance)
        {
            var cs = await _Context.TblBillPaymentRequest
                .FirstOrDefaultAsync(r => r.PayReqId == flowInstance.IntPaymentIdbufferId && r.IsActive == true);

            if (cs != null)
            {
                var approvedCS = MapToApproved(cs);
                await _Context.TblBillPaymentRequestApproved.AddAsync(approvedCS);
                await _Context.SaveChangesAsync();
            }
        }


        public  TblBillPaymentRequestApproved MapToApproved(TblBillPaymentRequest request)
        {
            if (request == null) return null;

            return new TblBillPaymentRequestApproved
            {
                PayReqId = request.PayReqId,
                PaymentRequistCode = request.PaymentRequistCode,
                VendorName = request.VendorName,
                BillCode = request.BillCode,
                ProposedAmount = request.ProposedAmount,
                BankName = request.BankName,
                Comments = request.Comments,
                CreateBy = request.CreateBy,
                UpdateBy = request.UpdateBy,
                CreateDate = request.CreateDate,
                UpdateDate = request.UpdateDate,
                IsStatus = request.IsStatus,
                IsActive = request.IsActive
            };
        }
        public static TblBillPaymentRequest MapToRequest(TblBillPaymentRequestApproved approved)
        {
            if (approved == null) return null;

            return new TblBillPaymentRequest
            {
                PayReqId = approved.PayReqId,
                PaymentRequistCode = approved.PaymentRequistCode,
                VendorName = approved.VendorName,
                BillCode = approved.BillCode,
                ProposedAmount = approved.ProposedAmount,
                BankName = approved.BankName,
                Comments = approved.Comments,
                CreateBy = approved.CreateBy,
                UpdateBy = approved.UpdateBy,
                CreateDate = approved.CreateDate,
                UpdateDate = approved.UpdateDate,
                IsStatus = approved.IsStatus,
                IsActive = approved.IsActive
            };
        }


        private async Task CreateResetFlowHistoryEntry(TblPaymentRequistFlowInstance flowInstance, TblFlowStepsListRow firstStep, long actorId, long currentStep)
        {
            var ss = await (from i in _Context.TblFlowStepsListRow
                            join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblPaymentRequistFlowInstanceHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                            && h.StrPaymentRequistCode == flowInstance.StrPaymentRequistCode && h.IsActive == true)
                            .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComments = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _Context.TblPaymentRequistFlowInstanceHistory.Update(flowHistory);

            var historyEntry = new TblPaymentRequistFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrPaymentRequistCode = flowInstance.StrPaymentRequistCode,
                StrAction = ss,
                //IntUpdatedBy = actorId,
                //IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblPaymentRequistFlowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }


        private async Task<MessageResponseModel> RejectStep(TblPaymentRequistFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _Context.TblFlowStepsListRow
                 .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true);

            if (currentStep1 == null)
            {

                var firstStep = await _Context.TblFlowStepsListRow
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


                await CreateResetFlowHistoryEntry(flowInstance, firstStep, actorId, currentStep.IntFlowStepsListRowId);

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Sent to initial stage due to system update";
            }
            else
            {
                var previousStep = await _Context.TblFlowStepsRowRelation
                .Where(r => r.IntFlowHeaderId == flowInstance.IntFlowHeaderId && r.IntNextFlowStepsListRowId == currentStep.IntFlowStepsListRowId && r.IsActive == true)
                .FirstOrDefaultAsync();

                if (previousStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "Cannot reject from the initial step.";
                    return mes;
                }

                var ss = await (from i in _Context.TblFlowStatus
                                join s in _Context.TblFlowStepsListRow on i.IntFlowStatusId equals s.IntFlowStatusId
                                where s.IntFlowStepsListRowId == previousStep.IntCurrentFlowStepsListRowId && i.IsActive == true
                                select i.StrFlowStatusName).FirstOrDefaultAsync();

                flowInstance.IntCurrentStepId = previousStep.IntCurrentFlowStepsListRowId;
                flowInstance.StrStatus = ss;
                flowInstance.IntUpdatedBy = actorId;
                flowInstance.DteUpdatedDate = DateTime.Now;

                var flowHistory = _Context.TblPaymentRequistFlowInstanceHistory
                               .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                               && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                               && h.StrPaymentRequistCode == flowInstance.StrPaymentRequistCode && h.IsActive == true)
                               .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefault();

                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _Context.TblPaymentRequistFlowInstanceHistory.Update(flowHistory);

                var historyEntry = new TblPaymentRequistFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrPaymentRequistCode = flowInstance.StrPaymentRequistCode,
                    StrAction = ss,
                    StrActionType = "Reject",
                    //IntUpdatedBy = actorId,
                    //IntCreatedBy = actorId,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsCancel = false,
                    IsActive = true
                    //StrComments = comments
                };

                _Context.TblPaymentRequistFlowInstanceHistory.Add(historyEntry);
                await _Context.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected : {ss}";
            }
            return mes;
        }


        private async Task<MessageResponseModel> CancelFlow(TblPaymentRequistFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblPaymentRequistFlowInstanceHistory
                .Where(h => h.IntFlowInstanceId == flowInstance.IntFlowInstanceId)
                .OrderByDescending(s => s.IntFlowInstanceHistoryId)
                .ToListAsync();

            bool isFirstMatchUpdated = false;

            foreach (var item in flowHistory)
            {
                if (!isFirstMatchUpdated && item.IntFlowStepId == currentStep.IntFlowStepsListRowId)
                {
                    item.StrComments = comments;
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

            _Context.TblPaymentRequistFlowInstanceHistory.UpdateRange(flowHistory);
            await _Context.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }

        public async Task<List<PaymentRequistGetUserFlowInstancesDto>> GetUserFlowPaymentRequistInfo(long userId)
        {
            try
            {
                
                var flowIds = await _Context.TblFlowHeader
                    .Where(n => n.IsActive == true)
                    .Select(n => n.IntFlowHeaderId)
                    .ToListAsync();

                
                var userSteps = await _Context.TblFlowUserStepsRow
                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && flowIds.Contains((long)u.IntFlowHeaderId) && u.IsActive == true)
                    .Select(u => new
                    {
                        u.IntFlowHeaderId,
                        u.IntFlowStepsListRowId,
                        u.IsFinalLevel,
                        u.IsUpdate,
                        u.IsApprove,
                        u.IsReject,
                        u.IsCancel,
                        u.StrAssignType
                    }).AsNoTracking()
                    .ToListAsync();

                
                var userGroups = await (from gh in _Context.TblUserGroupHeader
                                        join gr in _Context.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                        select new
                                        {
                                            gh.IntUserGroupHeaderId,
                                            gh.StrUserGroupName
                                        }).AsNoTracking().ToListAsync();

                var groupSteps = (from ug in userGroups
                                  join ugs in _Context.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                  where ugs.StrAssignType == "group" && ugs.IsActive == true && flowIds.Contains((long)ugs.IntFlowHeaderId)
                                  select new
                                  {
                                      ugs.IntFlowHeaderId,
                                      ugs.IntFlowStepsListRowId,
                                      ugs.IsFinalLevel,
                                      ugs.IsUpdate,
                                      ugs.IsApprove,
                                      ugs.IsReject,
                                      ugs.IsCancel,
                                      ugs.StrAssignType
                                  }).ToList();

                
                var userRoles = await (from ur in _Context.TblUserInfo
                                       join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                       where ur.IntUserId == userId && ur.IsActive == true
                                       select new
                                       {
                                           ur.IntUserRoleId,
                                           r.StrRoleName
                                       }).AsNoTracking().ToListAsync();

                var roleSteps = (from ur in userRoles
                                 join urs in _Context.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
                                 where urs.StrAssignType == "role" && urs.IsActive == true && flowIds.Contains((long)urs.IntFlowHeaderId)
                                 select new
                                 {
                                     urs.IntFlowHeaderId,
                                     urs.IntFlowStepsListRowId,
                                     urs.IsFinalLevel,
                                     urs.IsUpdate,
                                     urs.IsApprove,
                                     urs.IsReject,
                                     urs.IsCancel,
                                     urs.StrAssignType
                                 }).ToList();

                
                var flowUserStepsList = userSteps
                    .Concat(groupSteps)
                    .Concat(roleSteps)
                    .Select(step => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = step.IntFlowHeaderId,
                        IntFlowStepsListRowId = step.IntFlowStepsListRowId,
                        IsFinalLevel = step.IsFinalLevel,
                        IsUpdate = step.IsUpdate,
                        IsApprove = step.IsApprove,
                        IsReject = step.IsReject,
                        IsCancel = step.IsCancel,
                        StrAssignType = step.StrAssignType
                    }).ToList();

               
                var userInfo = await _Context.TblUserInfo
                    .Where(u => u.IntUserId == userId && u.IsActive == true)
                    .Select(u => new
                    {
                        u.IntUserId,
                        u.IntBusinessUnitId
                    }).AsNoTracking()
                    .FirstOrDefaultAsync();

                if (userInfo == null)
                {
                    return new List<PaymentRequistGetUserFlowInstancesDto>();
                }

                
                var currentApprove = (from fus in flowUserStepsList
                                      join ri in _Context.TblPaymentRequistFlowInstance on fus.IntFlowHeaderId equals ri.IntFlowHeaderId
                                      join c in _Context.TblComparativeStatements on ri.IntPaymentIdbufferId equals c.IntCsid
                                      join r in _Context.TblRequisition on c.PurchaseRequsitionId equals r.IntRequisitionId
                                      where
                                      (
                                          (fus.StrAssignType == "user" && ri.IntCurrentStepId == fus.IntFlowStepsListRowId) ||
                                          (fus.StrAssignType == "group" && ri.IntCurrentStepId == fus.IntFlowStepsListRowId) ||
                                          (fus.StrAssignType == "role" && ri.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                      )
                                       && ri.IsActive == true
                                    && ri.IsCancel == false
                                      && ri.IsComplete == false
                                      orderby ri.DteUpdatedDate descending
                                      select new PaymentRequistGetUserFlowInstancesDto
                                      {
                                          InstanceId = (int)ri.IntFlowInstanceId,
                                          FlowHeaderId = (int)ri.IntFlowHeaderId,
                                          CurrentStepId = (int)ri.IntCurrentStepId,
                                          CSCode = ri.StrPaymentRequistCode ?? string.Empty,
                                          //ItemGroup = _Context.TblItemGroup.Where(n => n.ItemGroupId == r.IntItemGroup).Select(n => n.ItemGroupName).FirstOrDefault() ?? string.Empty,
                                          //Product = _Context.TblProduct.Where(n => n.ProductId == r.IntProductId).Select(n => n.StrProductName).FirstOrDefault() ?? string.Empty,
                                          BusinessUnit = _Context.TblBusinessUnit.Where(n => n.IntBusinessUnitId == r.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault() ?? string.Empty,
                                          RequesitionTypeOrFor = _Context.TblProcurementType.Where(n => n.ProcurementTypeId == r.IntRequesitionTypeOrForId).Select(n => n.ProcurementTypeName).FirstOrDefault() ?? string.Empty,
                                          CurrentStock = r.DecCurrentStock ?? 0,
                                          RequesitionQnty = r.RequesitionQnty ?? 0,
                                          ExpectedDeliveryDate = r.ExpectedDeliveryDate ?? DateTime.MinValue,
                                          //ItemCategory = _Context.TblItemCategory.Where(n => n.ItemCategoryId == r.IntItemCategoryId).Select(n => n.ItemCategoryName).FirstOrDefault() ?? string.Empty,
                                          //ItemMaster = r.IntItemMaster ?? 0,
                                          StoreOrGodown = r.IntStoreNameId ?? 0,
                                          PurposeReason = r.StrPurposeReasone?.ToString() ?? string.Empty,
                                          DeliveryAt = r.StrDeliveryAt?.ToString() ?? string.Empty,
                                          Status = ri.StrStatus ?? string.Empty,
                                          //IsCs = r.IsCs ?? false,
                                          StatusLevel = _Context.TblFlowStepsListRow
                                              .Where(n => n.IntFlowStepsListRowId == ri.IntCurrentStepId && n.IsActive == true)
                                              .Select(n => n.IntFlowStatusLevel)
                                              .FirstOrDefault(),
                                          IsFinalLevel = fus.IsFinalLevel,
                                          IsApprove = fus.IsApprove,
                                          IsReject = fus.IsReject,
                                          IsCancel = fus.IsCancel
                                      }).ToList();

              
                return currentApprove.GroupBy(x => x.CSCode).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
              
                throw new Exception($"An error occurred while fetching requisition flow information: {ex.Message}");
            }
        }



        public async Task<List<PaymentRequistGetUserFlowInstancesHistoryDto>> GetUserFlowPaymentRequistInfoHistory(long userId)
        {
            try
            {
                // Fetch active flow headers (IQueryable)
                var flowIds = await _Context.TblFlowHeader
                    .Where(n => n.IsActive == true)
                    .Select(n => n.IntFlowHeaderId)
                    .ToListAsync();  // ToListAsync() is correct here

                // Fetch user-specific flow steps (IQueryable)
                var user = await _Context.TblFlowUserStepsRow
                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && flowIds.Contains((long)u.IntFlowHeaderId) && u.IsActive == true)
                    .Select(u => new
                    {
                        u.IntFlowHeaderId,
                        u.IntFlowStepsListRowId,
                        u.IsApprove,
                        u.IsReject,
                        u.IsCancel
                    }).ToListAsync();  // ToListAsync() is correct here

                // Fetch user group details (IQueryable)
                var userGroup = await (from gh in _Context.TblUserGroupHeader
                                       join gr in _Context.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                       where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                       select new
                                       {
                                           gh.IntUserGroupHeaderId,
                                           gh.StrUserGroupName
                                       }).ToListAsync();  // ToListAsync() is correct here

                // Fetch flow steps for user groups (IQueryable)
                var userGroupStep =  (from ug in userGroup
                                           join ugs in _Context.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                           where ugs.StrAssignType == "group" && ugs.IsActive == true && flowIds.Contains((long)ugs.IntFlowHeaderId)
                                           select new
                                           {
                                               ugs.IntFlowHeaderId,
                                               ugs.IntFlowStepsListRowId,
                                               ugs.IsApprove,
                                               ugs.IsReject,
                                               ugs.IsCancel
                                           }).ToList();  // ToListAsync() is correct here

                // Fetch user roles (IQueryable)
                var userRole =  (from ur in _Context.TblUserInfo
                                      join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                      where ur.IntUserId == userId && ur.IsActive == true
                                      select new
                                      {
                                          ur.IntUserRoleId,
                                          r.StrRoleName
                                      }).ToList();  // ToListAsync() is correct here

                // Fetch flow steps for user roles (IQueryable)
                var userRoleStep =  (from ur in userRole
                                          join urs in _Context.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
                                          where urs.StrAssignType == "role" && urs.IsActive == true && flowIds.Contains((long)urs.IntFlowHeaderId)
                                          select new
                                          {
                                              urs.IntFlowHeaderId,
                                              urs.IntFlowStepsListRowId,
                                              urs.IsApprove,
                                              urs.IsReject,
                                              urs.IsCancel
                                          }).ToList();  // ToListAsync() is correct here

                // Combine all flow steps (in-memory operation)
                var flowUserStepsList = user
                    .Select(userStep => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = userStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = userStep.IntFlowStepsListRowId,
                        IsApprove = userStep.IsApprove,
                        IsReject = userStep.IsReject,
                        IsCancel = userStep.IsCancel
                    }).ToList();

                flowUserStepsList.AddRange(userGroupStep
                    .Select(groupStep => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = groupStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = groupStep.IntFlowStepsListRowId,
                        IsApprove = groupStep.IsApprove,
                        IsReject = groupStep.IsReject,
                        IsCancel = groupStep.IsCancel
                    }).ToList());

                flowUserStepsList.AddRange(userRoleStep
                    .Select(roleStep => new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = roleStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = roleStep.IntFlowStepsListRowId,
                        IsApprove = roleStep.IsApprove,
                        IsReject = roleStep.IsReject,
                        IsCancel = roleStep.IsCancel
                    }).ToList());

                // Fetch and group flow instance history details (IQueryable)
                var currentApprove =  (from fus in flowUserStepsList
                                            join ch in _Context.TblPaymentRequistFlowInstanceHistory on fus.IntFlowStepsListRowId equals ch.IntFlowStepId
                                            join ci in _Context.TblPaymentRequistFlowInstance on ch.IntFlowInstanceId equals ci.IntFlowInstanceId
                                            join c in _Context.TblComparativeStatements on ci.IntPaymentIdbufferId equals c.IntCsid
                                            join r in _Context.TblRequisition on c.PurchaseRequsitionId equals r.IntRequisitionId
                                            join bu in _Context.TblBusinessUnit on (int)r.IntBusinessUnitId equals bu.IntBusinessUnitId
                                            join dp in _Context.TblProcurementType on (int)r.IntRequesitionTypeOrForId equals dp.ProcurementTypeId
                                            where   ch.IntUpdatedBy == userId
                                            orderby ch.DteUpdatedDate descending
                                            group new { ci, c, r, bu, dp } by ci.IntFlowInstanceId into grouped
                                            select new PaymentRequistGetUserFlowInstancesHistoryDto
                                            {
                                                InstanceId = grouped.Key,
                                                BusinessUnit = grouped.FirstOrDefault()?.bu.StrCompanyName ?? string.Empty,
                                                RequesitionTypeOrFor = grouped.FirstOrDefault()?.dp.ProcurementTypeName ?? string.Empty,
                                                CurrentStock = (double)(grouped.FirstOrDefault()?.r.DecCurrentStock ?? 0),
                                                RequesitionQnty = (double)(grouped.FirstOrDefault()?.r.RequesitionQnty ?? 0),
                                                ExpectedDeliveryDate = grouped.FirstOrDefault()?.r.ExpectedDeliveryDate ?? DateTime.MinValue,
                                                StoreOrGodown = grouped.FirstOrDefault()?.r.IntStoreNameId ?? 0,
                                                DeliveryAt = grouped.FirstOrDefault()?.r.StrDeliveryAt ?? string.Empty,
                                                UpdateBy = grouped.FirstOrDefault()?.c.UpdateBy ?? 0,
                                                IsActive = grouped.FirstOrDefault()?.c.IsActive ?? false,
                                                PaymentCode = grouped.FirstOrDefault()?.ci.StrPaymentRequistCode ?? string.Empty,
                                                PurposeReason = grouped.FirstOrDefault()?.r.StrPurposeReasone ?? string.Empty,
                                                FlowHeaderId = grouped.FirstOrDefault()?.ci.IntFlowHeaderId ?? 0,
                                                Status = grouped.FirstOrDefault()?.ci.StrStatus ?? string.Empty
                                            }).ToList();  // ToListAsync() is correct here because it's an IQueryable query

                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred: {ex.Message}");
            }
        }




        public async Task<List<tblApprovalLogDto>> GetFlowPaymentRequistInfoLog(long InstanceId)
        {
            
            var flowInstance = await _Context.TblPaymentRequistFlowInstance
                .Where(fi => fi.IntFlowInstanceId == InstanceId && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            
            var historyEntries = await _Context.TblPaymentRequistFlowInstanceHistory
                .Where(h => h.IntFlowInstanceId == InstanceId && h.IsActive)
                .OrderByDescending(h => h.DteCreatedDate)
                .Select(h => new
                {
                    h.IntFlowInstanceHistoryId,
                    h.IntFlowStepId,
                    h.StrAction,
                    h.StrActionType,
                    h.StrNextAction,
                    h.StrComments,
                    h.IntUpdatedBy,
                    h.DteCreatedDate,
                    h.DteUpdatedDate,
                }).ToListAsync();

           
            var userIds = historyEntries.Select(h => h.IntUpdatedBy).Distinct().ToList();
            var users = await _Context.TblUserInfo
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
                    ReviewedBy = currentEntry.IntUpdatedBy.HasValue && users.TryGetValue(currentEntry.IntUpdatedBy.Value, out var name) ? name : "TBD",
                    ReviewedDate = currentEntry.DteUpdatedDate,
                    ProcessingTime = FormatDuration(duration),
                    CurrentStatus = currentEntry.StrAction,
                    NextStatus = currentEntry.StrNextAction == null ? "Pending" : currentEntry.StrNextAction,
                    Remarks = currentEntry.StrComments ?? "TBD"
                });
            }
            return approvalLogs;
        }
        public async Task<List<tblGetAllPaymentRequistStatusDto>> GetAllPaymentRequistStatus()
        {
            try
            {
                var results = new List<tblGetAllPaymentRequistStatusDto>();

                await using (var connection = _Context.Database.GetDbConnection())
                {
                    await connection.OpenAsync();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = "EXEC pro.GetAllPaymentRequistStatus";
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                results.Add(new tblGetAllPaymentRequistStatusDto
                                {
                                    InstanceId = reader.GetInt32(0),
                                    PaymentCode = reader.GetString(1),
                                    BusinessUnit = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    RequesitionTypeOrFor = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    CurrentStock = reader.GetDecimal(4),
                                    RequesitionQnty = reader.GetDecimal(5),
                                    ExpectedDeliveryDate = reader.GetDateTime(6),
                                    StoreOrGodown = reader.GetInt32(7),
                                    DeliveryAt = reader.IsDBNull(8) ? null : reader.GetString(8),
                                    UpdateBy = reader.GetInt32(9),
                                    IsActive = reader.GetBoolean(10),
                                    PurposeReason = reader.IsDBNull(11) ? null : reader.GetString(11),
                                    IsCs = reader.GetBoolean(12),
                                    Status = reader.GetString(13)
                                });
                            }
                        }
                    }
                }
                return results;
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving CS status: {ex.Message}\n{ex.StackTrace}", ex);
            }
        }



        //public async Task<List<tblGetAllPaymentRequistStatusDto>> GetAllPaymentRequistStatus()
        //{
        //    try
        //    {
        //        var query = from i in _Context.TblPaymentRequistFlowInstance
        //                    join c in _Context.TblBillPaymentRequest on i.IntPaymentIdbufferId equals c.PayReqId
        //                    join b in _Context.TblProcurementBillGenerateApproved on c.BillCode equals b.StrBillCode
        //                    join gr in _Context.TblGoodsReciveNumberToBillApproved on b.StrGrncode equals gr.Grncode
        //                    join po in _Context.TblPurchaseOrder on gr.IntPoNumberOrPocode equals po.Pocode
        //                    join cs in _Context.TblComparativeStatements on po.Cscode equals cs.Cscode
        //                    join pr in _Context.TblRequisition on cs.Cscode equals pr.StrRequisitionCode
        //                    join bu in _Context.TblBusinessUnit on (long)pr.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
        //                    from bu in buGroup.DefaultIfEmpty()
        //                    join pt in _Context.TblProcurementType on pr.IntRequesitionTypeOrForId equals pt.ProcurementTypeId into ptGroup
        //                    from pt in ptGroup.DefaultIfEmpty()
        //                    where i.IsActive == true && pr.IsActive == true && i.IsComplete == false
        //                    orderby i.DteUpdatedDate descending
        //                    select new tblGetAllPaymentRequistStatusDto
        //                    {
        //                        InstanceId = i.IntFlowInstanceId,
        //                        PaymentCode = i.StrPaymentRequistCode,
        //                        BusinessUnit = bu != null ? bu.StrCompanyName : null,
        //                        RequesitionTypeOrFor = pt != null ? pt.ProcurementTypeName : null,
        //                        CurrentStock = pr.DecCurrentStock ?? 0,
        //                        RequesitionQnty = pr.RequesitionQnty ?? 0,
        //                        ExpectedDeliveryDate = pr.ExpectedDeliveryDate ?? DateTime.MinValue, // ✅ Null-safe
        //                        StoreOrGodown = pr.IntStoreNameId,
        //                        DeliveryAt = pr.StrDeliveryAt,
        //                        UpdateBy = pr.UpdateBy ?? 0,
        //                        IsActive = pr.IsActive ?? false,
        //                        PurposeReason = pr.StrPurposeReasone,
        //                        IsCs = pr.IsCs,
        //                        Status = i.StrStatus
        //                    };

        //        return await query.ToListAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"An error occurred while retrieving CS status: {ex.Message}\n{ex.StackTrace}", ex);
        //    }
        //}
        private string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalDays >= 1)
                return $"{duration.Days}D : {duration.Hours}H";
            else if (duration.TotalHours >= 1)
                return $"{duration.Hours}H : {duration.Minutes}M";
            else
                return $"{duration.Minutes}M : {duration.Seconds}S";
        }



        public async Task<List<PaymentRequistGetUserFlowInstancesDto>> GetApprovedAllUnitPaymentRequistInfoAsync()
        {
            string storedProcedureName = "";
            try
            {
                var result = new List<PaymentRequistGetUserFlowInstancesDto>();

                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                    storedProcedureName = "pro.GetAllUnitApprovedPaymentRequistDetails";

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var requisition = new PaymentRequistGetUserFlowInstancesDto
                                {
                                    RequisitionId = reader.GetInt32(reader.GetOrdinal("intRequisitionId")),
                                    CSCode = reader.GetString(reader.GetOrdinal("CSCode")),
                                    CSId = reader.GetInt32(reader.GetOrdinal("intCSId")),
                                    BusinessUnit = reader.GetString("BusinessUnitName"),
                                    RequesitionTypeOrFor = reader.GetString("RequesitionTypeName"),
                                    
                                    CurrentStock = reader.GetDecimal("decCurrentStock"),
                                    RequesitionQnty = reader.GetDecimal("RequesitionQnty"),
                                    ExpectedDeliveryDate = reader.GetDateTime("ExpectedDeliveryDate"),
                                    StoreOrGodown = reader.GetInt32("intStoreNameId"),
                                    DeliveryAt = reader.GetString("DeliveryAt"),
                                    UpdateBy = reader.GetInt32("UpdateBy"),
                                   
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    PurposeReason = reader.GetString("strPurposeReasone"),
                                   
                                   

                                };
                                result.Add(requisition);
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                
                throw new Exception($"Error fetching approved requisition information using stored procedure '{storedProcedureName}': " + ex.Message, ex);
            }
        }

        public async Task<List<PaymentRequistGetUserFlowInstancesDto>> GetApprovedByUnitPaymentRequistInfoAsync(int? businessUnitId = null)
        {
            try
            {
                var result = new List<PaymentRequistGetUserFlowInstancesDto>();

                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                    string storedProcedureName = "pro.GetAllUnitApprovedRequisitionDetailsByBUnitID"; 

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                       
                        command.Parameters.Add(new SqlParameter("@BusinessUnitId", SqlDbType.Int)
                        {
                            Value = businessUnitId ?? (object)DBNull.Value
                        });

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var requisition = new PaymentRequistGetUserFlowInstancesDto
                                {
                                    RequisitionId = reader.GetInt32(reader.GetOrdinal("intRequisitionId")),
                                    CSCode = reader.GetString(reader.GetOrdinal("strRequisitionCode")),
                                    
                                    BusinessUnit = reader.GetNullableString("BusinessUnitName"),
                                    RequesitionTypeOrFor = reader.GetNullableString("RequesitionTypeName"),
                                    //ItemMaster = reader.GetInt32("intItemMaster"),
                                    //ItemGroup = reader.GetNullableString("ItemGroupName"),
                                    //ItemCategory = reader.GetNullableString("ItemCategoryName"),
                                    CurrentStock = reader.GetNullableDecimal("decCurrentStock"),
                                    RequesitionQnty = reader.GetNullableDecimal("RequesitionQnty"),
                                    ExpectedDeliveryDate = reader.GetNullableDateTime("ExpectedDeliveryDate"),
                                    StoreOrGodown = reader.GetNullableInt32("intStoreNameId"),
                                    DeliveryAt = reader.GetNullableString("DeliveryAt"),
                                    UpdateBy = reader.GetNullableInt32("UpdateBy"),
                                    //IsNewProduct = reader.GetBoolean(reader.GetOrdinal("IsNewProduct")),
                                    //IsExist = reader.GetBoolean(reader.GetOrdinal("IsExist")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    PurposeReason = reader.GetNullableString("strPurposeReasone"),
                                    //Product = reader.GetNullableString("ProductName"),
                                    //Status = reader.GetNullableString("strStatus"),

                                };
                                result.Add(requisition);
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching approved requisition information with BusinessUnitId: {businessUnitId}: {ex.Message}", ex);
            }

        }

        
    }

}


