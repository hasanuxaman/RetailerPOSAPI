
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
using System.Collections.Immutable;
using System.Data;
using System.Linq;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class VendorApprovallRepository : IVendorApprovallRepository
    {
        private ALFGRPDB _Context;
        private readonly ILogger<VendorApprovallRepository> _logger;
        private readonly IServiceScopeFactory _scopeFactory;


        public VendorApprovallRepository(ALFGRPDB dbContext, ILogger<VendorApprovallRepository> logger, IServiceScopeFactory scopeFactory)
        {
            _Context = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
            _scopeFactory = scopeFactory;
        }


        public async Task<MessageResponseModel> ApprovalProcessVendorInfo(tblApprovalProcessDto Info)
        {


            var mes = new MessageResponseModel();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _Context.TblVendorFlowInstance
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
        public async Task<MessageResponseModel> CreateVendorApprovalFlow(string flowCode, TblVendorSupplier Info)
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

                
                var flowInstance = new TblVendorFlowInstance
                {
                    IntFlowHeaderId = flowHeader.IntFlowHeaderId,
                    IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                    StrVendorCode = Info.StrVendorCode,
                    StrStatus = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteCreatedDate = DateTime.Now,
                    IntUpdatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true,
                    IsCancel = false,
                    IsComplete = false,
                    IntVendorBufferId = Info.IntId
                };

                _Context.TblVendorFlowInstance.Add(flowInstance);
                await _Context.SaveChangesAsync();

                
                var historyEntry = new TblVendorFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = initialStep.IntFlowStepsListRowId,
                    StrVendorCode = Info.StrVendorCode,
                    StrAction = ss,
                    IntCreatedBy = (long)Info.UpdateBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _Context.TblVendorFlowInstanceHistory.Add(historyEntry);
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

        private async Task<MessageResponseModel> ApproveStep(TblVendorFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string? comments)
        {
            var mes = new MessageResponseModel();


            var currentStep1 = await _Context.TblFlowStepsListRow
                 .FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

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
                var nextStep = await _Context.TblFlowStepsRowRelation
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

                        var flowHistory = await _Context.TblVendorFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrVendorCode == flowInstance.StrVendorCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                        flowHistory.StrComments = comments;
                        flowHistory.StrActionType = "approve";
                        flowHistory.StrNextAction = "Completed";
                        flowHistory.IntUpdatedBy = actorId;
                        flowHistory.DteUpdatedDate = DateTime.Now;

                        _Context.TblVendorFlowInstanceHistory.Update(flowHistory);

                        var infoBuffer = await _Context.TblVendorSupplier.FirstOrDefaultAsync(b => b.IntId == flowInstance.IntVendorBufferId && b.IsActive == true);


                        TblApprovedVendorSuppliers Approved = MapToApprovedVendorSuppliers(infoBuffer);

                        await _Context.TblApprovedVendorSuppliers.AddAsync(Approved);
                        await _Context.SaveChangesAsync();


                      

                        mes.message = "Final approval reached. Flow completed.";

                    }
                    else
                    {
                        var ss = await (from i in _Context.TblFlowStepsListRow
                                        join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                        where i.IntFlowStepsListRowId == nextStep.IntNextFlowStepsListRowId && i.IsActive == true
                                        select s.StrFlowStatusName).FirstOrDefaultAsync();

                        
                        flowInstance.StrStatus = ss;
                        flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId;
                        mes.message = "Final approval reached.";

                        var isPresent = await _Context.TblVendorFlowInstanceHistory
                            .AnyAsync(h => h.IntFlowInstanceId == flowInstance.IntFlowInstanceId &&
                                                              h.IntFlowStepId == nextStep.IntNextFlowStepsListRowId && h.IsActive == true && h.StrActionType != "reject");
                        if (!isPresent)
                        {
                            flowInstance.IntUpdatedBy = actorId;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _Context.TblVendorFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrVendorCode == flowInstance.StrVendorCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComments = comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _Context.TblVendorFlowInstanceHistory.Update(flowHistory);

                            var historyEntry = new TblVendorFlowInstanceHistory
                            {
                                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrVendorCode = flowInstance.StrVendorCode,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                                //StrComments = comments
                            };


                            _Context.TblVendorFlowInstanceHistory.Add(historyEntry);
                            await _Context.SaveChangesAsync();
                        }
                    }
                }
                else
                {
                    if (nextStep != null)
                    {
                        var ss = await (from i in _Context.TblFlowStepsListRow
                                        join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                        where i.IntFlowStepsListRowId == nextStep.IntNextFlowStepsListRowId && i.IsActive == true
                                        select s.StrFlowStatusName).FirstOrDefaultAsync();
                        if (ss != null)
                        {
                            flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId;
                            flowInstance.StrStatus = ss;
                            flowInstance.IntUpdatedBy = actorId;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _Context.TblVendorFlowInstanceHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                                && h.StrVendorCode == flowInstance.StrVendorCode && h.IsActive == true)
                                .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComments = comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _Context.TblVendorFlowInstanceHistory.Update(flowHistory);



                            var historyEntry = new TblVendorFlowInstanceHistory
                            {
                                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrVendorCode = flowInstance.StrVendorCode,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                //IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                            };

                            _Context.TblVendorFlowInstanceHistory.Add(historyEntry);
                            await _Context.SaveChangesAsync();

                            mes.message = $"Moved to next step: {ss}";
                        }
                    }
                }
                mes.success = true;
                mes.statuscode = 200;
            }
            return mes;
        }
        public static TblApprovedVendorSuppliers MapToApprovedVendorSuppliers(TblVendorSupplier vendorSupplier)
        {
            return new TblApprovedVendorSuppliers
            {
                //IntId = vendorSupplier.IntId,
                IsVendor = (bool)vendorSupplier.IsVendor,
                IsSupplier = (bool)vendorSupplier.IsSupplier,
                IntBusinessUnit = (int)vendorSupplier.IntBusinessUnit,
                StrBusinessName = vendorSupplier.StrBusinessName,
                StrVendorCode = vendorSupplier.StrVendorCode,
                IntBusinessType = (int)vendorSupplier.IntBusinessType,
                IntMarketPlace = (int)vendorSupplier.IntMarketPlace,
                StrAddress = vendorSupplier.StrAddress,
                StrPhoneNumber = vendorSupplier.StrPhoneNumber,
                StrEmail = vendorSupplier.StrEmail,
                StrBankDetail = vendorSupplier.StrBankDetail,
                StrTaxInfo = vendorSupplier.StrTaxInfo,
                StrVatInfo = vendorSupplier.StrVatInfo,
                StrServiceLength = vendorSupplier.StrServiceLength,
                StrContractOrAgreementNo = vendorSupplier.StrContractOrAgreementNo,
                StrTradeLicence = vendorSupplier.StrTradeLicence,
                IntProcurementFor = (int)vendorSupplier.IntProcurementFor,
                StrBusiOwnerName = vendorSupplier.StrBusiOwnerName,
                StrBusiOwnerPhoneNumber = vendorSupplier.StrBusiOwnerPhoneNumber,
                StrBusiOwnerEmail = vendorSupplier.StrBusiOwnerEmail,
                CreateBy = (int)vendorSupplier.UpdateBy,
                UpdateBy = (int)vendorSupplier.UpdateBy,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = (bool)vendorSupplier.IsActive,
                IsStatus = true 
            };
        }

        private async Task CreateResetFlowHistoryEntry(TblVendorFlowInstance flowInstance, TblFlowStepsListRow firstStep, long actorId, long currentStep)
        {
            var ss = await (from i in _Context.TblFlowStepsListRow
                            join s in _Context.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblVendorFlowInstanceHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                            && h.StrVendorCode == flowInstance.StrVendorCode && h.IsActive == true)
                            .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComments = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _Context.TblVendorFlowInstanceHistory.Update(flowHistory);

            var historyEntry = new TblVendorFlowInstanceHistory
            {
                IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrVendorCode = flowInstance.StrVendorCode,
                StrAction = ss,
                //IntUpdatedBy = updatedBy,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _Context.TblVendorFlowInstanceHistory.Add(historyEntry);
            await _Context.SaveChangesAsync();
        }


        private async Task<MessageResponseModel> RejectStep(TblVendorFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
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

                var flowHistory = _Context.TblVendorFlowInstanceHistory
                               .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                               && h.IntFlowInstanceId == flowInstance.IntFlowInstanceId
                               && h.StrVendorCode == flowInstance.StrVendorCode && h.IsActive == true)
                               .OrderByDescending(h => h.IntFlowInstanceHistoryId)
                                .FirstOrDefault();

                flowHistory.StrComments = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _Context.TblVendorFlowInstanceHistory.Update(flowHistory);

                var historyEntry = new TblVendorFlowInstanceHistory
                {
                    IntFlowInstanceId = flowInstance.IntFlowInstanceId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
                    StrVendorCode = flowInstance.StrVendorCode,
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

                _Context.TblVendorFlowInstanceHistory.Add(historyEntry);
                await _Context.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected : {ss}";
            }
            return mes;
        }


        private async Task<MessageResponseModel> CancelFlow(TblVendorFlowInstance flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _Context.TblVendorFlowInstanceHistory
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

            _Context.TblVendorFlowInstanceHistory.UpdateRange(flowHistory);
            await _Context.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }


  

        public async Task<List<VendorGetUserFlowInstancesDto>> GetUserFlowVendorInfoStoreProc(long userId, string? flowCode)
        {
            try
            {
                var connection = _Context.Database.GetDbConnection();
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "GetUserFlowVendorInfo"; 
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                   
                    var userIdParameter = command.CreateParameter();
                    userIdParameter.ParameterName = "@UserId";
                    userIdParameter.Value = userId;
                    command.Parameters.Add(userIdParameter);

                    var flowCodeParameter = command.CreateParameter();
                    flowCodeParameter.ParameterName = "@FlowCode";
                    flowCodeParameter.Value = (object?)flowCode ?? DBNull.Value;
                    command.Parameters.Add(flowCodeParameter);

                    
                    if (connection.State != System.Data.ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                    
                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<VendorGetUserFlowInstancesDto>();
                        while (await reader.ReadAsync())
                        {
                            var dto = new VendorGetUserFlowInstancesDto
                            {
                                InstanceId = (long)reader["InstanceId"],
                                FlowHeaderId = (long)reader["FlowHeaderId"],
                                VendorCode = reader["VendorCode"].ToString(),
                                BusinessName = reader["BusinessName"].ToString(),
                                BusinessUnit = reader["BusinessUnit"].ToString(),
                                BusinessType = reader["BusinessType"].ToString(),
                                Address = reader["Address"].ToString(),
                                ProcurementFor = reader["ProcurementFor"].ToString(),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                BankDetail = reader["BankDetail"].ToString(),
                                TaxInfo = reader["TaxInfo"].ToString(),
                                ContractOrAgreementNo = reader["ContractOrAgreementNo"].ToString(),
                                TradeLicence = reader["TradeLicence"].ToString(),
                                Status = reader["Status"].ToString(),
                                StatusLevel = (long)reader["StatusLevel"],
                                IsFinalLevel = (bool)reader["IsFinalLevel"],
                                IsApprove = (bool)reader["IsApprove"],
                                IsReject = (bool)reader["IsReject"],
                                IsCancel = (bool)reader["IsCancel"],

                            };
                            result.Add(dto);
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure: {ex.Message}", ex);
            }
        }


        public async Task<List<VendorGetUserFlowInstancesDto>> GetUserFlowVendorInfo(long userId, string? flowCode)
        {

            try
            {
                var flowId = await _Context.TblFlowHeader.Where(n => n.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

                var user = await _Context.TblFlowUserStepsRow
                                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && u.IntFlowHeaderId == flowId && u.IsActive == true)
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
                                    }).AsNoTracking().ToListAsync();

                var userGroup = await (from gh in _Context.TblUserGroupHeader
                                       join gr in _Context.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                       where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                       select new
                                       {
                                           gh.IntUserGroupHeaderId,
                                           gh.StrUserGroupName
                                       }).AsNoTracking().ToListAsync();

                var userGroupStep = (from ug in userGroup
                                     join ugs in _Context.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                     where ugs.StrAssignType == "group" && ugs.IsActive == true && ugs.IntFlowHeaderId == flowId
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

                var userRole = await (from ur in _Context.TblUserInfo
                                      join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                      where ur.IntUserId == userId && ur.IsActive == true
                                      select new
                                      {
                                          ur.IntUserRoleId,
                                          r.StrRoleName
                                      }).AsNoTracking().ToListAsync();


                var userRoleStep = (from ur in userRole
                                    join urs in _Context.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
                                    where urs.StrAssignType == "role" && urs.IsActive == true && urs.IntFlowHeaderId == flowId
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



                var flowUserStepsList = new List<TblFlowUserStepsRow>();

                if (user != null)
                {
                    foreach (var userStep in user)
                    {
                        flowUserStepsList.Add(new TblFlowUserStepsRow
                        {
                            IntFlowHeaderId = userStep.IntFlowHeaderId,
                            IntFlowStepsListRowId = userStep.IntFlowStepsListRowId,
                            IsFinalLevel = userStep.IsFinalLevel,
                            IsUpdate = userStep.IsUpdate,
                            IsApprove = userStep.IsApprove,
                            IsReject = userStep.IsReject,
                            IsCancel = userStep.IsCancel,
                            StrAssignType = userStep.StrAssignType
                        });
                    }
                }

                foreach (var groupStep in userGroupStep)
                {
                    flowUserStepsList.Add(new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = groupStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = groupStep.IntFlowStepsListRowId,
                        IsFinalLevel = groupStep.IsFinalLevel,
                        IsUpdate = groupStep.IsUpdate,
                        IsApprove = groupStep.IsApprove,
                        IsReject = groupStep.IsReject,
                        IsCancel = groupStep.IsCancel,
                        StrAssignType = groupStep.StrAssignType
                    });
                }

                foreach (var roleStep in userRoleStep)
                {
                    flowUserStepsList.Add(new TblFlowUserStepsRow
                    {
                        IntFlowHeaderId = roleStep.IntFlowHeaderId,
                        IntFlowStepsListRowId = roleStep.IntFlowStepsListRowId,
                        IsFinalLevel = roleStep.IsFinalLevel,
                        IsUpdate = roleStep.IsUpdate,
                        IsApprove = roleStep.IsApprove,
                        IsReject = roleStep.IsReject,
                        IsCancel = roleStep.IsCancel,
                        StrAssignType = roleStep.StrAssignType
                    });
                }


                var userInfo = await (from u in _Context.TblUserInfo
                                      
                                      where u.IntUserId == userId && u.IsActive == true 
                                      select new
                                      {
                                          u.IntUserId,
                                          u.IntBusinessUnitId,
                                         
                                      }).AsNoTracking().FirstOrDefaultAsync();


                if (userInfo == null && flowUserStepsList.Any(a => a.StrAssignType == "group" && a.IntAssignId == userInfo.IntUserId))
                {

                    return new List<VendorGetUserFlowInstancesDto>();
                }

                List<VendorGetUserFlowInstancesDto> currentApprove = new List<VendorGetUserFlowInstancesDto>();


                 currentApprove = (from fus in flowUserStepsList
                                      join fi in _Context.TblVendorFlowInstance on fus.IntFlowHeaderId equals fi.IntFlowHeaderId
                                      join v in _Context.TblVendorSupplier on fi.IntVendorBufferId equals v.IntId
                                      join bu in _Context.TblBusinessUnit on (long)v.IntBusinessUnit equals bu.IntBusinessUnitId
                                      join pt in _Context.TblProcurementType on v.IntProcurementFor equals pt.ProcurementTypeId
                                      join bt in _Context.TblBusinessTypes on v.IntBusinessType equals bt.BusinessTypeId
                                       where
                                   (
                                       (fus.StrAssignType == "user" && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                       ||
                                       (fus.StrAssignType == "group" && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                       ||
                                       (fus.StrAssignType == "role" && fi.IntCurrentStepId == fus.IntFlowStepsListRowId)
                                   )
                                   && fi.IsActive == true
                                   && v.IsVendor == true && v.IsSupplier==false
                                    && fi.IsCancel == false
                                      && fi.IsComplete == false
                                   orderby fi.DteUpdatedDate descending
                                   select new VendorGetUserFlowInstancesDto
                                      {
                                       InstanceId = fi.IntFlowInstanceId,
                                       FlowHeaderId = fi.IntFlowHeaderId,
                                       CurrentStepId = fi.IntCurrentStepId,
                                       VendorCode = fi.StrVendorCode,
                                       BusinessName = v.StrBusinessName,
                                       BusinessUnit = bu.StrCompanyName,
                                       BusinessType= bt.BusinessTypeName,
                                       ProcurementFor= pt.ProcurementTypeName,
                                       Address=v.StrAddress,
                                       PhoneNumber=v.StrPhoneNumber,
                                       BankDetail=v.StrBankDetail,
                                       TaxInfo=v.StrTaxInfo,
                                       ContractOrAgreementNo=v.StrContractOrAgreementNo,
                                       TradeLicence=v.StrTradeLicence,
                                       Status = fi.StrStatus,
                                       StatusLevel = _Context.TblFlowStepsListRow.Where(n => n.IntFlowStepsListRowId == fi.IntCurrentStepId && n.IsActive == true).Select(n => n.IntFlowStatusLevel).FirstOrDefault(),
                                       IsFinalLevel = fus.IsFinalLevel,
                                       IsApprove = fus.IsApprove,
                                       IsReject = fus.IsReject,
                                       IsCancel = fus.IsCancel
                                   }).ToList();

                
                return currentApprove.GroupBy(x => x.InstanceId).Select(g => g.First()).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllUnitVendorOrSupplierInfoAsync(bool isVendor, int? businessUnitId = null)
        {
            try
            {
                var result = new List<VendorGetUserFlowInstancesDto>();

                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                    
                    string storedProcedureName = "pro.GetApprovedAllUnitVendorAndSupplierInfo";

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        
                        command.Parameters.Add(new SqlParameter("@IsVendor", SqlDbType.Bit) { Value = isVendor });
                        

                        
                        await connection.OpenAsync();

                        
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new VendorGetUserFlowInstancesDto
                                {
                                    VendorCode = reader.GetString(reader.GetOrdinal("VendorCode")),
                                    BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                                    BusinessUnit = reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    BusinessType = reader.GetString(reader.GetOrdinal("BusinessType")),
                                    ProcurementFor = reader.GetString(reader.GetOrdinal("ProcurementFor")),
                                    Address = reader.GetString(reader.GetOrdinal("Address")),
                                    PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                    BankDetail = reader.GetString(reader.GetOrdinal("BankDetail")),
                                    TaxInfo = reader.GetString(reader.GetOrdinal("TaxInfo")),
                                    ContractOrAgreementNo = reader.GetString(reader.GetOrdinal("ContractOrAgreementNo")),
                                    // If there's additional data you need to fetch (like VatInfo), ensure it's included
                                    // VatInfo = reader.GetString(reader.GetOrdinal("VatInfo"))
                                });
                            }
                        }
                    }
                }

                
                return result;
            }
            catch (Exception ex)
            {
              
                throw new Exception($"Error fetching vendor or supplier info using stored procedure  with parameters (IsVendor: {isVendor}, BusinessUnitId: {businessUnitId}): " + ex.Message, ex);
            }
        }

        public async Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllByUnitVendorOrSupplierInfoAsync(bool isVendor, int? businessUnitId = null)
        {
            try
            {
                var result = new List<VendorGetUserFlowInstancesDto>();

                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {

                    string storedProcedureName = "pro.GetApprovedAllVendorOrSupplierInfo";

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;


                        command.Parameters.Add(new SqlParameter("@IsVendor", SqlDbType.Bit) { Value = isVendor });
                        command.Parameters.Add(new SqlParameter("@BusinessUnitId", SqlDbType.Int)
                        {
                            Value = businessUnitId.HasValue ? (object)businessUnitId.Value : DBNull.Value
                        });


                        await connection.OpenAsync();


                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new VendorGetUserFlowInstancesDto
                                {
                                    VendorCode = reader.GetString(reader.GetOrdinal("VendorCode")),
                                    BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                                    BusinessUnit = reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    BusinessType = reader.GetString(reader.GetOrdinal("BusinessType")),
                                    ProcurementFor = reader.GetString(reader.GetOrdinal("ProcurementFor")),
                                    Address = reader.GetString(reader.GetOrdinal("Address")),
                                    PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                    BankDetail = reader.GetString(reader.GetOrdinal("BankDetail")),
                                    TaxInfo = reader.GetString(reader.GetOrdinal("TaxInfo")),
                                    ContractOrAgreementNo = reader.GetString(reader.GetOrdinal("ContractOrAgreementNo")),
                                    // If there's additional data you need to fetch (like VatInfo), ensure it's included
                                    // VatInfo = reader.GetString(reader.GetOrdinal("VatInfo"))
                                });
                            }
                        }
                    }
                }

               
                return result;
            }
            catch (Exception ex)
            {
                
                throw new Exception($"Error fetching vendor or supplier info using stored procedure  with parameters (IsVendor: {isVendor}, BusinessUnitId: {businessUnitId}): " + ex.Message, ex);
            }
        }


        public async Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllVendorAndSupplierInfo(bool isVendor)
        {
            try
            {
                var result = new List<VendorGetUserFlowInstancesDto>();

                using (var connection = new SqlConnection(_Context.Database.GetDbConnection().ConnectionString))
                {
                   
                    string storedProcedureName = "pro.GetApprovedAllUnitVendorAndSupplierInfo";

                    using (var command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                       
                       command.Parameters.Add(new SqlParameter("@IsVendor", SqlDbType.Bit) { Value = isVendor });
                        

                        
                        await connection.OpenAsync();

                       
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                result.Add(new VendorGetUserFlowInstancesDto
                                {
                                    VendorId = reader.GetInt32(reader.GetOrdinal("intId")),
                                    VendorCode = reader.GetString(reader.GetOrdinal("VendorCode")),
                                    BusinessName = reader.GetString(reader.GetOrdinal("BusinessName")),
                                    BusinessUnit = reader.GetString(reader.GetOrdinal("BusinessUnit")),
                                    BusinessType = reader.GetString(reader.GetOrdinal("BusinessType")),
                                    ProcurementFor = reader.GetString(reader.GetOrdinal("ProcurementFor")),
                                    Address = reader.GetString(reader.GetOrdinal("Address")),
                                    PhoneNumber = reader.GetString(reader.GetOrdinal("PhoneNumber")),
                                    BankDetail = reader.GetString(reader.GetOrdinal("BankDetail")),
                                    TaxInfo = reader.GetString(reader.GetOrdinal("TaxInfo")),
                                    ContractOrAgreementNo = reader.GetString(reader.GetOrdinal("ContractOrAgreementNo")),
                                    // If there's additional data you need to fetch (like VatInfo), ensure it's included
                                    // VatInfo = reader.GetString(reader.GetOrdinal("VatInfo"))
                                });
                            }
                        }
                    }
                }

                
                return result;
            }
            catch (Exception ex)
            {
                
                throw new Exception($"Error fetching vendor or supplier info using stored procedure  with parameters (IsVendor: , BusinessUnitId:): " + ex.Message, ex);
            }
        }


        public async Task<List<VendorGetUserFlowInstancesHistoryDto>> GetUserFlowVendorInfoHistory(long userId, string? flowCode)
        {
            try
            {
                var flowId = await _Context.TblFlowHeader.Where(n => n.StrFlowCode == flowCode && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

                var user = await _Context.TblFlowUserStepsRow
                                    .Where(u => u.IntAssignId == userId && u.StrAssignType == "user" && u.IntFlowHeaderId == flowId && u.IsActive == true)
                                    .Select(u => new
                                    {
                                        u.IntFlowHeaderId,
                                        u.IntFlowStepsListRowId,
                                        u.IsApprove,
                                        u.IsReject,
                                        u.IsCancel
                                    }).ToListAsync();

                var userGroup = await(from gh in _Context.TblUserGroupHeader
                                      join gr in _Context.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                      where gr.IntUserId == userId && gr.IsActive == true && gh.IsActive == true
                                      select new
                                      {
                                          gh.IntUserGroupHeaderId,
                                          gh.StrUserGroupName
                                      }).ToListAsync();

                var userGroupStep = (from ug in userGroup
                                     join ugs in _Context.TblFlowUserStepsRow on ug.IntUserGroupHeaderId equals ugs.IntAssignId
                                     where ugs.StrAssignType == "group" && ugs.IsActive == true && ugs.IntFlowHeaderId == flowId
                                     select new
                                     {
                                         ugs.IntFlowHeaderId,
                                         ugs.IntFlowStepsListRowId,
                                         ugs.IsApprove,
                                         ugs.IsReject,
                                         ugs.IsCancel
                                     }).ToList();

                var userRole = await(from ur in _Context.TblUserInfo
                                     join r in _Context.TblRoleHeader on ur.IntUserRoleId equals r.IntRoleHeaderId
                                     where ur.IntUserId == userId && ur.IsActive == true
                                     select new
                                     {
                                         ur.IntUserRoleId,
                                         r.StrRoleName
                                     }).ToListAsync();


                var userRoleStep = (from ur in userRole
                                    join urs in _Context.TblFlowUserStepsRow on ur.IntUserRoleId equals urs.IntAssignId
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
                }

                List<VendorGetUserFlowInstancesHistoryDto> currentApprove = new List<VendorGetUserFlowInstancesHistoryDto>();

                currentApprove = (from fus in flowUserStepsList
                                  join fh in _Context.TblVendorFlowInstanceHistory on fus.IntFlowStepsListRowId equals fh.IntFlowStepId
                                  join fi in _Context.TblVendorFlowInstance on fh.IntFlowInstanceId equals fi.IntFlowInstanceId
                                  join b in _Context.TblVendorSupplier on fi.IntVendorBufferId equals b.IntId
                                  where fi.IsActive == true && b.IsActive == true && fh.IsActive == true && fh.IntUpdatedBy == userId
                                  orderby fh.DteUpdatedDate descending
                                  group new { fi, b } by fi.IntFlowInstanceId into grouped
                                  select new VendorGetUserFlowInstancesHistoryDto
                                  {

                                      InstanceId = grouped.Key,
                                      VendorCode = grouped.First().fi.StrVendorCode,
                                      BusinessUnit = _Context.TblBusinessUnit.Where(n => n.IntBusinessUnitId == grouped.First().b.IntBusinessUnit && n.IsActive == true).Select(n => n.StrCompanyName).FirstOrDefault(),
                                      BusinessName = grouped.First().b.StrBusinessName,
                                      BusinessType = _Context.TblBusinessTypes.Where(n => n.BusinessTypeId == grouped.First().b.IntBusinessType).Select(n => n.BusinessTypeName).FirstOrDefault(),
                                      Address = grouped.First().fi.StrVendorCode,
                                      PhoneNumber = grouped.First().fi.StrVendorCode,
                                      BankDetail = grouped.First().fi.StrVendorCode,
                                      TaxInfo = grouped.First().fi.StrVendorCode,
                                      ContractOrAgreementNo = grouped.First().b.StrContractOrAgreementNo,
                                      ProcurementTypeName= _Context.TblProcurementType.Where(n => n.ProcurementTypeId == grouped.First().b.IntProcurementFor).Select(n => n.ProcurementTypeName).FirstOrDefault(),
                                      Status = grouped.First().fi.StrStatus,
                                  }).ToList();
                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<tblApprovalLogDto>> GetVendorInfoLog(long InstanceId)
        {
            
            var flowInstance = await _Context.TblVendorFlowInstance
                .Where(fi => fi.IntFlowInstanceId == InstanceId && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            
            var historyEntries = await _Context.TblVendorFlowInstanceHistory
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

        public async Task<List<tblGetAllVendorStatusDto>> GetAllVendorStatus()
        {
            try
            {
                List<tblGetAllVendorStatusDto> res = new List<tblGetAllVendorStatusDto>();

                res = await(from i in _Context.TblVendorFlowInstance
                            join b in _Context.TblVendorSupplier on i.IntVendorBufferId equals b.IntId
                            where i.IsActive == true && b.IsActive == true && i.IsComplete == false
                            orderby i.DteUpdatedDate descending
                            select new tblGetAllVendorStatusDto
                            {
                                InstanceId = i.IntFlowInstanceId,
                                VendorCode = i.StrVendorCode,
                                BusinessType = _Context.TblBusinessTypes.Where(n => n.BusinessTypeId == b.IntBusinessType).Select(n => n.BusinessTypeName).FirstOrDefault(),
                                BusinessUnit = _Context.TblBusinessUnit.Where(n => n.IntBusinessUnitId == b.IntBusinessUnit).Select(n => n.StrCompanyName).FirstOrDefault(),
                                ProcurementFor = _Context.TblProcurementType.Where(n => n.ProcurementTypeId == b.IntProcurementFor).Select(n => n.ProcurementTypeName).FirstOrDefault(),
                                Address = b.StrAddress,
                                PhoneNumber = b.StrPhoneNumber,
                                BusinessName = b.StrBusinessName,
                                BankDetails=b.StrBankDetail,
                                TaxsInfo=b.StrTaxInfo,
                                AgreeContactNo=b.StrContractOrAgreementNo,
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
    }
}
            



























