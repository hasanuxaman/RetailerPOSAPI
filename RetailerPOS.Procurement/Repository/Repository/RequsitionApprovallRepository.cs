using AFP.DATA.DbContexts.Models;
using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class RequsitionApprovallRepository : IRequsitionApprovallRepository
    {
        private ALFGRPDB _Context;
        private readonly ILogger<VendorApprovallRepository> _logger;
        private readonly IServiceScopeFactory _scopeFactory;


        public RequsitionApprovallRepository(ALFGRPDB dbContext, ILogger<VendorApprovallRepository> logger, IServiceScopeFactory scopeFactory)
        {
            _Context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
            _scopeFactory = scopeFactory;
        }


        public async Task<MessageResponseModel> ApprovalProcessRequsiInfo(tblApprovalProcessPurchaseRequsitionDto Info)
        {

            var mes = new MessageResponseModel();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _Context.TblRequisitionFlowInstance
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
                            mes = await ApproveStep(flowInstance, currentStep, Info.updatedBy, Info.comments,Info.IsCS);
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
        public async Task<MessageResponseModel> CreateRequsitionApprovalFlow(string flowCode, TblRequisition Info)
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

                
                var flowInstance = new TblRequisitionFlowInstance
                {
                    IntFlowHeaderId = flowHeader.IntFlowHeaderId,
                    IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                    StrRequsitionCode = Info.StrRequisitionCode,
                    StrStatus = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteCreatedDate = DateTime.Now,
                    IntUpdatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true,
                    IsCancel = false,
                    IsComplete = false,
                    IntRequsitionBufferId = Info.IntRequisitionId
                };

                _Context.TblRequisitionFlowInstance.Add(flowInstance);
                await _Context.SaveChangesAsync();

                
                var historyEntry = new TblRequsitionFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = initialStep.IntFlowStepsListRowId,
                    StrRequsitionCode = Info.StrRequisitionCode,
                    StrAction = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _Context.TblRequsitionFlowInstanceHistory.Add(historyEntry);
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


        private async Task<MessageResponseModel> ApproveStep(TblRequisitionFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments, bool? isCS)
        {
            var response = new MessageResponseModel();

           
            var currentStepEntity = await _Context.TblFlowStepsListRow
                .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive==true && s.IsStatus == true);

            if (currentStepEntity == null)
            {
                return await ResetToFirstStep(flowInstance, actorId, currentStep.IntFlowStepsListRowId);
            }

          
            var nextStep = await GetNextStep(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId);
            if (nextStep == null && currentStepEntity.IsFinalLevel == true)
            {
                return await HandleFinalStep(flowInstance, currentStep, actorId, comments, nextStep);
            }

            return await MoveToNextStep(flowInstance, currentStep, nextStep.Value, actorId, comments, isCS);
        }

        private async Task<MessageResponseModel> ResetToFirstStep(TblRequisitionFlowInstance flowInstance, long actorId, long currentStepId)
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
    TblRequisitionFlowInstance flowInstance,
    TblFlowStepsListRow currentStep,
    long actorId,
    string? comments,
    (long? IntNextFlowStepsListRowId, bool? IsFinalLevel)? nextStep)
        {
            
            if (!nextStep.HasValue && currentStep.IsFinalLevel==true )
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
    TblRequisitionFlowInstance flowInstance,
    TblFlowStepsListRow currentStep,
    (long? IntNextFlowStepsListRowId, bool? IsFinalLevel) nextStep,
    long actorId,
    string? comments,
    bool? isCS)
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

           
            if (isCS == true)
            {
                if (flowInstance.IntRequsitionBufferId.HasValue)
                {
                    await UpdateRequisitionWithCSFlag(flowInstance.IntRequsitionBufferId.Value);
                }
            }

           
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

        private async Task UpdateFlowHistory(TblRequisitionFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments, string nextAction)
        {
            var flowHistory = await _Context.TblRequsitionFlowInstanceHistory
                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId && h.IsActive == true)
                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                .FirstOrDefaultAsync();

            if (flowHistory != null)
            {
                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "approve";
                flowHistory.StrNextAction = nextAction;
                flowHistory.IntCreatedBy = actorId;
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _Context.TblRequsitionFlowInstanceHistory.Update(flowHistory);
                await _Context.SaveChangesAsync();
            }
        }

        private async Task AddFlowHistoryEntry(TblRequisitionFlowInstance flowInstance, long stepId, string action, long actorId)
        {
            var historyEntry = new TblRequsitionFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = stepId,
                StrRequsitionCode = flowInstance.StrRequsitionCode,
                StrAction = action,
                //IntUpdatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblRequsitionFlowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }

        private async Task UpdateRequisitionWithCSFlag(long requisitionId)
        {
            var requisition = await _Context.TblRequisition.FirstOrDefaultAsync(r => r.IntRequisitionId == requisitionId && r.IsActive == true);
            if (requisition != null)
            {
                requisition.IsCs = true;
                _Context.TblRequisition.Update(requisition);
                await _Context.SaveChangesAsync();
            }
        }

        private async Task FinalizeRequisition(TblRequisitionFlowInstance flowInstance)
        {
            var requisition = await _Context.TblRequisition
                .FirstOrDefaultAsync(r => r.IntRequisitionId == flowInstance.IntRequsitionBufferId && r.IsActive == true);

            if (requisition != null)
            {
                var approvedRequisition = MapToApprovedRequsition(requisition);
                await _Context.TblRequisitionApproved.AddAsync(approvedRequisition);
                await _Context.SaveChangesAsync();
            }
        }


       
        public static TblRequisitionApproved MapToApprovedRequsition(TblRequisition requisition)
        {
            return new TblRequisitionApproved
            {
                //IntRequisitionId = requisition.IntRequisitionId,
                StrRequisitionCode = requisition.StrRequisitionCode,
                IntProductId = requisition.IntProductId,
                IntBusinessUnitId = requisition.IntBusinessUnitId,
                IntRequesitionTypeOrForId = requisition.IntRequesitionTypeOrForId,
                IntItemMaster = requisition.IntItemMaster,
                IntItemGroup = requisition.IntItemGroup,
                IntItemCategoryId = requisition.IntItemCategoryId,
                DecCurrentStock = requisition.DecCurrentStock,
                RequesitionQnty = requisition.RequesitionQnty,
                ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
                IntStoreNameId = requisition.IntStoreNameId,
                DeliveryAt = requisition.StrDeliveryAt,
                CreateBy = requisition.UpdateBy,
                CreateDate = requisition.CreateDate,
                UpdateBy = requisition.UpdateBy,
                UpdateDate = requisition.UpdateDate,
                IsNewProduct = requisition.IsNewProduct,
                IsExist = requisition.IsExist,
                IsActive = requisition.IsActive,
                IsCsrequired = requisition.IsCs,
                StrPurposeReasone = requisition.StrPurposeReasone,
                IsRfqcompleted = false,
                IsCscompleted = false,
            };
        }

        private async Task CreateResetFlowHistoryEntry(TblRequisitionFlowInstance flowInstance, TblFlowStepsListRow firstStep, long actorId, long currentStep)
        {
            var ss = await (from i in _Context.TblFlowStepsListRow
                            join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblRequsitionFlowInstanceHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                            && h.StrRequsitionCode == flowInstance.StrRequsitionCode && h.IsActive == true)
                            .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComments = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _Context.TblRequsitionFlowInstanceHistory.Update(flowHistory);

            var historyEntry = new TblRequsitionFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrRequsitionCode = flowInstance.StrRequsitionCode,
                StrAction = ss,
                //IntUpdatedBy = actorId,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblRequsitionFlowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }


        private async Task<MessageResponseModel> RejectStep(TblRequisitionFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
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

                var flowHistory = _Context.TblRequsitionFlowInstanceHistory
                               .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                               && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                               && h.StrRequsitionCode == flowInstance.StrRequsitionCode && h.IsActive == true)
                               .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefault();

                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _Context.TblRequsitionFlowInstanceHistory.Update(flowHistory);

                var historyEntry = new TblRequsitionFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrRequsitionCode = flowInstance.StrRequsitionCode,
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

                _Context.TblRequsitionFlowInstanceHistory.Add(historyEntry);
                await _Context.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected : {ss}";
            }
            return mes;
        }


        private async Task<MessageResponseModel> CancelFlow(TblRequisitionFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;
            
            var flowHistory = await _Context.TblRequsitionFlowInstanceHistory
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

            _Context.TblRequsitionFlowInstanceHistory.UpdateRange(flowHistory);
            await _Context.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }

        public async Task<List<RequsitionGetUserFlowInstancesDto>> GetUserFlowRequesitionInfo(long userId)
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
                    return new List<RequsitionGetUserFlowInstancesDto>();
                }

                
                var currentApprove = (from fus in flowUserStepsList
                                      join ri in _Context.TblRequisitionFlowInstance on fus.IntFlowHeaderId equals ri.IntFlowHeaderId
                                      join r in _Context.TblRequisition on ri.IntRequsitionBufferId equals r.IntRequisitionId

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
                                      select new RequsitionGetUserFlowInstancesDto
                                      {
                                          InstanceId = (int)ri.IntFlowInstanceId,
                                          FlowHeaderId = (int)ri.IntFlowHeaderId,
                                          CurrentStepId = (int)ri.IntCurrentStepId,
                                          RequisitionCode = ri.StrRequsitionCode ?? string.Empty,
                                          ItemGroup = _Context.TblItemGroup.Where(n => n.ItemGroupId == r.IntItemGroup).Select(n => n.ItemGroupName).FirstOrDefault() ?? string.Empty,
                                          Product = _Context.TblProduct.Where(n => n.ProductId == r.IntProductId).Select(n => n.StrProductName).FirstOrDefault() ?? string.Empty,
                                          BusinessUnit = _Context.TblBusinessUnit.Where(n => n.IntBusinessUnitId == r.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault() ?? string.Empty,
                                          RequesitionTypeOrFor = _Context.TblProcurementType.Where(n => n.ProcurementTypeId == r.IntRequesitionTypeOrForId).Select(n => n.ProcurementTypeName).FirstOrDefault() ?? string.Empty,
                                          CurrentStock = r.DecCurrentStock ?? 0,
                                          RequesitionQnty = r.RequesitionQnty ?? 0,
                                          ExpectedDeliveryDate = r.ExpectedDeliveryDate ?? DateTime.MinValue,
                                          ItemCategory = _Context.TblItemCategory.Where(n => n.ItemCategoryId == r.IntItemCategoryId).Select(n => n.ItemCategoryName).FirstOrDefault() ?? string.Empty,
                                          ItemMaster = r.IntItemMaster ?? 0,
                                          StoreOrGodown = r.IntStoreNameId ?? 0,
                                          PurposeReason = r.StrPurposeReasone?.ToString() ?? string.Empty,
                                          DeliveryAt = r.StrDeliveryAt?.ToString() ?? string.Empty,
                                          Status = ri.StrStatus ?? string.Empty,
                                          IsCSRequired = r.IsCs ?? false,
                                          StatusLevel = _Context.TblFlowStepsListRow
                                              .Where(n => n.IntFlowStepsListRowId == ri.IntCurrentStepId && n.IsActive == true)
                                              .Select(n => n.IntFlowStatusLevel)
                                              .FirstOrDefault(),
                                          IsFinalLevel = fus.IsFinalLevel,
                                          IsApprove = fus.IsApprove,
                                          IsReject = fus.IsReject,
                                          IsCancel = fus.IsCancel
                                      }).ToList();

                
                return currentApprove.GroupBy(x => x.InstanceId).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
                
                throw new Exception($"An error occurred while fetching requisition flow information: {ex.Message}");
            }
        }



        public async Task<List<RequsitionGetUserFlowInstancesHistoryDto>> GetUserFlowRequesitionInfoHistory(long userId)
        {
            try
            {
                var flowId = await _Context.TblFlowHeader.Where(n=> n.IsActive == true).Select(n => n.IntFlowHeaderId).ToListAsync();

                var user = await _Context.TblFlowUserStepsRow
                                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && flowId.Contains((long)u.IntFlowHeaderId)  && u.IsActive == true)
                                    .Select(u => new
                                    {
                                        u.IntFlowHeaderId,
                                        u.IntFlowStepsListRowId,
                                        u.IsApprove,
                                        u.IsReject,
                                        u.IsCancel
                                    }).ToListAsync();

                var userGroup = await (from gh in _Context.TblUserGroupHeader
                                       join gr in _Context.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                       where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                       select new
                                       {
                                           gh.IntUserGroupHeaderId,
                                           gh.StrUserGroupName
                                       }).ToListAsync();

                var userGroupStep = (from ug in userGroup
                                     join ugs in _Context.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                     where ugs.StrAssignType == "group" && ugs.IsActive == true &&  flowId.Contains((long)ugs.IntFlowHeaderId)
                                     select new
                                     {
                                         ugs.IntFlowHeaderId,
                                         ugs.IntFlowStepsListRowId,
                                         ugs.IsApprove,
                                         ugs.IsReject,
                                         ugs.IsCancel
                                     }).ToList();

                var userRole = await (from ur in _Context.TblUserInfo
                                      join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                      where ur.IntUserId == userId && ur.IsActive == true
                                      select new
                                      {
                                          ur.IntUserRoleId,
                                          r.StrRoleName
                                      }).ToListAsync();


                var userRoleStep = (from ur in userRole
                                    join urs in _Context.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
                                    where urs.StrAssignType == "role" && urs.IsActive == true && flowId.Contains((long)urs.IntFlowHeaderId)
                                    select new
                                    {
                                        urs.IntFlowHeaderId,
                                        urs.IntFlowStepsListRowId,
                                        urs.IsApprove,
                                        urs.IsReject,
                                        urs.IsCancel
                                    }).ToList();



                var flowUserStepsList = new List<TblFlowUserStepsRow>();

                if (user != null)
                {
                    foreach (var userStep in user)
                    {
                        flowUserStepsList.Add(new TblFlowUserStepsRow
                        {
                            IntFlowHeaderId = userStep.IntFlowHeaderId,
                            IntFlowStepsListRowId = userStep.IntFlowStepsListRowId,
                            IsApprove = userStep.IsApprove,
                            IsReject = userStep.IsReject,
                            IsCancel = userStep.IsCancel
                        });
                    }
                }

                foreach (var groupStep in userGroupStep)
                {
                    flowUserStepsList.Add(new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = groupStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = groupStep.IntFlowStepsListRowId,
                        IsApprove = groupStep.IsApprove,
                        IsReject = groupStep.IsReject,
                        IsCancel = groupStep.IsCancel
                    });
                }

                foreach (var roleStep in userRoleStep)
                {
                    flowUserStepsList.Add(new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = roleStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = roleStep.IntFlowStepsListRowId,
                        IsApprove = roleStep.IsApprove,
                        IsReject = roleStep.IsReject,
                        IsCancel = roleStep.IsCancel
                    });
                }

        List<RequsitionGetUserFlowInstancesHistoryDto> currentApprove =
       (from fus in flowUserStepsList
        join rh in _Context.TblRequsitionFlowInstanceHistory on fus.IntFlowStepsListRowId equals rh.IntFlowStepId
        join ri in _Context.TblRequisitionFlowInstance on rh.IntFlowInstanceId equals ri.IntFlowInstanceId
        join r in _Context.TblRequisition on ri.IntRequsitionBufferId equals r.IntRequisitionId
        
        where ri.IsActive == true && r.IsActive == true && rh.IsActive == true && rh.IntUpdatedBy == userId
        orderby rh.DteUpdatedDate descending
        group new { ri, r } by ri.IntFlowInstanceId into grouped
        select new RequsitionGetUserFlowInstancesHistoryDto
        {
            InstanceId = grouped.Key,
            Product = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),
            ItemGroup = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),
            BusinessUnit = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),
            RequesitionTypeOrFor = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),
            ItemMaster = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),
            ItemCategory = _Context.TblProduct.Where(n => n.ProductId == grouped.First().r.IntProductId).Select(n => n.StrProductName).FirstOrDefault(),

            CurrentStock = (double)grouped.First().r.DecCurrentStock,
            RequesitionQnty = (double)grouped.First().r.RequesitionQnty,
            ExpectedDeliveryDate = (DateTime)grouped.First().r.ExpectedDeliveryDate,
            StoreOrGodown = grouped.First().r.IntStoreNameId.ToString(),
            DeliveryAt = grouped.First().r.StrDeliveryAt,
            
            IsNewProduct = (bool)grouped.First().r.IsNewProduct,
            IsExist = (bool)grouped.First().r.IsExist,
            IsActive = (bool)grouped.First().r.IsActive,
            RequisitionCode = grouped.First().ri.StrRequsitionCode,
            PurposeReason = grouped.First().r.StrPurposeReasone,
            
            Status = grouped.First().ri.StrStatus,
            IsCs = grouped.First().r.IsCs,
        }).ToList();

                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<tblApprovalLogDto>> GetFlowRequesitionInfoLog(long InstanceId)
        {

            var flowInstance = await _Context.TblRequisitionFlowInstance
                .Where(fi => fi.IntFlowInstanceId == InstanceId && fi.IsActive == true)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();


            var historyEntries = await _Context.TblRequsitionFlowInstanceHistory
                .Where(h => h.IntFlowInstanceId == InstanceId && h.IsActive == true)
                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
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


        public async Task<List<tblGetAllRequsitionStatusDto>> GetAllRequsitionStatus()
        {
            try
            {
                List<tblGetAllRequsitionStatusDto> res = new List<tblGetAllRequsitionStatusDto>();

                res = await (from i in _Context.TblRequisitionFlowInstance
                             join r in _Context.TblRequisition on i.IntRequsitionBufferId equals r.IntRequisitionId
                             where i.IsActive == true && r.IsActive == true && i.IsComplete == false
                             orderby i.DteUpdatedDate descending
                             select new tblGetAllRequsitionStatusDto
                             {
                                 InstanceId = i.IntFlowInstanceId,
                                 RequisitionCode = i.StrRequsitionCode,
                                 BusinessUnit = _Context.TblBusinessUnit.Where(n => n.IntBusinessUnitId == r.IntBusinessUnitId).Select(n => n.StrCompanyName).FirstOrDefault(),
                                 RequesitionTypeOrFor = _Context.TblProcurementType.Where(n => n.ProcurementTypeId == r.IntRequesitionTypeOrForId).Select(n => n.ProcurementTypeName).FirstOrDefault(),
                                 CurrentStock = (decimal)r.DecCurrentStock,
                                 RequesitionQnty = (decimal)r.RequesitionQnty,
                                 ExpectedDeliveryDate = (DateTime)r.ExpectedDeliveryDate,
                                 StoreOrGodown = r.IntStoreNameId.ToString(),
                                 DeliveryAt = r.StrDeliveryAt,
                                 UpdateBy = (int)r.UpdateBy,
                                 IsNewProduct = (bool)r.IsNewProduct,
                                 IsExist = (bool)r.IsExist,
                                 IsActive = (bool)r.IsActive,
                                 PurposeReason = r.StrPurposeReasone,
                                 IsCs=r.IsCs,
                               
                                 Status = i.StrStatus
                             }).ToListAsync();

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private string FormatDuration(TimeSpan duration)
        {
            if (duration.TotalDays >= 1)
                return $"{duration.Days}D : {duration.Hours}H";
            else if (duration.TotalHours >= 1)
                return $"{duration.Hours}H : {duration.Minutes}M";
            else
                return $"{duration.Minutes}M : {duration.Seconds}S";
        }



        public async Task<List<RequsitionGetUserFlowInstancesDto>> GetApprovedAllUnitRequsitionInfoAsync()
        {
            string storedProcedureName="";
            try
            {
                var result = new List<RequsitionGetUserFlowInstancesDto>();
               
                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                     storedProcedureName = "pro.GetAllUnitApprovedRequisitionDetails";

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                var requisition = new RequsitionGetUserFlowInstancesDto
                                {
                                    RequisitionId = reader.GetInt32(reader.GetOrdinal("intRequisitionId")),
                                    RequisitionCode = reader.GetString(reader.GetOrdinal("strRequisitionCode")),
                                    IsCSRequired = reader.GetBoolean(reader.GetOrdinal("IsCSRequired")),
                                    BusinessUnit = reader.GetNullableString("BusinessUnitName"),
                                    RequesitionTypeOrFor = reader.GetNullableString("RequesitionTypeName"),
                                    ItemMaster = reader.GetInt32("intItemMaster"),
                                    ItemGroup = reader.GetNullableString("ItemGroupName"),
                                    ItemCategory = reader.GetNullableString("ItemCategoryName"),
                                    CurrentStock = reader.GetNullableDecimal("decCurrentStock"),
                                    RequesitionQnty = reader.GetNullableDecimal("RequesitionQnty"),
                                    ExpectedDeliveryDate = reader.GetNullableDateTime("ExpectedDeliveryDate"),
                                    StoreOrGodown = reader.GetNullableInt32("intStoreNameId"),
                                    DeliveryAt = reader.GetNullableString("DeliveryAt"),
                                    UpdateBy = reader.GetNullableInt32("UpdateBy"),
                                    IsNewProduct = reader.GetBoolean(reader.GetOrdinal("IsNewProduct")),
                                    IsExist = reader.GetBoolean(reader.GetOrdinal("IsExist")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    PurposeReason = reader.GetNullableString("strPurposeReasone"),
                                    Product = reader.GetNullableString("ProductName"),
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
                
                throw new Exception($"Error fetching approved requisition information using stored procedure '{storedProcedureName}': " + ex.Message, ex);
            }
        }

        public async Task<List<RequsitionGetUserFlowInstancesDto>> GetApprovedByUnitRequsitionInfoAsync(int? businessUnitId = null)
        {
            try
            {
                var result = new List<RequsitionGetUserFlowInstancesDto>();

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
                                var requisition = new RequsitionGetUserFlowInstancesDto
                                {
                                    RequisitionId = reader.GetInt32(reader.GetOrdinal("intRequisitionId")),
                                    RequisitionCode = reader.GetString(reader.GetOrdinal("strRequisitionCode")),
                                    IsCSRequired = reader.GetBoolean(reader.GetOrdinal("IsCSRequired")),
                                    BusinessUnit = reader.GetNullableString("BusinessUnitName"),
                                    RequesitionTypeOrFor = reader.GetNullableString("RequesitionTypeName"),
                                    ItemMaster = reader.GetInt32("intItemMaster"),
                                    ItemGroup = reader.GetNullableString("ItemGroupName"),
                                    ItemCategory = reader.GetNullableString("ItemCategoryName"),
                                    CurrentStock = reader.GetNullableDecimal("decCurrentStock"),
                                    RequesitionQnty = reader.GetNullableDecimal("RequesitionQnty"),
                                    ExpectedDeliveryDate = reader.GetNullableDateTime("ExpectedDeliveryDate"),
                                    StoreOrGodown = reader.GetNullableInt32("intStoreNameId"),
                                    DeliveryAt = reader.GetNullableString("DeliveryAt"),
                                    UpdateBy = reader.GetNullableInt32("UpdateBy"),
                                    IsNewProduct = reader.GetBoolean(reader.GetOrdinal("IsNewProduct")),
                                    IsExist = reader.GetBoolean(reader.GetOrdinal("IsExist")),
                                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                    PurposeReason = reader.GetNullableString("strPurposeReasone"),
                                    Product = reader.GetNullableString("ProductName"),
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
    public static class SqlDataReaderExtensions
    {
        public static string GetNullableString(this SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName)) ? null : reader.GetString(reader.GetOrdinal(columnName));
        }

        public static decimal? GetNullableDecimal(this SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName)) ? (decimal?)null : reader.GetDecimal(reader.GetOrdinal(columnName));
        }

        public static DateTime? GetNullableDateTime(this SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName)) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal(columnName));
        }

        public static int? GetNullableInt32(this SqlDataReader reader, string columnName)
        {
            return reader.IsDBNull(reader.GetOrdinal(columnName)) ? (int?)null : reader.GetInt32(reader.GetOrdinal(columnName));
        }
    }



}
