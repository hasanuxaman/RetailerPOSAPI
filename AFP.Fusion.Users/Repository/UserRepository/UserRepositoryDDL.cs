using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.MenuDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class UserRepositoryDDL : IUserRepositoryDDL
    {
        private readonly ALFGRPDB _dbContext;

        public UserRepositoryDDL(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Get All User Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetUserDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from u in _dbContext.TblUserInfo
                                where u.IsActive == true
                                orderby u.IntUserId ascending
                                select new CommonDDLModel
                                {
                                    id = u.IntUserId,
                                    label = u.StrUserFullName + " [" + u.StrEmployeeId + "]"
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Nature of Employment not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        /// <summary>
        /// Get User Nature Of Employment Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetNatureOfEmploymentDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from a in _dbContext.TblNatureOfEmployment
                                where a.IsActive == true
                                orderby a.IntNatureOfEmploymentId ascending
                                select new CommonDDLModel
                                {
                                    id = a.IntNatureOfEmploymentId,
                                    label = a.StrNatureOfEmploymentName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Nature of Employment not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Position Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetUserPositionDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from p in _dbContext.TblPosition
                                where p.IsActive == true
                                orderby p.IntPositionId ascending
                                select new CommonDDLModel
                                {
                                    id = p.IntPositionId,
                                    label = p.StrPositionName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Position not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get all Business Unit Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetBusinessUnitDDL(long? sbuTypeId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from b in _dbContext.TblBusinessUnit
                                where (sbuTypeId==0 || sbuTypeId==null || b.IntSbutypeId==sbuTypeId) && b.IsActive == true
                                orderby b.IntBusinessUnitId ascending
                                select new CommonDDLModel
                                {
                                    id = b.IntBusinessUnitId,
                                    label = b.StrCompanyName,
                                }).ToListAsync();
                if (result == null)
                    throw new Exception("Business Unit not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Division Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetDivisionDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from d in _dbContext.TblDivision
                                where d.IsActive == true
                                orderby d.IntDivisionId ascending
                                select new CommonDDLModel
                                {
                                    id = d.IntDivisionId,
                                    label = d.StrDivisionName,
                                }).ToListAsync();
                if (result == null)
                    throw new Exception("Division not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Department Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetDepartmentDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from d in _dbContext.TblDepartment
                                where d.IsActive == true
                                orderby d.IntDepartmentId ascending
                                select new CommonDDLModel
                                {
                                    id = d.IntDepartmentId,
                                    label = d.StrDepartmentName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Department not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All Designation Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetDesignationDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from d in _dbContext.TblDesignation
                                where d.IsActive == true
                                orderby d.IntDesignationId ascending
                                select new CommonDDLModel
                                {
                                    id = d.IntDesignationId,
                                    label = d.StrDesignationName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Designation not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Section Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetSectionDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblSection
                                where s.IsActive == true
                                orderby s.IntSectionId ascending
                                select new CommonDDLModel
                                {
                                    id = s.IntSectionId,
                                    label = s.StrSectionName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Section not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Sub Section Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetSubSectionDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblSubSection
                                where s.IsActive == true
                                orderby s.IntSubSectionId ascending
                                select new CommonDDLModel
                                {
                                    id = s.IntSubSectionId,
                                    label = s.StrSubSectionName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Sub Section not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Reporting To Dropdown List. 
        /// This Dropdown List is used for User Reporting To but not yeat used in the system.
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetReportingToDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from r in _dbContext.TblReportingTo
                                where r.IsActive == true
                                orderby r.IntReportingToId ascending
                                select new CommonDDLModel
                                {
                                    id = r.IntReportingToId,
                                    label = r.StrUserFullName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Reporting To User not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Navigation Module Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<tblModuleDDL>> GetNavigationModuleDDL()
        {
            try
            {
                List<tblModuleDDL> result = new List<tblModuleDDL>();

                result = await (from n in _dbContext.TblNavigationItem
                                where n.IntParentId == null && n.IsActive == true
                                orderby n.IntItemId ascending
                                select new tblModuleDDL
                                {
                                    id = n.IntItemId,
                                    icon = n.StrIcon,
                                    label = n.StrTitle,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Navigation module not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Navigation Collapse Menu Dropdown List by Module Id
        /// </summary>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetNavigationCollapseMenuDDL(long moduleId)
        {
            try
            {
                var allItems = await _dbContext.TblNavigationItem
                                       .Where(um => um.StrType.ToLower() == "collapse" && um.IsActive == true)
                                       .ToListAsync();
                
                void AddChildren(long parentId, List<CommonDDLModel> resultList)
                {
                    var children = allItems.Where(item => item.IntParentId == parentId).ToList();
                    foreach (var child in children)
                    {
                        var childModel = new CommonDDLModel
                        {
                            id = child.IntItemId,
                            label = child.StrTitle
                        };
                        resultList.Add(childModel);
                        AddChildren(child.IntItemId, resultList); 
                    }
                }

                var result = new List<CommonDDLModel>();

                var parentItem = allItems.Where(n => n.IntItemId == moduleId).Select(n => new CommonDDLModel
                                            {
                                                id = n.IntItemId,
                                                label = n.StrTitle
                                            }).FirstOrDefault();
               
                if (parentItem == null)
                    throw new Exception("Collapse menu not found");

                result.Add(parentItem);

                AddChildren(moduleId, result);

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All Role Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetRoleDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from r in _dbContext.TblRoleHeader
                                where r.IsActive == true
                                orderby r.IntRoleHeaderId ascending
                                select new CommonDDLModel
                                {
                                    id = r.IntRoleHeaderId,
                                    label = r.StrRoleName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("User role name not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Group Dropdown List
        /// </summary>
        /// <returns></returns>
        public async Task<List<CommonDDLModel>> GetUserGroupDDL(string? groupType)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from g in _dbContext.TblUserGroupHeader
                                where g.IsActive == true && (string.IsNullOrEmpty(groupType) || g.StrGroupType == groupType)
                                orderby g.IntUserGroupHeaderId ascending
                                select new CommonDDLModel
                                {
                                    id = g.IntUserGroupHeaderId,
                                    label = g.StrUserGroupName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Nature of Employment not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Approval Flow All Status Dropdown List
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<CommonDDLModel>> GetApprovalFlowStatusDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblFlowStatus
                                where s.IsActive == true
                                orderby s.IntFlowStatusId ascending
                                select new CommonDDLModel
                                {
                                    id = s.IntFlowStatusId,
                                    label = s.StrFlowStatusName+" ["+s.StrFlowStatusCode+"]",
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("Approver Flow Steps not found");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get Approval Flow Dropdown List
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<CommonDDLModel>> GetApprovalFlowDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblFlowHeader
                                where s.IsActive == true
                                      && !(from r in _dbContext.TblFlowStepsRowRelation
                                           where r.IntFlowHeaderId == s.IntFlowHeaderId && r.IsActive == true
                                           select r.IntFlowHeaderId).Any()
                                orderby s.IntFlowHeaderId descending
                                select new CommonDDLModel
                                {
                                    id = s.IntFlowHeaderId,
                                    label = s.StrFlowName + " [" + s.StrFlowCode + "]",
                                }).AsNoTracking().ToListAsync();


                if (result == null)
                    throw new Exception("Approver Flow Steps not found");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CommonDDLModel>> GetUserBankInfo(long userId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblUserBankInfo
                                                     join b in _dbContext.TblBankInfo on s.IntBankId equals b.IntBankId
                                                     where s.IsActive == true && s.IntUserId == userId
                                                     group new { s, b } by new { b.IntBankId, b.StrBankFullName, b.StrBankCode } into bankGroup
                                                     orderby bankGroup.Key.IntBankId descending
                                                     select new CommonDDLModel
                                                     {
                                                         id = bankGroup.Key.IntBankId,
                                                         label = bankGroup.Key.StrBankFullName + " [" + bankGroup.Key.StrBankCode + "]"
                                                     }).AsNoTracking().ToListAsync();
                if (result == null)
                    throw new Exception("Approver Flow Steps not found");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CommonDDLModel>> GetUserBankAccountNoById(long bankId,long userId)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from s in _dbContext.TblUserBankInfo
                                join b in _dbContext.TblBankInfo on s.IntBankId equals b.IntBankId
                                where s.IsActive == true && s.IntBankId == bankId && s.IntUserId==userId
                                orderby s.IntBankId descending
                                select new CommonDDLModel
                                {
                                    id = s.IntUserBankId, 
                                    label = s.StrBankAccountNumber
                                }).AsNoTracking().ToListAsync();


                if (result == null)
                    throw new Exception("Approver Flow Steps not found");

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<CommonDDLModel>> GetSystemRoleNameDDL()
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from r in _dbContext.TblSystemRoleName
                                where r.IsActive == true
                                orderby r.IntSysRoleId ascending
                                select new CommonDDLModel
                                {
                                    id = r.IntSysRoleId,
                                    label = r.StrSystemRoleName,
                                }).ToListAsync();

                if (result == null)
                    throw new Exception("System Role not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
