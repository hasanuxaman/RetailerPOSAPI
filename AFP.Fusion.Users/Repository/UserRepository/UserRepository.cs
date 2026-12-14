using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AuthDto;
using AFP.DTOS.DTOs.UserDtos.UserAttributDto;
using AFP.DTOS.DTOs.UserDtos.UserInfoDto;
using AFP.Fusion.User.Interface.IUserRepository;
using AFP.Repository.IRepository.IEmailRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Text.Json;


namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class UserRepository : IUserRepository
    {
        private readonly ALFGRPDB _dbContext;
        private readonly IEmailService _emailService;
        private static IAuthRepository _auth;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly IConfiguration _configuration;
        private readonly ILogger<UserRepository> _logger;
        private readonly IUserLogService _userLogService;
        public UserRepository(ALFGRPDB dbContext, IEmailService emailService, IAuthRepository authRepository, IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ILogger<UserRepository> logger, IUserLogService userLogService)
        {
            _dbContext = dbContext;
            _emailService = emailService;
            _auth = authRepository;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
            _logger = logger;
            _userLogService = userLogService;

        }

        /// <summary>
        /// Create New User
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateUser(tblCreateUserDto user)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool isUserNameDuplicate = await _dbContext.TblUserInfo
                    .AnyAsync(u => u.StrUserName.ToLower().Trim() == user.UserName.ToLower().Trim() && u.IsActive == true);

                bool isEmployeeIdDuplicate = await _dbContext.TblUserInfo
                    .AnyAsync(u => u.StrEmployeeId.ToLower().Trim() == user.EmployeeId.ToLower().Trim() && u.IsActive == true);

                var role = await (from rh in _dbContext.TblRoleHeader
                                  join rr in _dbContext.TblRoleRow on rh.IntRoleHeaderId equals rr.IntRoleHeaderId
                                  where (rh.IntRoleHeaderId == user.UserRoleId && rh.IsActive == true && rr.IntRoleHeaderId == user.UserRoleId && rr.IsActive == true)
                                  select new
                                  {
                                      rr.IntRoleHeaderId,
                                      rr.IntNavigationItemId,
                                      rr.IsCreate,
                                      rr.IsRead,
                                      rr.IsUpdate,
                                      rr.IsDelete,
                                      rr.IsStatus,
                                      rr.IntUpdatedBy,
                                      rr.IntCreatedBy,
                                      rr.DteUpdatedDate,
                                      rr.DteCreatedDate,
                                      rr.IsActive
                                  }).ToListAsync();

                if (isUserNameDuplicate || isEmployeeIdDuplicate)
                {
                    if (isUserNameDuplicate && isEmployeeIdDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "Both the username and Employee ID already exist.";
                    }
                    else if (isUserNameDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This username already exists.";
                    }
                    else if (isEmployeeIdDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Employee ID already exists.";
                    }
                    return mes;
                }
                else
                {
                    string generatedUserPassword = GenerateRandomPassword();
                    string userPassword = await _auth.ComputeSha256Hash(generatedUserPassword);

                    TblUserInfo u = new TblUserInfo();

                    u.StrUserName = user.UserName.Trim();
                    u.StrUserFullName = user.UserFullName;
                    u.StrUserEmail = user.UserEmail.Trim();
                    u.StrUserPassword = userPassword;
                    u.StrPhotoPath = user.PhotoPath;
                    u.StrEmployeeId = user.EmployeeId.Trim();
                    u.StrUserMobileNo = user.UserMobileNo;
                    u.IntNatureOfEmploymentId = user.NatureOfEmploymentId;
                    u.IntUserPositionId = user.UserPositionId;
                    u.IntBusinessUnitId = user.BusinessUnitId;
                    u.IntUserDivisionId = user.UserDivisionId;
                    u.IntUserRoleId = user.UserRoleId;
                    u.IntDesignationId = user.DesignationId;
                    u.IntDepartmentId = user.DepartmentId;
                    u.IntSectionId = user.SectionId;
                    u.IntSubSectionId = user.SubSectionId;
                    u.IntReportingToId = user.ReportingToId;
                    u.StrGender = user.Gender;
                    u.StrPresentAddress = user.PresentAddress;
                    u.DteDob = user.Dob;
                    u.DteDateOfJoining = user.DateOfJoining;
                    u.IsStatus = true;
                    u.IntUpdatedBy = user.UpdatedBy;
                    u.IntCreatedBy = user.UpdatedBy;
                    u.DteUpdatedDate = DateTime.Now;
                    u.DteCreatedDate = DateTime.Now;
                    u.IsActive = true;

                    await _dbContext.TblUserInfo.AddAsync(u);
                    await _dbContext.SaveChangesAsync();

                    if (role == null)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This user role does not exist.";
                        return mes;
                    }
                    else
                    {
                        List<TblUserMenuPermission> rolePermission = new List<TblUserMenuPermission>();

                        foreach (var item in role)
                        {
                            TblUserMenuPermission roleMapping = new TblUserMenuPermission
                            {
                                IntUserId = u.IntUserId,
                                IntNavigationItemId = item.IntNavigationItemId,
                                IsCreate = item.IsCreate,
                                IsRead = item.IsRead,
                                IsUpdate = item.IsUpdate,
                                IsDelete = item.IsDelete,
                                IntUpdatedBy = user.UpdatedBy,
                                IntCreatedBy = (long)user.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsStatus = item.IsStatus,
                                IsActive = true
                            };

                            rolePermission.Add(roleMapping);
                        }

                        await _dbContext.TblUserMenuPermission.AddRangeAsync(rolePermission);
                        await _dbContext.SaveChangesAsync();
                    }

                    #region Log
                    TblUserInfoLog log = new TblUserInfoLog
                    {
                        IntUserId = u.IntUserId,
                        StrUserName = user.UserName.Trim(),
                        StrUserFullName = user.UserFullName,
                        StrUserEmail = user.UserEmail.Trim(),
                        StrUserPassword = userPassword,
                        StrPhotoPath = user.PhotoPath,
                        StrEmployeeId = user.EmployeeId,
                        StrUserMobileNo = user.UserMobileNo,
                        IntNatureOfEmploymentId = user.NatureOfEmploymentId,
                        IntUserPositionId = user.UserPositionId,
                        IntBusinessUnitId = user.BusinessUnitId,
                        IntUserDivisionId = user.UserDivisionId,
                        IntUserRoleId = user.UserRoleId,
                        IntDesignationId = user.DesignationId,
                        IntDepartmentId = user.DepartmentId,
                        IntSectionId = user.SectionId,
                        IntSubSectionId = user.SubSectionId,
                        IntReportingToId = user.ReportingToId,
                        StrGender = user.Gender,
                        StrPresentAddress = user.PresentAddress,
                        DteDob = user.Dob,
                        DteDateOfJoining = user.DateOfJoining,
                        IsStatus = true,
                        IntUpdatedBy = user.UpdatedBy,
                        IntCreatedBy = user.CreatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    await _dbContext.TblUserInfoLog.AddAsync(log);

                    if (user.SystemRoleId != null)
                    {
                        foreach (var item in user.SystemRoleId)
                        {
                            TblSystemUserRolePermission systemUserRolePermission = new TblSystemUserRolePermission
                            {
                                IntUserId = u.IntUserId,
                                IntSysRoleId = item,
                                IntUpdatedBy = user.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                IntCreatedBy = user.CreatedBy,
                                DteCreatedDate = DateTime.Now,
                                IsActive = true
                            };
                            await _dbContext.TblSystemUserRolePermission.AddAsync(systemUserRolePermission);
                        }
                    }
                    
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    string messageBody = $"{user.UserName}, your Al Fatah ERP account has been created. </br>" +
                                         $"Please log in using your username: {user.UserName}.</br>" +
                                         $"Your temporary password is: <span>{generatedUserPassword}</span></br></br> " +
                                         $"You can access the ERP system here: <a href='{user.BaseUrl}'>{user.BaseUrl}</a>";

                    _emailService.SendEmailAsync(u.StrUserEmail, $"{user.UserName} Check Al Fatah ERP Password", messageBody);

                    LogModel Userlog = new LogModel
                    {
                        Message = $"You have performed \"New user {u.StrUserFullName} added successfully\"",
                        JsonPayload = JsonSerializer.Serialize(u),
                        ActionType = "User Account Created",
                        UpdatedBy = user.UpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "New User created successfully.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get All User Info
        /// </summary>
        /// <param name="SBUId"></param>
        /// <returns></returns>
        public async Task<List<tblUserInfoDto>> GetAllUserInfo(long? SBUId, List<long>? natureOfEmploymentId)//, string? viewOrder, long pageSize, long pageNumber)
        {
            try
            {

                List<tblUserInfoDto> query = new List<tblUserInfoDto>();
                query = await(from u in _dbContext.TblUserInfo
                            join b in _dbContext.TblBusinessUnit on u.IntBusinessUnitId equals b.IntBusinessUnitId into bjoin
                            from b in bjoin.DefaultIfEmpty()
                            join ne in _dbContext.TblNatureOfEmployment on u.IntNatureOfEmploymentId equals ne.IntNatureOfEmploymentId into nejoin
                            from ne in nejoin.DefaultIfEmpty()
                            join d in _dbContext.TblDepartment on u.IntDepartmentId equals d.IntDepartmentId into djoin
                            from d in djoin.DefaultIfEmpty()
                            join de in _dbContext.TblDesignation on u.IntDesignationId equals de.IntDesignationId into dejoin
                            from de in dejoin.DefaultIfEmpty()
                            join r in _dbContext.TblRoleHeader on u.IntUserRoleId equals r.IntRoleHeaderId into rjoin
                            from r in rjoin.DefaultIfEmpty()
                            join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into sjoin
                            from s in sjoin.DefaultIfEmpty()
                            join subs in _dbContext.TblSubSection on u.IntSubSectionId equals subs.IntSubSectionId into subsjoin
                            from subs in subsjoin.DefaultIfEmpty()
                            join report in _dbContext.TblUserInfo on u.IntReportingToId equals report.IntUserId into reportjoin
                            from report in reportjoin.DefaultIfEmpty()
                            join div in _dbContext.TblDivision on u.IntUserDivisionId equals div.IntDivisionId into divjoin
                            from div in divjoin.DefaultIfEmpty()
                            join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into pjoin
                            from p in pjoin.DefaultIfEmpty()

                              where (SBUId == 0 || SBUId == null || u.IntBusinessUnitId == SBUId)
                            && (natureOfEmploymentId == null || !natureOfEmploymentId.Any() || natureOfEmploymentId.Contains((long)u.IntNatureOfEmploymentId))
                            && u.IsActive == true
                            orderby u.IntUserId descending
                            select new tblUserInfoDto
                            {
                                UserId = u.IntUserId,
                                UserName = u.StrUserName,
                                UserFullName = u.StrUserFullName,
                                UserEmail = u.StrUserEmail,
                                PhotoPath = u.StrPhotoPath,
                                EmployeeId = u.StrEmployeeId,
                                UserMobileNo = u.StrUserMobileNo,
                                NatureOfEmploymentId = u.IntNatureOfEmploymentId,
                                NatureOfEmploymentName = ne.StrNatureOfEmploymentName,
                                UserPositionId = u.IntUserPositionId,
                                UserPositionName = p.StrPositionName,
                                BusinessUnitId = u.IntBusinessUnitId,
                                BusinessUnitName = b.StrCompanyName,
                                UserDivisionId = u.IntUserDivisionId,
                                UserDivisionName = div.StrDivisionName,
                                UserRoleId = u.IntUserRoleId,
                                DesignationId = u.IntDesignationId,
                                Designation = de.StrDesignationName,
                                DepartmentId = u.IntDepartmentId,
                                DepartmentName = d.StrDepartmentName,
                                SectionId = u.IntSectionId,
                                SectionName = s.StrSectionName,
                                SubSectionId = u.IntSubSectionId,
                                SubSectionName =subs.StrSubSectionName,
                                ReportingToId = u.IntReportingToId,
                                ReportingToName = report.StrUserFullName,
                                Gender = u.StrGender,
                                PresentAddress = u.StrPresentAddress,
                                Dob = u.DteDob,
                                DateOfJoining = u.DteDateOfJoining,
                                UserRole = r.StrRoleName,
                                IsStatus = u.IsStatus,
                                SystemRoleId = _dbContext.TblSystemUserRolePermission.Where(d => d.IntUserId == u.IntUserId && d.IsActive == true).Select(d => d.IntSysRoleId).ToHashSet(),
                                SystemRoleName = _dbContext.TblSystemUserRolePermission.Where(su => su.IntUserId == u.IntUserId && su.IsActive == true)
                                                .Join(_dbContext.TblSystemRoleName,
                                                        su => su.IntSysRoleId,
                                                        sr => sr.IntSysRoleId,
                                                        (su, sr) => sr.StrSystemRoleName)
                                                .ToList()
                            }).AsNoTracking().ToListAsync();


                return query;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update User Info
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UpdateUser(tblUserInfoDto user)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();
                var userExists = await _dbContext.TblUserInfo.Where(u => u.IntUserId == user.UserId && u.IsActive == true).FirstOrDefaultAsync();

                if (userExists.IntUserRoleId != user.UserRoleId)
                {
                    var userRole = await (from rh in _dbContext.TblRoleHeader
                                          join rr in _dbContext.TblRoleRow on rh.IntRoleHeaderId equals rr.IntRoleHeaderId
                                          where (rh.IntRoleHeaderId == user.UserRoleId && rh.IsActive == true && rr.IntRoleHeaderId == user.UserRoleId && rr.IsActive == true)
                                          select new
                                          {
                                              rr.IntRoleHeaderId,
                                              rr.IntNavigationItemId,
                                              rr.IsCreate,
                                              rr.IsRead,
                                              rr.IsUpdate,
                                              rr.IsDelete,
                                              rr.IsStatus,
                                              rr.IntUpdatedBy,
                                              rr.IntCreatedBy,
                                              rr.DteUpdatedDate,
                                              rr.DteCreatedDate,
                                              rr.IsActive
                                          }).ToListAsync();
                    var oldpermission = await _dbContext.TblUserMenuPermission.Where(u => u.IntUserId == user.UserId && u.IsActive == true).ToListAsync();

                    foreach (var item in oldpermission)
                    {
                        item.IsActive = false;
                        item.IntUpdatedBy = user.UpdatedBy;
                        item.DteUpdatedDate = DateTime.Now;
                        _dbContext.TblUserMenuPermission.Update(item);
                        await _dbContext.SaveChangesAsync();
                    }

                    if (userRole == null)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This user role does not exist.";
                        return mes;
                    }
                    else
                    {
                        List<TblUserMenuPermission> rolePermission = new List<TblUserMenuPermission>();
                        foreach (var item in userRole)
                        {
                            TblUserMenuPermission roleMapping = new TblUserMenuPermission();
                            roleMapping.IntUserId = user.UserId;
                            roleMapping.IntNavigationItemId = item.IntNavigationItemId;
                            roleMapping.IsCreate = item.IsCreate;
                            roleMapping.IsRead = item.IsRead;
                            roleMapping.IsUpdate = item.IsUpdate;
                            roleMapping.IsDelete = item.IsDelete;

                            roleMapping.IntUpdatedBy = user.UpdatedBy;
                            roleMapping.IntCreatedBy = (long)user.UpdatedBy;
                            roleMapping.DteUpdatedDate = DateTime.Now;
                            roleMapping.DteCreatedDate = DateTime.Now;
                            roleMapping.IsStatus = item.IsStatus;
                            roleMapping.IsActive = true;

                            rolePermission.Add(roleMapping);
                        }

                        await _dbContext.TblUserMenuPermission.AddRangeAsync(rolePermission);
                        await _dbContext.SaveChangesAsync();
                    }
                }


                bool isUserNameDuplicate = await _dbContext.TblUserInfo
                    .AnyAsync(u => u.StrUserName.ToLower().Trim() == user.UserName.ToLower().Trim() && u.IsActive == true && u.IntUserId != user.UserId);

                bool isEmployeeIdDuplicate = await _dbContext.TblUserInfo
                    .AnyAsync(u => u.StrEmployeeId.ToLower().Trim() == user.EmployeeId.ToLower().Trim() && u.IsActive == true && u.IntUserId != user.UserId);

                if (isUserNameDuplicate || isEmployeeIdDuplicate)
                {
                    if (isUserNameDuplicate && isEmployeeIdDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "Both the username and Employee ID already exist.";
                    }
                    else if (isUserNameDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This username already exists.";
                    }
                    else if (isEmployeeIdDuplicate)
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Employee ID already exists.";
                    }
                    return mes;
                }
                else
                {
                    if (userExists != null)
                    {

                        userExists.StrUserName = user.UserName.Trim();
                        userExists.StrUserFullName = user.UserFullName;
                        userExists.StrUserEmail = user.UserEmail.Trim();
                        userExists.StrPhotoPath = user.PhotoPath;
                        userExists.StrEmployeeId = user.EmployeeId.Trim();
                        userExists.StrUserMobileNo = user.UserMobileNo;
                        userExists.IntNatureOfEmploymentId = user.NatureOfEmploymentId;
                        userExists.IntUserPositionId = user.UserPositionId;
                        userExists.IntBusinessUnitId = user.BusinessUnitId;
                        userExists.IntUserDivisionId = user.UserDivisionId;
                        userExists.IntUserRoleId = user.UserRoleId;
                        userExists.IntDesignationId = user.DesignationId;
                        userExists.IntDepartmentId = user.DepartmentId;
                        userExists.IntSectionId = user.SectionId;
                        userExists.IntSubSectionId = user.SubSectionId;
                        userExists.IntReportingToId = user.ReportingToId;
                        userExists.StrGender = user.Gender;
                        userExists.StrPresentAddress = user.PresentAddress;
                        userExists.DteDob = user.Dob;
                        userExists.DteDateOfJoining = user.DateOfJoining;
                        userExists.IsStatus = userExists.IsStatus;
                        userExists.IntUpdatedBy = user.UpdatedBy;
                        userExists.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblUserInfo.Update(userExists);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblUserInfoLog log = new TblUserInfoLog();
                        log.IntUserId = userExists.IntUserId;
                        log.StrUserName = userExists.StrUserName;
                        log.StrUserFullName = userExists.StrUserFullName;
                        log.StrUserEmail = userExists.StrUserEmail;
                        log.StrUserPassword = userExists.StrUserPassword;
                        log.StrPhotoPath = userExists.StrPhotoPath;
                        log.StrEmployeeId = userExists.StrEmployeeId;
                        log.StrUserMobileNo = userExists.StrUserMobileNo;
                        log.IntNatureOfEmploymentId = userExists.IntNatureOfEmploymentId;
                        log.IntUserPositionId = userExists.IntUserPositionId;
                        log.IntBusinessUnitId = userExists.IntBusinessUnitId;
                        log.IntUserDivisionId = userExists.IntUserDivisionId;
                        log.IntUserRoleId = userExists.IntUserRoleId;
                        log.IntDesignationId = userExists.IntDesignationId;
                        log.IntDepartmentId = userExists.IntDepartmentId;
                        log.IntSectionId = userExists.IntSectionId;
                        log.IntSubSectionId = userExists.IntSubSectionId;
                        log.IntReportingToId = userExists.IntReportingToId;
                        log.StrGender = userExists.StrGender;
                        log.StrPresentAddress = userExists.StrPresentAddress;
                        log.DteDob = userExists.DteDob;
                        log.DteDateOfJoining = userExists.DteDateOfJoining;
                        log.IsStatus = userExists.IsStatus;
                        log.IntUpdatedBy = userExists.IntUpdatedBy;
                        log.IntCreatedBy = userExists.IntCreatedBy;
                        log.DteUpdatedDate = userExists.DteUpdatedDate;
                        log.DteCreatedDate = userExists.DteCreatedDate;
                        log.IsActive = userExists.IsActive;

                        await _dbContext.TblUserInfoLog.AddAsync(log);



                        var userSystemRole = await _dbContext.TblSystemUserRolePermission.Where(u => u.IntUserId == user.UserId && u.IsActive==true).ToListAsync();

                          
                        foreach (var item in userSystemRole)
                        {
                            item.IsActive = false;
                            item.IntUpdatedBy = user.UpdatedBy;
                            item.DteUpdatedDate = DateTime.Now;
                        }

                        _dbContext.TblSystemUserRolePermission.UpdateRange(userSystemRole);

                        var newRoles = user.SystemRoleId.Select(roleId => new TblSystemUserRolePermission
                        {
                            IntUserId = user.UserId,
                            IntSysRoleId = roleId,
                            IsActive = true,
                            IntUpdatedBy = user.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            IntCreatedBy = user.UpdatedBy,
                            DteCreatedDate = DateTime.Now
                        }).ToList();

                        await _dbContext.TblSystemUserRolePermission.AddRangeAsync(newRoles);


                        await _dbContext.SaveChangesAsync();
                        #endregion

                        LogModel Userlog = new LogModel
                        {
                            Message = $"Updated user {userExists.StrUserFullName} information successfully",
                            JsonPayload = JsonSerializer.Serialize(userExists),
                            ActionType = "User Account Information Updated",
                            UpdatedBy = user.UpdatedBy
                        };

                        await _userLogService.CreateLog(Userlog);

                        mes.success = true;
                        mes.message = "User Update Successflly.";
                        mes.statuscode = 202;
                        return mes;
                    }
                    else
                    {
                        mes.success = false;
                        mes.message = "User data not updated.";
                        return mes;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// User Delete
        /// </summary>
        /// <param name="userDelete"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> DeleteUser(tblUserStatusUpdateDto userDelete)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var userExists = await _dbContext.TblUserInfo.Where(u => u.IntUserId == userDelete.UserId && u.IsActive == true).FirstOrDefaultAsync();

                if (userExists != null)
                {

                    userExists.IsActive = false;
                    userExists.IntUpdatedBy = userDelete.UpdatedBy;
                    userExists.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblUserInfo.Update(userExists);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblUserInfoLog log = new TblUserInfoLog();
                    log.IntUserId = userExists.IntUserId;
                    log.StrUserName = userExists.StrUserName;
                    log.StrUserFullName = userExists.StrUserFullName;
                    log.StrUserEmail = userExists.StrUserEmail;
                    log.StrUserPassword = userExists.StrUserPassword;
                    log.StrPhotoPath = userExists.StrPhotoPath;
                    log.StrEmployeeId = userExists.StrEmployeeId;
                    log.StrUserMobileNo = userExists.StrUserMobileNo;
                    log.IntNatureOfEmploymentId = userExists.IntNatureOfEmploymentId;
                    log.IntUserPositionId = userExists.IntUserPositionId;
                    log.IntBusinessUnitId = userExists.IntBusinessUnitId;
                    log.IntUserDivisionId = userExists.IntUserDivisionId;
                    log.IntUserRoleId = userExists.IntUserRoleId;
                    log.IntDesignationId = userExists.IntDesignationId;
                    log.IntDepartmentId = userExists.IntDepartmentId;
                    log.IntSectionId = userExists.IntSectionId;
                    log.IntSubSectionId = userExists.IntSubSectionId;
                    log.IntReportingToId = userExists.IntReportingToId;
                    log.StrGender = userExists.StrGender;
                    log.StrPresentAddress = userExists.StrPresentAddress;
                    log.DteDob = userExists.DteDob;
                    log.DteDateOfJoining = userExists.DteDateOfJoining;
                    log.IsStatus = userExists.IsStatus;
                    log.IntUpdatedBy = userExists.IntUpdatedBy;
                    log.IntCreatedBy = userExists.IntCreatedBy;
                    log.DteUpdatedDate = DateTime.Now;
                    log.DteCreatedDate = userExists.DteCreatedDate;
                    log.IsActive = userExists.IsActive;

                    await _dbContext.TblUserInfoLog.AddAsync(log);

                    var userSystemRole = await _dbContext.TblSystemUserRolePermission.Where(u => u.IntUserId == userDelete.UserId).ToListAsync();

                    if(userSystemRole!=null )
                    {
                        foreach (var item in userSystemRole)
                        {
                            item.IsActive = false;
                            item.IntUpdatedBy = userDelete.UpdatedBy;
                            item.DteUpdatedDate = DateTime.Now;
                        }

                        _dbContext.TblSystemUserRolePermission.UpdateRange(userSystemRole);
                    }
                    

                    await _dbContext.SaveChangesAsync();
                    #endregion

                    LogModel Userlog = new LogModel
                    {
                        Message = $"Updated user {userExists.StrUserFullName} Deleted successfully",
                        JsonPayload = JsonSerializer.Serialize(userExists),
                        ActionType = "User Account Deleted",
                        UpdatedBy = userDelete.UpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);


                    mes.success = true;
                    mes.message = "User Delete Successflly.";
                    return mes;
                }
                else
                {
                    mes.success = true;
                    mes.message = "This user does not exist.";
                    return mes;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// User Status Control
        /// </summary>
        /// <param name="userStatus"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UserStatus(tblUserStatusUpdateDto userStatus)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var userExists = await _dbContext.TblUserInfo.Where(u => u.IntUserId == userStatus.UserId && u.IsActive == true).FirstOrDefaultAsync();

                if (userExists != null)
                {

                    userExists.IsStatus = userStatus.IsStatus;
                    userExists.IntUpdatedBy = userStatus.UpdatedBy;
                    userExists.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblUserInfo.Update(userExists);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblUserInfoLog log = new TblUserInfoLog();
                    log.IntUserId = userExists.IntUserId;
                    log.StrUserName = userExists.StrUserName;
                    log.StrUserFullName = userExists.StrUserFullName;
                    log.StrUserEmail = userExists.StrUserEmail;
                    log.StrUserPassword = userExists.StrUserPassword;
                    log.StrPhotoPath = userExists.StrPhotoPath;
                    log.StrEmployeeId = userExists.StrEmployeeId;
                    log.StrUserMobileNo = userExists.StrUserMobileNo;
                    log.IntNatureOfEmploymentId = userExists.IntNatureOfEmploymentId;
                    log.IntUserPositionId = userExists.IntUserPositionId;
                    log.IntBusinessUnitId = userExists.IntBusinessUnitId;
                    log.IntUserDivisionId = userExists.IntUserDivisionId;
                    log.IntUserRoleId = userExists.IntUserRoleId;
                    log.IntDesignationId = userExists.IntDesignationId;
                    log.IntDepartmentId = userExists.IntDepartmentId;
                    log.IntSectionId = userExists.IntSectionId;
                    log.IntSubSectionId = userExists.IntSubSectionId;
                    log.IntReportingToId = userExists.IntReportingToId;
                    log.StrGender = userExists.StrGender;
                    log.StrPresentAddress = userExists.StrPresentAddress;
                    log.DteDob = userExists.DteDob;
                    log.DteDateOfJoining = userExists.DteDateOfJoining;
                    log.IsStatus = userStatus.IsStatus;
                    log.IntUpdatedBy = userExists.IntUpdatedBy;
                    log.IntCreatedBy = userExists.IntCreatedBy;
                    log.DteUpdatedDate = DateTime.Now;
                    log.DteCreatedDate = userExists.DteCreatedDate;
                    log.IsActive = userExists.IsActive;

                    await _dbContext.TblUserInfoLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    LogModel Userlog = new LogModel
                    {
                        Message = $"Account Status {userExists.StrUserFullName} update successfully",
                        JsonPayload = JsonSerializer.Serialize(userExists),
                        ActionType = "User Account Status Updated",
                        UpdatedBy = userStatus.UpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);

                    mes.success = true;
                    mes.message = "User Status Update Successflly.";
                    return mes;
                }
                else
                {
                    mes.success = true;
                    mes.message = "This user does not exist.";
                    return mes;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<MessageResponseModel> UserUnlock(SoftDeleteModel userUnlock)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var userExists = await _dbContext.TblUserInfo
                    .Where(u => u.IntUserId == userUnlock.Id && u.IsActive==true)
                    .FirstOrDefaultAsync();

                if (userExists == null)
                {
                    mes.success = false;
                    mes.message = "User not found or is inactive.";
                    mes.statuscode = 404;
                    return mes;
                }

                var checkDevice = await _dbContext.TblUserToken
                    .Where(u => u.IntUserId == userUnlock.Id)
                    .ToListAsync();

                if (checkDevice.Any())
                {
                    _dbContext.RemoveRange(checkDevice);
                    await _dbContext.SaveChangesAsync();

                    mes.success = true;
                    mes.message = "User unlocked successfully.";
                    mes.statuscode = 200;
                }
                else
                {
                    mes.success = false;
                    mes.message = "This user is not logged in on any device.";
                    mes.statuscode = 404;
                }

                return mes;
            }
            catch(Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Reset User Password
        /// </summary>
        /// <param name="uesetUser"></param>
        /// <returns></returns>
        public async Task<string> ResetUserPassword(tblPasswordResetDto uesetUser)
        {
            try
            {
                string mes = "";
                var userExists = await _dbContext.TblUserInfo.Where(u => u.IntUserId == uesetUser.ResetUserId && u.IsActive == true).FirstOrDefaultAsync();

                if (userExists != null)
                {
                    string genaretUserPassword = GenerateRandomPassword();
                    string userPassword = await _auth.ComputeSha256Hash(genaretUserPassword);

                    userExists.StrUserPassword = userPassword;
                    userExists.IntUpdatedBy = uesetUser.UpdatedBy;
                    userExists.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblUserInfo.Update(userExists);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblUserInfoLog log = new TblUserInfoLog();
                    log.IntUserId = userExists.IntUserId;
                    log.StrUserName = userExists.StrUserName;
                    log.StrUserFullName = userExists.StrUserFullName;
                    log.StrUserEmail = userExists.StrUserEmail;
                    log.StrUserPassword = userPassword;
                    log.StrPhotoPath = userExists.StrPhotoPath;
                    log.StrEmployeeId = userExists.StrEmployeeId;
                    log.StrUserMobileNo = userExists.StrUserMobileNo;
                    log.IntNatureOfEmploymentId = userExists.IntNatureOfEmploymentId;
                    log.IntUserPositionId = userExists.IntUserPositionId;
                    log.IntBusinessUnitId = userExists.IntBusinessUnitId;
                    log.IntUserDivisionId = userExists.IntUserDivisionId;
                    log.IntUserRoleId = userExists.IntUserRoleId;
                    log.IntDesignationId = userExists.IntDesignationId;
                    log.IntDepartmentId = userExists.IntDepartmentId;
                    log.IntSectionId = userExists.IntSectionId;
                    log.IntSubSectionId = userExists.IntSubSectionId;
                    log.IntReportingToId = userExists.IntReportingToId;
                    log.StrGender = userExists.StrGender;
                    log.StrPresentAddress = userExists.StrPresentAddress;
                    log.DteDob = userExists.DteDob;
                    log.DteDateOfJoining = userExists.DteDateOfJoining;
                    log.IsStatus = true;
                    log.IntUpdatedBy = userExists.IntUpdatedBy;
                    log.IntCreatedBy = userExists.IntCreatedBy;
                    log.DteUpdatedDate = DateTime.Now;
                    log.DteCreatedDate = userExists.DteCreatedDate;
                    log.IsActive = true;

                    await _dbContext.TblUserInfoLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    string message = $"{userExists.StrUserName}, your Al Fatah ERP account password has been reset.</br>" +
                                     $"Your temporary password is: <span>{genaretUserPassword}</span></br> " +
                                     $"You can access the ERP system here: <a href='{uesetUser.BaseUrl}'>{uesetUser.BaseUrl}</a>";




                    _emailService.SendEmailAsync(userExists.StrUserEmail, $"{userExists.StrUserName} Check Al Fatah ERP Reset Password", message);

                    LogModel Userlog = new LogModel
                    {
                        Message = $"Reset user {userExists.StrUserFullName} password successfully",
                        JsonPayload = JsonSerializer.Serialize(userExists),
                        ActionType = "Reset Account Password",
                        UpdatedBy = uesetUser.UpdatedBy
                    };

                    await _userLogService.CreateLog(Userlog);
                    return "User Password Reset Successflly.";
                }
                else
                {
                    mes = "This user does not exist.";
                }

                return mes;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Info By User Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> GetUserInfoById(long userId)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblUserInfo.Where(u => u.IntUserId == userId && u.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    var result = await (from u in _dbContext.TblUserInfo
                                        join b in _dbContext.TblBusinessUnit on u.IntBusinessUnitId equals b.IntBusinessUnitId into bjoin
                                        from b in bjoin.DefaultIfEmpty()
                                        join d in _dbContext.TblDepartment on u.IntDepartmentId equals d.IntDepartmentId into djoin
                                        from d in djoin.DefaultIfEmpty()
                                        join de in _dbContext.TblDesignation on u.IntDesignationId equals de.IntDesignationId into dejoin
                                        from de in dejoin.DefaultIfEmpty()
                                        join r in _dbContext.TblRoleHeader on u.IntUserRoleId equals r.IntRoleHeaderId into rjoin
                                        from r in rjoin.DefaultIfEmpty()
                                        where u.IntUserId == userId && u.IsActive == true
                                        orderby u.IntUserId descending
                                        select new tblUserInfoDto
                                        {
                                            UserId = u.IntUserId,
                                            UserName = u.StrUserName,
                                            UserFullName = u.StrUserFullName,
                                            UserEmail = u.StrUserEmail,
                                            PhotoPath = u.StrPhotoPath,
                                            EmployeeId = u.StrEmployeeId,
                                            UserMobileNo = u.StrUserMobileNo,
                                            NatureOfEmploymentId = u.IntNatureOfEmploymentId,
                                            NatureOfEmploymentName = (_dbContext.TblNatureOfEmployment.Where(d => d.IntNatureOfEmploymentId == u.IntNatureOfEmploymentId && d.IsActive == true).Select(d => d.StrNatureOfEmploymentName).FirstOrDefault()),
                                            UserPositionId = u.IntUserPositionId,
                                            UserPositionName = (_dbContext.TblPosition.Where(d => d.IntPositionId == u.IntUserPositionId && d.IsActive == true).Select(d => d.StrPositionName).FirstOrDefault()),
                                            BusinessUnitId = u.IntBusinessUnitId,
                                            BusinessUnitName = b.StrCompanyName,
                                            UserDivisionId = u.IntUserDivisionId,
                                            UserDivisionName = (_dbContext.TblDivision.Where(d => d.IntDivisionId == u.IntUserDivisionId && d.IsActive == true).Select(d => d.StrDivisionName).FirstOrDefault()),
                                            UserRoleId = u.IntUserRoleId,
                                            UserRole = (_dbContext.TblRoleHeader.Where(d => d.IntRoleHeaderId == u.IntUserRoleId && d.IsActive == true).Select(d => d.StrRoleName).FirstOrDefault()),
                                            DesignationId = u.IntDesignationId,
                                            Designation = de.StrDesignationName,
                                            DepartmentId = u.IntDepartmentId,
                                            DepartmentName = d.StrDepartmentName,
                                            SectionId = u.IntSectionId,
                                            SectionName = (_dbContext.TblSection.Where(d => d.IntSectionId == u.IntSectionId && d.IsActive == true).Select(d => d.StrSectionName).FirstOrDefault()),
                                            SubSectionId = u.IntSubSectionId,
                                            SubSectionName = (_dbContext.TblSubSection.Where(d => d.IntSubSectionId == u.IntSubSectionId && d.IsActive == true).Select(d => d.StrSubSectionName).FirstOrDefault()),
                                            ReportingToId = u.IntReportingToId,
                                            ReportingToName = (_dbContext.TblUserInfo.Where(d => d.IntUserId == u.IntUserRoleId && d.IsActive == true).Select(d => d.StrUserFullName).FirstOrDefault()),
                                            Gender = u.StrGender,
                                            PresentAddress = u.StrPresentAddress,
                                            Dob = u.DteDob,
                                            DateOfJoining = u.DteDateOfJoining,
                                            SystemRoleId = _dbContext.TblSystemUserRolePermission.Where(d => d.IntUserId == u.IntUserId).Select(d => d.IntSysRoleId).ToHashSet(),
                                            SystemRoleName = _dbContext.TblSystemUserRolePermission.Where(su => su.IntUserId == u.IntUserId)
                                                    .Join(_dbContext.TblSystemRoleName,
                                                            su => su.IntSysRoleId,
                                                            sr => sr.IntSysRoleId,
                                                            (su, sr) => sr.StrSystemRoleName)
                                                    .ToList()
                                        }).ToListAsync();

                    mes.success = true;
                    mes.message = "Successfull";
                    mes.data = result;
                    return mes;
                }
                else
                {
                    mes.success = false;
                    mes.message = "User not found";
                    return mes;
                }

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Auto Generate Password
        /// </summary>
        /// <returns></returns>
        public static string GenerateRandomPassword()
        {
            const string numbers = "0123456789";
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //const string specialChars = "!@#$%^&*()_-+=<>?";

            //var allChars = numbers + lowercase + uppercase + specialChars;
            var allChars = numbers + lowercase + uppercase;
            var random = new Random();
            var password = new char[8];


            password[0] = numbers[random.Next(numbers.Length)];
            password[1] = lowercase[random.Next(lowercase.Length)];
            password[2] = uppercase[random.Next(uppercase.Length)];
            //password[3] = specialChars[random.Next(specialChars.Length)];


            for (int i = 3; i < password.Length; i++)
            {
                password[i] = allChars[random.Next(allChars.Length)];
            }

            for (int i = 0; i < password.Length; i++)
            {
                int swapIndex = random.Next(password.Length);
                var temp = password[i];
                password[i] = password[swapIndex];
                password[swapIndex] = temp;
            }
            return new string(password);
        }

        /// <summary>
        /// Create Nature Of Employment
        /// </summary>
        /// <param name="noe"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateNatureOfEmployment(tblOrganizationalUnitDto noe)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblNatureOfEmployment.AnyAsync(n => n.StrNatureOfEmploymentName.ToLower().Trim() == noe.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblNatureOfEmployment n = new TblNatureOfEmployment();

                    n.StrNatureOfEmploymentName = noe.Name;
                    n.IntUpdatedBy = noe.UpdatedBy;
                    n.DteUpdatedDate = DateTime.Now;
                    n.IntCreatedBy = noe.UpdatedBy;
                    n.DteCreatedDate = DateTime.Now;
                    n.IsActive = true;

                    await _dbContext.TblNatureOfEmployment.AddAsync(n);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblNatureOfEmploymentLog log = new TblNatureOfEmploymentLog();
                    log.IntNatureOfEmploymentId = n.IntNatureOfEmploymentId;
                    log.StrNatureOfEmploymentName = n.StrNatureOfEmploymentName;
                    log.IntUpdatedBy = n.IntUpdatedBy;
                    log.DteUpdatedDate = n.DteUpdatedDate;
                    log.IntCreatedBy = n.IntCreatedBy;
                    log.DteCreatedDate = n.DteCreatedDate;
                    log.IsActive = n.IsActive;

                    await _dbContext.TblNatureOfEmploymentLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Nature Of Employment Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Nature Of Employment has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Nature Of Employment
        /// </summary>
        /// <param name="updateNOE"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateNatureOfEmployment(tblOrganizationalUnitDto updateNOE)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblNatureOfEmployment
                                          .Where(n => n.IntNatureOfEmploymentId == updateNOE.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblNatureOfEmployment.AnyAsync(n => n.StrNatureOfEmploymentName.ToLower().Trim() == updateNOE.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntNatureOfEmploymentId != updateNOE.Id);

                    if (!exists)
                    {
                        res.StrNatureOfEmploymentName = updateNOE.Name;
                        res.IntUpdatedBy = updateNOE.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblNatureOfEmployment.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblNatureOfEmploymentLog log = new TblNatureOfEmploymentLog();

                        log.IntNatureOfEmploymentId = res.IntNatureOfEmploymentId;
                        log.StrNatureOfEmploymentName = res.StrNatureOfEmploymentName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblNatureOfEmploymentLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Nature Of Employment updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Nature Of Employment already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Nature Of Employment does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Nature Of Employment
        /// </summary>
        /// <param name="deleteNOE"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteNatureOfEmployment(tblOrganizationalUnitDto deleteNOE)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblNatureOfEmployment.Where(n => n.IntNatureOfEmploymentId == deleteNOE.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = deleteNOE.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblNatureOfEmployment.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblNatureOfEmploymentLog log = new TblNatureOfEmploymentLog();

                    log.IntNatureOfEmploymentId = res.IntNatureOfEmploymentId;
                    log.StrNatureOfEmploymentName = res.StrNatureOfEmploymentName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblNatureOfEmploymentLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Nature Of Employment Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Nature Of Employment not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblBusinessUnit.AnyAsync(n => n.StrCompanyName.ToLower().Trim() == bu.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblBusinessUnit b = new TblBusinessUnit();

                    b.StrCompanyName = bu.Name;
                    b.IntUpdatedBy = bu.UpdatedBy;
                    b.IntCreatedBy = bu.UpdatedBy;
                    b.DteUpdatedDate = DateTime.Now;
                    b.DteCreatedDate = DateTime.Now;
                    b.IsActive = true;

                    await _dbContext.TblBusinessUnit.AddAsync(b);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBusinessUnitLog log = new TblBusinessUnitLog();
                    log.IntBusinessUnitId = b.IntBusinessUnitId;
                    log.StrCompanyName = b.StrCompanyName;
                    log.IntUpdatedBy = b.IntUpdatedBy;
                    log.IntCreatedBy = b.IntCreatedBy;
                    log.DteUpdatedDate = b.DteUpdatedDate;
                    log.DteCreatedDate = b.DteCreatedDate;
                    log.IsActive = b.IsActive;

                    await _dbContext.TblBusinessUnitLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Business Unit Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Business Unit has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// update Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBusinessUnit
                                          .Where(n => n.IntBusinessUnitId == bu.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblBusinessUnit.AnyAsync(n => n.StrCompanyName.ToLower().Trim() == bu.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntBusinessUnitId != bu.Id);

                    if (!exists)
                    {
                        res.StrCompanyName = bu.Name;
                        res.IntUpdatedBy = bu.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBusinessUnit.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblBusinessUnitLog log = new TblBusinessUnitLog();

                        log.IntBusinessUnitId = res.IntBusinessUnitId;
                        log.StrCompanyName = res.StrCompanyName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblBusinessUnitLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Business Unit updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Business Unit already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Business Unit does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblBusinessUnit.Where(n => n.IntBusinessUnitId == bu.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = bu.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblBusinessUnit.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblBusinessUnitLog log = new TblBusinessUnitLog();

                    log.IntBusinessUnitId = res.IntBusinessUnitId;
                    log.StrCompanyName = res.StrCompanyName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblBusinessUnitLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Business unit Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Business Unit not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblDivision.AnyAsync(n => n.StrDivisionName.ToLower().Trim() == division.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblDivision d = new TblDivision();

                    d.StrDivisionName = division.Name;
                    d.IntUpdatedBy = division.UpdatedBy;
                    d.IntCreatedBy = division.UpdatedBy;
                    d.DteUpdatedDate = DateTime.Now;
                    d.DteCreatedDate = DateTime.Now;
                    d.IsActive = true;

                    await _dbContext.TblDivision.AddAsync(d);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDivisionLog log = new TblDivisionLog();
                    log.IntDivisionId = d.IntDivisionId;
                    log.StrDivisionName = d.StrDivisionName;
                    log.IntUpdatedBy = d.IntUpdatedBy;
                    log.IntCreatedBy = d.IntCreatedBy;
                    log.DteUpdatedDate = d.DteUpdatedDate;
                    log.DteCreatedDate = d.DteCreatedDate;
                    log.IsActive = d.IsActive;

                    await _dbContext.TblDivisionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Business Division Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Business Division has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDivision
                                          .Where(n => n.IntDivisionId == division.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblDivision.AnyAsync(n => n.StrDivisionName.ToLower().Trim() == division.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntDivisionId != division.Id);

                    if (!exists)
                    {
                        res.StrDivisionName = division.Name;
                        res.IntUpdatedBy = division.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblDivision.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblDivisionLog log = new TblDivisionLog();

                        log.IntDivisionId = res.IntDivisionId;
                        log.StrDivisionName = res.StrDivisionName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblDivisionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Division updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Division already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Division does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDivision.Where(n => n.IntDivisionId == division.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = division.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblDivision.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDivisionLog log = new TblDivisionLog();

                    log.IntDivisionId = res.IntDivisionId;
                    log.StrDivisionName = res.StrDivisionName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblDivisionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Division Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Division not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblDepartment.AnyAsync(n => n.StrDepartmentName.ToLower().Trim() == dept.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblDepartment d = new TblDepartment();

                    d.StrDepartmentName = dept.Name;
                    d.IntUpdatedBy = dept.UpdatedBy;
                    d.IntCreatedBy = dept.UpdatedBy;
                    d.DteUpdatedDate = DateTime.Now;
                    d.DteCreatedDate = DateTime.Now;
                    d.IsActive = true;

                    await _dbContext.TblDepartment.AddAsync(d);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDepartmentLog log = new TblDepartmentLog();

                    log.IntDepartmentId = d.IntDepartmentId;
                    log.StrDepartmentName = d.StrDepartmentName;
                    log.IntUpdatedBy = d.IntUpdatedBy;
                    log.IntCreatedBy = d.IntCreatedBy;
                    log.DteUpdatedDate = d.DteUpdatedDate;
                    log.DteCreatedDate = d.DteCreatedDate;
                    log.IsActive = d.IsActive;

                    await _dbContext.TblDepartmentLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Department Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Department has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDepartment
                                          .Where(n => n.IntDepartmentId == dept.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblDepartment.AnyAsync(n => n.StrDepartmentName.ToLower().Trim() == dept.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntDepartmentId != dept.Id);

                    if (!exists)
                    {
                        res.StrDepartmentName = dept.Name;
                        res.IntUpdatedBy = dept.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblDepartment.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblDepartmentLog log = new TblDepartmentLog();

                        log.IntDepartmentId = res.IntDepartmentId;
                        log.StrDepartmentName = res.StrDepartmentName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblDepartmentLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Department updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Department already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Department does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDepartment.Where(n => n.IntDepartmentId == dept.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = dept.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblDepartment.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDepartmentLog log = new TblDepartmentLog();

                    log.IntDepartmentId = res.IntDepartmentId;
                    log.StrDepartmentName = res.StrDepartmentName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = res.IsActive;

                    await _dbContext.TblDepartmentLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Department Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Department not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Section
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreatePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblPosition.AnyAsync(n => n.StrPositionName.ToLower().Trim() == position.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblPosition p = new TblPosition();

                    p.StrPositionName = position.Name;
                    p.IntUpdatedBy = position.UpdatedBy;
                    p.IntCreatedBy = position.UpdatedBy;
                    p.DteUpdatedDate = DateTime.Now;
                    p.DteCreatedDate = DateTime.Now;
                    p.IsActive = true;

                    await _dbContext.TblPosition.AddAsync(p);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblPositionLog log = new TblPositionLog();

                    log.IntPositionId = p.IntPositionId;
                    log.StrPositionName = p.StrPositionName;
                    log.IntUpdatedBy = p.IntUpdatedBy;
                    log.IntCreatedBy = p.IntCreatedBy;
                    log.DteUpdatedDate = p.DteUpdatedDate;
                    log.DteCreatedDate = p.DteCreatedDate;
                    log.IsActive = (bool)p.IsActive;

                    await _dbContext.TblPositionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Position Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Position has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdatePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPosition
                                          .Where(n => n.IntPositionId == position.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblPosition.AnyAsync(n => n.StrPositionName.ToLower().Trim() == position.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntPositionId != position.Id);

                    if (!exists)
                    {
                        res.StrPositionName = position.Name;
                        res.IntUpdatedBy = position.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblPosition.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblPositionLog log = new TblPositionLog();

                        log.IntPositionId = res.IntPositionId;
                        log.StrPositionName = res.StrPositionName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = (bool)res.IsActive;

                        await _dbContext.TblPositionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Position updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Position already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Position does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeletePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblPosition.Where(n => n.IntPositionId == position.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = position.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblPosition.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblPositionLog log = new TblPositionLog();

                    log.IntPositionId = res.IntPositionId;
                    log.StrPositionName = res.StrPositionName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = (bool)res.IsActive;

                    await _dbContext.TblPositionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Position Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Position not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblDesignation.AnyAsync(n => n.StrDesignationName.ToLower().Trim() == designation.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblDesignation d = new TblDesignation();

                    d.StrDesignationName = designation.Name;
                    d.IntUpdatedBy = designation.UpdatedBy;
                    d.IntCreatedBy = designation.UpdatedBy;
                    d.DteUpdatedDate = DateTime.Now;
                    d.DteCreatedDate = DateTime.Now;
                    d.IsActive = true;

                    await _dbContext.TblDesignation.AddAsync(d);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDesignationLog log = new TblDesignationLog();

                    log.IntDesignationId = d.IntDesignationId;
                    log.StrDesignationName = d.StrDesignationName;
                    log.IntUpdatedBy = d.IntUpdatedBy;
                    log.IntCreatedBy = d.IntCreatedBy;
                    log.DteUpdatedDate = d.DteUpdatedDate;
                    log.DteCreatedDate = d.DteCreatedDate;
                    log.IsActive = d.IsActive;

                    await _dbContext.TblDesignationLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Designation Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Designation has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDesignation
                                          .Where(n => n.IntDesignationId == designation.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblDesignation.AnyAsync(n => n.StrDesignationName.ToLower().Trim() == designation.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntDesignationId != designation.Id);

                    if (!exists)
                    {
                        res.StrDesignationName = designation.Name;
                        res.IntUpdatedBy = designation.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblDesignation.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblDesignationLog log = new TblDesignationLog();

                        log.IntDesignationId = res.IntDesignationId;
                        log.StrDesignationName = res.StrDesignationName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblDesignationLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Designation updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Designation already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Designation does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblDesignation.Where(n => n.IntDesignationId == designation.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = designation.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblDesignation.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblDesignationLog log = new TblDesignationLog();

                    log.IntDesignationId = res.IntDesignationId;
                    log.StrDesignationName = res.StrDesignationName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = (bool)res.IsActive;

                    await _dbContext.TblDesignationLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Designation Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Designation not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateSection(tblOrganizationalUnitDto section)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblSection.AnyAsync(n => n.StrSectionName.ToLower().Trim() == section.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblSection s = new TblSection();

                    s.StrSectionName = section.Name;
                    s.IntUpdatedBy = section.UpdatedBy;
                    s.IntCreatedBy = section.UpdatedBy;
                    s.DteUpdatedDate = DateTime.Now;
                    s.DteCreatedDate = DateTime.Now;
                    s.IsActive = true;

                    await _dbContext.TblSection.AddAsync(s);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSectionLog log = new TblSectionLog();

                    log.IntSectionId = s.IntSectionId;
                    log.StrSectionName = s.StrSectionName;
                    log.IntUpdatedBy = s.IntUpdatedBy;
                    log.IntCreatedBy = s.IntCreatedBy;
                    log.DteUpdatedDate = s.DteUpdatedDate;
                    log.DteCreatedDate = s.DteCreatedDate;
                    log.IsActive = s.IsActive;

                    await _dbContext.TblSectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "Section Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Section has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateSection(tblOrganizationalUnitDto section)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSection
                                          .Where(n => n.IntSectionId == section.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblSection.AnyAsync(n => n.StrSectionName.ToLower().Trim() == section.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntSectionId != section.Id);

                    if (!exists)
                    {
                        res.StrSectionName = section.Name;
                        res.IntUpdatedBy = section.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblSection.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblSectionLog log = new TblSectionLog();

                        log.IntSectionId = res.IntSectionId;
                        log.StrSectionName = res.StrSectionName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblSectionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Section updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This Section already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Section does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteSection(tblOrganizationalUnitDto section)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSection.Where(n => n.IntSectionId == section.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = section.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblSection.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSectionLog log = new TblSectionLog();

                    log.IntSectionId = res.IntSectionId;
                    log.StrSectionName = res.StrSectionName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = (bool)res.IsActive;

                    await _dbContext.TblSectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Section Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Section not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool noeExists = await _dbContext.TblSubSection.AnyAsync(n => n.StrSubSectionName.ToLower().Trim() == subsection.Name.ToLower().Trim() && n.IsActive == true);

                if (!noeExists)
                {
                    TblSubSection sub = new TblSubSection();

                    sub.StrSubSectionName = subsection.Name;
                    sub.IntUpdatedBy = subsection.UpdatedBy;
                    sub.IntCreatedBy = subsection.UpdatedBy;
                    sub.DteUpdatedDate = DateTime.Now;
                    sub.DteCreatedDate = DateTime.Now;
                    sub.IsActive = true;

                    await _dbContext.TblSubSection.AddAsync(sub);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSubSectionLog log = new TblSubSectionLog();

                    log.IntSectionId = sub.IntSectionId;
                    log.StrSubSectionName = sub.StrSubSectionName;
                    log.IntUpdatedBy = sub.IntUpdatedBy;
                    log.IntCreatedBy = sub.IntCreatedBy;
                    log.DteUpdatedDate = sub.DteUpdatedDate;
                    log.DteCreatedDate = sub.DteCreatedDate;
                    log.IsActive = sub.IsActive;

                    await _dbContext.TblSubSectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "SubSection Create Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This SubSection has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSubSection
                                          .Where(n => n.IntSubSectionId == subsection.Id && n.IsActive == true)
                                          .FirstOrDefaultAsync();

                if (res != null)
                {
                    bool exists = await _dbContext.TblSubSection.AnyAsync(n => n.StrSubSectionName.ToLower().Trim() == subsection.Name.ToLower().Trim()
                                                              && n.IsActive == true && n.IntSectionId != subsection.Id);

                    if (!exists)
                    {
                        res.StrSubSectionName = subsection.Name;
                        res.IntUpdatedBy = subsection.UpdatedBy;
                        res.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblSubSection.Update(res);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblSubSectionLog log = new TblSubSectionLog();

                        log.IntSubSectionId = res.IntSubSectionId;
                        log.StrSubSectionName = res.StrSubSectionName;
                        log.IntUpdatedBy = res.IntUpdatedBy;
                        log.IntCreatedBy = res.IntCreatedBy;
                        log.DteUpdatedDate = res.DteUpdatedDate;
                        log.DteCreatedDate = res.DteCreatedDate;
                        log.IsActive = res.IsActive;

                        await _dbContext.TblSubSectionLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "SubSection updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This SubSection already exists.";
                    }
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This SubSection does not exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblSubSection.Where(n => n.IntSubSectionId == subsection.Id && n.IsActive == true).FirstOrDefaultAsync();

                if (res != null)
                {
                    res.IsActive = false;
                    res.IntUpdatedBy = subsection.UpdatedBy;
                    res.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblSubSection.Update(res);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblSubSectionLog log = new TblSubSectionLog();

                    log.IntSubSectionId = res.IntSubSectionId;
                    log.StrSubSectionName = res.StrSubSectionName;
                    log.IntUpdatedBy = res.IntUpdatedBy;
                    log.IntCreatedBy = res.IntCreatedBy;
                    log.DteUpdatedDate = res.DteUpdatedDate;
                    log.DteCreatedDate = res.DteCreatedDate;
                    log.IsActive = (bool)res.IsActive;

                    await _dbContext.TblSubSectionLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    #endregion

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = "This Section Deleted Successflly.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This Section not Deleted.";
                }
                return mes;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
