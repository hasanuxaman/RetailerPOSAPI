using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class BookApprovalRepository : IBookApprovalRepository
    {
        private ALFGRPDB _dbContext;
        public BookApprovalRepository(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Approval Flow Create For Book Code
        /// </summary>
        /// <param name="flowHeaderId"></param>
        /// <param name="updatedBy"></param>
        /// <param name="bookCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateBookInfoApprovalFlow(string flowCode, TblBookInfoBuffer bookInfo)
        {
            var mes = new MessageResponseModel();

            try
            {
                var flowHeader = await _dbContext.TblFlowHeader
                .FirstOrDefaultAsync(fh => fh.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && fh.IsActive == true);

                if (flowHeader == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow not found or inactive.";
                    return mes;
                }

                var initialStep = await _dbContext.TblFlowStepsListRow
                .Where(s => s.IntFlowHeaderId == flowHeader.IntFlowHeaderId && s.IsActive == true)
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

                var flowInstance = new TblFlowInstance
                {
                    IntFlowHeaderId = flowHeader.IntFlowHeaderId,
                    IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                    StrBookCode = bookInfo.StrBookCode,
                    StrStatus = ss,
                    IntCreatedBy = bookInfo.IntUpdatedBy,
                    DteCreatedDate = DateTime.Now,
                    IntUpdatedBy = bookInfo.IntUpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true,
                    IsComplete = false,
                    IntBookBufferId = bookInfo.IntBookBufferId
                };

                _dbContext.TblFlowInstance.Add(flowInstance);
                await _dbContext.SaveChangesAsync();


                var historyEntry = new TblFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = initialStep.IntFlowStepsListRowId,
                    StrBookCode = bookInfo.StrBookCode,
                    StrAction = ss,
                    //IntUpdatedBy = updatedBy,
                    IntCreatedBy = bookInfo.IntUpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true,
                    //StrComments = initialData
                };

                _dbContext.TblFlowInstanceHistory.Add(historyEntry);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 201;
                mes.message = $"Flow instance created successfully";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Approval Flow Approval Process and History
        /// <summary>
        /// Book Info Approval Process there are three actions: Approve, Reject, Cancel
        /// </summary>
        /// <param name="book"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> ApprovalProcessBookInfo(tblApprovalProcessDto book)
        {


            var mes = new MessageResponseModel();

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _dbContext.TblFlowInstance
                    .FirstOrDefaultAsync(fi => fi.IntFlowInstanceId == book.Id && fi.IsActive);

                if (flowInstance == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow instance not found or inactive.";
                    return mes;
                }

                var currentStep = await _dbContext.TblFlowStepsListRow
                    .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == flowInstance.IntCurrentStepId);

                if (currentStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Current step not found.";
                    return mes;
                }

                if (!await HasPermissionForAction(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId, book.updatedBy))
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "You don't have permission to perform this action.";
                    return mes;
                }

                switch (book.action.ToLower())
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
                            mes = await ApproveStep(flowInstance, currentStep, book.updatedBy, book.comments);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, book.updatedBy, book.comments);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, book.updatedBy, book.comments);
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
        private async Task<MessageResponseModel> ApproveStep(TblFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments)
        {
            var mes = new MessageResponseModel();


            var currentStep1 = await _dbContext.TblFlowStepsListRow
                 .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, actorId, currentStep.IntFlowStepsListRowId);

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
                        flowInstance.IntUpdatedBy = actorId;
                        flowInstance.StrStatus = "Completed";
                        flowInstance.DteUpdatedDate = DateTime.Now;
                        flowInstance.IsComplete = true;

                        var flowHistory = await _dbContext.TblFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrBookCode == flowInstance.StrBookCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                        flowHistory.StrComments = comments;
                        flowHistory.StrActionType = "approve";
                        flowHistory.StrNextAction = "Completed";
                        flowHistory.IntUpdatedBy = actorId;
                        flowHistory.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblFlowInstanceHistory.Update(flowHistory);

                        var infoBuffer = await _dbContext.TblBookInfoBuffer.FirstOrDefaultAsync(b => b.IntBookBufferId == flowInstance.IntBookBufferId && b.IsActive == true);

                        #region add book information in main book info table 

                        TblBookInfo b = new TblBookInfo
                        {
                            StrBookNameEnglish = infoBuffer.StrBookNameEnglish,
                            StrBookNameBangla = infoBuffer.StrBookNameBangla,
                            StrBookCode = infoBuffer.StrBookCode,
                            StrMainBookCode = infoBuffer.StrBookCode,
                            StrOldBookCode = infoBuffer.StrBookCode,
                            IntBusinessUnitId = infoBuffer.IntBusinessUnitId,
                            IntBookOptionId = infoBuffer.IntBookOptionId,
                            IntBookModeId = infoBuffer.IntBookModeId,
                            IntRnDsectionId = infoBuffer.IntRnDsectionId,
                            IntProjectSeriesId = infoBuffer.IntProjectSeriesId,
                            IntSubProjectId = infoBuffer.IntSubProjectId,
                            IntBookCategoryId = infoBuffer.IntBookCategoryId,
                            IntBookClassId = infoBuffer.IntBookClassId,
                            IntBookTypeId = infoBuffer.IntBookTypeId,
                            IntBookGroupId = infoBuffer.IntBookGroupId,
                            IntPrintColor = infoBuffer.IntPrintColor,
                            IntEditionVersion = infoBuffer.IntEditionVersion,
                            IntEditionYearId = infoBuffer.IntEditionYearId,
                            IntExamYearId = infoBuffer.IntExamYearId,
                            IntSubjectId = infoBuffer.IntSubjectId,
                            IntPaperId = infoBuffer.IntPaperId,
                            IntVolumeId = infoBuffer.IntVolumeId,
                            IntPartId = infoBuffer.IntPartId,
                            IntBookSourceId = infoBuffer.IntBookSourceId,
                            IntPublisherId = infoBuffer.IntPublisherId,
                            IntCountryId = infoBuffer.IntCountryId,
                            IntBonusCategoryId = infoBuffer.IntBonusCategoryId,
                            IntUpdatedBy = infoBuffer.IntUpdatedBy,
                            IntCreatedBy = infoBuffer.IntCreatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = infoBuffer.DteCreatedDate,
                            IsStatus = true,
                            IsActive = true,
                            IsPasting = false,
                            IsProduction = false,
                            IsGroupBook = false,
                            IsStartCosting = false,
                            IsSingleCosting = true,
                        };

                        await _dbContext.TblBookInfo.AddAsync(b);
                        await _dbContext.SaveChangesAsync();


                        #endregion

                        mes.message = "Final approval reached. Flow completed.";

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

                        var isPresent = await _dbContext.TblFlowInstanceHistory
                            .AnyAsync(h => h.IntFlowInstanceId == flowInstance.IntFlowInstanceId &&
                                                              h.IntFlowStepId == nextStep.IntNextFlowStepsListRowId && h.IsActive == true && h.StrActionType != "reject");
                        if (!isPresent)
                        {
                            flowInstance.IntUpdatedBy = actorId;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrBookCode == flowInstance.StrBookCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComments = comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblFlowInstanceHistory.Update(flowHistory);

                            var historyEntry = new TblFlowInstanceHistory
                            {
                                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrBookCode = flowInstance.StrBookCode,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                                //StrComments = comments
                            };


                            _dbContext.TblFlowInstanceHistory.Add(historyEntry);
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
                            flowInstance.IntUpdatedBy = actorId;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrBookCode == flowInstance.StrBookCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComments = comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblFlowInstanceHistory.Update(flowHistory);



                            var historyEntry = new TblFlowInstanceHistory
                            {
                                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrBookCode = flowInstance.StrBookCode,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                            };

                            _dbContext.TblFlowInstanceHistory.Add(historyEntry);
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
        private async Task CreateResetFlowHistoryEntry(TblFlowInstance flowInstance, TblFlowStepsListRow firstStep, long actorId, long currentStep)
        {
            var ss = await (from i in _dbContext.TblFlowStepsListRow
                            join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblFlowInstanceHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                            && h.StrBookCode == flowInstance.StrBookCode && h.IsActive == true)
                            .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComments = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _dbContext.TblFlowInstanceHistory.Update(flowHistory);

            var historyEntry = new TblFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrBookCode = flowInstance.StrBookCode,
                StrAction = ss,
                //IntUpdatedBy = updatedBy,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _dbContext.TblFlowInstanceHistory.Add(historyEntry);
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
        private async Task<MessageResponseModel> RejectStep(TblFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _dbContext.TblFlowStepsListRow
                 .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true);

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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, actorId, currentStep.IntFlowStepsListRowId);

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

                var flowHistory = _dbContext.TblFlowInstanceHistory
                               .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                               && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                               && h.StrBookCode == flowInstance.StrBookCode && h.IsActive == true)
                               .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefault();

                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _dbContext.TblFlowInstanceHistory.Update(flowHistory);

                var historyEntry = new TblFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrBookCode = flowInstance.StrBookCode,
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

                _dbContext.TblFlowInstanceHistory.Add(historyEntry);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected : {ss}";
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
        private async Task<MessageResponseModel> CancelFlow(TblFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblFlowInstanceHistory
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

            _dbContext.TblFlowInstanceHistory.UpdateRange(flowHistory);
            await _dbContext.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }
        #endregion

        #region Book Approval Flow all Get Methods are here

        /// <summary>
        /// User waiting Approval Flow Book Info 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetUserFlowInstancesDto>> GetUserFlowBookInfo(long userId, List<string> flowCode)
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

                var userInfo = await (from u in _dbContext.TblUserInfo
                                      join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into section
                                      from s in section.DefaultIfEmpty()
                                      join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into position
                                      from p in position.DefaultIfEmpty()
                                      //join sysu in _dbContext.TblSystemUserRolePermission on u.IntUserId equals sysu.IntUserId into sysuser
                                      //from sysu in sysuser.DefaultIfEmpty()
                                      //join sys in _dbContext.TblSystemRoleName on sysu.IntSysRoleId equals sys.IntSysRoleId into sysrole
                                      //from sys in sysrole.DefaultIfEmpty()
                                      where u.IntUserId == userId && u.IsActive == true && s.IsActive == true && p.IsActive == true /*&& sys.IsActive == true && sysu.IsActive == true*/
                                      select new
                                      {
                                          u.IntUserId,
                                          u.IntBusinessUnitId,
                                          u.IntSectionId,
                                          s.StrSectionName,
                                          u.IntUserPositionId,
                                          p.StrPositionName,
                                         // sysu.IntSysRoleId,
                                      }).AsNoTracking().FirstOrDefaultAsync();


                if (userInfo == null && flowUserStepsList.Any(a => a.StrAssignType == "group" && a.IntAssignId == userInfo.IntUserId))
                {

                    return new List<tblGetUserFlowInstancesDto>();
                }

                List<tblGetUserFlowInstancesDto> currentApprove = new List<tblGetUserFlowInstancesDto>();

                //IntSysRoleId == 3 for Manager and IntSysRoleId == 4 for Section Head

                currentApprove = (from fus in flowUserStepsList
                                  join fi in _dbContext.TblFlowInstance on fus.IntFlowHeaderId equals fi.IntFlowHeaderId
                                  join b in _dbContext.TblBookInfoBuffer on fi.IntBookBufferId equals b.IntBookBufferId
                                  join bs in _dbContext.TblRnDsection on b.IntRnDsectionId equals bs.IntRnDsectionId into rndsection
                                  from bs in rndsection.DefaultIfEmpty()
                                  join us in _dbContext.TblSection on bs.IntSectionId equals us.IntSectionId into usersection
                                  from us in usersection.DefaultIfEmpty()
                                  join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bookmode
                                  from bm in bookmode.DefaultIfEmpty()
                                  join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into projectseries
                                  from ps in projectseries.DefaultIfEmpty()
                                  join bc in _dbContext.TblBookClass on b.IntBookClassId equals bc.IntBookClassId into bookclass
                                  from bc in bookclass.DefaultIfEmpty()
                                  join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into booktype
                                  from bt in booktype.DefaultIfEmpty()
                                  join y in _dbContext.TblYear on b.IntEditionYearId equals y.IntYearId into year
                                  from y in year.DefaultIfEmpty()
                                  join sub in _dbContext.TblSubject on b.IntSubjectId equals sub.IntSubjectId into subject
                                  from sub in subject.DefaultIfEmpty()
                                  join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into paper
                                  from p in paper.DefaultIfEmpty()

                                  where (
                                  fus.StrAssignType == "user"
                                      ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                      : fus.StrAssignType == "group"
                                          //? (userInfo.IntSysRoleId == 3
                                          //    ? (b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                          //    : (userInfo.IntSysRoleId == 4 && bs.IntSectionId == userInfo.IntSectionId)
                                          //        ? b.IntBusinessUnitId == userInfo.IntBusinessUnitId && fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                          //        : false)
                                          //: fus.StrAssignType == "role"
                                          //    ? fi.IntCurrentStepId == fus.IntFlowStepsListRowId
                                          //    : false
                                          )
                                  && fi.IsActive == true
                                  && fi.IsCancel == false
                                  && fi.IsComplete == false
                                  && bs.IsActive == true
                                  && us.IsActive == true
                                  && bm.IsActive == true
                                  //&& (bs == null || bs.IsActive == true) 
                                  //&& (us == null || us.IsActive == true) 
                                  //&& (bm == null || bm.IsActive == true) 

                                  orderby fi.DteUpdatedDate descending

                                  select new tblGetUserFlowInstancesDto
                                  {
                                      BookInstanceId = fi.IntFlowInstanceId,
                                      FlowHeaderId = fi.IntFlowHeaderId,
                                      CurrentStepId = fi.IntCurrentStepId,
                                      BookCode = fi.StrBookCode,
                                      BookMode = bm.StrBookModeName,
                                      BookName = b.StrBookNameEnglish,
                                      ProjectSeries = b.IntProjectSeriesId!=null?ps.StrProjectSeriesName: "N/A",
                                      BookClass = bc.StrBookClassName,
                                      BookType = bt.StrBookTypeName,
                                      Edition = y.StrYearNameEnglish,
                                      Subject = b.IntSubjectId != null ? sub.StrSubjectName:"N/A",
                                      Paper = p.StrPaperName,
                                      Status = fi.StrStatus,
                                      StatusLevel = _dbContext.TblFlowStepsListRow.Where(n => n.IntFlowStepsListRowId == fi.IntCurrentStepId && n.IsActive == true).Select(n => n.IntFlowStatusLevel).FirstOrDefault(),
                                      IsFinalLevel = fus.IsFinalLevel,
                                      IsUpdate = fus.IsUpdate,
                                      IsApprove = fus.IsApprove,
                                      IsReject = fus.IsReject,
                                      IsCancel = fus.IsCancel
                                  }).ToList();

                return currentApprove.GroupBy(x => x.BookInstanceId).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Get User wise Book Info Approval History
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetUserFlowInstancesHistoryDto>> GetUserFlowBookInfoHistory(long userId, List<string>? flowCode)
        {
            try
            {
                /*var flowId = await _dbContext.TblFlowHeader.Where(n => n.StrFlowCode == flowCode && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

                var user = await _dbContext.TblFlowUserStepsRow
                                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && u.IntFlowHeaderId == flowId && u.IsActive == true)
                                    .Select(u => new
                                    {
                                        u.IntFlowHeaderId,
                                        u.IntFlowStepsListRowId,
                                        u.IsApprove,
                                        u.IsReject,
                                        u.IsCancel
                                    }).ToListAsync();

                var userGroup = await (from gh in _dbContext.TblUserGroupHeader
                                       join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                       where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                       select new
                                       {
                                           gh.IntUserGroupHeaderId,
                                           gh.StrUserGroupName
                                       }).ToListAsync();

                var userGroupStep = (from ug in userGroup
                                     join ugs in _dbContext.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                     where ugs.StrAssignType == "group" && ugs.IsActive == true && ugs.IntFlowHeaderId == flowId
                                     select new
                                     {
                                         ugs.IntFlowHeaderId,
                                         ugs.IntFlowStepsListRowId,
                                         ugs.IsApprove,
                                         ugs.IsReject,
                                         ugs.IsCancel
                                     }).ToList();

                var userRole = await (from ur in _dbContext.TblUserInfo
                                      join r in _dbContext.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                      where ur.IntUserId == userId && ur.IsActive == true
                                      select new
                                      {
                                          ur.IntUserRoleId,
                                          r.StrRoleName
                                      }).ToListAsync();


                var userRoleStep = (from ur in userRole
                                    join urs in _dbContext.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
                                    where urs.StrAssignType == "role" && urs.IsActive == true && urs.IntFlowHeaderId == flowId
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
                }*/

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

                List<tblGetUserFlowInstancesHistoryDto> currentApprove = new List<tblGetUserFlowInstancesHistoryDto>();

                currentApprove = (from fus in flowUserStepsList
                                  join fh in _dbContext.TblFlowInstanceHistory on fus.IntFlowStepsListRowId equals fh.IntFlowStepId
                                  join fi in _dbContext.TblFlowInstance on fh.IntFlowInstanceId equals fi.IntFlowInstanceId
                                  join b in _dbContext.TblBookInfoBuffer on fi.IntBookBufferId equals b.IntBookBufferId
                                  where fi.IsActive == true && b.IsActive == true && fh.IsActive == true && fh.IntUpdatedBy == userId
                                  orderby fh.DteUpdatedDate descending
                                  group new { fi, b } by fi.IntFlowInstanceId into grouped
                                  select new tblGetUserFlowInstancesHistoryDto
                                  {
                                      BookInstanceId = grouped.Key,
                                      BookCode = grouped.First().fi.StrBookCode,
                                      BookMode = _dbContext.TblBookMode.Where(n => n.IntBookModeId == grouped.First().b.IntBookModeId && n.IsActive == true).Select(n => n.StrBookModeName).FirstOrDefault(),
                                      BookName = grouped.First().b.StrBookNameEnglish,
                                      ProjectSeries = _dbContext.TblProjectSeries.Where(n => n.IntProjectSeriesId == grouped.First().b.IntProjectSeriesId && n.IsActive == true).Select(n => n.StrProjectSeriesName).FirstOrDefault(),
                                      BookClass = _dbContext.TblBookClass.Where(n => n.IntBookClassId == grouped.First().b.IntBookClassId && n.IsActive == true).Select(n => n.StrBookClassName).FirstOrDefault(),
                                      BookType = _dbContext.TblBookType.Where(n => n.IntBookTypeId == grouped.First().b.IntBookTypeId && n.IsActive == true).Select(n => n.StrBookTypeName).FirstOrDefault(),
                                      Edition = _dbContext.TblYear.Where(n => n.IntYearId == grouped.First().b.IntEditionYearId && n.IsActive == true).Select(n => n.StrYearNameEnglish).FirstOrDefault(),
                                      Subject = _dbContext.TblSubject.Where(n => n.IntSubjectId == grouped.First().b.IntSubjectId && n.IsActive == true).Select(n => n.StrSubjectName).FirstOrDefault(),
                                      Paper = _dbContext.TblPaper.Where(n => n.IntPaperId == grouped.First().b.IntPaperId && n.IsActive == true).Select(n => n.StrPaperName).FirstOrDefault(),
                                      Status = grouped.First().fi.StrStatus,
                                  }).ToList();

                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        /// <summary>
        /// Get Book Info Log By Book Instance Id
        /// </summary>
        /// <param name="bookInstanceId"></param>
        /// <returns></returns>
        public async Task<List<tblApprovalLogDto>> GetBookInfoLog(long bookInstanceId)
        {
            // Get the flow header id for this instance
            var flowInstance = await _dbContext.TblFlowInstance
                .Where(fi => fi.IntFlowInstanceId == bookInstanceId && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            // Get all history entries
            var historyEntries = await _dbContext.TblFlowInstanceHistory
                .Where(h => h.IntFlowInstanceId == bookInstanceId && h.IsActive)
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

            // Get user information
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
                    ReviewedBy = currentEntry.IntUpdatedBy.HasValue && users.TryGetValue(currentEntry.IntUpdatedBy.Value, out var name) ? name : "TBD",
                    ReviewedDate = currentEntry.DteUpdatedDate,
                    ProcessingTime = FormatDuration(duration),
                    CurrentStatus = currentEntry.StrAction,
                    NextStatus = currentEntry.StrActionType == null ? "Pending" : currentEntry.StrNextAction,
                    Remarks = currentEntry.StrComments ?? "TBD"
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
        /// All Book Status Which Are In Book Approval Flow
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetAllBookStatusDto>> GetAllBookStatus()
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

        #endregion
    }
}
