using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.EntityFrameworkCore;


namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class UserApprovalRepository : IUserApprovalRepository
    {
        private readonly ALFGRPDB _dbContext;

        public UserApprovalRepository(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Create Approval Flow Status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                // Check for duplicate FlowStatusName
                bool isNameDuplicate = await _dbContext.TblFlowStatus.AsNoTracking()
                    .AnyAsync(n => n.StrFlowStatusName.ToLower().Trim() == status.FlowStatusName.ToLower().Trim() && n.IsActive == true);

                // Check for duplicate FlowStatusCode
                bool isCodeDuplicate = await _dbContext.TblFlowStatus
                    .AnyAsync(n => n.StrFlowStatusCode == status.FlowStatusCode && n.IsActive == true);

                if (!isNameDuplicate && !isCodeDuplicate)
                {
                    string lastFlowStatusCode = await _dbContext.TblFlowStatus
                        .Where(n => n.IsActive == true).AsNoTracking()
                        .OrderByDescending(n => n.DteCreatedDate)
                        .Select(n => n.StrFlowStatusCode)
                        .FirstOrDefaultAsync();

                    int newFlowStatusCode = 1;

                    if (!string.IsNullOrEmpty(lastFlowStatusCode) && lastFlowStatusCode.StartsWith("SC") && int.TryParse(lastFlowStatusCode.Substring(2), out int parsedCode))
                    {
                        newFlowStatusCode = parsedCode + 1;
                    }

                    TblFlowStatus flowStatus = new TblFlowStatus()
                    {
                        StrFlowStatusName = status.FlowStatusName,
                        //StrFlowStatusCode = $"SC{newFlowStatusCode:D3}",
                        StrFlowStatusCode = status.FlowStatusCode,
                        IntFlowStepOrder = newFlowStatusCode,
                        IntUpdatedBy = status.UpdatedBy,
                        IntCreatedBy = (long)status.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        IsStatus = true
                    };

                    await _dbContext.TblFlowStatus.AddAsync(flowStatus);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    // Logging logic here
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Approval Flow Status Created Successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;

                    if (isNameDuplicate && isCodeDuplicate)
                    {
                        mes.message = "This Approval Flow Status Name and Code already exist.";
                    }
                    else if (isNameDuplicate)
                    {
                        mes.message = "This Approval Flow Status Name already exists.";
                    }
                    else if (isCodeDuplicate)
                    {
                        mes.message = "This Approval Flow Status Code already exists.";
                    }
                }

                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Approval Flow Status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblFlowStatus
                                          .Where(n => n.IntFlowStatusId == status.FlowStatusId && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool isNameDuplicate = await _dbContext.TblFlowStatus.AsNoTracking()
                        .AnyAsync(n => n.StrFlowStatusName.ToLower().Trim() == status.FlowStatusName.ToLower().Trim() && n.IsActive == true && n.IntFlowStatusId != status.FlowStatusId);

                    bool isCodeDuplicate = await _dbContext.TblFlowStatus.AsNoTracking()
                        .AnyAsync(n => n.StrFlowStatusCode == status.FlowStatusCode && n.IsActive == true && n.IntFlowStatusId != status.FlowStatusId);

                    if (!isNameDuplicate && !isCodeDuplicate)
                    {
                        res.StrFlowStatusName = status.FlowStatusName;
                        res.StrFlowStatusCode = status.FlowStatusCode;
                        res.IntUpdatedBy = status.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblFlowStatus.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        //TblBusinessUnitLog log = new TblBusinessUnitLog();

                        //log.IntBusinessUnitId = res.IntBusinessUnitId;
                        //log.StrCompanyName = res.StrCompanyName;
                        //log.IntUpdatedBy = res.IntUpdatedBy;
                        //log.IntCreatedBy = res.IntCreatedBy;
                        //log.DteUpdatedDate = res.DteUpdatedDate;
                        //log.DteCreatedDate = res.DteCreatedDate;
                        //log.IsActive = res.IsActive;

                        //await _dbContext.TblBusinessUnitLog.AddAsync(log);
                        //await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Approval Flow Status updated successfully.";
                    }
                    else
                    {
                        if (isNameDuplicate && isCodeDuplicate)
                        {
                            mes.success = false;
                            mes.statuscode = 409;
                            mes.message = "This Approval Flow Status Name and Code already exist.";
                        }
                        else if (isNameDuplicate)
                        {
                            mes.success = false;
                            mes.statuscode = 409;
                            mes.message = "This Approval Flow Status Name already exists.";
                        }
                        else if (isCodeDuplicate)
                        {
                            mes.success = false;
                            mes.statuscode = 409;
                            mes.message = "This Approval Flow Status Code already exists.";
                        }
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Approval Flow Status does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Approval Flow Status
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteApprovalFlowStatus(tblApprovalFlowStatusDto status)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblFlowStatus.Where(n => n.IntFlowStatusId == status.FlowStatusId && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    var isPresent = await _dbContext.TblFlowStepsListRow.AnyAsync(n => n.IntFlowStatusId == status.FlowStatusId && n.IsActive == true);
                    if (isPresent)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Approval Flow Status is in use.";
                        return mes;
                    }
                    res.IsActive = false;
                    res.IntUpdatedBy = status.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblFlowStatus.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    //TblBusinessUnitLog log = new TblBusinessUnitLog();

                    //log.IntBusinessUnitId = res.IntBusinessUnitId;
                    //log.StrCompanyName = res.StrCompanyName;
                    //log.IntUpdatedBy = res.IntUpdatedBy;
                    //log.IntCreatedBy = res.IntCreatedBy;
                    //log.DteUpdatedDate = res.DteUpdatedDate;
                    //log.DteCreatedDate = res.DteCreatedDate;
                    //log.IsActive = res.IsActive;

                    //await _dbContext.TblBusinessUnitLog.AddAsync(log);
                    //await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Approval Flow Status Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Approval Flow Status not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region Approval Flow Steps
        /// <summary>
        /// Get Approval Flow Status
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblApprovalFlowStatusDto>> GetApprovalFlowStatus()
        {
            try
            {


                List<tblApprovalFlowStatusDto> res = new List<tblApprovalFlowStatusDto>();

                res = await (from f in _dbContext.TblFlowStatus
                             where f.IsActive == true
                             orderby f.IntFlowStatusId descending
                             select new tblApprovalFlowStatusDto
                             {
                                 FlowStatusId = f.IntFlowStatusId,
                                 FlowStatusName = f.StrFlowStatusName,
                                 FlowStatusCode = f.StrFlowStatusCode,
                                 StatusUsages = _dbContext.TblFlowStepsListRow.Where(n => n.IntFlowStatusId == f.IntFlowStatusId && n.IsActive == true).AsNoTracking().Count(),
                             }).AsNoTracking().ToListAsync();

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Create Approval Flow List
        /// </summary>
        /// <param name="flow"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateApprovalFlowList(tblCreateApprovalFlowListDto flow)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    MessageResponseModel mes = new MessageResponseModel();

                    bool isNameDuplicate = await _dbContext.TblFlowHeader.AsNoTracking()
                        .AnyAsync(n => n.StrFlowName.ToLower().Trim() == flow.FlowName.ToLower().Trim() && n.IsActive == true);

                    bool isCodeDuplicate = await _dbContext.TblFlowHeader
                        .AnyAsync(n => n.StrFlowCode == flow.FlowCode && n.IsActive == true);

                    if (!isNameDuplicate && !isCodeDuplicate)
                    {
                        TblFlowHeader f = new TblFlowHeader
                        {
                            StrFlowName = flow.FlowName,
                            StrFlowCode = flow.FlowCode.Trim(),
                            StrFlowDescription = flow.FlowDescription,
                            IntUpdatedBy = flow.UpdatedBy,
                            IntCreatedBy = flow.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true
                        };

                        await _dbContext.TblFlowHeader.AddAsync(f);
                        await _dbContext.SaveChangesAsync();

                        foreach (var item in flow.Status)
                        {
                            TblFlowStepsListRow s = new TblFlowStepsListRow
                            {
                                IntFlowHeaderId = f.IntFlowHeaderId,
                                IntFlowStatusId = item.FlowStatusId,
                                IntFlowStatusLevel = item.FlowStatusLevel,
                                IsFinalLevel = item.IsFinalLevel,
                                IntUpdatedBy = flow.UpdatedBy,
                                IntCreatedBy = flow.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsStatus = true,
                                IsActive = true
                            };

                            await _dbContext.TblFlowStepsListRow.AddAsync(s);
                            await _dbContext.SaveChangesAsync();

                            TblFlowUserStepsRow u = new TblFlowUserStepsRow
                            {
                                IntAssignId = item.AssignedMemberId,
                                StrAssignType = item.AssignedType,
                                IntFlowHeaderId = f.IntFlowHeaderId,
                                IntFlowStepsListRowId = s.IntFlowStepsListRowId,
                                IsFinalLevel = item.IsFinalLevel,
                                IsUpdate = item.IsUpdate,
                                IsApprove = true,
                                IsReject = item.IsReject,
                                IsCancel = item.IsCancel,
                                IntUpdatedBy = flow.UpdatedBy,
                                IntCreatedBy = flow.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsStatus = true,
                                IsActive = true
                            };

                            await _dbContext.TblFlowUserStepsRow.AddAsync(u);
                            await _dbContext.SaveChangesAsync();
                        }

                        await transaction.CommitAsync();

                        mes.success = true;
                        mes.statuscode = 201;
                        mes.message = "Approval Flow Created Successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;

                        if (isNameDuplicate && isCodeDuplicate)
                        {
                            mes.message = "This Approval Flow Name and Code already exist.";
                        }
                        else if (isNameDuplicate)
                        {
                            mes.message = "This Approval Flow Name already exists.";
                        }
                        else if (isCodeDuplicate)
                        {
                            mes.message = "This Approval Flow Code already exists.";
                        }
                    }

                    return mes;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
        }
        
        /// <summary>
        /// Get Approval Flow List By Id
        /// </summary>
        /// <param name="flowId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task<tblGetApprovalFlowListByIdDto> GetApprovalFlowListById(long flowId)
        {
            try
            {
                if (flowId == 0)
                {
                    throw new ArgumentException("Flow Id is required.", nameof(flowId));
                }

                var query = await (from fh in _dbContext.TblFlowHeader
                                   join fs in _dbContext.TblFlowStepsListRow on fh.IntFlowHeaderId equals fs.IntFlowHeaderId
                                   join fsl in _dbContext.TblFlowStatus on fs.IntFlowStatusId equals fsl.IntFlowStatusId
                                   join u in _dbContext.TblFlowUserStepsRow on fs.IntFlowStepsListRowId equals u.IntFlowStepsListRowId
                                   where fh.IntFlowHeaderId == flowId && fh.IsActive == true && fh.IsStatus == true && fs.IsActive == true && fs.IsStatus == true && fsl.IsActive == true
                                   select new
                                   {
                                       fh.IntFlowHeaderId,
                                       fh.StrFlowName,
                                       fh.StrFlowCode,
                                       fh.StrFlowDescription,
                                       fh.IntUpdatedBy,
                                       fs.IntFlowStepsListRowId,
                                       fs.IntFlowStatusId,
                                       fsl.StrFlowStatusName,
                                       fs.IntFlowStatusLevel,
                                       fs.IsFinalLevel,
                                       u.IntFlowUserStepsRowId,
                                       u.StrAssignType,
                                       u.IntAssignId,
                                       u.IsUpdate,
                                       u.IsApprove,
                                       u.IsReject,
                                       u.IsCancel
                                   }).ToListAsync();

                var flowDto = query.GroupBy(x => new
                {
                    x.IntFlowHeaderId,
                    x.StrFlowName,
                    x.StrFlowCode,
                    x.StrFlowDescription,
                    x.IntUpdatedBy
                })
                .Select(g => new tblGetApprovalFlowListByIdDto
                {
                    FlowId = g.Key.IntFlowHeaderId,
                    FlowName = g.Key.StrFlowName,
                    FlowCode = g.Key.StrFlowCode,
                    FlowDescription = g.Key.StrFlowDescription,
                    UpdatedBy = g.Key.IntUpdatedBy,
                    Status = g.Select(s => new tblUserStepsList
                    {
                        FlowStepsListRowId = s.IntFlowStepsListRowId,
                        FlowStatusId = s.IntFlowStatusId ?? 0,
                        FlowStatusName = s.StrFlowStatusName,
                        FlowStatusLevel = s.IntFlowStatusLevel ?? 0,
                        IsFinalLevel = s.IsFinalLevel ?? false,
                        FlowUserStepsRowId = s.IntFlowUserStepsRowId,
                        AssignedType = s.StrAssignType,
                        AssignedName = s.StrAssignType == "user" ? _dbContext.TblUserInfo.Where(u => u.IntUserId == s.IntAssignId && u.IsActive == true).Select(u => u.StrUserFullName).FirstOrDefault()
                                        : s.StrAssignType == "group" ? _dbContext.TblUserGroupHeader.Where(u => u.IntUserGroupHeaderId == s.IntAssignId && u.IsActive == true).Select(u => u.StrUserGroupName).FirstOrDefault()
                                            : _dbContext.TblRoleHeader.Where(r => r.IntRoleHeaderId == s.IntAssignId && r.IsActive == true).Select(r => r.StrRoleName).FirstOrDefault(),

                        AssignedMemberId = s.IntAssignId ?? 0,
                        IsUpdate = s.IsUpdate ?? false,
                        IsApprove = s.IsApprove ?? true,
                        IsReject = s.IsReject ?? true,
                        IsCancel = s.IsCancel ?? true
                    }).ToList()
                }).FirstOrDefault();

                return flowDto;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Update Approval Flow List
        /// </summary>
        /// <param name="flow"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateApprovalFlowList(tblGetApprovalFlowListByIdDto flow)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    MessageResponseModel mes = new MessageResponseModel();

                    // Check for duplicates
                    bool isNameDuplicate = await _dbContext.TblFlowHeader.AsNoTracking().AnyAsync(n => n.StrFlowName.ToLower().Trim() == flow.FlowName.ToLower().Trim() && n.IsActive == true && n.IntFlowHeaderId != flow.FlowId);

                    bool isCodeDuplicate = await _dbContext.TblFlowHeader.AsNoTracking().AnyAsync(n => n.StrFlowCode == flow.FlowCode && n.IsActive == true && n.IntFlowHeaderId != flow.FlowId);

                    if (!isNameDuplicate && !isCodeDuplicate)
                    {
                        TblFlowHeader existingFlow = await _dbContext.TblFlowHeader.FindAsync(flow.FlowId);

                        if (existingFlow != null)
                        {
                            // Update flow header
                            existingFlow.StrFlowName = flow.FlowName;
                            existingFlow.StrFlowCode = flow.FlowCode.Trim();
                            existingFlow.StrFlowDescription = flow.FlowDescription;
                            existingFlow.IntUpdatedBy = flow.UpdatedBy;
                            existingFlow.DteUpdatedDate = DateTime.Now;

                            foreach (var item in flow.Status)
                            {
                                if (item.FlowStepsListRowId == 0 && !item.IsRemove)
                                {
                                    // Add new flow step and user step
                                    var newStep = new TblFlowStepsListRow
                                    {
                                        IntFlowHeaderId = existingFlow.IntFlowHeaderId,
                                        IntFlowStatusId = item.FlowStatusId,
                                        IntFlowStatusLevel = item.FlowStatusLevel,
                                        IsFinalLevel = item.IsFinalLevel,
                                        IntUpdatedBy = flow.UpdatedBy,
                                        IntCreatedBy = flow.UpdatedBy,
                                        DteUpdatedDate = DateTime.Now,
                                        DteCreatedDate = DateTime.Now,
                                        IsStatus = true,
                                        IsActive = true
                                    };
                                    await _dbContext.TblFlowStepsListRow.AddAsync(newStep);
                                    await _dbContext.SaveChangesAsync();

                                    var newUserStep = new TblFlowUserStepsRow
                                    {
                                        IntAssignId = item.AssignedMemberId,
                                        StrAssignType = item.AssignedType,
                                        IntFlowHeaderId = existingFlow.IntFlowHeaderId,
                                        IntFlowStepsListRowId = newStep.IntFlowStepsListRowId,
                                        IsFinalLevel = item.IsFinalLevel,
                                        IsUpdate = item.IsUpdate,
                                        IsApprove = true,
                                        IsReject = item.IsReject,
                                        IsCancel = item.IsCancel,
                                        IntUpdatedBy = flow.UpdatedBy,
                                        IntCreatedBy = flow.UpdatedBy,
                                        DteUpdatedDate = DateTime.Now,
                                        DteCreatedDate = DateTime.Now,
                                        IsStatus = true,
                                        IsActive = true
                                    };
                                    await _dbContext.TblFlowUserStepsRow.AddAsync(newUserStep);
                                }
                                else if (item.FlowStepsListRowId != 0 && !item.IsRemove)
                                {
                                    // Update existing flow step and user step
                                    var existingStep = await _dbContext.TblFlowStepsListRow.FindAsync(item.FlowStepsListRowId);
                                    if (existingStep != null)
                                    {
                                        existingStep.IntFlowStatusId = item.FlowStatusId;
                                        existingStep.IntFlowStatusLevel = item.FlowStatusLevel;
                                        existingStep.IsFinalLevel = item.IsFinalLevel;
                                        existingStep.IntUpdatedBy = flow.UpdatedBy;
                                        existingStep.DteUpdatedDate = DateTime.Now;

                                        var existingUserStep = await _dbContext.TblFlowUserStepsRow.FindAsync(item.FlowUserStepsRowId);
                                        if (existingUserStep != null)
                                        {
                                            existingUserStep.IntAssignId = item.AssignedMemberId;
                                            existingUserStep.StrAssignType = item.AssignedType;
                                            existingUserStep.IsFinalLevel = item.IsFinalLevel;
                                            existingUserStep.IsUpdate = item.IsUpdate;
                                            existingUserStep.IsApprove = item.IsApprove;
                                            existingUserStep.IsReject = item.IsReject;
                                            existingUserStep.IsCancel = item.IsCancel;
                                            existingUserStep.IntUpdatedBy = flow.UpdatedBy;
                                            existingUserStep.DteUpdatedDate = DateTime.Now;
                                        }
                                    }
                                }
                                else if (item.FlowStepsListRowId != 0 && item.IsRemove)
                                {
                                    // Soft delete flow step and user step
                                    var stepToRemove = await _dbContext.TblFlowStepsListRow.FindAsync(item.FlowStepsListRowId);
                                    if (stepToRemove != null)
                                    {
                                        //stepToRemove.IsActive = false;
                                        stepToRemove.IsStatus = false;
                                        stepToRemove.IntUpdatedBy = flow.UpdatedBy;
                                        stepToRemove.DteUpdatedDate = DateTime.Now;

                                        var userStepsToRemove = await _dbContext.TblFlowUserStepsRow.FindAsync(item.FlowUserStepsRowId);
                                        if (userStepsToRemove != null)
                                        {
                                            //userStepsToRemove.IsActive = false;
                                            userStepsToRemove.IsStatus = false;
                                            userStepsToRemove.IntUpdatedBy = flow.UpdatedBy;
                                            userStepsToRemove.DteUpdatedDate = DateTime.Now;
                                        }
                                    }
                                }
                            }

                            await _dbContext.SaveChangesAsync();
                            await transaction.CommitAsync();

                            mes.success = true;
                            mes.statuscode = 200;
                            mes.message = "Approval Flow Updated Successfully.";
                        }
                        else
                        {
                            mes.success = false;
                            mes.statuscode = 404;
                            mes.message = "Approval Flow not found.";
                        }
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = isNameDuplicate && isCodeDuplicate ? "This Approval Flow Name and Code already exist."
                                    : isNameDuplicate ? "This Approval Flow Name already exists."
                                    : "This Approval Flow Code already exists.";
                    }

                    return mes;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception("An error occurred while updating the approval flow: " + ex.Message);
                }
            }
        }
        
        /// <summary>
        /// Get Approval Flow Steps
        /// </summary>
        /// <param name="flowId"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task<tblCreateApprovalFlowStepsDto> GetApprovalFlowSteps(long flowId)
        {
            try
            {
                if (flowId == 0)
                {
                    throw new ArgumentException("Flow Id is required.", nameof(flowId));
                }

                var query = from fh in _dbContext.TblFlowHeader
                            join fs in _dbContext.TblFlowStepsListRow on fh.IntFlowHeaderId equals fs.IntFlowHeaderId
                            join fsl in _dbContext.TblFlowStatus on fs.IntFlowStatusId equals fsl.IntFlowStatusId
                            where fh.IntFlowHeaderId == flowId && fh.IsActive == true && fs.IsActive == true && fs.IsStatus == true && fsl.IsActive == true
                            select new { fs, fsl };

                var result = await query.ToListAsync();

                if (!result.Any())
                {
                    return null;
                }

                var orderedResult = result.OrderBy(x => x.fs.IntFlowStatusLevel).ToList();
                var minLevel = orderedResult.First().fs.IntFlowStatusLevel;
                //var maxLevel = orderedResult.Max(x => x.fs.IntFlowStatusLevel);


                var finalStatus = orderedResult
                    .Where(x => x.fs.IsFinalLevel == true && x.fs.IntFlowHeaderId == flowId && x.fs.IsActive == true)
                    .FirstOrDefault();

                tblCreateApprovalFlowStepsDto res = new tblCreateApprovalFlowStepsDto
                {
                    ApprovalFlowId = flowId,
                    TotalSteps = result.Count - 1,
                   /* StartStatusId = orderedResult.First().fs.IntFlowStepsListRowId,
                    StartStatusLevel = minLevel,
                    StartStatusName = $"{orderedResult.First().fsl.StrFlowStatusName} [{orderedResult.First().fsl.StrFlowStatusCode}]",*/
                    FinalStatusId = finalStatus?.fs.IntFlowStepsListRowId ?? orderedResult.Last().fs.IntFlowStepsListRowId,
                   /* FinalStatusLevel = finalStatus?.fs.IntFlowStatusLevel ?? maxLevel,
                    FinalStatusName = finalStatus != null
                        ? $"{finalStatus.fsl.StrFlowStatusName} [{finalStatus.fsl.StrFlowStatusCode}]"
                        : $"{orderedResult.Last().fsl.StrFlowStatusName} [{orderedResult.Last().fsl.StrFlowStatusCode}]",
                    IsFinalLevel = finalStatus?.fs.IsFinalLevel ?? true,*/
                    Status = orderedResult
                    .Where(x => x.fs.IntFlowStepsListRowId != (finalStatus?.fs.IntFlowStepsListRowId ?? orderedResult.Last().fs.IntFlowStepsListRowId))
                    .Select(x => new tblStepsStatusList
                    {
                        Id = x.fs.IntFlowStepsListRowId,
                        Name = (x.fs.IntFlowStatusLevel == minLevel && (finalStatus?.fs.IsFinalLevel ?? false))
                                ? $"{x.fsl.StrFlowStatusName} [{x.fsl.StrFlowStatusCode}] [Start]" : $"{x.fsl.StrFlowStatusName} [{x.fsl.StrFlowStatusCode}]",
                        StatusLevel = x.fs.IntFlowStatusLevel,
                    }).ToList()
                };

                res.Status.Add(new tblStepsStatusList
                {
                    Id = finalStatus.fs.IntFlowStepsListRowId,
                    Name = $"{finalStatus.fsl.StrFlowStatusName} [{finalStatus.fsl.StrFlowStatusCode}] [Final]",
                    StatusLevel = finalStatus.fs.IntFlowStatusLevel
                });

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Get Approval Flow Steps List
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetApprovalFlowListDto>> GetApprovalFlowList()
        {
            try
            {
                List<tblGetApprovalFlowListDto> res = new List<tblGetApprovalFlowListDto>();

                res = await (from fh in _dbContext.TblFlowHeader
                             where fh.IsActive == true
                             orderby fh.IntFlowHeaderId descending
                             select new tblGetApprovalFlowListDto
                             {
                                 FlowId = fh.IntFlowHeaderId,
                                 FlowName = fh.StrFlowName,
                                 FlowCode = fh.StrFlowCode,
                                 FlowDescription = fh.StrFlowDescription,
                                 TotalStatus = _dbContext.TblFlowStepsListRow.Where(n => n.IntFlowHeaderId == fh.IntFlowHeaderId && n.IsActive == true && n.IsStatus == true).Count()
                             }).AsNoTracking().ToListAsync();

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        #endregion

        #region Approval Flow Steps Relation
        /// <summary>
        /// Relation between Approval Flow Steps and Status
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto row)
        {
            var mes = new MessageResponseModel();

            try
            {
                if (row == null) throw new ArgumentNullException(nameof(row));
                if (row.FlowId == 0) throw new ArgumentException("Flow Id is required.", nameof(row.FlowId));
                if (row.Steps == null || !row.Steps.Any()) throw new ArgumentException("Status are required.", nameof(row.Steps));

                var flow = await _dbContext.TblFlowHeader.Where(n => n.IntFlowHeaderId == row.FlowId && n.IsActive == true).FirstOrDefaultAsync();

                if (flow == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow not found or is inactive.";
                    return mes;
                }

                var stepsExist = await _dbContext.TblFlowStepsRowRelation.AnyAsync(n => n.IntFlowHeaderId == row.FlowId && n.IsActive == true);

                if (stepsExist)
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Flow Status already exist for the specified Flow Id.";
                    return mes;
                }

                using var transaction = await _dbContext.Database.BeginTransactionAsync();

                try
                {
                    foreach (var item in row.Steps)
                    {
                        var tblFlowStepsRowRelation = new TblFlowStepsRowRelation
                        {
                            IntFlowHeaderId = row.FlowId,
                            IntCurrentFlowStepsListRowId = item.CurrentLevelId,
                            IntCurrentFlowStatuLevel = item.CurrentLevel,
                            IntNextFlowStepsListRowId = item.NextLevelId,
                            IntNextFlowStatuLevel = item.NextLevel,
                            IsFinalLevel = item.IsFinalLevel,
                            IntUpdatedBy = row.UpdatedBy,
                            IntCreatedBy = row.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true
                        };

                        _dbContext.TblFlowStepsRowRelation.Add(tblFlowStepsRowRelation);
                    }

                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Flow Status relation created successfully.";
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Update Approval Flow Steps Relation
        /// </summary>
        /// <param name="updateRow"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UpdateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto updateRow)
        {
            var mes = new MessageResponseModel();
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                var now = DateTime.Now;

                var flowStepsUpdated = await _dbContext.TblFlowStepsListRow
                    .Where(s => s.IntFlowHeaderId == updateRow.FlowId && s.IsStatus==false)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.IsActive, false)
                        .SetProperty(x => x.IsStatus, false)
                        .SetProperty(x => x.IntUpdatedBy, updateRow.UpdatedBy)
                        .SetProperty(x => x.DteUpdatedDate, now));

                var flowStepsUserUpdated = await _dbContext.TblFlowUserStepsRow
                    .Where(s => s.IntFlowHeaderId == updateRow.FlowId && s.IsStatus == false)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.IsActive, false)
                        .SetProperty(x => x.IsStatus, false)
                        .SetProperty(x => x.IntUpdatedBy, updateRow.UpdatedBy)
                        .SetProperty(x => x.DteUpdatedDate, now));

                // Update TblFlowStepsRowRelation
                var flowStepsRelationUpdated = await _dbContext.TblFlowStepsRowRelation
                    .Where(sr => sr.IntFlowHeaderId == updateRow.FlowId && sr.IsActive==true)
                    .ExecuteUpdateAsync(sr => sr
                        .SetProperty(x => x.IsActive, false)
                        .SetProperty(x => x.IsStatus, false)
                        .SetProperty(x => x.IntUpdatedBy, updateRow.UpdatedBy)
                        .SetProperty(x => x.DteUpdatedDate, now));

                // Add new TblFlowStepsRowRelation entries
                var newRelations = updateRow.Steps.Select(item => new TblFlowStepsRowRelation
                {
                    IntFlowHeaderId = updateRow.FlowId,
                    IntCurrentFlowStepsListRowId = item.CurrentLevelId,
                    IntCurrentFlowStatuLevel = item.CurrentLevel,
                    IntNextFlowStepsListRowId = item.NextLevelId,
                    IntNextFlowStatuLevel = item.NextLevel,
                    IsFinalLevel = item.IsFinalLevel,
                    IntUpdatedBy = updateRow.UpdatedBy,
                    IntCreatedBy = updateRow.UpdatedBy,
                    DteUpdatedDate = now,
                    DteCreatedDate = now,
                    IsActive = true,
                    IsStatus = true
                });

                await _dbContext.TblFlowStepsRowRelation.AddRangeAsync(newRelations);
                var newRelationsAdded = await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                mes.success = true;
                mes.message = "Approval flow steps relation updated successfully.";
                mes.statuscode = 200;
                mes.data = new
                {
                    FlowStepsUpdated = flowStepsUpdated,
                    FlowStepsRelationUpdated = flowStepsRelationUpdated,
                    NewRelationsAdded = newRelationsAdded
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                mes.message = "Failed to update approval flow steps relation.";
                mes.statuscode = 500;
                mes.data = ex.Message;
            }
            return mes;
        }

        /// <summary>
        /// Get Approval Flow Steps Relation
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetApprovalFlowRelationDto>> GetApprovalFlowRelationList()
        {
            try
            {
                List<tblGetApprovalFlowRelationDto> res = new List<tblGetApprovalFlowRelationDto>();

                res = await (from h in _dbContext.TblFlowHeader
                             join r in _dbContext.TblFlowStepsRowRelation on h.IntFlowHeaderId equals r.IntFlowHeaderId
                             where h.IsActive == true && r.IsActive == true
                             group r by new { h.IntFlowHeaderId, h.StrFlowName, h.StrFlowCode } into grouped
                             orderby grouped.Key.IntFlowHeaderId descending
                             select new tblGetApprovalFlowRelationDto
                             {
                                 FlowId = grouped.Key.IntFlowHeaderId,
                                 FlowName = grouped.Key.StrFlowName,
                                 FlowCode = grouped.Key.StrFlowCode,
                                 TotalStatus = _dbContext.TblFlowStepsListRow.Where(sr=>sr.IntFlowHeaderId == grouped.Key.IntFlowHeaderId 
                                                && sr.IsActive==true && sr.IsStatus==true).Count(),
                                 TotalSteps = grouped.Count()
                             }).AsNoTracking().ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        /// <summary>
        /// Get Approval Flow Steps Relation By Id
        /// </summary>
        /// <param name="flowId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetFlowStepsRowRelationDto>> GetApprovalFlowRelationById(long flowId)
        {
            try
            {
                List<tblGetFlowStepsRowRelationDto> res = new List<tblGetFlowStepsRowRelationDto>();

                res = await (from fh in _dbContext.TblFlowHeader
                             join fsr in _dbContext.TblFlowStepsListRow on fh.IntFlowHeaderId equals fsr.IntFlowHeaderId
                             join fr in _dbContext.TblFlowStepsRowRelation on fsr.IntFlowStepsListRowId equals fr.IntCurrentFlowStepsListRowId
                             join fs in _dbContext.TblFlowStatus on fsr.IntFlowStatusId equals fs.IntFlowStatusId
                             join nextFsr in _dbContext.TblFlowStepsListRow on fr.IntNextFlowStepsListRowId equals nextFsr.IntFlowStepsListRowId
                             join nextFs in _dbContext.TblFlowStatus on nextFsr.IntFlowStatusId equals nextFs.IntFlowStatusId

                             where fh.IsActive == true && fsr.IsActive == true && fs.IsActive == true
                             && nextFsr.IsActive == true && fr.IsActive == true && fh.IntFlowHeaderId == flowId

                             orderby fh.IntFlowHeaderId descending, fsr.IntFlowStatusLevel ascending, fr.IntFlowStepsRowRelationId descending
                             select new tblGetFlowStepsRowRelationDto
                             {
                                 StepsRelationId = fr.IntFlowStepsRowRelationId,
                                 FlowId = fh.IntFlowHeaderId,
                                 FlowName = fh.StrFlowName,
                                 FlowCode = fh.StrFlowCode,
                                 CurrentLevelId = fsr.IntFlowStepsListRowId,
                                 CurrentLevel = fsr.IntFlowStatusLevel,
                                 CurrentLevelName = fs.StrFlowStatusName,
                                 NextLevelId = nextFsr.IntFlowStepsListRowId,
                                 NextLevel = nextFsr.IntFlowStatusLevel,
                                 NextLevelName = nextFs.StrFlowStatusName,
                                 IsFinalLevel = nextFsr.IsFinalLevel ?? false
                             }).AsNoTracking().ToListAsync();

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
