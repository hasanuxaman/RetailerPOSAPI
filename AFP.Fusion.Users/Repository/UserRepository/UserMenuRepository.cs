using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AclDto;
using AFP.DTOS.DTOs.UserDtos.MenuDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;




namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class UserMenuRepository : IUserMenuRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ALFGRPDB _dbContext;
        public UserMenuRepository(IConfiguration configuration, ALFGRPDB dbContext)
        {
            _configuration = configuration;
            _dbContext = dbContext;
        }

        /// <summary>
        /// User Menu Permission List
        /// </summary>
        /// <returns></returns>
        public async Task<List<tblNavigationItemDto>> GetUserMenu(long uid)
        {
            try
            {
                var navigationItems = await _dbContext.TblNavigationItem.Where(n => n.IsActive == true).OrderBy(n => n.IntLabelSl).AsNoTracking().ToListAsync();


                var userGroups = await _dbContext.TblUserGroupRow
                    .Where(ug => ug.IntUserId == uid && ug.IsActive == true)
                    .Select(ug => ug.IntUserGroupHeaderId)
                    .Distinct()
                    .ToListAsync();


                var groupPermissions = await _dbContext.TblMenuGroupRow
                    .Where(mgr => userGroups.Contains(mgr.IntUserGroupHeaderId) &&
                    mgr.IsActive == true && (mgr.IsCreate == true || mgr.IsRead == true || mgr.IsUpdate == true || mgr.IsDelete == true))
                    .GroupBy(mgr => mgr.IntNavigationItemId)
                    .Select(g => new
                    {
                        IntNavigationItemId = g.Key,
                        IsCreate = g.Max(mgr => mgr.IsCreate == true ? 1 : 0),
                        IsRead = g.Max(mgr => mgr.IsRead == true ? 1 : 0),
                        IsUpdate = g.Max(mgr => mgr.IsUpdate == true ? 1 : 0),
                        IsDelete = g.Max(mgr => mgr.IsDelete == true ? 1 : 0),
                        IsStatus = g.Max(mgr => mgr.IsStatus == true ? 1 : 0)
                    }).ToListAsync();


                var userMenuPermissions = await _dbContext.TblUserMenuPermission
                    .Where(ump => ump.IntUserId == uid && ump.IsActive == true &&
                    (ump.IsCreate == true || ump.IsRead == true || ump.IsUpdate == true || ump.IsDelete == true))
                    .ToListAsync();


                var groupPermissionsDict = groupPermissions.ToDictionary(gp => gp.IntNavigationItemId);
                var userPermissionsDict = userMenuPermissions.ToDictionary(ump => ump.IntNavigationItemId);


                var allPermittedItemIds = userPermissionsDict.Keys
                    .Union(groupPermissionsDict.Keys)
                    .ToList();

                var filteredNavigationItems = navigationItems
                    .Where(n => allPermittedItemIds.Contains(n.IntItemId) || allPermittedItemIds.Contains(n.IntParentId ?? 0) || n.StrType == "collapse")
                    .OrderBy(n => n.IntLabelSl).ToList();


                List<tblNavigationItemDto?> BuildMenuHierarchy(List<TblNavigationItem> items, long? parentId)
                {
                    return items.Where(i => i.IntParentId == parentId)
                        .Select(i =>
                        {
                            bool hasPermission =
                                (userPermissionsDict.ContainsKey(i.IntItemId) &&
                                 (userPermissionsDict[i.IntItemId].IsCreate == true ||
                                  userPermissionsDict[i.IntItemId].IsRead == true ||
                                  userPermissionsDict[i.IntItemId].IsUpdate == true ||
                                  userPermissionsDict[i.IntItemId].IsDelete == true)) ||
                                (groupPermissionsDict.ContainsKey(i.IntItemId) &&
                                 (groupPermissionsDict[i.IntItemId].IsCreate == 1 ||
                                  groupPermissionsDict[i.IntItemId].IsRead == 1 ||
                                  groupPermissionsDict[i.IntItemId].IsUpdate == 1 ||
                                  groupPermissionsDict[i.IntItemId].IsDelete == 1));

                            if (!hasPermission && i.StrType != "collapse")
                            {
                                return null;
                            }

                            var dto = new tblNavigationItemDto
                            {
                                Id = i.IntItemId,
                                Title = i.StrTitle,
                                Type = i.StrType,
                                Icon = i.StrIcon,
                                ParentId = i.IntParentId,
                                Children = BuildMenuHierarchy(items, i.IntItemId)
                            };

                            if (i.StrType == "item")
                            {
                                dto.Url = i.StrUrl;
                                dto.ParentId = i.IntParentId;
                                dto.IsCreate = (userPermissionsDict.ContainsKey(i.IntItemId) && userPermissionsDict[i.IntItemId].IsCreate == true) ||
                                                (groupPermissionsDict.ContainsKey(i.IntItemId) && (groupPermissionsDict[i.IntItemId].IsCreate == 1) ? true : false);

                                dto.IsRead = (userPermissionsDict.ContainsKey(i.IntItemId) && userPermissionsDict[i.IntItemId].IsRead == true) ||
                                             (groupPermissionsDict.ContainsKey(i.IntItemId) && (groupPermissionsDict[i.IntItemId].IsRead == 1) ? true : false);

                                dto.IsUpdate = (userPermissionsDict.ContainsKey(i.IntItemId) && userPermissionsDict[i.IntItemId].IsUpdate == true) ||
                                               (groupPermissionsDict.ContainsKey(i.IntItemId) && (groupPermissionsDict[i.IntItemId].IsUpdate == 1) ? true : false);

                                dto.IsDelete = (userPermissionsDict.ContainsKey(i.IntItemId) && userPermissionsDict[i.IntItemId].IsDelete == true) ||
                                               (groupPermissionsDict.ContainsKey(i.IntItemId) && (groupPermissionsDict[i.IntItemId].IsDelete == 1) ? true : false);
                            }
                            else
                            {

                                dto.Url = null;
                                dto.ParentId = null;
                                dto.IsCreate = null;
                                dto.IsRead = null;
                                dto.IsUpdate = null;
                                dto.IsDelete = null;
                            }


                            if (i.StrType == "collapse" && dto.Children.Count == 0)
                            {
                                return null;
                            }

                            return dto;
                        }).Where(dto => dto != null).ToList();
                }
                var rootModules = BuildMenuHierarchy(filteredNavigationItems, null);
                return rootModules;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Navigation Module
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> CreateModule(tblCreateNavigationModuleDto module)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool userExists = await _dbContext.TblNavigationItem.AnyAsync(n => n.StrTitle.ToLower().Trim() == module.Title.ToLower().Trim() && n.IntParentId == null && n.IsActive == true);

                if (!userExists)
                {
                    TblNavigationItem moduleitem = new TblNavigationItem();

                    moduleitem.StrTitle = module.Title;
                    moduleitem.StrType = module.Type;//there must need Type="collapse"
                    moduleitem.StrIcon = module.Icon;
                    moduleitem.StrBaseUrl = module.BaseUrl + "/";
                    moduleitem.IntParentId = null;
                    moduleitem.IntCreatedBy = module.CreatedBy;
                    moduleitem.IntUpdatedBy = module.UpdatedBy;
                    moduleitem.DteCreatedDate = DateTime.Now;
                    moduleitem.DteUpdatedDate = DateTime.Now;
                    moduleitem.IsActive = true;

                    await _dbContext.TblNavigationItem.AddAsync(moduleitem);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblNavigationItemLog log = new TblNavigationItemLog();

                    log.IntItemId = moduleitem.IntItemId;
                    log.StrTitle = moduleitem.StrTitle;
                    log.StrType = moduleitem.StrType;
                    log.StrIcon = moduleitem.StrIcon;
                    log.StrUrl = moduleitem.StrUrl;
                    log.StrBaseUrl = moduleitem.StrBaseUrl;
                    log.IntParentId = moduleitem.IntParentId;
                    log.IntUpdatedBy = moduleitem.IntUpdatedBy;
                    log.IntCreatedBy = moduleitem.IntCreatedBy;
                    log.DteCreatedDate = moduleitem.DteCreatedDate;
                    log.DteUpdatedDate = moduleitem.DteUpdatedDate;
                    log.IsActive = moduleitem.IsActive;

                    await _dbContext.TblNavigationItemLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 200;
                    mes.message = "Navigation Module has been created successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This Navigation Module has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Navigation Collapse Menu or Child Item
        /// </summary>
        /// <param name="navigation"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> CreateMenu(tblCreateNavigationDto navigation)
        {
            try
            {
                var response = new MessageResponseModel();

                var parentNavigation = await _dbContext.TblNavigationItem
                                            .Where(n => n.IntItemId == navigation.ParentId && n.IsActive==true)
                                            .Select(n => new { n.StrBaseUrl })
                                            .FirstOrDefaultAsync();

                if (parentNavigation == null)
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 404,
                        message = "Parent navigation not found or inactive."
                    };
                }

                // Construct base URL and check if the navigation already exists
                string baseUrl = parentNavigation.StrBaseUrl;
                string newUrl = baseUrl + navigation.Url + (navigation.Type == "collapse" ? "/" : string.Empty);
                bool urlExists = await _dbContext.TblNavigationItem.AnyAsync(n => n.StrBaseUrl == newUrl && n.IsActive==true);

                if (urlExists)
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 409,
                        message = "This Navigation already exists."
                    };
                }

                // Create the navigation item
                var menu = new TblNavigationItem
                {
                    StrTitle = navigation.Title,
                    StrType = navigation.Type,
                    StrIcon = navigation.Icon,
                    StrUrl = navigation.Type == "item" ? newUrl : null,
                    StrBaseUrl = newUrl + (navigation.Type == "item" ? "/" : string.Empty),
                    IntParentId = navigation.ParentId,
                    IntCreatedBy = navigation.CreatedBy,
                    IntUpdatedBy = navigation.UpdatedBy,
                    DteCreatedDate = DateTime.Now,
                    DteUpdatedDate = DateTime.Now,
                    IsActive = true
                };

                await _dbContext.TblNavigationItem.AddAsync(menu);
                await _dbContext.SaveChangesAsync();

                // Log the creation
                var log = new TblNavigationItemLog
                {
                    IntItemId = menu.IntItemId,
                    StrTitle = menu.StrTitle,
                    StrType = menu.StrType,
                    StrIcon = menu.StrIcon,
                    StrUrl = menu.StrUrl,
                    StrBaseUrl = menu.StrBaseUrl,
                    IntParentId = menu.IntParentId,
                    IntCreatedBy = menu.IntCreatedBy,
                    IntUpdatedBy = menu.IntUpdatedBy,
                    DteCreatedDate = menu.DteCreatedDate,
                    DteUpdatedDate = menu.DteUpdatedDate,
                    IsActive = menu.IsActive
                };

                await _dbContext.TblNavigationItemLog.AddAsync(log);
                await _dbContext.SaveChangesAsync();

                return new MessageResponseModel
                {
                    success = true,
                    statuscode = 200,
                    message = "Navigation Module has been created successfully."
                };


                /*MessageResponseModel mes = new MessageResponseModel();

                //var userExists = await _dbContext.TblNavigationItem.Where(n => n.StrUrl.ToLower().Trim() == navigation.Url.ToLower().Trim() && n.IntParentId != null && n.IsActive == true).FirstOrDefaultAsync();

                //if (userExists == null)
                //{
                TblNavigationItem menu = new TblNavigationItem();

                if (navigation.Type == "collapse")
                {
                    var baseUrl = await (from n in _dbContext.TblNavigationItem
                                         where n.IntItemId == navigation.ParentId && n.IsActive == true
                                         select n.StrBaseUrl).FirstOrDefaultAsync();

                    var checkUrl = baseUrl + navigation.Url + "/";
                    var checkUrlExists = await _dbContext.TblNavigationItem.AnyAsync(n => n.StrBaseUrl == checkUrl && n.IsActive == true);
                    if (checkUrlExists)
                    {
                        return mes = new MessageResponseModel
                        {
                            success = false,
                            statuscode = 409,
                            message = "This Navigation Module has been already exist."
                        };
                    }

                    menu.StrTitle = navigation.Title;
                    menu.StrType = navigation.Type;
                    menu.StrIcon = navigation.Icon;
                    menu.StrBaseUrl = baseUrl + navigation.Url + "/";
                    menu.IntParentId = navigation.ParentId;
                    menu.IntCreatedBy = navigation.CreatedBy;
                    menu.IntUpdatedBy = navigation.UpdatedBy;
                    menu.DteCreatedDate = DateTime.Now;
                    menu.DteUpdatedDate = DateTime.Now;
                    menu.IsActive = true;

                    await _dbContext.TblNavigationItem.AddAsync(menu);
                    await _dbContext.SaveChangesAsync();
                }
                else if (navigation.Type == "item")
                {
                    var baseUrl = await (from n in _dbContext.TblNavigationItem
                                         where n.IntItemId == navigation.ParentId && n.IsActive == true
                                         select n.StrBaseUrl).FirstOrDefaultAsync();

                    var checkUrl = baseUrl + navigation.Url;
                    var checkUrlExists = await _dbContext.TblNavigationItem.AnyAsync(n => n.StrUrl == checkUrl && n.IsActive == true);
                    if (checkUrlExists)
                    {
                        return mes = new MessageResponseModel
                        {
                            success = false,
                            statuscode = 409,
                            message = "This Navigation Module has been already exist."
                        };
                    }

                    menu.StrTitle = navigation.Title;
                    menu.StrIcon = navigation.Icon;
                    menu.StrType = navigation.Type;
                    menu.StrUrl = baseUrl + navigation.Url;
                    menu.StrBaseUrl = menu.StrUrl + "/";
                    menu.IntParentId = navigation.ParentId;
                    menu.IntCreatedBy = navigation.CreatedBy;
                    menu.IntUpdatedBy = navigation.UpdatedBy;
                    menu.DteCreatedDate = DateTime.Now;
                    menu.DteUpdatedDate = DateTime.Now;
                    menu.IsActive = true;

                    await _dbContext.TblNavigationItem.AddAsync(menu);
                    await _dbContext.SaveChangesAsync();
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "Invalid Navigation Type.";
                    return mes;
                }

                #region Log
                TblNavigationItemLog log = new TblNavigationItemLog();

                log.IntItemId = menu.IntItemId;
                log.StrTitle = menu.StrTitle;
                log.StrType = menu.StrType;
                log.StrIcon = menu.StrIcon;
                log.StrUrl = menu.StrUrl;
                log.StrBaseUrl = menu.StrBaseUrl;
                log.IntParentId = menu.IntParentId;
                log.IntUpdatedBy = menu.IntUpdatedBy;
                log.IntCreatedBy = menu.IntCreatedBy;
                log.DteCreatedDate = menu.DteCreatedDate;
                log.DteUpdatedDate = menu.DteUpdatedDate;
                log.IsActive = menu.IsActive;

                await _dbContext.TblNavigationItemLog.AddAsync(log);
                await _dbContext.SaveChangesAsync();
                #endregion

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Navigation Module has been created successfully.";
                //}
                //else
                //{
                //    mes.success = false;
                //    mes.statuscode = 409;
                //    mes.message = "This Navigation Module has been already exist.";
                //}

                return mes;*/
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        ///  Get user  menu list
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<tblUserMenuListDto>> GetUserMenuList(long userId)
        {
            try
            {
                var navigationItems = await _dbContext.TblNavigationItem.Where(n => n.IsActive == true).OrderBy(n => n.IntLabelSl).AsNoTracking().ToListAsync();

                var rootModules = navigationItems
                        .Where(n => n.IntParentId == null)
                        .ToDictionary(n => n.IntItemId, n => n.StrTitle);

                string GetRootModuleName(long itemId)
                {
                    var item = navigationItems.FirstOrDefault(n => n.IntItemId == itemId);
                    if (item == null || item.IntParentId == null)
                        return rootModules.TryGetValue(itemId, out var title) ? title : "";
                    return GetRootModuleName(item.IntParentId.Value);
                }

                var userGroups = _dbContext.TblUserGroupRow
                .Where(ug => ug.IntUserId == userId && ug.IsActive == true)
                .Select(ug => ug.IntUserGroupHeaderId)
                .Distinct()
                .ToList();

                // Group permissions
                var groupPermissions = _dbContext.TblMenuGroupRow
                    .Where(mgr => userGroups.Contains(mgr.IntUserGroupHeaderId) && mgr.IsActive == true &&
                                  (mgr.IsCreate == true || mgr.IsRead == true || mgr.IsUpdate == true || mgr.IsDelete == true))
                    .GroupBy(mgr => mgr.IntNavigationItemId)
                    .Select(g => new
                    {
                        intNavigationItemId = g.Key,
                        isCreate = g.Max(mgr => mgr.IsCreate == true ? 1 : 0),
                        isRead = g.Max(mgr => mgr.IsRead == true ? 1 : 0),
                        isUpdate = g.Max(mgr => mgr.IsUpdate == true ? 1 : 0),
                        isDelete = g.Max(mgr => mgr.IsDelete == true ? 1 : 0),
                        isStatus = g.Max(mgr => mgr.IsStatus == true ? 1 : 0)
                    }).ToList();

                // Recursively fetch navigation items
                Func<long?, List<TblNavigationItem>> getRecursiveNavItems = null;
                getRecursiveNavItems = parentId =>
                {
                    var items = navigationItems
                        .Where(n => n.IntParentId == parentId)
                        .ToList();

                    var childItems = new List<TblNavigationItem>();
                    foreach (var item in items)
                    {
                        childItems.Add(item);
                        childItems.AddRange(getRecursiveNavItems(item.IntItemId));
                    }
                    return childItems;
                };

                var recursiveNavItems = getRecursiveNavItems(null);

                // User menu permissions
                var userMenuPermissions = _dbContext.TblUserMenuPermission
                    .Where(ump => ump.IntUserId == userId && ump.IsActive == true &&
                    (ump.IsCreate == true || ump.IsRead == true || ump.IsUpdate == true || ump.IsDelete == true)).AsNoTracking().ToList();

                // Join and project the result
                var result = recursiveNavItems
                    .Where(ni => ni.StrType == "item")
                    .GroupJoin(userMenuPermissions, ni => ni.IntItemId, ump => ump.IntNavigationItemId, (ni, umps) => new { ni, umps = umps.DefaultIfEmpty() })
                    .SelectMany(ni_ump => ni_ump.umps, (ni_ump, ump) => new { ni_ump.ni, ump })
                    .GroupJoin(groupPermissions, ni_ump => ni_ump.ni.IntItemId, gp => gp.intNavigationItemId, (ni_ump, gps) => new { ni_ump.ni, ni_ump.ump, gps = gps.DefaultIfEmpty() })
                    .SelectMany(ni_ump_gp => ni_ump_gp.gps, (ni_ump_gp, gp) => new tblUserMenuListDto
                    {
                        Id = ni_ump_gp.ni.IntItemId,
                        Module = GetRootModuleName(ni_ump_gp.ni.IntItemId),
                        Item = ni_ump_gp.ni.StrTitle,
                        IsCreate = ni_ump_gp.ump?.IsCreate == true || gp?.isCreate == 1 ? true : false,
                        IsFromGroupCreate = gp?.isCreate == 1 ? true : false,
                        IsRead = ni_ump_gp.ump?.IsRead == true || gp?.isRead == 1 ? true : false,
                        IsFromGroupRead = gp?.isRead == 1 ? true : false,
                        IsUpdate = ni_ump_gp.ump?.IsUpdate == true || gp?.isUpdate == 1 ? true : false,
                        IsFromGroupUpdate = gp?.isUpdate == 1 ? true : false,
                        IsDelete = ni_ump_gp.ump?.IsDelete == true || gp?.isDelete == 1 ? true : false,
                        IsFromGroupDelete = gp?.isDelete == 1 ? true : false,
                        IsStatus = ni_ump_gp.ump?.IsStatus == true || gp?.isStatus == 1 ? true : false,
                        //IsFromGroup = gp != null
                    }).ToList();//.OrderBy(x => x.Module).ThenBy(x => x.Item)

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update user Menu List
        /// </summary>
        /// <param name="groupMenu"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UpdateUserMenuList(tblMenuGroupHeaderDto userMenu)
        {
            try
            {
                var res = await _dbContext.TblUserInfo.Where(m => m.IntUserId == userMenu.Id && m.IsActive == true).FirstOrDefaultAsync();

                if (res == null)
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 409,
                        message = "This User does not exist."
                    };
                }
                else
                {
                    foreach (var item in userMenu.MenuList)
                    {
                        var existingPermission = _dbContext.TblUserMenuPermission
                            .FirstOrDefault(p => p.IntUserId == userMenu.Id && p.IntNavigationItemId == item.ItemId && p.IsActive == true);

                        if (existingPermission != null)
                        {
                            // Update existing row
                            existingPermission.IsCreate = item.IsCreate;
                            existingPermission.IsRead = item.IsRead;
                            existingPermission.IsUpdate = item.IsUpdate;
                            existingPermission.IsDelete = item.IsDelete;
                            existingPermission.IsStatus = true;
                            existingPermission.IntUpdatedBy = userMenu.UpdatedBy;
                            existingPermission.DteUpdatedDate = DateTime.Now;
                        }
                        else
                        {
                            // Insert new row
                            var newRow = new TblUserMenuPermission
                            {
                                IntUserId = userMenu.Id,
                                IntNavigationItemId = item.ItemId,
                                IsCreate = item.IsCreate,
                                IsRead = item.IsRead,
                                IsUpdate = item.IsUpdate,
                                IsDelete = item.IsDelete,
                                IsStatus = true,
                                IntUpdatedBy = userMenu.UpdatedBy,
                                IntCreatedBy = (long)userMenu.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsActive = true,
                            };
                            await _dbContext.TblUserMenuPermission.AddAsync(newRow);
                        }
                    }

                    await _dbContext.SaveChangesAsync();

                    return new MessageResponseModel
                    {
                        success = true,
                        statuscode = 200,
                        message = "User Group Menu has been saved successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Role wise Menu List
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<List<tblMenuListDto>> GetRoleMenuList(long roleId)
        {
            try
            {
                var allNavigationItems = await _dbContext.TblNavigationItem.Where(n => n.IsActive == true).OrderBy(n => n.IntLabelSl).AsNoTracking().ToListAsync();

                var rootModules = allNavigationItems.Where(n => n.IntParentId == null).ToDictionary(n => n.IntItemId, n => n.StrTitle);

                string GetRootModuleName(long itemId)
                {
                    var item = allNavigationItems.FirstOrDefault(n => n.IntItemId == itemId);
                    if (item == null || item.IntParentId == null)
                        return rootModules.TryGetValue(itemId, out var title) ? title : "";
                    return GetRootModuleName(item.IntParentId.Value);
                }

                // Role permissions
                var rolePermissions = _dbContext.TblRoleRow
                    .Where(rr => rr.IntRoleHeaderId == roleId && rr.IsActive == true &&
                     (rr.IsCreate == true || rr.IsRead == true || rr.IsUpdate == true || rr.IsDelete == true))
                    .GroupBy(rr => rr.IntNavigationItemId)
                    .Select(g => new
                    {
                        IntNavigationItemId = g.Key,
                        IsCreate = g.Max(rr => rr.IsCreate == true ? 1 : 0),
                        IsRead = g.Max(rr => rr.IsRead == true ? 1 : 0),
                        IsUpdate = g.Max(rr => rr.IsUpdate == true ? 1 : 0),
                        IsDelete = g.Max(rr => rr.IsDelete == true ? 1 : 0),
                        IsStatus = g.Max(rr => rr.IsStatus == true ? 1 : 0)
                    })
                    .ToList();

                // Recursively fetch navigation items
                Func<long?, List<TblNavigationItem>> getRecursiveNavItems = null;
                getRecursiveNavItems = parentId =>
                {
                    var items = allNavigationItems
                        .Where(n => n.IntParentId == parentId)
                        .ToList();

                    var childItems = new List<TblNavigationItem>();
                    foreach (var item in items)
                    {
                        childItems.Add(item);
                        childItems.AddRange(getRecursiveNavItems(item.IntItemId));
                    }
                    return childItems;
                };

                var recursiveNavItems = getRecursiveNavItems(null);

                // Join and project the result
                var result = recursiveNavItems
                    .Where(n => n.StrType == "item")
                    .GroupJoin(rolePermissions, n => n.IntItemId, rp => rp.IntNavigationItemId, (n, rps) => new { n, rps = rps.DefaultIfEmpty() })
                    .SelectMany(n_rp => n_rp.rps, (n_rp, rp) => new tblMenuListDto
                    {
                        Id = n_rp.n.IntItemId,
                        Module = GetRootModuleName(n_rp.n.IntItemId),
                        Item = n_rp.n.StrTitle,
                        IsCreate = rp?.IsCreate == 1 ? true : false,
                        IsRead = rp?.IsRead == 1 ? true : false,
                        IsUpdate = rp?.IsUpdate == 1 ? true : false,
                        IsDelete = rp?.IsDelete == 1 ? true : false,
                        IsStatus = rp?.IsStatus == 1 ? true : false
                    })
                    .Where(x => !string.IsNullOrEmpty(x.Module)).ToList();
                //.OrderBy(x => x.Module)
                //.ThenBy(x => x.Item)

                return result;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// User wise Menu List
        /// </summary>
        /// <param name="roleMenu"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateRoleMenuList(tblMenuGroupHeaderDto roleMenu)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var role = await _dbContext.TblRoleHeader.FirstOrDefaultAsync(m => m.IntRoleHeaderId == roleMenu.Id && m.IsActive == true);

                    if (role == null)
                    {
                        return new MessageResponseModel
                        {
                            success = false,
                            statuscode = 409,
                            message = "This Role does not exist."
                        };
                    }

                    var userInfo = await _dbContext.TblUserInfo.Where(m => m.IntUserRoleId == roleMenu.Id && m.IsActive == true).ToListAsync();

                    role.IntUpdatedBy = roleMenu.UpdatedBy;
                    role.DteUpdatedDate = DateTime.Now;

                    var existingRows = await _dbContext.TblRoleRow
                        .Where(r => r.IntRoleHeaderId == roleMenu.Id && r.IsActive == true)
                        .ToDictionaryAsync(r => r.IntNavigationItemId);

                    foreach (var item in roleMenu.MenuList)
                    {
                        if (existingRows.TryGetValue(item.ItemId, out var existingRow))
                        {
                            // Update existing row
                            existingRow.IsCreate = item.IsCreate;
                            existingRow.IsRead = item.IsRead;
                            existingRow.IsUpdate = item.IsUpdate;
                            existingRow.IsDelete = item.IsDelete;
                            existingRow.IsStatus = true;
                            existingRow.IntUpdatedBy = roleMenu.UpdatedBy;
                            existingRow.DteUpdatedDate = DateTime.Now;
                        }
                        else
                        {
                            // Insert new row
                            var newRow = new TblRoleRow
                            {
                                IntRoleHeaderId = roleMenu.Id,
                                IntNavigationItemId = item.ItemId,
                                IsCreate = item.IsCreate,
                                IsRead = item.IsRead,
                                IsUpdate = item.IsUpdate,
                                IsDelete = item.IsDelete,
                                IsStatus = true,
                                IntUpdatedBy = roleMenu.UpdatedBy,
                                IntCreatedBy = (long)roleMenu.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsActive = true,
                            };
                            await _dbContext.TblRoleRow.AddAsync(newRow);
                        }

                        foreach (var user in userInfo)
                        {
                            var existingUserPermission = await _dbContext.TblUserMenuPermission
                                .FirstOrDefaultAsync(p => p.IntUserId == user.IntUserId && p.IntNavigationItemId == item.ItemId && p.IsActive == true);

                            if (existingUserPermission != null)
                            {
                                // Update existing row
                                existingUserPermission.IsCreate = item.IsCreate;
                                existingUserPermission.IsRead = item.IsRead;
                                existingUserPermission.IsUpdate = item.IsUpdate;
                                existingUserPermission.IsDelete = item.IsDelete;
                                existingUserPermission.IsStatus = true;
                                existingUserPermission.IntUpdatedBy = roleMenu.UpdatedBy;
                                existingUserPermission.DteUpdatedDate = DateTime.Now;
                            }
                            else
                            {
                                // Insert new row
                                var newUserPermission = new TblUserMenuPermission
                                {
                                    IntUserId = user.IntUserId,
                                    IntNavigationItemId = item.ItemId,
                                    IsCreate = item.IsCreate,
                                    IsRead = item.IsRead,
                                    IsUpdate = item.IsUpdate,
                                    IsDelete = item.IsDelete,
                                    IsStatus = true,
                                    IntUpdatedBy = roleMenu.UpdatedBy,
                                    IntCreatedBy = (long)roleMenu.UpdatedBy,
                                    DteUpdatedDate = DateTime.Now,
                                    DteCreatedDate = DateTime.Now,
                                    IsActive = true,
                                };
                                await _dbContext.TblUserMenuPermission.AddAsync(newUserPermission);
                            }
                        }
                        await _dbContext.SaveChangesAsync();
                    }

                    await transaction.CommitAsync();

                    return new MessageResponseModel
                    {
                        success = true,
                        statuscode = 200,
                        message = "Role Menu has been saved successfully."
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception(ex.Message);
                }
            }
        }

        /// <summary>
        /// Group wise Menu List
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<List<tblMenuListDto>> GetGroupMenuList(long groupId)
        {
            try
            {
                var allNavigationItems = await _dbContext.TblNavigationItem.Where(n => n.IsActive == true).OrderBy(n => n.IntLabelSl).AsNoTracking().ToListAsync();

                var rootModules = allNavigationItems
                    .Where(n => n.IntParentId == null)
                    .ToDictionary(n => n.IntItemId, n => n.StrTitle);

                string GetRootModuleName(long itemId)
                {
                    var item = allNavigationItems.FirstOrDefault(n => n.IntItemId == itemId);
                    if (item == null || item.IntParentId == null)
                        return rootModules.TryGetValue(itemId, out var title) ? title : "";
                    return GetRootModuleName(item.IntParentId.Value);
                }

                // Group permissions
                var groupPermissions = _dbContext.TblMenuGroupRow
                    .Where(mgr => mgr.IntUserGroupHeaderId == groupId && mgr.IsActive == true &&
                                  (mgr.IsCreate == true || mgr.IsRead == true || mgr.IsUpdate == true || mgr.IsDelete == true))
                    .GroupBy(mgr => mgr.IntNavigationItemId)
                    .Select(g => new
                    {
                        IntNavigationItemId = g.Key,
                        IsCreate = g.Max(mgr => mgr.IsCreate == true ? 1 : 0),
                        IsRead = g.Max(mgr => mgr.IsRead == true ? 1 : 0),
                        IsUpdate = g.Max(mgr => mgr.IsUpdate == true ? 1 : 0),
                        IsDelete = g.Max(mgr => mgr.IsDelete == true ? 1 : 0),
                        IsStatus = g.Max(mgr => mgr.IsStatus == true ? 1 : 0)
                    })
                    .ToList();

                // Recursively fetch navigation items
                Func<long?, List<TblNavigationItem>> getRecursiveNavItems = null;
                getRecursiveNavItems = parentId =>
                {
                    var items = allNavigationItems
                        .Where(n => n.IntParentId == parentId)
                        .ToList();

                    var childItems = new List<TblNavigationItem>();
                    foreach (var item in items)
                    {
                        childItems.Add(item);
                        childItems.AddRange(getRecursiveNavItems(item.IntItemId));
                    }
                    return childItems;
                };

                var recursiveNavItems = getRecursiveNavItems(null);

                // Join and project the result
                var result = recursiveNavItems
                    .Where(n => n.StrType == "item")
                    .GroupJoin(groupPermissions, n => n.IntItemId, gp => gp.IntNavigationItemId, (n, gps) => new { n, gps = gps.DefaultIfEmpty() })
                    .SelectMany(n_gp => n_gp.gps, (n_gp, gp) => new tblMenuListDto
                    {
                        Id = n_gp.n.IntItemId,
                        Module = GetRootModuleName(n_gp.n.IntItemId),
                        Item = n_gp.n.StrTitle,
                        IsCreate = gp?.IsCreate == 1 ? true : false,
                        IsRead = gp?.IsRead == 1 ? true : false,
                        IsUpdate = gp?.IsUpdate == 1 ? true : false,
                        IsDelete = gp?.IsDelete == 1 ? true : false,
                        IsStatus = gp?.IsStatus == 1 ? true : false
                    })
                    .Where(x => !string.IsNullOrEmpty(x.Module)).ToList();
                //.OrderBy(x => x.Module)
                //.ThenBy(x => x.Item)


                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create Group Of User Menu
        /// </summary>
        /// <param name="groupMenu"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UpdateGroupOfUserMenu(tblMenuGroupHeaderDto groupMenu)
        {
            try
            {
                var userGroup = await _dbContext.TblUserGroupHeader.FirstOrDefaultAsync(m => m.IntUserGroupHeaderId == groupMenu.Id && m.IsActive == true);

                if (userGroup == null)
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 409,
                        message = "This Group does not exist."
                    };
                }

                userGroup.IntUpdatedBy = groupMenu.UpdatedBy;
                userGroup.DteUpdatedDate = DateTime.Now;

                var existingRows = await _dbContext.TblMenuGroupRow
                    .Where(r => r.IntUserGroupHeaderId == groupMenu.Id && r.IsActive == true)
                    .ToDictionaryAsync(r => r.IntNavigationItemId);

                foreach (var item in groupMenu.MenuList)
                {
                    if (existingRows.TryGetValue(item.ItemId, out var existingRow))
                    {
                        // Update existing row
                        existingRow.IsCreate = item.IsCreate;
                        existingRow.IsRead = item.IsRead;
                        existingRow.IsUpdate = item.IsUpdate;
                        existingRow.IsDelete = item.IsDelete;
                        existingRow.IsStatus = true;
                        existingRow.IntUpdatedBy = groupMenu.UpdatedBy;
                        existingRow.DteUpdatedDate = DateTime.Now;
                    }
                    else
                    {
                        // Insert new row
                        var newRow = new TblMenuGroupRow
                        {
                            IntUserGroupHeaderId = groupMenu.Id,
                            IntNavigationItemId = item.ItemId,
                            IsCreate = item.IsCreate,
                            IsRead = item.IsRead,
                            IsUpdate = item.IsUpdate,
                            IsDelete = item.IsDelete,
                            IsStatus = true,
                            IntUpdatedBy = groupMenu.UpdatedBy,
                            IntCreatedBy = (long)groupMenu.UpdatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                        };
                        await _dbContext.TblMenuGroupRow.AddAsync(newRow);
                    }
                }

                await _dbContext.SaveChangesAsync();

                return new MessageResponseModel
                {
                    success = true,
                    statuscode = 200,
                    message = "Group Menu has been save successfully."
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        ///  Create User Group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateGroup(tblAllGroupOfUserDto group)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool groupNameExists = await _dbContext.TblUserGroupHeader.AnyAsync(n => n.StrUserGroupName.ToLower().Trim() == group.GroupName.ToLower().Trim() && n.IsActive == true);

                bool groupCodeExists = await _dbContext.TblUserGroupHeader.AnyAsync(n => n.StrGroupCode.ToLower().Trim() == group.GroupCode.ToLower().Trim() && n.IsActive == true);

                if (!groupNameExists && !groupCodeExists)
                {
                    TblUserGroupHeader newGroup = new TblUserGroupHeader
                    {
                        StrUserGroupName = group.GroupName,
                        StrGroupDescription = group.GroupDescription,
                        IsStatus = true,
                        IntUpdatedBy = group.UpdatedBy,
                        IntCreatedBy = group.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        StrGroupCode = group.GroupCode,
                        StrGroupType = group.GroupType
                    };

                    await _dbContext.TblUserGroupHeader.AddAsync(newGroup);
                    await _dbContext.SaveChangesAsync();

                    List<TblUserGroupRow> userGroupList = group.Users.Select(u => new TblUserGroupRow
                    {
                        IntUserGroupHeaderId = newGroup.IntUserGroupHeaderId,
                        IntUserId = u.Id,
                        IsStatus = true,
                        IntUpdatedBy = group.UpdatedBy,
                        IntCreatedBy = group.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        IsGroupLeader = u.IsGroupLeader
                    }).ToList();

                    await _dbContext.TblUserGroupRow.AddRangeAsync(userGroupList);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblUserGroupHeaderLog log = new TblUserGroupHeaderLog
                    {
                        IntUserGroupHeaderId = newGroup.IntUserGroupHeaderId,
                        StrUserGroupName = newGroup.StrUserGroupName,
                        IsStatus = newGroup.IsStatus,
                        IntUpdatedBy = group.UpdatedBy,
                        IntCreatedBy = newGroup.IntCreatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = newGroup.DteCreatedDate,
                        IsActive = newGroup.IsActive,
                        StrGroupDescription = group.GroupDescription,
                        StrGroupCode = group.GroupCode,
                        StrGroupType = group.GroupType
                    };

                    await _dbContext.TblUserGroupHeaderLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();

                    List<TblUserGroupRowLog> userGroupLogList = userGroupList.Select(u => new TblUserGroupRowLog
                    {
                        IntUserGroupRowId = u.IntUserGroupRowId,
                        IntUserGroupHeaderId = newGroup.IntUserGroupHeaderId,
                        IntUserId = u.IntUserId,
                        IsStatus = u.IsStatus,
                        IntUpdatedBy = u.IntUpdatedBy,
                        IntCreatedBy = u.IntCreatedBy,
                        DteCreatedDate = u.DteCreatedDate,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                        IsGroupLeader = u.IsGroupLeader
                    }).ToList();

                    await _dbContext.TblUserGroupRowLog.AddRangeAsync(userGroupLogList);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 200;
                    mes.message = "User group created successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = groupNameExists ? "This User group name already exists." : "This User group code already exists.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        ///  Update Group Name
        /// </summary>
        /// <param name="updateGroup"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> UpdateGroup(tblGroupOfUserDto updateGroup)
        {
            try
            {
                var mes = new MessageResponseModel();

                // Validate group code
                if (!IsValidGroupCode(updateGroup.GroupCode))
                {
                    mes.success = false;
                    mes.statuscode = 400;
                    mes.message = "Invalid Group Code. It must start with 'G' followed by 3 digits.";
                    return mes;
                }

                var groupExists = await _dbContext.TblUserGroupHeader.FirstOrDefaultAsync(g => g.IntUserGroupHeaderId == updateGroup.GroupId && g.IsActive == true);

                if (groupExists == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "This User group does not exist.";
                    return mes;
                }

                bool groupNameExists = await _dbContext.TblUserGroupHeader.AnyAsync(n => n.StrUserGroupName.ToLower().Trim() == updateGroup.GroupName.ToLower().Trim() && n.IsActive == true && n.IntUserGroupHeaderId != updateGroup.GroupId);

                bool groupCodeExists = await _dbContext.TblUserGroupHeader.AnyAsync(n => n.StrGroupCode == updateGroup.GroupCode && n.IsActive == true && n.IntUserGroupHeaderId != updateGroup.GroupId);

                if (groupNameExists || groupCodeExists)
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = groupNameExists ? "This User group name already exists." : "This User group code already exists.";
                    return mes;
                }

                // Update group header
                groupExists.StrUserGroupName = updateGroup.GroupName;
                groupExists.StrGroupDescription = updateGroup.GroupDescription;
                groupExists.StrGroupCode = updateGroup.GroupCode;
                groupExists.StrGroupType = updateGroup.GroupType;
                groupExists.IntUpdatedBy = updateGroup.UpdatedBy;
                groupExists.DteUpdatedDate = DateTime.Now;

                _dbContext.TblUserGroupHeader.Update(groupExists);

                // Update or add group leader
                if (updateGroup.GroupLeader != null)
                {
                    await UpdateGroupLeader(updateGroup);
                }

                await _dbContext.SaveChangesAsync();

                // Log the update
                await LogGroupHeaderUpdate(groupExists);

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "User group updated successfully.";

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private bool IsValidGroupCode(string groupCode)
        {
            return !string.IsNullOrWhiteSpace(groupCode) && System.Text.RegularExpressions.Regex.IsMatch(groupCode, @"^G\d{3}$");
        }

        private async Task UpdateGroupLeader(tblGroupOfUserDto updateGroup)
        {
            var groupLeader = await _dbContext.TblUserGroupRow.FirstOrDefaultAsync(g => g.IntUserGroupHeaderId == updateGroup.GroupId && g.IntUserGroupRowId == updateGroup.GroupLeader.GroupRowId && g.IsActive == true);

            if (groupLeader != null)
            {
                groupLeader.IntUserId = updateGroup.GroupLeader.Id;
                groupLeader.IsGroupLeader = true;
                groupLeader.IntUpdatedBy = updateGroup.UpdatedBy;
                groupLeader.DteUpdatedDate = DateTime.Now;

                _dbContext.TblUserGroupRow.Update(groupLeader);
            }
            else
            {
                groupLeader = new TblUserGroupRow
                {
                    IntUserGroupHeaderId = updateGroup.GroupId,
                    IntUserId = updateGroup.GroupLeader.Id,
                    IsStatus = true,
                    IntUpdatedBy = updateGroup.UpdatedBy,
                    IntCreatedBy = updateGroup.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true,
                    IsGroupLeader = true
                };

                await _dbContext.TblUserGroupRow.AddAsync(groupLeader);
            }

            await _dbContext.SaveChangesAsync();
            await LogGroupRowUpdate(groupLeader);
        }

        private async Task LogGroupHeaderUpdate(TblUserGroupHeader groupExists)
        {
            var log = new TblUserGroupHeaderLog
            {
                IntUserGroupHeaderId = groupExists.IntUserGroupHeaderId,
                StrUserGroupName = groupExists.StrUserGroupName,
                IsStatus = groupExists.IsStatus,
                IntUpdatedBy = groupExists.IntUpdatedBy,
                IntCreatedBy = groupExists.IntCreatedBy,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = groupExists.DteCreatedDate,
                IsActive = groupExists.IsActive,
                StrGroupDescription = groupExists.StrGroupDescription,
                StrGroupCode = groupExists.StrGroupCode
            };

            await _dbContext.TblUserGroupHeaderLog.AddAsync(log);
            await _dbContext.SaveChangesAsync();
        }

        private async Task LogGroupRowUpdate(TblUserGroupRow groupLeader)
        {
            var rowLog = new TblUserGroupRowLog
            {
                IntUserGroupRowId = groupLeader.IntUserGroupRowId,
                IntUserGroupHeaderId = groupLeader.IntUserGroupHeaderId,
                IntUserId = groupLeader.IntUserId,
                IsStatus = groupLeader.IsStatus,
                IntUpdatedBy = groupLeader.IntUpdatedBy,
                IntCreatedBy = groupLeader.IntCreatedBy,
                DteCreatedDate = groupLeader.DteCreatedDate,
                DteUpdatedDate = groupLeader.DteUpdatedDate,
                IsActive = groupLeader.IsActive,
                IsGroupLeader = groupLeader.IsGroupLeader
            };

            await _dbContext.TblUserGroupRowLog.AddAsync(rowLog);
            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// update Group Name
        /// </summary>
        /// <param name="deleteGroup"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteGroup(tblGroupOfUserDto deleteGroup)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    MessageResponseModel mes = new MessageResponseModel();

                    var groupExists = await _dbContext.TblUserGroupHeader
                        .Where(g => g.IntUserGroupHeaderId == deleteGroup.GroupId && g.IsActive == true)
                        .FirstOrDefaultAsync();

                    if (groupExists != null)
                    {
                        var groupRows = await _dbContext.TblUserGroupRow
                            .Where(gr => gr.IntUserGroupHeaderId == deleteGroup.GroupId && gr.IsStatus == true)
                            .ToListAsync();
                        var groupMenuRows = await _dbContext.TblMenuGroupRow
                            .Where(gr => gr.IntUserGroupHeaderId == deleteGroup.GroupId && gr.IsActive == true)
                            .ToListAsync();

                        if (groupRows.Count > 0)
                        {
                            groupExists.IntUpdatedBy = deleteGroup.UpdatedBy;
                            groupExists.DteUpdatedDate = DateTime.Now;
                            groupExists.IsActive = false;

                            groupRows.ForEach(r => { r.IsActive = false; });

                            if (groupMenuRows.Count > 0)
                            {
                                groupMenuRows.ForEach(r => { r.IsCreate = false; r.IsRead = false; r.IsUpdate = false; r.IsDelete = false; r.IsActive = false; });
                                _dbContext.TblMenuGroupRow.UpdateRange(groupMenuRows);

                                #region Log Menu Group Row
                                List<TblMenuGroupRowLog> groupMenuRowsLogs = new List<TblMenuGroupRowLog>();

                                foreach (var item in groupMenuRows)
                                {
                                    TblMenuGroupRowLog groupMenuRowslog = new TblMenuGroupRowLog
                                    {
                                        InMenuGroupRowId = item.InMenuGroupRowId,
                                        IntUserGroupHeaderId = item.IntUserGroupHeaderId,
                                        IntNavigationItemId = item.IntNavigationItemId,
                                        IsCreate = item.IsCreate,
                                        IsRead = item.IsRead,
                                        IsUpdate = item.IsUpdate,
                                        IsDelete = item.IsDelete,
                                        IsStatus = item.IsStatus,
                                        IntUpdatedBy = item.IntUpdatedBy,
                                        IntCreatedBy = item.IntCreatedBy,
                                        DteUpdatedDate = item.DteUpdatedDate,
                                        DteCreatedDate = item.DteCreatedDate,
                                        IsActive = item.IsActive
                                    };

                                    groupMenuRowsLogs.Add(groupMenuRowslog);
                                }

                                await _dbContext.TblMenuGroupRowLog.AddRangeAsync(groupMenuRowsLogs);
                                #endregion
                            }

                            _dbContext.TblUserGroupRow.UpdateRange(groupRows);
                            _dbContext.TblUserGroupHeader.Update(groupExists);
                            await _dbContext.SaveChangesAsync();

                            #region Log Header

                            TblUserGroupHeaderLog log = new TblUserGroupHeaderLog();

                            log.IntUserGroupHeaderId = groupExists.IntUserGroupHeaderId;
                            log.StrUserGroupName = groupExists.StrUserGroupName;
                            log.IsStatus = groupExists.IsStatus;
                            log.IntUpdatedBy = deleteGroup.UpdatedBy;
                            log.IntCreatedBy = groupExists.IntCreatedBy;
                            log.DteUpdatedDate = DateTime.Now;
                            log.DteCreatedDate = groupExists.DteCreatedDate;
                            log.IsActive = groupExists.IsActive;
                            log.StrGroupDescription = deleteGroup.GroupDescription;

                            await _dbContext.TblUserGroupHeaderLog.AddAsync(log);
                            #endregion

                            #region Log Row
                            foreach (var item in groupRows)
                            {
                                TblUserGroupRowLog Rowlog = new TblUserGroupRowLog();

                                Rowlog.IntUserGroupRowId = item.IntUserGroupRowId;
                                Rowlog.IntUserGroupHeaderId = item.IntUserGroupHeaderId;
                                Rowlog.IntUserId = item.IntUserId;
                                Rowlog.IsStatus = item.IsStatus;
                                Rowlog.IntUpdatedBy = item.IntUpdatedBy;
                                Rowlog.IntCreatedBy = item.IntCreatedBy;
                                Rowlog.DteUpdatedDate = DateTime.Now;
                                Rowlog.DteCreatedDate = item.DteCreatedDate;
                                Rowlog.IsActive = item.IsActive;
                                Rowlog.IsGroupLeader = item.IsGroupLeader;

                                await _dbContext.TblUserGroupRowLog.AddAsync(Rowlog);
                                await _dbContext.SaveChangesAsync();
                            }
                            #endregion

                            await transaction.CommitAsync();

                            mes.success = true;
                            mes.statuscode = 200;
                            mes.message = "User group updated successfully.";
                        }
                        else
                        {
                            mes.success = false;
                            mes.statuscode = 409;
                            mes.message = "This group does not exist.";
                        }
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This user group does not exist.";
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
        /// Get Group Of User
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblAllGroupOfUserDto>> GetGroupOfUser(long? groupId, string? groupType)
        {
            try
            {
                var groupsQuery = from ugh in _dbContext.TblUserGroupHeader
                                  where ugh.IsActive == true && (string.IsNullOrEmpty(groupType) || ugh.StrGroupType == groupType)
                                  select new tblAllGroupOfUserDto
                                  {
                                      GroupId = ugh.IntUserGroupHeaderId,
                                      GroupName = ugh.StrUserGroupName,
                                      GroupDescription = ugh.StrGroupDescription,
                                      GroupCode = ugh.StrGroupCode,
                                      GroupType = ugh.StrGroupType,
                                      Users = (from ugr in _dbContext.TblUserGroupRow
                                               join ui in _dbContext.TblUserInfo on ugr.IntUserId equals ui.IntUserId
                                               where ugr.IntUserGroupHeaderId == ugh.IntUserGroupHeaderId && ugr.IsActive == true && ui.IsActive == true
                                               select new tblGroupOfUsersDto
                                               {
                                                   GroupRowId = ugr.IntUserGroupRowId,
                                                   Id = ui.IntUserId,
                                                   Name = ui.StrUserFullName + " (" + ui.StrEmployeeId + ")",
                                                   IsGroupLeader = ugr.IsGroupLeader ?? false,
                                               }).ToList()
                                  };

                if (groupId.HasValue)
                {
                    groupsQuery = groupsQuery.Where(g => g.GroupId == groupId.Value);
                }

                var groups = await groupsQuery.OrderByDescending(x => x.GroupId).ToListAsync();

                // Separate group leader and other users in memory
                foreach (var group in groups)
                {
                    var leader = group.Users.FirstOrDefault(u => u.IsGroupLeader == true);
                    group.GroupLeader = leader;
                    group.Users = group.Users.Where(u => u.IsGroupLeader == false).ToList();
                    group.MemberCount = group.Users.Count;
                }

                return groups;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Add User In a group
        /// </summary>
        /// <param name="groupOfUser"></param>
        /// <returns></returns>
        public async Task<MessageResponseModel> AddGroupOfUser(tblAllGroupOfUserDto groupOfUser)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var addedUsers = new tblAllGroupOfUserDto { Users = new List<tblGroupOfUsersDto>() };
                var existingUsers = new tblAllGroupOfUserDto { Users = new List<tblGroupOfUsersDto>() };

                var groupExists = await _dbContext.TblUserGroupHeader.Where(g => g.IntUserGroupHeaderId == groupOfUser.GroupId && g.IsActive == true).FirstOrDefaultAsync();
                if (groupExists != null)
                {
                    groupExists.IntUpdatedBy = groupOfUser.UpdatedBy;
                    groupExists.DteUpdatedDate = DateTime.Now;

                    addedUsers.GroupId = groupExists.IntUserGroupHeaderId;
                    addedUsers.GroupName = groupExists.StrUserGroupName;

                    existingUsers.GroupId = groupExists.IntUserGroupHeaderId;
                    existingUsers.GroupName = groupExists.StrUserGroupName;

                    foreach (var item in groupOfUser.Users)
                    {
                        var userExists = await _dbContext.TblUserGroupRow.AnyAsync(ug => ug.IntUserGroupHeaderId == groupOfUser.GroupId && ug.IntUserId == item.Id && ug.IsActive == true);

                        if (!userExists)
                        {
                            TblUserGroupRow newGroup = new TblUserGroupRow
                            {
                                IntUserGroupHeaderId = groupOfUser.GroupId,
                                IntUserId = item.Id,
                                IsStatus = true,
                                IntUpdatedBy = groupOfUser.UpdatedBy,
                                IntCreatedBy = groupOfUser.UpdatedBy,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsActive = true,
                                IsGroupLeader = item.IsGroupLeader
                            };

                            await _dbContext.TblUserGroupRow.AddAsync(newGroup);
                            await _dbContext.SaveChangesAsync();

                            addedUsers.Users.Add(new tblGroupOfUsersDto
                            {
                                Name = item.Name,
                            });

                            #region Log
                            TblUserGroupRowLog log = new TblUserGroupRowLog
                            {
                                IntUserGroupRowId = newGroup.IntUserGroupRowId,
                                IntUserGroupHeaderId = newGroup.IntUserGroupHeaderId,
                                IntUserId = newGroup.IntUserId,
                                IsStatus = newGroup.IsStatus,
                                IntUpdatedBy = newGroup.IntUpdatedBy,
                                IntCreatedBy = newGroup.IntCreatedBy,
                                DteUpdatedDate = newGroup.DteUpdatedDate,
                                DteCreatedDate = newGroup.DteCreatedDate,
                                IsActive = newGroup.IsActive,
                                IsGroupLeader = newGroup.IsGroupLeader
                            };
                            await _dbContext.TblUserGroupRowLog.AddAsync(log);
                            await _dbContext.SaveChangesAsync();
                            #endregion
                        }
                        else
                        {
                            existingUsers.Users.Add(new tblGroupOfUsersDto
                            {
                                Name = item.Name,
                            });
                        }
                    }

                    if (addedUsers.Users.Any())
                    {

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Some users are added successfully.";
                        mes.data = addedUsers;
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "No new users are added.";
                    }

                    if (existingUsers.Users.Any())
                    {
                        mes.data = existingUsers;
                    }

                    return mes;
                }
                else
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 409,
                        message = "This group does not exist."
                    };
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete User From Group
        /// </summary>
        /// <param name="deleteGroupOfUser"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteGroupOfUser(tblAllGroupOfUserDto deleteGroupOfUser)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                List<TblUserGroupRow> UserGroupRow = new List<TblUserGroupRow>();

                foreach (var item in deleteGroupOfUser.Users)
                {
                    var userGroup = await _dbContext.TblUserGroupRow
                        .Where(ug => ug.IntUserGroupHeaderId == deleteGroupOfUser.GroupId && ug.IntUserId == item.Id && ug.IsActive == true)
                        .FirstOrDefaultAsync();

                    if (userGroup != null)
                    {
                        userGroup.IsActive = false;
                        userGroup.IntUpdatedBy = deleteGroupOfUser.UpdatedBy;
                        userGroup.DteUpdatedDate = DateTime.Now;

                        UserGroupRow.Add(userGroup);
                    }
                }

                if (UserGroupRow.Any())
                {
                    _dbContext.TblUserGroupRow.UpdateRange(UserGroupRow);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    List<TblUserGroupRowLog> UserGroupRowLog = new List<TblUserGroupRowLog>();

                    foreach (var item in UserGroupRow)
                    {
                        TblUserGroupRowLog ugrLog = new TblUserGroupRowLog
                        {
                            IntUserGroupRowId = item.IntUserGroupRowId,
                            IntUserGroupHeaderId = item.IntUserGroupHeaderId,
                            IntUserId = item.IntUserId,
                            IsStatus = item.IsStatus,
                            IntUpdatedBy = item.IntUpdatedBy,
                            IntCreatedBy = item.IntCreatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = item.DteCreatedDate,
                            IsActive = item.IsActive,
                            IsGroupLeader = item.IsGroupLeader,
                        };

                        UserGroupRowLog.Add(ugrLog);
                    }
                    await _dbContext.TblUserGroupRowLog.AddRangeAsync(UserGroupRowLog);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 200;
                    mes.message = "User has been deleted successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "No user has been deleted.";
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Create User Role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateRole(tblRoleDto role)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                bool roleExists = await _dbContext.TblRoleHeader.AnyAsync(r => r.StrRoleName.ToLower().Trim() == role.RoleName.ToLower().Trim() && r.IsActive == true);

                if (!roleExists)
                {
                    TblRoleHeader newRole = new TblRoleHeader();

                    newRole.StrRoleName = role.RoleName;
                    newRole.StrRoleDescription = role.RoleDescription;
                    newRole.IntUpdatedBy = role.UpdatedBy;
                    newRole.IntCreatedBy = role.UpdatedBy;
                    newRole.DteUpdatedDate = DateTime.Now;
                    newRole.DteCreatedDate = DateTime.Now;
                    newRole.IsActive = true;

                    await _dbContext.TblRoleHeader.AddAsync(newRole);
                    await _dbContext.SaveChangesAsync();

                    #region Log
                    TblRoleHeaderLog log = new TblRoleHeaderLog();

                    log.IntRoleHeaderId = newRole.IntRoleHeaderId;
                    log.StrRoleName = newRole.StrRoleName;
                    log.IntUpdatedBy = newRole.IntUpdatedBy;
                    log.IntCreatedBy = newRole.IntCreatedBy;
                    log.DteUpdatedDate = DateTime.Now;
                    log.DteCreatedDate = newRole.DteCreatedDate;
                    log.IsActive = newRole.IsActive;
                    log.StrRoleDescription = newRole.StrRoleDescription;

                    await _dbContext.TblRoleHeaderLog.AddAsync(log);
                    await _dbContext.SaveChangesAsync();
                    #endregion

                    mes.success = true;
                    mes.statuscode = 200;
                    mes.message = "User Role created successfully.";
                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This User Role has been already exist.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Update User Role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateRole(tblRoleDto role)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var roleExists = await _dbContext.TblRoleHeader.Where(r => r.IntRoleHeaderId == role.RoleId && r.IsActive == true).FirstOrDefaultAsync();
                bool roleCheck = await _dbContext.TblRoleHeader.AnyAsync(n => n.StrRoleName.ToLower().Trim() == role.RoleName.ToLower().Trim() && n.IsActive == true && n.IntRoleHeaderId != role.RoleId);
                if (roleCheck)
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This User Role has been already exist.";
                    return mes;
                }
                else
                {
                    if (roleExists != null)
                    {

                        roleExists.StrRoleName = role.RoleName;
                        roleExists.StrRoleDescription = role.RoleDescription;
                        roleExists.IntUpdatedBy = role.UpdatedBy;
                        roleExists.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblRoleHeader.Update(roleExists);
                        await _dbContext.SaveChangesAsync();

                        #region Log
                        TblRoleHeaderLog log = new TblRoleHeaderLog();

                        log.IntRoleHeaderId = roleExists.IntRoleHeaderId;
                        log.StrRoleName = roleExists.StrRoleName;
                        log.IntUpdatedBy = roleExists.IntUpdatedBy;
                        log.IntCreatedBy = roleExists.IntCreatedBy;
                        log.DteUpdatedDate = DateTime.Now;
                        log.DteCreatedDate = roleExists.DteCreatedDate;
                        log.IsActive = roleExists.IsActive;
                        log.StrRoleDescription = roleExists.StrRoleDescription;

                        await _dbContext.TblRoleHeaderLog.AddAsync(log);
                        await _dbContext.SaveChangesAsync();
                        #endregion

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "User Role Updated successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This User Role not exist.";
                    }

                    return mes;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Delete User Role
        /// </summary>
        /// <param name="role"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> DeleteRole(tblRoleDto role)
        {


            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var userRole = await _dbContext.TblUserInfo.Where(u => u.IntUserRoleId == role.RoleId && u.IsActive == true).ToListAsync();

                if (userRole == null || userRole.Count == 0)
                {
                    var roleExists = await _dbContext.TblRoleHeader.Where(r => r.IntRoleHeaderId == role.RoleId && r.IsActive == true).FirstOrDefaultAsync();

                    if (roleExists != null)
                    {
                        var roleRows = await _dbContext.TblRoleRow
                            .Where(rr => rr.IntRoleHeaderId == role.RoleId && rr.IsActive == true)
                            .ToListAsync();

                        roleExists.IntUpdatedBy = role.UpdatedBy;
                        roleExists.DteUpdatedDate = DateTime.Now;
                        roleExists.IsActive = false;

                        _dbContext.TblRoleHeader.Update(roleExists);
                        await _dbContext.SaveChangesAsync();

                        if (roleRows.Count > 0)
                        {
                            roleRows.ForEach(r => { r.IsActive = false; });

                            _dbContext.TblRoleRow.UpdateRange(roleRows);
                            await _dbContext.SaveChangesAsync();
                        }

                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = "Role delete successfully.";
                    }
                    else
                    {
                        mes.success = false;
                        mes.statuscode = 409;
                        mes.message = "This role can not be present.";
                    }

                }
                else
                {
                    mes.success = false;
                    mes.statuscode = 409;
                    mes.message = "This role can not be deleted there present some user.";
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        /// <summary>
        /// Get All Role name
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetRoleDto>> GetRole(long? roleId)
        {
            try
            {
                var roleQuery = from rh in _dbContext.TblRoleHeader
                                where rh.IsActive == true
                                select new tblGetRoleDto
                                {
                                    RoleId = rh.IntRoleHeaderId,
                                    RoleName = rh.StrRoleName,
                                    RoleDescription = rh.StrRoleDescription,
                                    Users = (from ui in _dbContext.TblUserInfo
                                             where ui.IntUserRoleId == rh.IntRoleHeaderId && ui.IsActive == true
                                             select new tblRoleUserDto
                                             {
                                                 Id = ui.IntUserId,
                                                 Name = ui.StrUserFullName + " (" + ui.StrEmployeeId + ")"
                                             }).ToList()
                                };

                if (roleId.HasValue)
                {
                    roleQuery = roleQuery.Where(r => r.RoleId == roleId.Value);
                }

                var role = await roleQuery.OrderByDescending(r => r.RoleId).ToListAsync();

                foreach (var r in role)
                {
                    r.MemberCount = r.Users.Count;
                }

                return role;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> AddMenuShortcut(tblMenuShortcutDto menuShortcut)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();


                var userShortcuts = await _dbContext.TblMenuShortcut.Where(ms => ms.IntUserId == menuShortcut.UserId && ms.IsActive == true).ToListAsync();

                if (userShortcuts.Count >= 5)
                {
                    mes.success = false;
                    mes.message = "You cannot add more than 5 menu shortcuts.";
                    return mes;
                }

                if (userShortcuts.Any(ms => ms.IntMenuItemId == menuShortcut.UserId))
                {
                    mes.success = false;
                    mes.message = "This menu item has already been added as a shortcut.";
                    return mes;
                }

                TblMenuShortcut newShortcut = new TblMenuShortcut
                {
                    IntUserId = menuShortcut.UserId,
                    IntMenuItemId = menuShortcut.MenuItemId,
                    IntUpdatedBy = menuShortcut.UpdatedBy,
                    IntCreatedBy = menuShortcut.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                _dbContext.TblMenuShortcut.Add(newShortcut);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.message = "Menu shortcut added successfully.";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> RemoveMenuShortcut(tblMenuShortcutDto menuShortcut)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var res = await _dbContext.TblMenuShortcut.FirstOrDefaultAsync(ms => ms.IntUserId == menuShortcut.UserId && ms.IntMenuItemId == menuShortcut.MenuItemId && ms.IsActive == true);

                if (res == null)
                {
                    mes.success = false;
                    mes.message = "Menu shortcut not found.";
                    return mes;
                }


                res.IsActive = false;
                res.DteUpdatedDate = DateTime.Now;
                res.IntUpdatedBy = menuShortcut.UserId;

                _dbContext.TblMenuShortcut.Update(res);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.message = "Menu shortcut removed successfully.";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<tblMenuShortcutDto>> GetMenuShortcutList(long userId)
        {
            try
            {

                var menuShortcuts = await _dbContext.TblMenuShortcut.Where(ms => ms.IntUserId == userId && ms.IsActive == true)
                    .Select(ms => new tblMenuShortcutDto
                    {
                        MenuShortcutId = ms.IntMenuShortcutId,
                        UserId = ms.IntUserId,
                        MenuItemId = ms.IntMenuItemId,
                    })
                    .ToListAsync();

                return menuShortcuts;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<tblGetUsersWithPermissionByNavigationItemDto>> GetUsersPermissionByNavigationItemId(long navigationItemId)
        {
            try
            {
                var userMenuPermissions = await _dbContext.TblUserMenuPermission
                                         .Where(ump => ump.IntNavigationItemId == navigationItemId && ump.IsActive == true &&
                                                       (ump.IsCreate == true || ump.IsRead == true || ump.IsUpdate == true || ump.IsDelete == true))
                                         .Select(ump => new
                                         {
                                             UserId = ump.IntUserId,
                                             isCreate = ump.IsCreate == true ? 1 : 0,
                                             isRead = ump.IsRead == true ? 1 : 0,
                                             isUpdate = ump.IsUpdate == true ? 1 : 0,
                                             isDelete = ump.IsDelete == true ? 1 : 0,
                                         }).ToListAsync();

                // Fetch group-based permissions and aggregate max permissions per user
                var groupPermissions = await _dbContext.TblMenuGroupRow
                    .Where(mgr => mgr.IntNavigationItemId == navigationItemId && mgr.IsActive == true &&
                                  (mgr.IsCreate == true || mgr.IsRead == true || mgr.IsUpdate == true || mgr.IsDelete == true))
                    .SelectMany(mgr => _dbContext.TblUserGroupRow
                        .Where(ug => ug.IntUserGroupHeaderId == mgr.IntUserGroupHeaderId && ug.IsActive == true)
                        .Select(ug => new
                        {
                            UserId = ug.IntUserId,
                            IsCreate = mgr.IsCreate,
                            IsRead = mgr.IsRead,
                            IsUpdate = mgr.IsUpdate,
                            IsDelete = mgr.IsDelete,

                        }))
                    .GroupBy(p => p.UserId)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        isCreate = g.Max(mgr => mgr.IsCreate == true ? 1 : 0),
                        isRead = g.Max(mgr => mgr.IsRead == true ? 1 : 0),
                        isUpdate = g.Max(mgr => mgr.IsUpdate == true ? 1 : 0),
                        isDelete = g.Max(mgr => mgr.IsDelete == true ? 1 : 0)
                    }).ToListAsync();

                // Combine permissions using Concat and GroupBy
                var combinedPermissions = userMenuPermissions
                    .Concat(groupPermissions)
                    .GroupBy(p => p.UserId)
                    .Select(g => new tblGetUsersWithPermissionByNavigationItemDto
                    {
                        Id = g.Key,
                        IsCreate = g.Any(p => p.isCreate == 1 ? true : false),
                        IsRead = g.Any(p => p.isRead == 1 ? true : false),
                        IsUpdate = g.Any(p => p.isUpdate == 1 ? true : false),
                        IsDelete = g.Any(p => p.isDelete == 1 ? true : false),
                        IsFromGroupCreate = groupPermissions.Any(gp => gp.UserId == g.Key && gp.isCreate == 1 ? true : false),
                        IsFromGroupRead = groupPermissions.Any(gp => gp.UserId == g.Key && gp.isRead == 1 ? true : false),
                        IsFromGroupUpdate = groupPermissions.Any(gp => gp.UserId == g.Key && gp.isUpdate == 1 ? true : false),
                        IsFromGroupDelete = groupPermissions.Any(gp => gp.UserId == g.Key && gp.isDelete == 1 ? true : false),
                    })
                    .Where(p => p.IsCreate || p.IsRead || p.IsUpdate || p.IsDelete)
                    .ToList();

                // Retrieve user details from TblUserInfo
                var userIds = combinedPermissions.Select(p => p.Id).Distinct().ToList();
                var userDetails = await _dbContext.TblUserInfo
                    .Where(u => userIds.Contains(u.IntUserId) && u.IsActive == true)
                    .Select(u => new
                    {
                        u.IntUserId,
                        u.StrUserName,
                        u.StrUserFullName,
                        u.StrUserEmail,
                        u.StrPhotoPath,
                        u.StrEmployeeId
                    })
                    .ToListAsync();

                // Map user details to the DTOs
                var result = combinedPermissions
                    .Where(p => userDetails.Any(u => u.IntUserId == p.Id))
                    .Select(p =>
                    {
                        var userDetail = userDetails.FirstOrDefault(u => u.IntUserId == p.Id);
                        if (userDetail != null)
                        {
                            p.UserName = userDetail.StrUserName;
                            p.UserFullName = userDetail.StrUserFullName;
                            p.UserEmail = userDetail.StrUserEmail;
                            p.PhotoPath = userDetail.StrPhotoPath;
                            p.EmployeeId = userDetail.StrEmployeeId;
                        }
                        return p;
                    }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<MessageResponseModel> AddSystemRolePermission(tblAddSystemRolePermissionDto sysRolePermissio)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var sysRole = await _dbContext.TblSystemUserRolePermission
                              .Where(sr => sr.IntSysRoleId == sysRolePermissio.SystemRoleId && sr.IntUserId == sysRolePermissio.UserId && sr.IsActive == true)
                              .FirstOrDefaultAsync();
                if (sysRole != null)
                {
                    mes.message = "This System Role Permission already exists.";
                    mes.statuscode = 409;
                    mes.success = false;
                }
                TblSystemUserRolePermission tblSystemUserRolePermission = new TblSystemUserRolePermission
                {
                    IntSysRoleId = sysRolePermissio.SystemRoleId,
                    IntUserId = sysRolePermissio.UserId,
                    IntUpdatedBy = sysRolePermissio.UpdatedBy,
                    IntCreatedBy = sysRolePermissio.UpdatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                };

                await _dbContext.TblSystemUserRolePermission.AddAsync(tblSystemUserRolePermission);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 201;
                mes.message = "System Role Permission added successfully.";

                return mes;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<tblGetSystemRolePermissionDto>> GetSystemRolePermission(long? sysRoleId)
        {
            try
            {
                var systemRoleQuery = await (from sr in _dbContext.TblSystemRoleName
                                             join srp in _dbContext.TblSystemUserRolePermission on sr.IntSysRoleId equals srp.IntSysRoleId
                                             join u in _dbContext.TblUserInfo on srp.IntUserId equals u.IntUserId
                                             join b in _dbContext.TblBusinessUnit on u.IntBusinessUnitId equals b.IntBusinessUnitId
                                             where (sysRoleId == 0 || sysRoleId == null || sr.IntSysRoleId == sysRoleId)
                                             && sr.IsActive == true
                                             && srp.IsActive == true
                                             && u.IsActive == true
                                             orderby srp.IntSystemUserRolePermissionId descending
                                             select new tblGetSystemRolePermissionDto
                                             {
                                                 SysRoleId = sr.IntSysRoleId,
                                                 SysRoleName = sr.StrSystemRoleName,
                                                 UserId = u.IntUserId,
                                                 UserName = u.StrUserName,
                                                 UserFullName = u.StrUserFullName,
                                                 UserEmail = u.StrUserEmail,
                                                 PhotoPath = u.StrPhotoPath,
                                                 EmployeeId = u.StrEmployeeId,
                                                 BusinessUnitName = b.StrCompanyName,

                                             }).ToListAsync();
                return systemRoleQuery;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<tblTotalUserMenuListDto>> GetUserPermissionList()
        {
            try
            {
                // Fetch all navigation items
                var navigationItems = await _dbContext.TblNavigationItem
                    .Where(n => n.IsActive == true)
                    .OrderBy(n => n.IntLabelSl)
                    .AsNoTracking()
                    .ToListAsync();

                var rootModules = navigationItems
                    .Where(n => n.IntParentId == null)
                    .ToDictionary(n => n.IntItemId, n => n.StrTitle);

                // Helper to get the root module name
                string GetRootModuleName(long itemId)
                {
                    var item = navigationItems.FirstOrDefault(n => n.IntItemId == itemId);
                    if (item == null || item.IntParentId == null)
                        return rootModules.TryGetValue(itemId, out var title) ? title : "";
                    return GetRootModuleName(item.IntParentId.Value);
                }

                // Recursive function to fetch navigation items
                Func<long?, List<TblNavigationItem>> getRecursiveNavItems = null;
                getRecursiveNavItems = parentId =>
                {
                    var items = navigationItems
                        .Where(n => n.IntParentId == parentId)
                        .ToList();

                    var childItems = new List<TblNavigationItem>();
                    foreach (var item in items)
                    {
                        childItems.Add(item);
                        childItems.AddRange(getRecursiveNavItems(item.IntItemId));
                    }
                    return childItems;
                };

                // Get all navigation items recursively
                var recursiveNavItems = getRecursiveNavItems(null);

                // User group-based permissions
                var groupUserCounts = await _dbContext.TblMenuGroupRow
                    .Where(mgr => mgr.IsActive == true &&
                        (mgr.IsCreate == true || mgr.IsRead == true || mgr.IsUpdate == true || mgr.IsDelete == true))
                    .GroupJoin(
                        _dbContext.TblUserGroupRow.Where(ug => ug.IsActive == true),
                        mgr => mgr.IntUserGroupHeaderId,
                        ug => ug.IntUserGroupHeaderId,
                        (mgr, userGroups) => new { mgr.IntNavigationItemId, Users = userGroups.Select(ug => ug.IntUserId).Distinct() }
                    )
                    .SelectMany(x => x.Users, (x, userId) => new { x.IntNavigationItemId, UserId = userId })
                    .GroupBy(x => x.IntNavigationItemId)
                    .Select(g => new
                    {
                        NavigationItemId = g.Key,
                        TotalUser = g.Select(x => x.UserId).Distinct().Count()
                    }).ToListAsync();

                // User-specific permissions
                var userMenuPermissions = await _dbContext.TblUserMenuPermission
                    .Where(ump => ump.IsActive == true &&
                        (ump.IsCreate == true || ump.IsRead == true || ump.IsUpdate == true || ump.IsDelete == true))
                    .GroupBy(ump => ump.IntNavigationItemId)
                    .Select(g => new
                    {
                        NavigationItemId = g.Key,
                        TotalUser = g.Select(ump => ump.IntUserId).Distinct().Count()
                    })
                    .ToListAsync();

                // Combine the user counts from both sources
                var combinedUserCounts = userMenuPermissions
                    .Union(groupUserCounts)
                    .GroupBy(x => x.NavigationItemId)
                    .Select(g => new
                    {
                        NavigationItemId = g.Key,
                        TotalUser = g.Sum(x => x.TotalUser)
                    })
                    .ToList();

                // Join recursive navigation items with user counts
                var result = recursiveNavItems
                    .Where(ni => ni.StrType == "item") // Only include "item" type navigation items
                    .GroupJoin(combinedUserCounts,
                        ni => ni.IntItemId,
                        userCounts => userCounts.NavigationItemId,
                        (ni, userCounts) => new { ni, TotalUser = userCounts.FirstOrDefault()?.TotalUser ?? 0 })
                    .Select(x => new tblTotalUserMenuListDto
                    {
                        Id = x.ni.IntItemId,
                        Module = GetRootModuleName(x.ni.IntItemId),
                        Item = x.ni.StrTitle,
                        Url = x.ni.StrUrl,
                        Icon = x.ni.StrIcon,
                        TotalUsers = x.TotalUser,
                        CreatedDate = x.ni.DteCreatedDate ?? DateTime.MinValue
                    })
                    //.OrderBy(x => x.Module)
                    //.ThenBy(x => x.Item)
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}