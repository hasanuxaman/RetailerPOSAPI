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
    public class ComparativeStatementApprovalRepository : IComparativeStatementApprovalRepository
    {
        private ALFGRPDB _Context;
        private readonly ILogger<ComparativeStatementApprovalRepository> _logger;
        private readonly IServiceScopeFactory _scopeFactory;


        public ComparativeStatementApprovalRepository(ALFGRPDB dbContext, ILogger<ComparativeStatementApprovalRepository> logger, IServiceScopeFactory scopeFactory)
        {
            _Context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
            _scopeFactory = scopeFactory;
        }


        public async Task<MessageResponseModel> ApprovalProcessCSInfo(tblApprovalProcessCSDto Info)
        {


            var mes = new MessageResponseModel();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _Context.TblCsflowInstance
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
                            mes = await ApproveStep(flowInstance, currentStep, Info);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, Info);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, Info);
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
        public async Task<MessageResponseModel> CreateCSApprovalFlow(string flowCode, TblComparativeStatementsMasterInfo Info)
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
                var flowInstance = new TblCsflowInstance
                {
                    IntFlowHeaderId = flowHeader.IntFlowHeaderId,
                    IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                    StrCscode = Info.Cscode,
                    StrStatus = ss,
                    IntCreatedBy = (long)Info.CreateBy,
                    DteCreatedDate = DateTime.Now,
                    IntUpdatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true,
                    IsCancel = false,
                    IsComplete = false,
                    IntCsbufferId = Info.IntCsid,
                    
                };

                _Context.TblCsflowInstance.Add(flowInstance);
                await _Context.SaveChangesAsync();

                // Create flow instance history
                var historyEntry = new TblCsflowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = initialStep.IntFlowStepsListRowId,
                    StrCscode = Info.Cscode,
                    StrAction = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true

                };

                _Context.TblCsflowInstanceHistory.Add(historyEntry);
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


        private async Task<MessageResponseModel> ApproveStep(TblCsflowInstance flowInstance, TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info)
        {
            var response = new MessageResponseModel();

            
            var currentStepEntity = await _Context.TblFlowStepsListRow
                .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

            if (currentStepEntity == null)
            {
                return await ResetToFirstStep(flowInstance, info, currentStep.IntFlowStepsListRowId);
            }

            // Get next step
            var nextStep = await GetNextStep(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId);
            if (nextStep == null && currentStepEntity.IsFinalLevel == true)
            {
                return await HandleFinalStep(flowInstance, currentStep, info, nextStep);
            }

            return await MoveToNextStep(flowInstance, currentStep, info, nextStep.Value);
        }

        private async Task<MessageResponseModel> ResetToFirstStep(TblCsflowInstance flowInstance, tblApprovalProcessCSDto info, long currentStepId)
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

            await CreateResetFlowHistoryEntry(flowInstance, firstStep, info, currentStepId);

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
                                                                TblCsflowInstance flowInstance,
                                                                TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info,
    
                                                                (long? IntNextFlowStepsListRowId, bool? IsFinalLevel)? nextStep)
        {
            
            if (!nextStep.HasValue && currentStep.IsFinalLevel == true)
            {
               
                flowInstance.IntUpdatedBy = info.updatedBy;
                flowInstance.VendorCode=info.strVendorCode;
                flowInstance.VendorName=info.strVendorName;
                flowInstance.FinalVendor = info.IsFinalVendor;
                flowInstance.StrStatus = "Completed";
                flowInstance.DteUpdatedDate = DateTime.Now;
                flowInstance.IsComplete = true;

                await UpdateFlowHistory(flowInstance, currentStep, info, "Completed");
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
                                                                TblCsflowInstance flowInstance,
                                                                TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info,
                                                                (long? IntNextFlowStepsListRowId, bool? IsFinalLevel) nextStep)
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
            flowInstance.IntUpdatedBy = info.updatedBy;
            flowInstance.DteUpdatedDate = DateTime.Now;
            flowInstance.VendorCode= info.strVendorCode;
            flowInstance.VendorName= info.strVendorName;
            flowInstance.FinalVendor=info.strVendorRecomanded;
            _Context.TblCsflowInstance.Update(flowInstance);
            await _Context.SaveChangesAsync();

            await UpdateFlowHistory(flowInstance, currentStep, info, nextStatus);


            await AddFlowHistoryEntry(flowInstance, nextStep.IntNextFlowStepsListRowId.Value, nextStatus, info);

            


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

        private async Task UpdateFlowHistory(TblCsflowInstance flowInstance, TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info , string nextAction)
        {
            var flowHistory = await _Context.TblCsflowInstanceHistory
                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId && h.IsActive)
                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                .FirstOrDefaultAsync();

            if (flowHistory != null)
            {
                flowHistory.StrComments = info.comments;
                flowHistory.StrActionType = "approve";
                flowHistory.StrNextAction = nextAction;
                flowHistory.IntUpdatedBy = info.updatedBy;
                flowHistory.DteUpdatedDate = DateTime.Now;
                flowHistory.StrVendorCode = info.strVendorCode;
                flowHistory.StrVendorName = info.strVendorName;
                flowHistory.StrVendorRecomanded = info.strVendorRecomanded;
                flowHistory.IsFinalVendor = info.IsFinalVendor;

                _Context.TblCsflowInstanceHistory.Update(flowHistory);
                await _Context.SaveChangesAsync();
            }
        }

        private async Task AddFlowHistoryEntry(TblCsflowInstance flowInstance, long stepId, string action, tblApprovalProcessCSDto info)
        {
            var vendorList = await _Context.TblComparativeStatements
                .Where(c => c.Cscode == flowInstance.StrCscode).Select(s => new { s.StrVendorCode, s.StrVendorName })
                .ToListAsync();
            var historyEntry = new TblCsflowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = stepId,
                StrCscode = flowInstance.StrCscode,
                StrAction = action,
                //IntUpdatedBy = actorId,
                //IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                StrVendorCode=info.strVendorCode,
                StrVendorName=info.strVendorName,
                IsFinalVendor=info.IsFinalVendor,
                StrVendorRecomanded=info.strVendorRecomanded,
               
            };

            _Context.TblCsflowInstanceHistory.Add(historyEntry);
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

        private async Task FinalizeRequisition(TblCsflowInstance flowInstance)
        {
            

            var cs = await _Context.TblComparativeStatementsMasterInfo
               .FirstOrDefaultAsync(r => r.IntCsid == flowInstance.IntCsbufferId);

            if (cs != null)
            {
                var approvedCS = MapToApproved(cs);
                await _Context.TblComparativeStatementsApproved.AddAsync(approvedCS);
                await _Context.SaveChangesAsync();
              
            }
        }
        public TblComparativeStatementsApproved MapToApproved(TblComparativeStatementsMasterInfo source)
        {
            if (source == null) return null;

            return new TblComparativeStatementsApproved
            {
                //IntCsid = source.IntCsid,
                Cscode = source.Cscode,
                PurchaseRequsitionCode=source.PurchaseRequsitionCode,
                PurchaseRequsitionId=source.PurchaseRequsitionId,
                Rfqcode=source.Rfqcode,
                Rfqid=source.Rfqid,
                CreateBy = source.UpdateBy,
                UpdatedBy = source.UpdateBy,
                CreateDate = source.CreateDate,
                UpdateDate = source.UpdateDate,
                IsActive = source.IsActive
                //StrVendorCode = source.StrVendorCode,
                //IntBusinessType = source.IntBusinessType,
                //StrVendorName = source.StrVendorName,
                //DecUnitRate = source.DecUnitRate,
                //DecTotalPrice = source.DecTotalPrice,
                //DecAdditionalCost = source.DecAdditionalCost,
                //DecDiscount = source.DecDiscount,
                //IntPaymentMode = source.IntPaymentMode,

            };
        }

        public TblComparativeStatements MapToComparative(TblComparativeStatementsApproved source)
        {
            if (source == null) return null;

            return new TblComparativeStatements
            {
                IntCsid = source.IntCsid,
                Cscode = source.Cscode,
                //StrVendorCode = source.StrVendorCode,
                //IntBusinessType = source.IntBusinessType,
                //StrVendorName = source.StrVendorName,
                //DecUnitRate = source.DecUnitRate,
                //DecTotalPrice = source.DecTotalPrice,
                //DecAdditionalCost = source.DecAdditionalCost,
                //DecDiscount = source.DecDiscount,
                //IntPaymentMode = source.IntPaymentMode,
                CreateBy = source.UpdatedBy,
                UpdateBy = source.UpdatedBy,
                CreateDate = source.CreateDate,
                UpdateDate = source.UpdateDate,
                IsActive = source.IsActive
            };
        }

        private async Task CreateResetFlowHistoryEntry(TblCsflowInstance flowInstance, TblFlowStepsListRow firstStep, tblApprovalProcessCSDto info, long currentStep)
        {
            var ss = await (from i in _Context.TblFlowStepsListRow
                            join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;

            flowInstance.IntUpdatedBy = info.updatedBy;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblCsflowInstanceHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                            && h.StrCscode == flowInstance.StrCscode && h.IsActive == true)
                            .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComments = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.StrVendorCode = info.strVendorCode;
            flowHistory.StrVendorName = info.strVendorName;
            flowHistory.StrVendorRecomanded = info.strVendorRecomanded;
            flowHistory.IsFinalVendor = info.IsFinalVendor;
            flowHistory.IntUpdatedBy = info.updatedBy;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _Context.TblCsflowInstanceHistory.Update(flowHistory);

            var historyEntry = new TblCsflowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrCscode = flowInstance.StrCscode,
                StrAction = ss,
                StrVendorCode=info.strVendorCode,
                StrVendorName=info.strVendorName,
                StrVendorRecomanded=info.strVendorRecomanded,
                IsFinalVendor=info.IsFinalVendor,
                //IntUpdatedBy = actorId,
                //IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblCsflowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }

        private async Task<MessageResponseModel> RejectStep(TblCsflowInstance flowInstance, TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info)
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


                await CreateResetFlowHistoryEntry(flowInstance, firstStep, info, currentStep.IntFlowStepsListRowId);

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
                flowInstance.IntUpdatedBy = info.updatedBy;
                flowInstance.DteUpdatedDate = DateTime.Now;

                var flowHistory = _Context.TblCsflowInstanceHistory
                               .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                               && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                               && h.StrCscode == flowInstance.StrCscode && h.IsActive == true)
                               .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefault();

                flowHistory.StrComments = info.comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = info.updatedBy;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _Context.TblCsflowInstanceHistory.Update(flowHistory);

                var historyEntry = new TblCsflowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrCscode = flowInstance.StrCscode,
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

                _Context.TblCsflowInstanceHistory.Add(historyEntry);
                await _Context.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected : {ss}";
            }
            return mes;
        }

        private async Task<MessageResponseModel> CancelFlow(TblCsflowInstance flowInstance, TblFlowStepsListRow currentStep, tblApprovalProcessCSDto info)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = info.updatedBy;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblCsflowInstanceHistory
                .Where(h => h.IntFlowInstanceId == flowInstance.IntFlowInstanceId)
                .OrderByDescending(s => s.IntFlowInstanceHistoryId)
                .ToListAsync();

            bool isFirstMatchUpdated = false;

            foreach (var item in flowHistory)
            {
                if (!isFirstMatchUpdated && item.IntFlowStepId == currentStep.IntFlowStepsListRowId)
                {
                    item.StrComments = info.comments;
                    item.StrActionType = "cancel";
                    item.StrNextAction = "Canceled";
                    item.IntUpdatedBy = info.updatedBy;
                    item.IsCancel = true;
                    item.DteUpdatedDate = DateTime.Now;
                    isFirstMatchUpdated = true;
                }
                else
                {
                    item.IsCancel = true;
                }

            }

            _Context.TblCsflowInstanceHistory.UpdateRange(flowHistory);
            await _Context.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }

        public async Task<List<CSGetUserFlowInstancesDto>> GetUserFlowCSInfo(long userId)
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
                    return new List<CSGetUserFlowInstancesDto>();
                }

                
                var currentApprove = (from fus in flowUserStepsList
                                      join ri in _Context.TblCsflowInstance on fus.IntFlowHeaderId equals ri.IntFlowHeaderId
                                      join c in _Context.TblComparativeStatements on ri.IntCsbufferId equals c.IntCsid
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
                                      select new CSGetUserFlowInstancesDto
                                      {
                                          InstanceId = (int)ri.IntFlowInstanceId,
                                          FlowHeaderId = (int)ri.IntFlowHeaderId,
                                          CurrentStepId = (int)ri.IntCurrentStepId,
                                          CSCode = ri.StrCscode ?? string.Empty,
                                          RequsitionDate = _Context.TblRequisitionApproved.Where(n => n.IntRequisitionId == r.IntRequisitionId).Select(n => n.CreateDate).FirstOrDefault(),
                                          //ItemGroup = _Context.TblItemGroup.Where(n => n.ItemGroupId == r.IntItemGroup).Select(n => n.ItemGroupName).FirstOrDefault() ?? string.Empty,
                                          ProductName = _Context.TblProduct.Where(n => n.ProductId == r.IntProductId).Select(n => n.StrProductName).FirstOrDefault() ?? string.Empty,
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

        public async Task<List<CSGetUserFlowInstancesHistoryDto>> GetUserFlowCSInfoHistory(long userId)
        {
            try
            {
                
                var flowIds = await _Context.TblFlowHeader
                    .Where(n => n.IsActive == true)
                    .Select(n => n.IntFlowHeaderId)
                    .ToListAsync();  

                
                var user = await _Context.TblFlowUserStepsRow
                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && flowIds.Contains((long)u.IntFlowHeaderId) && u.IsActive == true)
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
                                           }).ToList();  

               
                var userRole =  (from ur in _Context.TblUserInfo
                                      join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                      where ur.IntUserId == userId && ur.IsActive == true
                                      select new
                                      {
                                          ur.IntUserRoleId,
                                          r.StrRoleName
                                      }).ToList();  

               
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
                                          }).ToList();  

                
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
                                            join ch in _Context.TblCsflowInstanceHistory on fus.IntFlowStepsListRowId equals ch.IntFlowStepId
                                            join ci in _Context.TblCsflowInstance on ch.IntFlowInstanceId equals ci.IntFlowInstanceId
                                            join c in _Context.TblComparativeStatements on ci.IntCsbufferId equals c.IntCsid
                                            join r in _Context.TblRequisition on c.PurchaseRequsitionId equals r.IntRequisitionId
                                            join bu in _Context.TblBusinessUnit on (int)r.IntBusinessUnitId equals bu.IntBusinessUnitId
                                            join dp in _Context.TblProcurementType on (int)r.IntRequesitionTypeOrForId equals dp.ProcurementTypeId
                                            where   ch.IntUpdatedBy == userId
                                            orderby ch.DteUpdatedDate descending
                                            group new { ci, c, r, bu, dp } by ci.IntFlowInstanceId into grouped
                                            select new CSGetUserFlowInstancesHistoryDto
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
                                                CSCode = grouped.FirstOrDefault()?.ci.StrCscode ?? string.Empty,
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

        public async Task<List<tblApprovalLogDto>> GetFlowCSInfoLog(long InstanceId)
        {
            
            var flowInstance = await _Context.TblCsflowInstance
                .Where(fi => fi.IntFlowInstanceId == InstanceId && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            
            var historyEntries = await _Context.TblCsflowInstanceHistory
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

        public async Task<List<tblGetAllCSStatusDto>> GetAllCSStatus()
        {
            try
            {
                var query = from i in _Context.TblCsflowInstance
                            join c in _Context.TblComparativeStatements on i.IntCsbufferId equals c.IntCsid
                            join r in _Context.TblRequisition on c.PurchaseRequsitionId equals r.IntRequisitionId
                            join bu in _Context.TblBusinessUnit on (int)r.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                            from bu in buGroup.DefaultIfEmpty()
                            join pt in _Context.TblProcurementType on r.IntRequesitionTypeOrForId equals pt.ProcurementTypeId into ptGroup
                            from pt in ptGroup.DefaultIfEmpty()
                            where i.IsActive == true && r.IsActive == true && i.IsComplete == false
                            orderby i.DteUpdatedDate descending
                            select new tblGetAllCSStatusDto
                            {
                                InstanceId = i.IntFlowInstanceId,
                                CSCode = i.StrCscode,
                                BusinessUnit = bu != null ? bu.StrCompanyName : null,
                                RequesitionTypeOrFor = pt != null ? pt.ProcurementTypeName : null,
                                CurrentStock = r.DecCurrentStock.HasValue ? r.DecCurrentStock.Value : 0,
                                RequesitionQnty = r.RequesitionQnty.HasValue ? r.RequesitionQnty.Value : 0,
                                ExpectedDeliveryDate = (DateTime)r.ExpectedDeliveryDate,
                                StoreOrGodown = r.IntStoreNameId,
                                DeliveryAt = r.StrDeliveryAt,
                                UpdateBy = r.UpdateBy.HasValue ? r.UpdateBy.Value : 0,
                                IsActive = r.IsActive.HasValue && r.IsActive.Value,
                                PurposeReason = r.StrPurposeReasone,
                                IsCs = r.IsCs,
                                Status = i.StrStatus
                            };

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving CS status: {ex.Message}", ex);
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

        public async Task<List<ApprovedCSGetUserFlowInstancesDto>> GetApprovedAllUnitCSInfoAsync(int? busiUnitId = null)
        {
            string storedProcedureName = "pro.GetAllUnitApprovedCSDetailsByBUnitID"; 
            var result = new List<ApprovedCSGetUserFlowInstancesDto>(); 

            try
            {
                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                       
                        command.Parameters.Add(new SqlParameter("@BusinessUnitId", (object)busiUnitId ?? DBNull.Value));

                        await connection.OpenAsync();

                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            //List<string> columnNames = new List<string>();
                            //for (int i = 0; i < reader.FieldCount; i++)
                            //{
                            //    columnNames.Add(reader.GetName(i)); // Get the column names dynamically
                            //}
                            //Console.WriteLine("Columns: " + string.Join(", ", columnNames)); // Debugging output

                            while (await reader.ReadAsync())
                            {
                                var requisition = new ApprovedCSGetUserFlowInstancesDto
                                {
                                    RequisitionId = reader.IsDBNull(reader.GetOrdinal("intRequisitionId")) ? 0 : reader.GetInt32(reader.GetOrdinal("intRequisitionId")),
                                    CSId = reader.IsDBNull(reader.GetOrdinal("intCSId")) ? 0 : reader.GetInt32(reader.GetOrdinal("intCSId")),
                                    CSCode = reader.IsDBNull(reader.GetOrdinal("CSCode")) ? null : reader.GetString(reader.GetOrdinal("CSCode")),
                                    BusinessUnit = reader.IsDBNull(reader.GetOrdinal("strCompanyName")) ? null : reader.GetString(reader.GetOrdinal("strCompanyName")),
                                    RequesitionTypeOrFor = reader.IsDBNull(reader.GetOrdinal("ProcurementTypeName")) ? null : reader.GetString(reader.GetOrdinal("ProcurementTypeName")),
                                    StoreOrGodownId = reader.IsDBNull(reader.GetOrdinal("intStoreNameId")) ? 0 : reader.GetInt32(reader.GetOrdinal("intStoreNameId")),
                                    CurrentStock = reader.IsDBNull(reader.GetOrdinal("decCurrentStock")) ? 0 : reader.GetDecimal(reader.GetOrdinal("decCurrentStock")),
                                    RequesitionQnty = reader.IsDBNull(reader.GetOrdinal("RequesitionQnty")) ? 0 : reader.GetDecimal(reader.GetOrdinal("RequesitionQnty")),
                                    RequsitionDate = reader.IsDBNull(reader.GetOrdinal("CreateDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("CreateDate")),
                                    Product = reader.IsDBNull(reader.GetOrdinal("ItemName")) ? null : reader.GetString(reader.GetOrdinal("ItemName")),
                                    StoreName = reader.IsDBNull(reader.GetOrdinal("strStoreName")) ? null : reader.GetString(reader.GetOrdinal("strStoreName")),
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



    }





}


