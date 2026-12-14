using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AuthDto;
using AFP.DTOS.DTOs.UserDtos.UserInfoDto;
using AFP.Fusion.User.Interface.IUserRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ALFGRPDB _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly IUserLogService _userLogService;
        public AuthRepository(IConfiguration configuration, IHttpContextAccessor httpContextAccessor, ALFGRPDB dbContext, IUserLogService userLogService)
        {
            _configuration = configuration;
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _userLogService = userLogService;
        }

        /// <summary>
        /// LogIn Api for User.This api are open for all.
        /// </summary>
        /// <param name="credentials"></param>
        /// <returns></returns>
        public async Task<tblLoginDto> Login(UserCredentialsDto credentials, string ipAddress)
        {

            try
            {
                var userInfo = await _dbContext.TblUserInfo
                   .Where(u => u.StrUserName.Trim() == credentials.Username.Trim() && u.IsStatus == true && u.IsActive == true)
                   .FirstOrDefaultAsync();

                var mes = new tblLoginDto { StatusCode = 200 };

                if (userInfo == null)
                {
                    mes.Message = "SignIn Failed";
                    mes.StatusCode = 404;
                    return mes;
                }

                if (userInfo.StrUserPassword != credentials.Password)
                {
                    mes.Message = "SignIn Failed";
                    mes.StatusCode = 401;
                    return mes;
                }


                var existingToken = await _dbContext.TblUserToken.Where(t => t.IntUserId == userInfo.IntUserId && t.DteExpirationTime > DateTime.Now).FirstOrDefaultAsync();

                if (existingToken != null)
                {
                    mes.Message = "User is already logged in on another device";
                    mes.StatusCode = 403;
                    return mes;
                }
                mes.Message = "Welcome User";
                mes.Token = await GenerateJwtToken(userInfo, ipAddress);
                mes.StatusCode = 200;

                return mes;
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// Generate JWT Token for User
        /// </summary>
        /// <param name="userInfo"></param>
        /// <returns></returns>
        public async Task<string> GenerateJwtToken(TblUserInfo userInfo, string ipAddress)
        {
            try
            {
                var claims = new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userInfo.IntUserId.ToString()),
                    new Claim(ClaimTypes.Name, userInfo.StrUserName),
                    new Claim("Guid", Guid.NewGuid().ToString()),
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: creds
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                var existingTokens = await _dbContext.TblUserToken.Where(t => t.IntUserId == userInfo.IntUserId).ToListAsync();

                _dbContext.TblUserToken.RemoveRange(existingTokens);

                var jwtToken = new TblUserToken
                {
                    StrJwtToken = tokenString,
                    DteExpirationTime = token.ValidTo,
                    IntUserId = userInfo.IntUserId,
                    DteCurrentTime = DateTime.Now,
                    StrIpAddress = ipAddress
                };
                await _dbContext.TblUserToken.AddAsync(jwtToken);
                await _dbContext.SaveChangesAsync();

                return tokenString;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //public async Task<bool> LockDevice(string deviceId)
        //{
        //    try
        //    {
        //        var device = await _dbContext.TblDeviceLock.FirstOrDefaultAsync(d => d.StrDeviceId == deviceId);

        //        if (device == null)
        //        {
        //            device = new TblDeviceLock
        //            {
        //                StrDeviceId = deviceId,
        //                IsLocked = true,
        //                DteLockTime = DateTime.Now
        //            };
        //            await _dbContext.TblDeviceLock.AddAsync(device);
        //        }
        //        else
        //        {
        //            device.IsLocked = true;
        //            device.DteLockTime = DateTime.Now;
        //        }

        //        await _dbContext.SaveChangesAsync();
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}

        //public async Task<bool> UnlockDevice(string deviceId)
        //{
        //    try
        //    {
        //        var device = await _dbContext.TblDeviceLock
        //            .FirstOrDefaultAsync(d => d.StrDeviceId == deviceId);

        //        if (device != null)
        //        {
        //            device.IsLocked = false;
        //            device.DteUnlockTime = DateTime.Now;
        //            await _dbContext.SaveChangesAsync();
        //        }

        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}

        /// <summary>
        /// Get User Information by UserId
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<MessageHelperModel> GetUser(long userId)
        {
            try
            {
                var mes = new MessageHelperModel { Message = "", StatusCode = 200 };
                var userExist = _dbContext.TblUserInfo.FirstOrDefault(t => t.IntUserId == userId);

                if (userExist != null)
                {
                    var user = await (from u in _dbContext.TblUserInfo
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
                                          ReportingToName = (_dbContext.TblUserInfo.Where(d => d.IntUserId == u.IntReportingToId && d.IsActive == true).Select(d => d.StrUserFullName).FirstOrDefault()),
                                          Gender = u.StrGender,
                                          PresentAddress = u.StrPresentAddress,
                                          Dob = u.DteDob,
                                          DateOfJoining = u.DteDateOfJoining,
                                          UserTabGroup = _dbContext.TblUserGroupRow
                                                          .Where(ug => ug.IntUserId == userId && ug.IsActive == true)
                                                          .Join(_dbContext.TblUserGroupHeader,
                                                                ug => ug.IntUserGroupHeaderId,
                                                                gh => gh.IntUserGroupHeaderId,
                                                                (ug, gh) => gh.StrGroupCode).ToList(),
                                          //SystemRoleId = _dbContext.TblSystemUserRolePermission.Where(d => d.IntUserId == u.IntUserId && d.IsActive == true).Select(d => d.IntSysRoleId).ToHashSet(),
                                          //SystemRoleName = _dbContext.TblSystemUserRolePermission.Where(su => su.IntUserId == u.IntUserId && su.IsActive == true)
                                          //          .Join(_dbContext.TblSystemRoleName,
                                          //                  su => su.IntSysRoleId,
                                          //                  sr => sr.IntSysRoleId,
                                          //                  (su, sr) => sr.StrSystemRoleName)
                                          //          .ToList()

                                      }).AsNoTracking().FirstOrDefaultAsync();


                    if (user != null)
                    {
                        mes.data = user;
                        mes.Message = "Seccessfull";
                        return mes;

                    }
                    mes.Message = "User Not found";
                    mes.data = user;
                    return mes;

                }
                return mes;
            }
            catch (Exception)
            {
                throw;
            }

        }
        /// <summary>
        /// Encrypt Password for User
        /// </summary>
        /// <param name="strUserPassword"></param>
        /// <returns></returns>
        public async Task<string> ComputeSha256Hash(string strUserPassword)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(strUserPassword));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return await Task.FromResult(builder.ToString());
            }
        }
        /// <summary>
        /// Change Password Api for User
        /// </summary>
        /// <param name="changePasswordDto"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> ChangePassword(tblChangePasswordDto changePasswordDto)
        {
            var mes = new MessageResponseModel { message = "", statuscode = 200 };

            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var userInfo = await _dbContext.TblUserInfo
                        .Where(u => u.IntUserId == changePasswordDto.UserId && u.IsActive == true)
                        .FirstOrDefaultAsync();

                    if (userInfo == null)
                    {
                        mes.success = false;
                        mes.message = "User Not Found";
                        mes.statuscode = 404;
                        return mes;
                    }
                    else
                    {
                        if (userInfo.StrUserPassword != changePasswordDto.NewPassword)
                        {
                            if (userInfo.StrUserPassword == changePasswordDto.OldPassword)
                            {
                                userInfo.StrUserPassword = changePasswordDto.NewPassword;
                                userInfo.IntUpdatedBy = changePasswordDto.UpdatedBy;
                                userInfo.DteUpdatedDate = DateTime.Now;

                                _dbContext.TblUserInfo.Update(userInfo);
                                await _dbContext.SaveChangesAsync();

                                #region Log
                                TblUserInfoLog log = new TblUserInfoLog();
                                log.IntUserId = userInfo.IntUserId;
                                log.StrUserName = userInfo.StrUserName;
                                log.StrUserFullName = userInfo.StrUserFullName;
                                log.StrUserEmail = userInfo.StrUserEmail;
                                log.StrUserPassword = userInfo.StrUserPassword;
                                log.StrPhotoPath = userInfo.StrPhotoPath;
                                log.StrEmployeeId = userInfo.StrEmployeeId;
                                log.StrUserMobileNo = userInfo.StrUserMobileNo;
                                log.IntNatureOfEmploymentId = userInfo.IntNatureOfEmploymentId;
                                log.IntUserPositionId = userInfo.IntUserPositionId;
                                log.IntBusinessUnitId = userInfo.IntBusinessUnitId;
                                log.IntUserDivisionId = userInfo.IntUserDivisionId;
                                log.IntUserRoleId = userInfo.IntUserRoleId;
                                log.IntDesignationId = userInfo.IntDesignationId;
                                log.IntDepartmentId = userInfo.IntDepartmentId;
                                log.IntSectionId = userInfo.IntSectionId;
                                log.IntSubSectionId = userInfo.IntSubSectionId;
                                log.IntReportingToId = userInfo.IntReportingToId;
                                log.StrGender = userInfo.StrGender;
                                log.StrPresentAddress = userInfo.StrPresentAddress;
                                log.DteDob = userInfo.DteDob;
                                log.DteDateOfJoining = userInfo.DteDateOfJoining;
                                log.IsStatus = userInfo.IsStatus;
                                log.IntUpdatedBy = userInfo.IntUpdatedBy;
                                log.IntCreatedBy = userInfo.IntCreatedBy;
                                log.DteUpdatedDate = userInfo.DteUpdatedDate;
                                log.DteCreatedDate = userInfo.DteCreatedDate;
                                log.IsActive = userInfo.IsActive;

                                await _dbContext.TblUserInfoLog.AddAsync(log);
                                await _dbContext.SaveChangesAsync();
                                #endregion

                                // Commit the transaction if all operations succeed
                                LogModel Userlog = new LogModel
                                {
                                    Message = $"Change user {userInfo.StrUserFullName} password successfully",
                                    JsonPayload = JsonSerializer.Serialize(userInfo),
                                    ActionType = "Change Account Password",
                                    UpdatedBy = changePasswordDto.UpdatedBy
                                };

                                await _userLogService.CreateLog(Userlog);

                                await transaction.CommitAsync();

                                mes.success = true;
                                mes.message = "Password Changed Successfully";
                                mes.statuscode = 200;
                            }
                            else
                            {
                                mes.success = false;
                                mes.message = "Old Password is Incorrect";
                                mes.statuscode = 422;
                            }
                        }
                        else
                        {
                            mes.success = false;
                            mes.message = "New Password is same as Old Password";
                            mes.statuscode = 422;
                            return mes;
                        }
                    }

                    return mes;
                }
                catch (Exception)
                {
                    // Rollback the transaction if any operation fails
                    await transaction.RollbackAsync();
                    throw;
                }
            }
        }
        /// <summary>
        /// User Logout Api
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> Logout(long userId, string? deviceId)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel { message = "", statuscode = 200, success = true };
                var token = await _dbContext.TblUserToken.FirstOrDefaultAsync(t => t.IntUserId == userId);

                if (token != null)
                {
                    _dbContext.TblUserToken.Remove(token);
                    await _dbContext.SaveChangesAsync();
                    return mes;
                }

                return mes;
            }
            catch (Exception)
            {
                return new MessageResponseModel
                {
                    message = "Error",
                    statuscode = 500,
                    success = false
                };
            }
        }


    }
}
