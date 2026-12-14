using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.INotificationRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class BookPlanRepository : IBookPlanRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        private readonly INotificationService _notificationService;
        public BookPlanRepository(ALFGRPDB dbContext, IUserLogService userLogService, INotificationService notificationService)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;
            _notificationService = notificationService;
        }

        public async Task<List<CommonDDLModel>> GetPreFinalizeBookCode(string? bookCode, long? businessUnitId)
        {
            try
            {
                List<CommonDDLModel> res = new List<CommonDDLModel>();

                res = await (from b in _dbContext.TblBookInfo
                             where
                             b.IntBookSourceId == 1 &&
                             (string.IsNullOrEmpty(bookCode) || b.StrBookCode.ToLower().Trim().Contains(bookCode.ToLower().Trim()))
                             && b.IsActive == true && b.IsPasting == false && b.IsProduction == false
                             && (!businessUnitId.HasValue || b.IntBusinessUnitId == businessUnitId || b.IntBusinessUnitId == 0 || b.IntBusinessUnitId == null)
                             
                             orderby b.DteUpdatedDate descending
                             select new CommonDDLModel
                             {
                                 id = b.IntBookId,
                                 label = b.StrBookCode
                             }).AsNoTracking().Take(20).ToListAsync();

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public async Task<List<CommonDDLModel>> GetTaskAssignUserList(long userId)
        {
            try
            {
                List<CommonDDLModel> allData = new List<CommonDDLModel>();

                //There Using Only for Book Task Assign User List with Group Code G004, G001, G002
                // Retrieve user group information
                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true && gr.IsGroupLeader == true
                                              && (gh.StrGroupCode == "G001" || gh.StrGroupCode == "G002" || gh.StrGroupCode == "G003")
                                        select new
                                        {
                                            UserId = gr.IntUserId,
                                            GroupHeaderId = gr.IntUserGroupHeaderId,
                                            GroupCode = gh.StrGroupCode
                                        }).ToListAsync();

                // Ensure we have at least one group for the user
                if (userGroups.Any())
                {
                    // Loop through each group the user is a leader of
                    foreach (var group in userGroups)
                    {
                        var groupCode = group.GroupCode;

                        // Perform different actions based on the group code
                        var data = await (from u in _dbContext.TblUserInfo
                                          join ug in _dbContext.TblUserGroupRow on u.IntUserId equals ug.IntUserId
                                          join gh in _dbContext.TblUserGroupHeader on ug.IntUserGroupHeaderId equals gh.IntUserGroupHeaderId
                                          where gh.StrGroupCode == groupCode && gh.IsActive == true && ug.IsActive == true && u.IntUserId != userId
                                          select new CommonDDLModel
                                          {
                                              id = u.IntUserId,
                                              label = u.StrUserFullName + " [" + u.StrEmployeeId + "]"
                                          }).ToListAsync();

                        allData.AddRange(data);
                    }
                }

                return allData;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> CreateBookPlan(tblCreateBookBookPlanHeaderDto bookPlan)
        {
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                // Check if the book plan already exists
                var existingBookPlan = await _dbContext.TblBookPlanHeader
                    .Where(x => x.StrBookCode == bookPlan.BookCode && x.IntBookPlanHeaderId == bookPlan.BookPlanHeaderId && x.IsActive == true)
                    .FirstOrDefaultAsync();

                if (existingBookPlan != null)
                {
                    // Create book plan rows and logs
                    List<TblBookPlanRow> bpr = new List<TblBookPlanRow>();
                    List<TblBookPlanRowLog> bprlog = new List<TblBookPlanRowLog>();

                    List<(long UserId, string Message)> notifications = new List<(long UserId, string Message)>();

                    foreach (var item in bookPlan.BookPlanTasks)
                    {
                        TblBookPlanRow newRow = new TblBookPlanRow
                        {
                            IntBookPlanHeaderId = existingBookPlan.IntBookPlanHeaderId,
                            IntBookPlanTaskId = item.BookPlanTaskId,
                            StrBookCode = existingBookPlan.StrBookCode,
                            IntAssigneeUserId = item.AssigneeUserId,
                            DteBookPlanStartTime = item.BookPlanStartTime,
                            DteBookPlanEndTime = item.BookPlanEndTime,
                            StrCurrentStatus = existingBookPlan.StrCurrentStatus,
                            IntBusinessUnitId = existingBookPlan.IntBusinessUnitId,
                            IsDone = false,
                            IsPause = false,
                            IsAccept = false,
                            IntUpdatedBy = bookPlan.UpdatedBy,
                            IntCreatedBy = bookPlan.UpdatedBy,
                            DteCreatedDate = DateTime.Now,
                            DteUpdatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true,
                            StrComment = item.Comment,
                        };

                        #region Notification
                        var taskName = await _dbContext.TblBookPlanTask.Where(t => t.IntBookPlanTaskId == item.BookPlanTaskId).Select(t => t.StrBookPlanTaskName).FirstOrDefaultAsync();
                        var bookinfo = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == bookPlan.BookCode && b.IsActive == true).FirstOrDefaultAsync();
                        string message = $"Task '{taskName}' for Book {bookinfo.StrBookNameEnglish} [{bookPlan.BookCode}].";
                        notifications.Add((item.AssigneeUserId, message));
                        #endregion


                        bpr.Add(newRow);

                    }
                    await _dbContext.TblBookPlanRow.AddRangeAsync(bpr);
                    await _dbContext.SaveChangesAsync();

                    await _notificationService.SendNotificationToUser(notifications, bookPlan.UpdatedBy);

                    foreach (var item in bpr)
                    {
                        bprlog.Add(new TblBookPlanRowLog
                        {
                            IntBookPlanRowId = item.IntBookPlanRowId,
                            IntBookPlanHeaderId = item.IntBookPlanHeaderId,
                            IntBookPlanTaskId = item.IntBookPlanTaskId,
                            StrBookCode = item.StrBookCode,
                            IntAssigneeUserId = item.IntAssigneeUserId,
                            StrCurrentStatus = item.StrCurrentStatus,
                            StrActionType = item.StrCurrentStatus,
                            IntBusinessUnitId = item.IntBusinessUnitId,
                            IsDone = item.IsDone,
                            IsPause = item.IsPause,
                            IsAccept = item.IsAccept,
                            IntUpdatedBy = item.IntUpdatedBy,
                            IntCreatedBy = item.IntCreatedBy,
                            DteCreatedDate = item.DteCreatedDate,
                            DteUpdatedDate = item.DteUpdatedDate,
                            IsActive = item.IsActive,
                            IsStatus = true,
                        });
                    }

                    await _dbContext.TblBookPlanRowLog.AddRangeAsync(bprlog);
                    await _dbContext.SaveChangesAsync();

                }
                else
                {
                    var prefix = bookPlan.BookCode[0];
                    var genaretedBookPlanId = await GenerateBookPlanId(prefix);
                    // Create new book plan header
                    TblBookPlanHeader bp = new TblBookPlanHeader
                    {
                        StrBookCode = bookPlan.BookCode,
                        StrPlanId = genaretedBookPlanId,
                        NumPlannedForma = bookPlan.PlannedForma,
                        IntBookSizeId = bookPlan.BookSizeId,
                        IntPlannedPage = bookPlan.PlannedPage,
                        IntPaperSizeId = bookPlan.PaperSizeId,
                        IntBusinessUnitId = bookPlan.BusinessUnitId,
                        StrCurrentStatus = "Assigned",
                        IsPasting = false,
                        IsProduction = false,
                        IntUpdatedBy = bookPlan.UpdatedBy,
                        IntCreatedBy = bookPlan.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                        IntBookSettingsId = bookPlan.BookSettingsId                       
                    };

                    await _dbContext.TblBookPlanHeader.AddAsync(bp);
                    await _dbContext.SaveChangesAsync();

                    // Create book plan rows and logs
                    List<TblBookPlanRow> bpr = new List<TblBookPlanRow>();
                    List<TblBookPlanRowLog> bprlog = new List<TblBookPlanRowLog>();

                    List<(long UserId, string Message)> notifications = new List<(long UserId, string Message)>();

                    foreach (var item in bookPlan.BookPlanTasks)
                    {
                        TblBookPlanRow newRow = new TblBookPlanRow
                        {
                            IntBookPlanHeaderId = bp.IntBookPlanHeaderId,
                            IntBookPlanTaskId = item.BookPlanTaskId,
                            StrBookCode = bookPlan.BookCode,
                            IntAssigneeUserId = item.AssigneeUserId,
                            DteBookPlanStartTime = item.BookPlanStartTime,
                            DteBookPlanEndTime = item.BookPlanEndTime,
                            StrCurrentStatus = bp.StrCurrentStatus,
                            IntBusinessUnitId = bp.IntBusinessUnitId,
                            IsDone = false,
                            IsPause = false,
                            IsAccept = false,
                            IntUpdatedBy = bookPlan.UpdatedBy,
                            IntCreatedBy = bookPlan.UpdatedBy,
                            DteCreatedDate = DateTime.Now,
                            DteUpdatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true,
                            StrComment = item.Comment,
                        };

                        #region Notification
                        var taskName = await _dbContext.TblBookPlanTask.Where(t => t.IntBookPlanTaskId == item.BookPlanTaskId).Select(t => t.StrBookPlanTaskName).FirstOrDefaultAsync();
                        var bookinfo = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == bookPlan.BookCode && b.IsActive == true).FirstOrDefaultAsync();
                        string message = $"Task '{taskName}' for Book {bookinfo.StrBookNameEnglish} [{bookPlan.BookCode}].";
                        notifications.Add((item.AssigneeUserId, message));
                        #endregion

                        bpr.Add(newRow);
                    }
                    await _dbContext.TblBookPlanRow.AddRangeAsync(bpr);
                    await _dbContext.SaveChangesAsync();

                    await _notificationService.SendNotificationToUser(notifications, bookPlan.UpdatedBy);

                    foreach (var item in bpr)
                    {
                        bprlog.Add(new TblBookPlanRowLog
                        {
                            IntBookPlanRowId = item.IntBookPlanRowId,
                            IntBookPlanHeaderId = item.IntBookPlanHeaderId,
                            IntBookPlanTaskId = item.IntBookPlanTaskId,
                            StrBookCode = item.StrBookCode,
                            IntAssigneeUserId = item.IntAssigneeUserId,
                            StrCurrentStatus = item.StrCurrentStatus,
                            StrActionType = item.StrCurrentStatus,
                            IntBusinessUnitId = item.IntBusinessUnitId,
                            IsDone = item.IsDone,
                            IsPause = item.IsPause,
                            IsAccept = item.IsAccept,
                            IntUpdatedBy = item.IntUpdatedBy,
                            IntCreatedBy = item.IntCreatedBy,
                            DteCreatedDate = item.DteCreatedDate,
                            DteUpdatedDate = item.DteUpdatedDate,
                            IsActive = item.IsActive,
                            IsStatus = true,
                        });
                    }

                    await _dbContext.TblBookPlanRowLog.AddRangeAsync(bprlog);
                    await _dbContext.SaveChangesAsync();

                }


                await transaction.CommitAsync();


                mes.message = "Book Plan Created Successfully";
                mes.success = true;
                mes.statuscode = 201;
                return mes;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookPlanTaskListDto>> GetBookPlanList(long? businessUnitId, long userId)
        {
            try
            {
                List<tblGetBookPlanTaskListDto> result = new List<tblGetBookPlanTaskListDto>();

                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true
                                              && (gh.StrGroupCode == "G001" || gh.StrGroupCode == "G002" || gh.StrGroupCode == "G003")
                                        select new { gr.IntUserId, gr.IsGroupLeader }).AsNoTracking().ToListAsync();

                if (!userGroups.Any())
                {
                    return result;
                }

                bool isGroupLeader = userGroups.Any(ug => ug.IsGroupLeader == true);

                var bookPlans = await (from bph in _dbContext.TblBookPlanHeader
                                       where bph.IsActive == true && (businessUnitId == 0 || businessUnitId == null || bph.IntBusinessUnitId == businessUnitId)
                                       join bs in _dbContext.TblBookSize on bph.IntBookSizeId equals bs.IntBookSizeId into bsJoin
                                       from bs in bsJoin.DefaultIfEmpty()
                                       join ps in _dbContext.TblPaperSize on bph.IntPaperSizeId equals ps.IntPaperSizeId into psJoin
                                       from ps in psJoin.DefaultIfEmpty()
                                       join bpr in _dbContext.TblBookPlanRow on bph.IntBookPlanHeaderId equals bpr.IntBookPlanHeaderId
                                       join b in _dbContext.TblBookInfo on bph.StrBookCode equals b.StrBookCode
                                       where bpr.IsActive == true && bpr.IsStatus == true && (isGroupLeader ? true && bpr.IsAccept == false : (bpr.IntAssigneeUserId == userId && bpr.IsAccept == false))
                                       join t in _dbContext.TblBookPlanTask on bpr.IntBookPlanTaskId equals t.IntBookPlanTaskId
                                       where t.IsActive == true
                                       join u in _dbContext.TblUserInfo on bpr.IntAssigneeUserId equals u.IntUserId
                                       where u.IsActive == true
                                       orderby bpr.IntBookPlanRowId descending
                                       group new { bph, bs, ps, bpr, t, u,b } by new
                                       {
                                           bph.IntBookPlanHeaderId,
                                           bph.StrBookCode,
                                           bph.StrPlanId,
                                           bph.NumPlannedForma,
                                           bph.IntBookSizeId,
                                           BookSize = bs.StrBookSizeDimensions,
                                           bph.IntPlannedPage,
                                           bph.IntPaperSizeId,
                                           PaperSize = ps.StrPaperSizeDimensions,
                                           bpr.DteUpdatedDate
                                       } into g
                                       select new
                                       {
                                           g.Key.IntBookPlanHeaderId,
                                           g.Key.StrBookCode,
                                           g.Key.StrPlanId,
                                           g.Key.NumPlannedForma,
                                           g.Key.IntBookSizeId,
                                           g.Key.BookSize,
                                           g.Key.IntPlannedPage,
                                           g.Key.IntPaperSizeId,
                                           g.Key.PaperSize,
                                           g.Key.DteUpdatedDate,
                                           BookPlanTasks = g.Select(x => new tblGetBookPlanRowDto
                                           {
                                               BookPlanRowId = x.bpr.IntBookPlanRowId,
                                               BookCode = x.bpr.StrBookCode,
                                               BookNameEnglish = x.b.StrBookNameEnglish,
                                               BookNameBangla = x.b.StrBookNameBangla,
                                               BookPlanTaskId = x.t.IntBookPlanTaskId,
                                               BookPlanTaskName = x.t.StrBookPlanTaskName,
                                               AssigneeUserId = x.bpr.IntAssigneeUserId,
                                               AssigneeUserName = isGroupLeader ? x.u.StrUserFullName : x.u.StrUserFullName,
                                               BookPlanStartTime = x.bpr.DteBookPlanStartTime,
                                               BookPlanEndTime = x.bpr.DteBookPlanEndTime,
                                               CurrentStatus = x.bpr.StrCurrentStatus,
                                               IsDone = x.bpr.IsDone,
                                               IsPause = x.bpr.IsPause,
                                               IsAccept = x.bpr.IsAccept,
                                               IsGroupLeader = isGroupLeader,
                                               Comment = x.bpr.StrComment
                                           }).ToList()
                                       }).OrderByDescending(u => u.DteUpdatedDate).AsNoTracking().ToListAsync();

                result = bookPlans.Select(bp => new tblGetBookPlanTaskListDto
                {
                    BookPlanHeaderId = bp.IntBookPlanHeaderId,
                    BookCode = bp.StrBookCode,
                    PlanId = bp.StrPlanId,
                    PlannedForma = bp.NumPlannedForma,
                    BookSizeId = bp.IntBookSizeId,
                    BookSize = bp.BookSize,
                    PlannedPage = bp.IntPlannedPage,
                    PaperSizeId = bp.IntPaperSizeId,
                    PaperSize = bp.PaperSize,
                    BookPlanTasks = bp.BookPlanTasks
                }).Where(bp => bp.BookPlanTasks.Any()).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookPlanTaskListDto>> GetBookPlanHistoryList(long? businessUnitId, long userId)
        {
            try
            {

                List<tblGetBookPlanTaskListDto> result = new List<tblGetBookPlanTaskListDto>();

                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true
                                              && (gh.StrGroupCode == "G001" || gh.StrGroupCode == "G002" || gh.StrGroupCode == "G003")
                                        select new { gr.IntUserId, gr.IsGroupLeader }).AsNoTracking().ToListAsync();

                if (!userGroups.Any())
                {
                    return result;
                }

                bool isGroupLeader = userGroups.Any(ug => ug.IsGroupLeader == true);

                var bookPlans = await (from bph in _dbContext.TblBookPlanHeader
                                       where bph.IsActive == true && (businessUnitId == 0 || businessUnitId == null || bph.IntBusinessUnitId == businessUnitId)
                                       join bs in _dbContext.TblBookSize on bph.IntBookSizeId equals bs.IntBookSizeId into bsJoin
                                       from bs in bsJoin.DefaultIfEmpty()
                                       join ps in _dbContext.TblPaperSize on bph.IntPaperSizeId equals ps.IntPaperSizeId into psJoin
                                       from ps in psJoin.DefaultIfEmpty()
                                       join bpr in _dbContext.TblBookPlanRow on bph.IntBookPlanHeaderId equals bpr.IntBookPlanHeaderId
                                       join b in _dbContext.TblBookInfo on bph.StrBookCode equals b.StrBookCode
                                       where bpr.IsActive == true && (isGroupLeader ? true && bpr.IsAccept == true || bpr.IsStatus == false : (bpr.IntAssigneeUserId == userId && bpr.IsAccept == true))
                                       join t in _dbContext.TblBookPlanTask on bpr.IntBookPlanTaskId equals t.IntBookPlanTaskId
                                       where t.IsActive == true
                                       join u in _dbContext.TblUserInfo on bpr.IntAssigneeUserId equals u.IntUserId
                                       where u.IsActive == true
                                       group new { bph, bs, ps, bpr, t, u,b } by new
                                       {
                                           bph.IntBookPlanHeaderId,
                                           bph.StrBookCode,
                                           bph.StrPlanId,
                                           bph.NumPlannedForma,
                                           bph.IntBookSizeId,
                                           BookSize = bs.StrBookSizeDimensions,
                                           bph.IntPlannedPage,
                                           bph.IntPaperSizeId,
                                           PaperSize = ps.StrPaperSizeDimensions,
                                           bpr.DteUpdatedDate
                                       } into g
                                       select new
                                       {
                                           g.Key.IntBookPlanHeaderId,
                                           g.Key.StrBookCode,
                                           g.Key.StrPlanId,
                                           g.Key.NumPlannedForma,
                                           g.Key.IntBookSizeId,
                                           g.Key.BookSize,
                                           g.Key.IntPlannedPage,
                                           g.Key.IntPaperSizeId,
                                           g.Key.PaperSize,
                                           g.Key.DteUpdatedDate,
                                           BookPlanTasks = g.Select(x => new tblGetBookPlanRowDto
                                           {
                                               BookPlanRowId = x.bpr.IntBookPlanRowId,
                                               BookCode = x.bpr.StrBookCode,
                                               BookNameEnglish = x.b.StrBookNameEnglish,
                                               BookNameBangla = x.b.StrBookNameBangla,
                                               BookPlanTaskId = x.t.IntBookPlanTaskId,
                                               BookPlanTaskName = x.t.StrBookPlanTaskName,
                                               AssigneeUserId = x.bpr.IntAssigneeUserId,
                                               AssigneeUserName = isGroupLeader ? x.u.StrUserFullName : x.u.StrUserFullName,
                                               BookPlanStartTime = x.bpr.DteBookPlanStartTime,
                                               BookPlanEndTime = x.bpr.DteBookPlanEndTime,
                                               CurrentStatus = x.bpr.StrCurrentStatus,
                                               IsDone = x.bpr.IsDone,
                                               IsPause = x.bpr.IsPause,
                                               IsAccept = x.bpr.IsAccept,
                                               IsGroupLeader = isGroupLeader,
                                               Comment = x.bpr.StrComment
                                           }).ToList()
                                       }).OrderByDescending(u => u.DteUpdatedDate).AsNoTracking().ToListAsync();


                result = bookPlans.Select(bp => new tblGetBookPlanTaskListDto
                {
                    BookPlanHeaderId = bp.IntBookPlanHeaderId,
                    BookCode = bp.StrBookCode,
                    PlanId = bp.StrPlanId,
                    PlannedForma = bp.NumPlannedForma,
                    BookSizeId = bp.IntBookSizeId,
                    BookSize = bp.BookSize,
                    PlannedPage = bp.IntPlannedPage,
                    PaperSizeId = bp.IntPaperSizeId,
                    PaperSize = bp.PaperSize,
                    BookPlanTasks = bp.BookPlanTasks
                }).Where(bp => bp.BookPlanTasks.Any()).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<tblGetBookPlanTaskListDto> GetBookPlanByCode(string bookCode)
        {
            try
            {
                tblGetBookPlanTaskListDto res = new tblGetBookPlanTaskListDto();


                var existBook = await _dbContext.TblBookPlanHeader.Where(b => b.StrBookCode == bookCode && b.IsActive == true && b.IsPasting == false).FirstOrDefaultAsync();

                if (existBook != null)
                {
                    res.BookPlanHeaderId = existBook.IntBookPlanHeaderId;
                    res.BookCode = existBook.StrBookCode;
                    res.PlanId = existBook.StrPlanId;
                    res.PlannedForma = existBook.NumPlannedForma;
                    res.BookSizeId = existBook.IntBookSizeId;
                    res.BookSize = await _dbContext.TblBookSize.Where(bz => bz.IntBookSizeId == existBook.IntBookSizeId && bz.IsActive == true).Select(bz => bz.StrBookSizeDimensions).FirstOrDefaultAsync();
                    res.PlannedPage = existBook.IntPlannedPage;
                    res.BookSettingsId = existBook.IntBookSettingsId ?? 0;
                    res.BookSettingsName = await _dbContext.TblBookSettings.Where(bs => bs.IntBookSettingsId == existBook.IntBookSettingsId && bs.IsActive == true).Select(bs => bs.StrBookSettingsName).FirstOrDefaultAsync();
                    res.PaperSizeId = existBook.IntPaperSizeId;
                    res.PaperSize = await _dbContext.TblPaperSize.Where(pz => pz.IntPaperSizeId == existBook.IntPaperSizeId && pz.IsActive == true).Select(pz => pz.StrPaperSizeDimensions).FirstOrDefaultAsync();
                    var bookPlanTasks = await (from bpr in _dbContext.TblBookPlanRow
                                                join b in _dbContext.TblBookInfo on bpr.StrBookCode equals b.StrBookCode
                                               where bpr.IntBookPlanHeaderId == existBook.IntBookPlanHeaderId && bpr.IsActive == true && bpr.IsStatus == true
                                               select new
                                               {
                                                   bpr,
                                                   b
                                               }).OrderByDescending(x => x.bpr.IntBookPlanRowId).AsNoTracking().ToListAsync();                                       
                    res.BookPlanTasks = bookPlanTasks.Select(task => new tblGetBookPlanRowDto
                    {
                        BookPlanRowId = task.bpr.IntBookPlanRowId,
                        BookCode = task.bpr.StrBookCode,
                        BookNameEnglish = task.b.StrBookNameEnglish,
                        BookNameBangla = task.b.StrBookNameBangla,
                        BookPlanTaskId = task.bpr.IntBookPlanTaskId,
                        BookPlanTaskName = _dbContext.TblBookPlanTask.Where(bt => bt.IntBookPlanTaskId == task.bpr.IntBookPlanTaskId).Select(bt => bt.StrBookPlanTaskName).FirstOrDefault(),
                        AssigneeUserId = task.bpr.IntAssigneeUserId,
                        AssigneeUserName = _dbContext.TblUserInfo.Where(t => t.IntUserId == task.bpr.IntAssigneeUserId && t.IsActive == true).Select(bt => bt.StrUserFullName).FirstOrDefault(),
                        BookPlanStartTime = task.bpr.DteBookPlanStartTime,
                        BookPlanEndTime = task.bpr.DteBookPlanEndTime,
                        CurrentStatus = task.bpr.StrCurrentStatus,
                        IsDone = task.bpr.IsDone,
                        IsPause = task.bpr.IsPause,
                        IsAccept = task.bpr.IsAccept,
                        Comment = task.bpr.StrComment,
                    }).ToList();
                }

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblSubTaskLogDto>> GetBookPlanTaskLogs(long BookPlanTaskId, string bookCode, long BookPlanRowId)
        {
            try
            {
                var query = await _dbContext.TblBookPlanRowLog
                                .Where(l => l.IntBookPlanTaskId == BookPlanTaskId &&
                                            l.IntBookPlanRowId == BookPlanRowId &&
                                            l.StrBookCode == bookCode &&
                                            l.IsActive == true)
                                .OrderBy(l => l.DteCreatedDate)
                                .Select(l => new
                                {
                                    l.IntBookPlanRowLogId,
                                    l.IntCreatedBy,
                                    l.IntUpdatedBy,
                                    l.DteCreatedDate,
                                    l.StrCurrentStatus,
                                    l.StrActionType,
                                    l.StrPauseReason,
                                    l.IsAccept,
                                    l.IsStatus
                                }).AsNoTracking().ToListAsync();

                var result = new List<tblSubTaskLogDto>();
                for (int i = 0; i < query.Count; i++)
                {
                    var current = query[i];
                    var next = i < query.Count - 1 ? query[i + 1] : null;
                    var previous = i > 0 ? query[i - 1] : null;

                    // Skip this item if its status is "Accept" or "Delete"
                    if (current.IsAccept == true || current.IsStatus == false)
                    {
                        continue;
                    }

                    var reviewerId = next != null && next.IntCreatedBy != 0
                        ? next.IntCreatedBy
                        : current.IntCreatedBy;

                    var reviewedBy = await _dbContext.TblUserInfo
                        .Where(u => u.IntUserId == reviewerId)
                        .Select(u => u.StrUserFullName)
                        .FirstOrDefaultAsync();

                    var dto = new tblSubTaskLogDto
                    {
                        Id = (int)current.IntBookPlanRowLogId,
                        ReviewedDate = next?.DteCreatedDate ?? current.DteCreatedDate.Value,
                        CurrentStatus = current.StrCurrentStatus ?? string.Empty,
                        NextStatus = current.IsAccept == true ? current.StrCurrentStatus : next?.StrCurrentStatus ?? "Ongoing",
                        Remarks = current.StrActionType ?? string.Empty
                    };

                    // Update remarks logic
                    if (next != null && next.StrPauseReason != null)
                    {
                        dto.ReviewedBy = reviewedBy ?? "TBD";
                        dto.Remarks = $"{next.StrActionType} - {next.StrPauseReason}";
                    }
                    else if (next != null)
                    {
                        dto.ReviewedBy = reviewedBy ?? "TBD";
                        dto.Remarks = next.StrActionType ?? "TBD";
                    }
                    else
                    {
                        dto.ReviewedBy = "TBD";
                        dto.Remarks = "TBD";
                    }

                    // Calculate processing time
                    if (next != null)
                    {
                        TimeSpan duration = next.DteCreatedDate.Value - current.DteCreatedDate.Value;
                        dto.ProcessingTime = FormatDuration(duration);
                    }
                    else
                    {
                        TimeSpan duration = DateTime.Now - current.DteCreatedDate.Value;
                        dto.ProcessingTime = FormatDuration(duration);
                    }

                    result.Add(dto);
                }

                return result.OrderByDescending(r => r.Id).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private async Task<string> GenerateBookPlanId(char prefix)
        {
            prefix = char.ToUpper(prefix);
            var newPrefix = $"{prefix}BP";

            var currentYear = DateTime.Now.Year % 100;
            var currentMonth = DateTime.Now.Month;

            string lastWorkOrder = null;
            try
            {
                lastWorkOrder = await _dbContext.TblBookPlanHeader
                    .FromSqlRaw($"SELECT TOP 1 StrPlanId FROM rnd.TblBookPlanHeader WITH (UPDLOCK) " +
                                $"WHERE StrPlanId LIKE '{newPrefix}{currentYear:D2}{currentMonth:D2}%' " +
                                $"ORDER BY StrPlanId DESC")
                    .Select(wo => wo.StrPlanId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error querying the database: {ex.Message}");
            }
            int nextOrderNumber = 1;
            if (!string.IsNullOrEmpty(lastWorkOrder))
            {
                if (lastWorkOrder.Length >= 9 && int.TryParse(lastWorkOrder.Substring(8), out int lastOrderNumber))
                {
                    nextOrderNumber = lastOrderNumber + 1;
                }
                else
                {
                    Console.WriteLine($"Unexpected work order format: {lastWorkOrder}");
                }
            }
            // Format the new sub task as PREFIX + YYMM + 3-digit sequence number
            string newWorkOrderNo = $"{newPrefix}{currentYear:D2}{currentMonth:D2}{nextOrderNumber:D3}";

            return newWorkOrderNo;
        }

        #region UpdateBookPlan

        public async Task<MessageResponseModel> UpdateBookPlanTaskStatus(tblUpdateBookPlanTaskStatusDto bookPlanStatus)
        {
            try
            {
                var bookPlanRow = await _dbContext.TblBookPlanRow.FirstOrDefaultAsync(x => x.IntBookPlanRowId == bookPlanStatus.BookPlanRowId && x.StrBookCode == bookPlanStatus.BookCode && x.IsActive == true);

                if (bookPlanRow == null)
                {
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 404,
                        message = "Book plan task not found."
                    };
                }

                // Update TblBookPlanRow
                /*                bookPlanRow.IsDone = bookPlanStatus.IsDone ?? bookPlanRow.IsDone;
                bookPlanRow.IsPause = bookPlanStatus.IsPause ?? bookPlanRow.IsPause;
                bookPlanRow.IsAccept = bookPlanStatus.IsAccept ?? bookPlanRow.IsAccept;
                bookPlanRow.IsActive = bookPlanStatus.IsActive ?? bookPlanRow.IsActive;
                bookPlanRow.IntUpdatedBy = bookPlanStatus.UpdatedBy;
                bookPlanRow.DteUpdatedDate = DateTime.Now;

                var bookPlanRowLog = new TblBookPlanRowLog
                {
                    IntBookPlanRowId = bookPlanRow.IntBookPlanRowId,
                    IntBookPlanHeaderId = bookPlanRow.IntBookPlanHeaderId,
                    IntBookPlanTaskId = bookPlanRow.IntBookPlanTaskId,
                    StrBookCode = bookPlanRow.StrBookCode,
                    IntAssigneeUserId = bookPlanRow.IntAssigneeUserId,
                    StrCurrentStatus = bookPlanRow.StrCurrentStatus,
                    StrActionType = bookPlanStatus.ActionType,
                    StrPauseReason = bookPlanStatus.PauseReason,
                    IsDone = bookPlanRow.IsDone,
                    IsPause = bookPlanRow.IsPause,
                    IsAccept = bookPlanRow.IsAccept,
                    IntBusinessUnitId = bookPlanRow.IntBusinessUnitId,
                    IntUpdatedBy = bookPlanStatus.UpdatedBy,
                    IntCreatedBy = bookPlanRow.IntCreatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = bookPlanRow.IsActive
                };

                _dbContext.TblBookPlanRowLog.Add(bookPlanRowLog);*/

                MessageResponseModel result;

                switch (bookPlanStatus.ActionType?.ToLower())
                {
                    case "done":
                        result = await DoneTask(bookPlanStatus, bookPlanRow);
                        break;
                    case "pause":
                        result = await PauseTask(bookPlanStatus, bookPlanRow);
                        break;
                    case "resume":
                        result = await ResumeTask(bookPlanStatus, bookPlanRow);
                        break;
                    case "accept":
                        result = await AcceptTask(bookPlanStatus, bookPlanRow);
                        break;
                    case "deny":
                        result = await DenyTask(bookPlanStatus, bookPlanRow);
                        break;
                    case "delete":
                        result = await DeleteTask(bookPlanStatus, bookPlanRow);
                        break;
                    default:
                        result = new MessageResponseModel
                        {
                            success = false,
                            statuscode = 400,
                            message = "Invalid action."
                        };
                        break;
                }

                if (result.success)
                {
                    await _dbContext.SaveChangesAsync();
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private TblBookPlanRowLog CreateBookPlanTaskLog(TblBookPlanRow bookPlanRow, string actionType, tblUpdateBookPlanTaskStatusDto status)
        {
            return new TblBookPlanRowLog
            {
                IntBookPlanRowId = bookPlanRow.IntBookPlanRowId,
                IntBookPlanHeaderId = bookPlanRow.IntBookPlanHeaderId,
                IntBookPlanTaskId = bookPlanRow.IntBookPlanTaskId,
                StrBookCode = bookPlanRow.StrBookCode,
                IntAssigneeUserId = bookPlanRow.IntAssigneeUserId,
                StrCurrentStatus = bookPlanRow.StrCurrentStatus,
                StrActionType = actionType,
                StrPauseReason = status.PauseReason,
                IsDone = bookPlanRow.IsDone,
                IsPause = bookPlanRow.IsPause,
                IsAccept = bookPlanRow.IsAccept,
                IntBusinessUnitId = bookPlanRow.IntBusinessUnitId,
                IntUpdatedBy = status.UpdatedBy,
                IntCreatedBy = status.UpdatedBy,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = bookPlanRow.IsActive
            };
        }
        private async Task<MessageResponseModel> DoneTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            bool allSubtasksAccepted = await AreAllSubtasksAccepted(bookPlanRow.StrBookCode, bookPlanRow.IntBookPlanTaskId);
            if (!allSubtasksAccepted)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "Cannot done. Not all subtasks are accepted."
                };
            }

            bookPlanRow.IsDone = true;
            bookPlanRow.StrCurrentStatus = "Done";
            bookPlanRow.IntUpdatedBy = status.UpdatedBy;
            bookPlanRow.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var TaskLog = CreateBookPlanTaskLog(bookPlanRow, "done", status);
            _dbContext.TblBookPlanRowLog.Add(TaskLog);



            //await _dbContext.SaveChangesAsync();

            //bookPlanRow.IsDone = true;
            //bookPlanRow.StrCurrentStatus = "Done";
            return new MessageResponseModel { success = true, statuscode = 200, message = "Task marked as done." };
        }
        private async Task<MessageResponseModel> AcceptTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            bool allSubtasksAccepted = await AreAllSubtasksAccepted(bookPlanRow.StrBookCode, bookPlanRow.IntBookPlanTaskId);
            if (!allSubtasksAccepted)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "Cannot accept. Not all subtasks are accepted."
                };
            }

            bookPlanRow.IsAccept = true;
            //bookPlanSubTask.IsDone = true;
            bookPlanRow.StrCurrentStatus = "Accepted";
            bookPlanRow.IntUpdatedBy = status.UpdatedBy;
            bookPlanRow.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var TaskLog = CreateBookPlanTaskLog(bookPlanRow, "accept", status);
            _dbContext.TblBookPlanRowLog.Add(TaskLog);

            //await _dbContext.SaveChangesAsync();

            //bookPlanRow.IsAccept = true;
            //bookPlanRow.StrCurrentStatus = "Accepted";
            return new MessageResponseModel { success = true, statuscode = 200, message = "Task accepted." };
        }
        private async Task<bool> AreAllSubtasksAccepted(string bookCode, long bookPlanTaskId)
        {
            var bookPlanSubtasks = await _dbContext.TblBookPlanRowSubTask
                .Where(x => x.StrBookCode == bookCode && x.IntBookPlanTaskId == bookPlanTaskId && x.IsActive == true && x.IsStatus == true).AsNoTracking().ToListAsync();

            var workOrderSubtasks = await _dbContext.TblWorkOrderSubTask
                .Where(x => x.StrBookCode == bookCode && x.IntBookPlanTaskId == bookPlanTaskId && x.IsActive == true && x.IsStatus == true).AsNoTracking().ToListAsync();

            bool allBookPlanSubtasksAccepted = bookPlanSubtasks.All(t => t.IsAccept == true);
            bool allWorkOrderSubtasksAccepted = workOrderSubtasks.All(t => t.IsAccept == true);

            return allBookPlanSubtasksAccepted && allWorkOrderSubtasksAccepted;
        }
        private async Task<MessageResponseModel> PauseTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            bookPlanRow.IsPause = true;
            bookPlanRow.StrCurrentStatus = "Paused";
            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var taskLog = CreateBookPlanTaskLog(bookPlanRow, "pause", status);
            _dbContext.TblBookPlanRowLog.Add(taskLog);

            var subtasks = await _dbContext.TblBookPlanRowSubTask
               .Where(x => x.StrBookCode == bookPlanRow.StrBookCode &&
                           x.IntBookPlanTaskId == bookPlanRow.IntBookPlanTaskId &&
                           x.IsActive == true &&
                           (x.IsAccept == false || x.IsStatus == true) &&
                           x.IsPause == false)
               .ToListAsync();

            var workOrderSubtasks = await _dbContext.TblWorkOrderSubTask
                .Where(x => x.StrBookCode == bookPlanRow.StrBookCode &&
                            x.IntBookPlanTaskId == bookPlanRow.IntBookPlanTaskId &&
                            x.IsActive == true &&
                            (x.IsAccept == false || x.IsStatus == true) &&
                            x.IsPause == false)
                .ToListAsync();

            if (subtasks.Any())
            {
                foreach (var subtask in subtasks)
                {
                    subtask.IsPause = true;
                    subtask.IsDone = false;
                    subtask.IsInprogress = false;
                    subtask.StrCurrentStatus = "Paused";

                    var subtaskLog = new TblBookPlanRowSubTaskLog
                    {
                        IntBookPlanRowSubTaskId = subtask.IntBookPlanRowSubTaskId,
                        IntBookPlanHeaderId = subtask.IntBookPlanHeaderId,
                        IntBookPlanTaskId = subtask.IntBookPlanTaskId,
                        IntBookPlanSubTaskId = subtask.IntBookPlanSubTaskId,
                        StrBookCode = subtask.StrBookCode,
                        IntSubTaskAssigneeUserId = subtask.IntSubTaskAssigneeUserId,
                        NumAssignAmount = subtask.NumAssignAmount,
                        IntBookPlanUnitId = subtask.IntBookPlanUnitId,
                        StrCurrentStatus = subtask.StrCurrentStatus,
                        StrActionType = "Pause",
                        StrPauseReason = status.PauseReason,
                        IsDone = subtask.IsDone,
                        IsPause = subtask.IsPause,
                        IsAccept = subtask.IsAccept,
                        IntUpdatedBy = status.UpdatedBy,
                        IntCreatedBy = subtask.IntCreatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                    };

                    _dbContext.TblBookPlanRowSubTaskLog.Add(subtaskLog);
                    var subtaskReport = CreateSubtaskReport(subtask, status.UpdatedBy);
                    _dbContext.TblSubTaskProgressReport.Add(subtaskReport);
                }
            }

            if (workOrderSubtasks.Any())
            {
                foreach (var workOrderSubtask in workOrderSubtasks)
                {
                    workOrderSubtask.IsPause = true;
                    workOrderSubtask.IsDone = false;
                    workOrderSubtask.StrCurrentStatus = "Paused";

                    var workOrderSubtaskLog = new TblWorkOrderSubTaskLog
                    {
                        IntWorkOrderSubTaskId = workOrderSubtask.IntWorkOrderSubTaskId,
                        StrWorkOrderNo = workOrderSubtask.StrWorkOrderNo,
                        IntBookPlanHeaderId = workOrderSubtask.IntBookPlanHeaderId,
                        IntBookPlanRowId = workOrderSubtask.IntBookPlanRowId,
                        IntBookPlanTaskId = workOrderSubtask.IntBookPlanTaskId,
                        IntBookPlanSubTaskId = workOrderSubtask.IntBookPlanSubTaskId,
                        StrBookCode = workOrderSubtask.StrBookCode,
                        IntSubTaskAssigneeUserId = workOrderSubtask.IntSubTaskAssigneeUserId,
                        NumAssignAmount = workOrderSubtask.NumAssignAmount,
                        NumReceivedAmount = workOrderSubtask.NumReceivedAmount,
                        IntBookPlanUnitId = workOrderSubtask.IntBookPlanUnitId,
                        StrCurrentStatus = workOrderSubtask.StrCurrentStatus,
                        StrActionType = "Pause",
                        StrPauseReason = status.PauseReason,
                        IsDone = workOrderSubtask.IsDone,
                        IsPause = workOrderSubtask.IsPause,
                        IsAccept = workOrderSubtask.IsAccept,
                        IntUpdatedBy = status.UpdatedBy,
                        IntCreatedBy = workOrderSubtask.IntCreatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                        IsStatus = workOrderSubtask.IsStatus,
                    };

                    _dbContext.TblWorkOrderSubTaskLog.Add(workOrderSubtaskLog);
                }
            }

            await _dbContext.SaveChangesAsync();
            return new MessageResponseModel { success = true, statuscode = 200, message = "Task paused." };
        }
        private async Task<MessageResponseModel> ResumeTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            //bookPlanRow.IsPause = false;
            //bookPlanRow.StrCurrentStatus = "Assigned";
            bookPlanRow.IsPause = false;
            bookPlanRow.IsDone = false;
            bookPlanRow.IsAccept = false;
            bookPlanRow.StrCurrentStatus = "Assigned";
            bookPlanRow.IntUpdatedBy = status.UpdatedBy;
            bookPlanRow.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var TaskLog = CreateBookPlanTaskLog(bookPlanRow, "resume", status);
            _dbContext.TblBookPlanRowLog.Add(TaskLog);

            return new MessageResponseModel { success = true, statuscode = 200, message = "Task resumed." };
        }
        private async Task<MessageResponseModel> DenyTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            //bookPlanRow.IsAccept = false;
            //bookPlanRow.IsDone = false;
            //bookPlanRow.IsPause = false;
            //bookPlanRow.StrCurrentStatus = "Assigned";

            bookPlanRow.IsAccept = false;
            bookPlanRow.IsDone = false;
            bookPlanRow.IsPause = false;
            bookPlanRow.StrCurrentStatus = "Assigned";
            bookPlanRow.IntUpdatedBy = status.UpdatedBy;
            bookPlanRow.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var TaskLog = CreateBookPlanTaskLog(bookPlanRow, "deny", status);
            _dbContext.TblBookPlanRowLog.Add(TaskLog);

            return new MessageResponseModel { success = true, statuscode = 200, message = "Task denied." };
        }
        private async Task<MessageResponseModel> DeleteTask(tblUpdateBookPlanTaskStatusDto status, TblBookPlanRow bookPlanRow)
        {
            var subtasks = await _dbContext.TblBookPlanRowSubTask
              .Where(x => x.StrBookCode == bookPlanRow.StrBookCode && x.IntBookPlanTaskId == bookPlanRow.IntBookPlanTaskId && x.IsActive == true && x.IsStatus == true).ToListAsync();

            if (subtasks.Any())
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "Cannot delete. Subtasks are assigned."
                };
            }

            //bookPlanRow.IsAccept = false;
            //bookPlanRow.IsDone = false;
            //bookPlanRow.IsPause = false;
            //bookPlanRow.StrCurrentStatus = "Deleted";

            bookPlanRow.IsStatus = false;
            bookPlanRow.StrCurrentStatus = "Deleted";
            bookPlanRow.IntUpdatedBy = status.UpdatedBy;
            bookPlanRow.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRow.Update(bookPlanRow);

            var TaskLog = CreateBookPlanTaskLog(bookPlanRow, "delete", status);
            _dbContext.TblBookPlanRowLog.Add(TaskLog);

            return new MessageResponseModel { success = true, statuscode = 200, message = "Task delete." };
        }


        #endregion

        public async Task<List<CommonDDLModel>> GetSubTaskAssignUserList(long userId)
        {
            try
            {
                List<CommonDDLModel> allData = new List<CommonDDLModel>();

                //There Using Only for Book Task Assign User List with Group Code G004, G001, G002
                // Retrieve user group information
                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true && gr.IsGroupLeader == true
                                              && (gh.StrGroupCode == "G004" || gh.StrGroupCode == "G005" || gh.StrGroupCode == "G006"
                                              || gh.StrGroupCode == "G007" || gh.StrGroupCode == "G008" || gh.StrGroupCode == "G009"
                                              || gh.StrGroupCode == "G010" || gh.StrGroupCode == "G011" || gh.StrGroupCode == "G012"
                                              || gh.StrGroupCode == "G013" || gh.StrGroupCode == "G014" || gh.StrGroupCode == "G015"
                                              || gh.StrGroupCode == "G016" || gh.StrGroupCode == "G017" || gh.StrGroupCode == "G018"
                                              || gh.StrGroupCode == "G019" || gh.StrGroupCode == "G020" || gh.StrGroupCode == "G021")
                                        select new
                                        {
                                            UserId = gr.IntUserId,
                                            GroupHeaderId = gr.IntUserGroupHeaderId,
                                            GroupCode = gh.StrGroupCode
                                        }).ToListAsync();

                // Ensure we have at least one group for the user
                if (userGroups.Any())
                {
                    // Loop through each group the user is a leader of
                    foreach (var group in userGroups)
                    {
                        var groupCode = group.GroupCode;

                        // Perform different actions based on the group code
                        var data = await (from u in _dbContext.TblUserInfo
                                          join ug in _dbContext.TblUserGroupRow on u.IntUserId equals ug.IntUserId
                                          join gh in _dbContext.TblUserGroupHeader on ug.IntUserGroupHeaderId equals gh.IntUserGroupHeaderId
                                          where gh.StrGroupCode == groupCode && gh.IsActive == true && ug.IsActive == true //&& u.IntUserId != userId
                                          select new CommonDDLModel
                                          {
                                              id = u.IntUserId,
                                              label = u.StrUserFullName + " [" + u.StrEmployeeId + "]"
                                          }).ToListAsync();

                        allData.AddRange(data);
                    }
                }

                return allData;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetSubTaskBookListDto>> GetSubTaskBookList(long userId)
        {
            try
            {
                List<tblGetSubTaskBookListDto> res = new List<tblGetSubTaskBookListDto>();

                // Retrieve user group information
                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId
                                              && gh.IsActive == true
                                              && gr.IsActive == true
                                              && gr.IsGroupLeader == true
                                              && (gh.StrGroupCode == "G004" || gh.StrGroupCode == "G005" || gh.StrGroupCode == "G006"
                                              || gh.StrGroupCode == "G007" || gh.StrGroupCode == "G008" || gh.StrGroupCode == "G009"
                                              || gh.StrGroupCode == "G010" || gh.StrGroupCode == "G011" || gh.StrGroupCode == "G012"
                                              || gh.StrGroupCode == "G013" || gh.StrGroupCode == "G014" || gh.StrGroupCode == "G015"
                                              || gh.StrGroupCode == "G016" || gh.StrGroupCode == "G017" || gh.StrGroupCode == "G018"
                                              || gh.StrGroupCode == "G019" || gh.StrGroupCode == "G020" || gh.StrGroupCode == "G021")
                                        select new
                                        {
                                            UserId = gr.IntUserId,
                                            GroupHeaderId = gr.IntUserGroupHeaderId,
                                            GroupCode = gh.StrGroupCode
                                        }).ToListAsync();

                // Assign Task book list
                if (userGroups.Any())
                {
                    res = await (from bph in _dbContext.TblBookPlanHeader
                                 join bpr in _dbContext.TblBookPlanRow on bph.IntBookPlanHeaderId equals bpr.IntBookPlanHeaderId
                                 join u in _dbContext.TblUserInfo on bpr.IntAssigneeUserId equals u.IntUserId
                                 join b in _dbContext.TblBookInfo on bph.StrBookCode equals b.StrBookCode
                                 join bu in _dbContext.TblBusinessUnit on b.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                                 from bu in buGroup.DefaultIfEmpty()
                                 join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bmGroup
                                 from bm in bmGroup.DefaultIfEmpty()
                                 join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into psGroup
                                 from ps in psGroup.DefaultIfEmpty()
                                 join bc in _dbContext.TblBookClass on b.IntBookClassId equals bc.IntBookClassId into bcGroup
                                 from bc in bcGroup.DefaultIfEmpty()
                                 join bcat in _dbContext.TblBookCategory on b.IntBookCategoryId equals bcat.IntBookCategoryId into bcatGroup
                                 from bcat in bcatGroup.DefaultIfEmpty()
                                 join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into btGroup
                                 from bt in btGroup.DefaultIfEmpty()
                                 join e in _dbContext.TblYear on b.IntEditionYearId equals e.IntYearId into eGroup
                                 from e in eGroup.DefaultIfEmpty()
                                 join ey in _dbContext.TblYear on b.IntExamYearId equals ey.IntYearId into eyGroup
                                 from ey in eyGroup.DefaultIfEmpty()
                                 join s in _dbContext.TblSubject on b.IntSubjectId equals s.IntSubjectId into sGroup
                                 from s in sGroup.DefaultIfEmpty()
                                 join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into pGroup
                                 from p in pGroup.DefaultIfEmpty()
                                 join part in _dbContext.TblPart on b.IntPartId equals part.IntPartId into partGroup
                                 from part in partGroup.DefaultIfEmpty()
                                 join v in _dbContext.TblVolume on b.IntVolumeId equals v.IntVolumeId into vGroup
                                 from v in vGroup.DefaultIfEmpty()
                                 join o in _dbContext.TblBookOption on b.IntBookOptionId equals o.IntBookOptionId into oGroup
                                 from o in oGroup.DefaultIfEmpty()
                                 join rnd in _dbContext.TblRnDsection on b.IntRnDsectionId equals rnd.IntRnDsectionId into rndGroup
                                 from rnd in rndGroup.DefaultIfEmpty()
                                 join bs in _dbContext.TblBookGroup on b.IntBookGroupId equals bs.IntBookGroupId into bsGroup
                                 from bs in bsGroup.DefaultIfEmpty()
                                 join pro in _dbContext.TblProject on b.IntSubProjectId equals pro.IntProjectId into proGroup
                                 from pro in proGroup.DefaultIfEmpty()
                                 join bonus in _dbContext.TblBonusCategory on b.IntBonusCategoryId equals bonus.IntBonusCategoryId into bonusGroup
                                 from bonus in bonusGroup.DefaultIfEmpty()
                                 where u.IsActive == true
                                       && bph.IsActive == true
                                       && bpr.IsActive == true && bpr.IsStatus == true
                                       && b.IsActive == true
                                       && bpr.IsDone == false
                                       && bpr.IntAssigneeUserId == userId
                                 group new { b, bu, bm, ps, bc, bcat, bt, e, ey, s, p, part, v, o, rnd, bs, pro, bonus, bph, bpr } by bph.StrBookCode into bookGroup
                                 select new tblGetSubTaskBookListDto
                                 {
                                     id = bookGroup.First().b.IntBookId,
                                     label = bookGroup.Key,
                                     PlanId = bookGroup.First().bph.StrPlanId,
                                     BookPlanHeaderId = bookGroup.First().bph.IntBookPlanHeaderId,
                                     BookPlanRowId = bookGroup.First().bpr.IntBookPlanRowId,
                                     BookPlanTaskId = bookGroup.First().bpr.IntBookPlanTaskId,
                                     BookInfo = new SubTaskBookInfoDto
                                     {
                                         BookId = bookGroup.First().b.IntBookId,
                                         BookNameEnglish = bookGroup.First().b.StrBookNameEnglish,
                                         BookNameBangla = bookGroup.First().b.StrBookNameBangla,
                                         BookCode = bookGroup.First().b.StrBookCode,
                                         MainBookCode = bookGroup.First().b.StrMainBookCode,
                                         OldBookCode = bookGroup.First().b.StrOldBookCode,
                                         BusinessUnitName = bookGroup.First().bu.StrCompanyName,
                                         BookOptionName = bookGroup.First().o.StrEditionTypeName,
                                         BookModeName = bookGroup.First().bm.StrBookModeName,
                                         RnDsectionName = bookGroup.First().rnd.StrRnDsectionName,
                                         SubProjectNameEnglish = bookGroup.First().pro.StrProjectNameEnglish,
                                         SubProjectNameBangla = bookGroup.First().pro.StrProjectNameBangla,
                                         BookGroupName = bookGroup.First().bs.StrBookGroupName,
                                         PrintColor = bookGroup.First().b.IntPrintColor,
                                         ProjectSeriesName = bookGroup.First().ps.StrProjectSeriesName,
                                         BookClassName = bookGroup.First().bc.StrBookClassName,
                                         BookCategoryName = bookGroup.First().bcat.StrBookCategoryName,
                                         BookTypeName = bookGroup.First().bt.StrBookTypeName,
                                         EditionVersion = bookGroup.First().b.IntEditionVersion,
                                         Edition = bookGroup.First().e.StrYearNameEnglish,
                                         ExamYear = bookGroup.First().ey.StrYearNameEnglish,
                                         SubjectName = bookGroup.First().s.StrSubjectName,
                                         PaperName = bookGroup.First().p.StrPaperName,
                                         PartName = bookGroup.First().part.StrPartName,
                                         VolumeName = bookGroup.First().v.StrVolumeName,
                                         BonusCategoryName = bookGroup.First().bonus.StrBonusCategoryName,
                                         PublisherId = bookGroup.First().b.IntPublisherId,
                                         CountryId = bookGroup.First().b.IntCountryId ?? 0,
                                         BookSourceId = bookGroup.First().b.IntBookSourceId
                                     }
                                 }).AsNoTracking().ToListAsync();
                }

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<DropdownOptionModel>> GetSubTaskList(string bookCode, long userId)
        {
            try
            {
                List<DropdownOptionModel> res = new List<DropdownOptionModel>();

                res = await (from header in _dbContext.TblBookPlanHeader
                             join row in _dbContext.TblBookPlanRow on header.IntBookPlanHeaderId equals row.IntBookPlanHeaderId
                             join subTask in _dbContext.TblBookPlanSubTask on row.IntBookPlanTaskId equals subTask.IntBookPlanTaskId
                             where header.StrBookCode == bookCode
                                 && header.IsActive == true && header.IsPasting == false && row.IsActive == true
                                 && row.IntAssigneeUserId == userId && row.IsAccept == false && row.IsPause == false && row.IsStatus == true
                                 && subTask.IsActive == true
                             group subTask by new { subTask.IntBookPlanSubTaskId, subTask.StrBookPlanSubTaskName, subTask.IntBookPlanTaskId } into g
                             select new DropdownOptionModel
                             {
                                 id = g.Key.IntBookPlanSubTaskId,
                                 label = g.Key.StrBookPlanSubTaskName,
                                 code= g.Key.IntBookPlanTaskId
                             }).AsNoTracking().ToListAsync();



                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<MessageResponseModel> CreateBookPlanSubTask(tblCreateBookPlanSubTaskDto bookPlanSubTask)
        {
            try
            {
                if (bookPlanSubTask == null || bookPlanSubTask.BookPlanSubTasks == null || !bookPlanSubTask.BookPlanSubTasks.Any())
                {
                    return new MessageResponseModel
                    {
                        message = "Invalid input data.",
                        success = false,
                        statuscode = 400
                    };
                }

                List<(long UserId, string Message)> notifications = new List<(long UserId, string Message)>();

                foreach (var subTask in bookPlanSubTask.BookPlanSubTasks)
                {
                    var newSubTask = new TblBookPlanRowSubTask
                    {
                        IntBookPlanRowId = bookPlanSubTask.BookPlanRowId,
                        IntBookPlanHeaderId = bookPlanSubTask.BookPlanHeaderId,
                        IntBookPlanTaskId = subTask.BookPlanTaskId,
                        IntBookPlanSubTaskId = subTask.BookPlanSubTaskId,
                        StrBookCode = bookPlanSubTask.BookCode,
                        IntSubTaskAssigneeUserId = subTask.SubTaskAssigneeUserId,
                        NumAssignAmount = subTask.AssignAmount,
                        IntBookPlanUnitId = subTask.BookPlanUnitId,
                        DteSubTaskStartTime = subTask.SubTaskStartTime,
                        DteSubTaskEndTime = subTask.SubTaskEndTime,
                        StrCurrentStatus = "Assigned",
                        IsDone = false,
                        IsPause = false,
                        IsAccept = false,
                        IntUpdatedBy = bookPlanSubTask.UpdatedBy,
                        IntCreatedBy = bookPlanSubTask.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                        IsStatus = true,
                        StrComment = subTask.Comment
                    };

                    _dbContext.TblBookPlanRowSubTask.Add(newSubTask);
                    await _dbContext.SaveChangesAsync();

                    var subTaskLog = new TblBookPlanRowSubTaskLog
                    {
                        IntBookPlanRowSubTaskId = newSubTask.IntBookPlanRowSubTaskId,
                        IntBookPlanRowId = newSubTask.IntBookPlanRowId,
                        IntBookPlanHeaderId = newSubTask.IntBookPlanHeaderId,
                        IntBookPlanTaskId = newSubTask.IntBookPlanTaskId,
                        IntBookPlanSubTaskId = subTask.BookPlanSubTaskId,
                        StrBookCode = bookPlanSubTask.BookCode,
                        IntSubTaskAssigneeUserId = subTask.SubTaskAssigneeUserId,
                        IntBookPlanUnitId = subTask.BookPlanUnitId,
                        NumAssignAmount = subTask.AssignAmount,
                        StrCurrentStatus = "Assigned",
                        StrActionType = "Assigned",
                        IsDone = false,
                        IsPause = false,
                        IsAccept = false,
                        IntUpdatedBy = bookPlanSubTask.UpdatedBy,
                        IntCreatedBy = bookPlanSubTask.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        DteUpdatedDate = DateTime.Now,
                        IsActive = true,
                        IsStatus = true,
                    };

                    _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

                    #region Notification
                    var subTaskName = await _dbContext.TblBookPlanSubTask.Where(t => t.IntBookPlanTaskId == subTask.BookPlanSubTaskId).Select(t => t.StrBookPlanSubTaskName).FirstOrDefaultAsync();
                    var bookinfo = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == newSubTask.StrBookCode && b.IsActive == true).FirstOrDefaultAsync();
                    string message = $"Task '{subTaskName}' for Book '{bookinfo.StrBookNameEnglish}'[{bookinfo.StrBookCode}].";
                    notifications.Add((newSubTask.IntSubTaskAssigneeUserId, message));
                    #endregion
                }

                await _dbContext.SaveChangesAsync();

                await _notificationService.SendNotificationToUser(notifications, bookPlanSubTask.UpdatedBy);

                return new MessageResponseModel
                {
                    message = "Book plan subtasks created successfully.",
                    success = true,
                    statuscode = 201
                };
            }
            catch (Exception ex)
            {
                // Log the error if necessary and throw the exception
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskList(long? businessUnitId, long userId)
        {
            try
            {

                List<tblGetBookPlanSubTaskDto> res = new List<tblGetBookPlanSubTaskDto>();

                // Retrieve user group information to check group membership and leadership
                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true
                                              && (gh.StrGroupCode == "G004" || gh.StrGroupCode == "G005" || gh.StrGroupCode == "G006"
                                              || gh.StrGroupCode == "G007" || gh.StrGroupCode == "G008" || gh.StrGroupCode == "G009"
                                              || gh.StrGroupCode == "G010" || gh.StrGroupCode == "G011" || gh.StrGroupCode == "G012"
                                              || gh.StrGroupCode == "G013" || gh.StrGroupCode == "G014" || gh.StrGroupCode == "G015"
                                              || gh.StrGroupCode == "G016" || gh.StrGroupCode == "G017" || gh.StrGroupCode == "G018"
                                              || gh.StrGroupCode == "G019" || gh.StrGroupCode == "G020" || gh.StrGroupCode == "G021")
                                        select new { gr.IntUserId, gr.IsGroupLeader }).AsNoTracking().ToListAsync();

                // If the user is not in the required group, return an empty list
                if (userGroups == null || !userGroups.Any())
                {
                    return res;
                }

                bool isGroupLeader = userGroups.Any(g => g.IsGroupLeader == true);

                // Base query for fetching subtasks
                var subTaskQuery = from subTask in _dbContext.TblBookPlanRowSubTask
                                   join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                   join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                   join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                   from unit in units.DefaultIfEmpty()
                                   join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                   from subtasklist in subtasklists.DefaultIfEmpty()
                                   join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                   from bu in buGroup.DefaultIfEmpty()
                                       //join bookPlanRow in _dbContext.TblBookPlanRow on new { subTask.StrBookCode, subTask.IntBookPlanTaskId }
                                       // equals new { bookPlanRow.StrBookCode, bookPlanRow.IntBookPlanTaskId }
                                   where subTask.IsActive == true && (businessUnitId == null || subTask.IntBookPlanUnitId == businessUnitId) && subTask.IsStatus == true && subTask.IsAccept == false
                                   orderby subTask.DteUpdatedDate descending
                                   select new tblGetBookPlanSubTaskDto
                                   {
                                       BookPlanRowSubTaskId = subTask.IntBookPlanRowSubTaskId,
                                       BookPlanSubTaskId = subTask.IntBookPlanSubTaskId,
                                       BookCode = subTask.StrBookCode,
                                       BookNameEnglish = b.StrBookNameEnglish,
                                       BookNameBangla = b.StrBookNameBangla,
                                       BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                       SubTaskAssigneeUserId = subTask.IntSubTaskAssigneeUserId,
                                       AssigneeUserName = assignee.StrUserFullName,
                                       AssignAmount = subTask.NumAssignAmount,
                                       BookPlanUnitId = subTask.IntBookPlanUnitId,
                                       BookPlanUnitName = bu.StrBookPlanUnitName,
                                       SubTaskStartTime = subTask.DteSubTaskStartTime,
                                       SubTaskEndTime = subTask.DteSubTaskEndTime,
                                       CurrentStatus = subTask.StrCurrentStatus,
                                       IsDone = subTask.IsDone,
                                       IsPause = subTask.IsPause,
                                       IsAccept = subTask.IsAccept,
                                       CreatedBy = subTask.IntCreatedBy,
                                       IsGroupLeader = isGroupLeader,
                                       //IsBookPlanRowAccepted = bookPlanRow.IsAccept
                                       IsStatus = subTask.IsStatus,
                                       Comment = subTask.StrComment
                                   };

                if (isGroupLeader)
                {
                    res = await subTaskQuery.Where(subTask => subTask.CreatedBy == userId).AsNoTracking().ToListAsync();
                }
                else
                {
                    res = await subTaskQuery.Where(subTask => subTask.SubTaskAssigneeUserId == userId).AsNoTracking().ToListAsync();
                }

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskHistoryList(long? businessUnitId, long userId)
        {
            try
            {

                List<tblGetBookPlanSubTaskDto> res = new List<tblGetBookPlanSubTaskDto>();

                // Retrieve user group information to check group membership and leadership
                var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true
                                              && (gh.StrGroupCode == "G004" || gh.StrGroupCode == "G005" || gh.StrGroupCode == "G006"
                                              || gh.StrGroupCode == "G007" || gh.StrGroupCode == "G008" || gh.StrGroupCode == "G009"
                                              || gh.StrGroupCode == "G010" || gh.StrGroupCode == "G011" || gh.StrGroupCode == "G012"
                                              || gh.StrGroupCode == "G013" || gh.StrGroupCode == "G014" || gh.StrGroupCode == "G015"
                                              || gh.StrGroupCode == "G016" || gh.StrGroupCode == "G017" || gh.StrGroupCode == "G018"
                                              || gh.StrGroupCode == "G019" || gh.StrGroupCode == "G020" || gh.StrGroupCode == "G021")
                                        select new { gr.IntUserId, gr.IsGroupLeader }).AsNoTracking().ToListAsync();

                // If the user is not in the required group, return an empty list
                if (userGroups == null || !userGroups.Any())
                {
                    return res;
                }

                bool isGroupLeader = userGroups.Any(g => g.IsGroupLeader == true);

                // Base query for fetching subtasks
                var subTaskQuery = from subTask in _dbContext.TblBookPlanRowSubTask
                                   join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                   join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                   join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                   from unit in units.DefaultIfEmpty()
                                   join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                   from subtasklist in subtasklists.DefaultIfEmpty()
                                   join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                   from bu in buGroup.DefaultIfEmpty()
                                       //join bookPlanRow in _dbContext.TblBookPlanRow on new { subTask.StrBookCode, subTask.IntBookPlanTaskId }
                                       // equals new { bookPlanRow.StrBookCode, bookPlanRow.IntBookPlanTaskId }
                                   where subTask.IsActive == true && (businessUnitId == null || subTask.IntBookPlanUnitId == businessUnitId) && subTask.IsAccept == true || subTask.IsStatus == false
                                   orderby subTask.DteUpdatedDate descending
                                   select new tblGetBookPlanSubTaskDto
                                   {
                                       BookPlanRowSubTaskId = subTask.IntBookPlanRowSubTaskId,
                                       BookPlanSubTaskId = subTask.IntBookPlanSubTaskId,
                                       BookCode = subTask.StrBookCode,
                                       BookNameEnglish = b.StrBookNameEnglish,
                                       BookNameBangla = b.StrBookNameBangla,
                                       BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                       SubTaskAssigneeUserId = subTask.IntSubTaskAssigneeUserId,
                                       AssigneeUserName = assignee.StrUserFullName,
                                       AssignAmount = subTask.NumAssignAmount,
                                       BookPlanUnitId = subTask.IntBookPlanUnitId,
                                       BookPlanUnitName = bu.StrBookPlanUnitName,
                                       SubTaskStartTime = subTask.DteSubTaskStartTime,
                                       SubTaskEndTime = subTask.DteSubTaskEndTime,
                                       CurrentStatus = subTask.StrCurrentStatus,
                                       IsDone = subTask.IsDone,
                                       IsPause = subTask.IsPause,
                                       IsAccept = subTask.IsAccept,
                                       CreatedBy = subTask.IntCreatedBy,
                                       IsGroupLeader = isGroupLeader,
                                       //IsBookPlanRowAccepted = bookPlanRow.IsAccept
                                       IsStatus = subTask.IsStatus,
                                       Comment = subTask.StrComment
                                   };

                if (isGroupLeader)
                {
                    res = await subTaskQuery.Where(subTask => subTask.CreatedBy == userId).AsNoTracking().ToListAsync();
                }
                else
                {
                    res = await subTaskQuery.Where(subTask => subTask.SubTaskAssigneeUserId == userId && subTask.IsStatus == true).AsNoTracking().ToListAsync();
                }

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskByCode(string bookCode, long? userId)
        {
            try
            {
                List<tblGetBookPlanSubTaskDto> res = new List<tblGetBookPlanSubTaskDto>();

                var bookPlanHeader = await _dbContext.TblBookPlanHeader.Where(b => b.StrBookCode == bookCode && b.IsActive == true && b.IsPasting == false).FirstOrDefaultAsync();

                if (bookPlanHeader != null)
                {
                    var subTasks = await (from subTask in _dbContext.TblBookPlanRowSubTask
                                          join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                          join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                          join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                          from unit in units.DefaultIfEmpty()
                                          join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                          from subtasklist in subtasklists.DefaultIfEmpty()
                                          join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                          from bu in buGroup.DefaultIfEmpty()
                                          where subTask.StrBookCode == bookCode && subTask.IsActive == true && subTask.IsStatus == true && (userId == 0 || userId == null || subTask.IntCreatedBy == userId)
                                          orderby subTask.IntBookPlanRowSubTaskId descending
                                          select new tblGetBookPlanSubTaskDto
                                          {
                                              BookPlanRowSubTaskId = subTask.IntBookPlanRowSubTaskId,
                                              BookCode = subTask.StrBookCode,
                                              BookNameEnglish = b.StrBookNameEnglish,
                                              BookNameBangla = b.StrBookNameBangla,
                                              BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                              SubTaskAssigneeUserId = subTask.IntSubTaskAssigneeUserId,
                                              AssigneeUserName = assignee.StrUserFullName,
                                              AssignAmount = subTask.NumAssignAmount,
                                              BookPlanUnitId = subTask.IntBookPlanUnitId,
                                              BookPlanUnitName = bu.StrBookPlanUnitName,
                                              SubTaskStartTime = subTask.DteSubTaskStartTime,
                                              SubTaskEndTime = subTask.DteSubTaskEndTime,
                                              CurrentStatus = subTask.StrCurrentStatus,
                                              IsDone = subTask.IsDone,
                                              IsPause = subTask.IsPause,
                                              IsAccept = subTask.IsAccept,
                                              Comment = subTask.StrComment
                                          }).AsNoTracking().ToListAsync();

                    res = subTasks;
                }

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblSubTaskLogDto>> GetSubTaskLogs(long bookPlanSubTaskId, string bookCode, long bookPlanRowSubTaskId)
        {
            try
            {
                var query = await _dbContext.TblBookPlanRowSubTaskLog
                                .Where(l => l.IntBookPlanSubTaskId == bookPlanSubTaskId &&
                                            l.IntBookPlanRowSubTaskId == bookPlanRowSubTaskId &&
                                            l.StrBookCode == bookCode &&
                                            l.IsActive == true)
                                .OrderBy(l => l.DteCreatedDate)
                                .Select(l => new
                                {
                                    l.IntBookPlanRowSubTaskLogId,
                                    l.IntCreatedBy,
                                    l.IntUpdatedBy,
                                    l.DteCreatedDate,
                                    l.StrCurrentStatus,
                                    l.StrActionType,
                                    l.StrPauseReason,
                                    l.IsAccept,
                                    l.IsStatus
                                }).AsNoTracking().ToListAsync();

                var result = new List<tblSubTaskLogDto>();
                for (int i = 0; i < query.Count; i++)
                {
                    var current = query[i];
                    var next = i < query.Count - 1 ? query[i + 1] : null;
                    var previous = i > 0 ? query[i - 1] : null;

                    // Skip this item if its status is "Accept" or "Delete"
                    if (current.IsAccept == true || current.IsStatus == false)
                    {
                        continue;
                    }

                    var reviewerId = next != null && next.IntCreatedBy != 0
                        ? next.IntCreatedBy
                        : current.IntCreatedBy;

                    var reviewedBy = await _dbContext.TblUserInfo
                        .Where(u => u.IntUserId == reviewerId)
                        .Select(u => u.StrUserFullName)
                        .FirstOrDefaultAsync();

                    var dto = new tblSubTaskLogDto
                    {
                        Id = (int)current.IntBookPlanRowSubTaskLogId,
                        ReviewedDate = next?.DteCreatedDate ?? current.DteCreatedDate.Value,
                        CurrentStatus = current.StrCurrentStatus ?? string.Empty,
                        NextStatus = current.IsAccept == true ? current.StrCurrentStatus : next?.StrCurrentStatus ?? "Ongoing",
                        Remarks = current.StrActionType ?? string.Empty
                    };

                    // Update remarks logic
                    if (next != null && next.StrPauseReason != null)
                    {
                        dto.ReviewedBy = reviewedBy ?? "TBD";
                        dto.Remarks = $"{next.StrActionType} - {next.StrPauseReason}";
                    }
                    else if (next != null)
                    {
                        dto.ReviewedBy = reviewedBy ?? "TBD";
                        dto.Remarks = next.StrActionType ?? "TBD";
                    }
                    else
                    {
                        dto.ReviewedBy = "TBD";
                        dto.Remarks = "TBD";
                    }

                    // Calculate processing time
                    if (next != null)
                    {
                        TimeSpan duration = next.DteCreatedDate.Value - current.DteCreatedDate.Value;
                        dto.ProcessingTime = FormatDuration(duration);
                    }
                    else
                    {
                        TimeSpan duration = DateTime.Now - current.DteCreatedDate.Value;
                        dto.ProcessingTime = FormatDuration(duration);
                    }

                    result.Add(dto);
                }

                return result.OrderByDescending(r => r.Id).ToList();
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


        #region UpdateSubTaskStatus

        public async Task<MessageResponseModel> UpdateSubTaskStatus(tblUpdateBookPlanSubTaskStatusDto subTaskStatus)
        {
            try
            {
                var mes = new MessageResponseModel();

                if (!await IsUserAuthorized(subTaskStatus.UpdatedBy))
                {
                    return CreateUnauthorizedResponse();
                }

                var bookPlanSubTask = await GetBookPlanSubTask(subTaskStatus.BookPlanRowSubTaskId, subTaskStatus.BookCode);
                if (bookPlanSubTask == null)
                {
                    return CreateNotFoundResponse();
                }

                mes = await ProcessActionType(subTaskStatus, bookPlanSubTask);

                return mes;
            }
            catch (Exception ex)
            {
                // Consider logging the exception here
                throw new Exception("An error occurred while updating sub-task status.", ex);
            }
        }
        private async Task<bool> IsUserAuthorized(long userId)
        {
            var authorizedGroups = new[] { "G004", "G005", "G006", "G007", "G008", "G009", "G010", "G011", "G012", "G013", "G014", "G015", "G016", "G017", "G018", "G019", "G020", "G021", "G022" };
            return await _dbContext.TblUserGroupHeader
                .Join(_dbContext.TblUserGroupRow,
                    gh => gh.IntUserGroupHeaderId,
                    gr => gr.IntUserGroupHeaderId,
                    (gh, gr) => new { GroupHeader = gh, GroupRow = gr })
                .AnyAsync(x => x.GroupRow.IntUserId == userId &&
                               x.GroupHeader.IsActive == true &&
                               x.GroupRow.IsActive == true &&
                               authorizedGroups.Contains(x.GroupHeader.StrGroupCode));
        }
        private MessageResponseModel CreateUnauthorizedResponse()
        {
            return new MessageResponseModel
            {
                message = "User is not authorized to perform this action.",
                success = false,
                statuscode = 401
            };
        }
        private async Task<TblBookPlanRowSubTask> GetBookPlanSubTask(long BookPlanRowSubTaskId, string bookCode)
        {
            return await _dbContext.TblBookPlanRowSubTask.FirstOrDefaultAsync(b => b.IntBookPlanRowSubTaskId == BookPlanRowSubTaskId && b.StrBookCode == bookCode && b.IsActive == true);
        }
        private MessageResponseModel CreateNotFoundResponse()
        {
            return new MessageResponseModel
            {
                message = "Sub-task not found or inactive.",
                success = false,
                statuscode = 404
            };
        }
        private async Task<MessageResponseModel> ProcessActionType(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            switch (subTaskStatus.ActionType?.ToLower())
            {
                case "done":
                    return await DoneSubTask(subTaskStatus, bookPlanSubTask);
                //=======================================================================================================InProgress
                case "assign":
                    return await AssignSubTask(subTaskStatus, bookPlanSubTask);
                case "inprogress":
                    return await InprogressSubTask(subTaskStatus, bookPlanSubTask);
                //=======================================================================================================
                case "pause":
                    return await PauseSubTask(subTaskStatus, bookPlanSubTask);
                case "resume":
                    return await ResumeSubTask(subTaskStatus, bookPlanSubTask);
                case "accept":
                    return await AcceptSubTask(subTaskStatus, bookPlanSubTask);
                case "deny":
                    return await DenySubTask(subTaskStatus, bookPlanSubTask);
                case "delete":
                    return await DeleteSubTask(subTaskStatus, bookPlanSubTask);
                default:
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 400,
                        message = "Invalid action."
                    };
            }
        }
        private async Task<MessageResponseModel> DoneSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsDone = true;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Done";
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "done", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            var SubtaskReport = CreateSubtaskReport(bookPlanSubTask, subTaskStatus.UpdatedBy);
            _dbContext.TblSubTaskProgressReport.Add(SubtaskReport);

            await _dbContext.SaveChangesAsync();


            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task done successfully."
            };
        }
        private async Task<MessageResponseModel> DeleteSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsStatus = false;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Deleted";
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "delete", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task marked as done successfully."
            };
        }
        private async Task<MessageResponseModel> PauseSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsPause = true;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Paused";
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;


            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "pause", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            var SubtaskReport = CreateSubtaskReport(bookPlanSubTask, subTaskStatus.UpdatedBy);
            _dbContext.TblSubTaskProgressReport.Add(SubtaskReport);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task paused successfully."
            };
        }
        private async Task<MessageResponseModel> ResumeSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bool checkIsPuse = await _dbContext.TblBookPlanRow.AnyAsync(b => b.IntBookPlanRowId == bookPlanSubTask.IntBookPlanRowId && b.IsActive == true && b.IsPause == true);

            if (checkIsPuse)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "The task is paused. Resume the task before resuming the sub-task."
                };
            }

            bookPlanSubTask.IsPause = false;
            bookPlanSubTask.IsDone = false;
            bookPlanSubTask.IsAccept = false;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Assigned";
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "resume", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task resumed successfully."
            };
        }
        private async Task<MessageResponseModel> AcceptSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsAccept = true;
            bookPlanSubTask.IsDone = true;
            bookPlanSubTask.IsPause = false;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Accepted";
            bookPlanSubTask.NumReceivedAmount = subTaskStatus.ReceivedAmount;
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "accept", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task accepted successfully."
            };
        }
        private async Task<MessageResponseModel> AssignSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "WorkingPause", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);


            var SubtaskReport = CreateSubtaskReport(bookPlanSubTask, subTaskStatus.UpdatedBy);
            _dbContext.TblSubTaskProgressReport.Add(SubtaskReport);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task Move Inprogress to ReWork successfully."
            };
        }
        private async Task<MessageResponseModel> InprogressSubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {

            var existingInProgressTask = await _dbContext.TblBookPlanRowSubTask.AnyAsync(b => b.IntSubTaskAssigneeUserId == bookPlanSubTask.IntSubTaskAssigneeUserId
                                                          && b.IsInprogress == true && b.IsActive == true
                                                          && b.IntBookPlanRowSubTaskId != bookPlanSubTask.IntBookPlanRowSubTaskId);

            if (existingInProgressTask)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "The assignee already has an in-progress sub-task. Complete or pause the current task before starting a new one."
                };
            }

            bookPlanSubTask.IsInprogress = true;
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "InProgress", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            var SubtaskReport = CreateSubtaskReport(bookPlanSubTask, subTaskStatus.UpdatedBy);
            _dbContext.TblSubTaskProgressReport.Add(SubtaskReport);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task Move InProgress successfully."
            };
        }
        private async Task<MessageResponseModel> DenySubTask(tblUpdateBookPlanSubTaskStatusDto subTaskStatus, TblBookPlanRowSubTask bookPlanSubTask)
        {
            bookPlanSubTask.IsAccept = false;
            bookPlanSubTask.IsDone = false;
            bookPlanSubTask.IsPause = false;
            bookPlanSubTask.IsInprogress = false;
            bookPlanSubTask.StrCurrentStatus = "Assigned";
            bookPlanSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            bookPlanSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblBookPlanRowSubTask.Update(bookPlanSubTask);

            var subTaskLog = CreateSubTaskLog(bookPlanSubTask, "deny", subTaskStatus);
            _dbContext.TblBookPlanRowSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task deny successfully."
            };
        }
        private TblBookPlanRowSubTaskLog CreateSubTaskLog(TblBookPlanRowSubTask bookPlanSubTask, string actionType, tblUpdateBookPlanSubTaskStatusDto subTaskStatus)
        {
            return new TblBookPlanRowSubTaskLog
            {
                IntBookPlanRowSubTaskId = bookPlanSubTask.IntBookPlanRowSubTaskId,
                IntBookPlanHeaderId = bookPlanSubTask.IntBookPlanHeaderId,
                IntBookPlanTaskId = bookPlanSubTask.IntBookPlanTaskId,
                IntBookPlanSubTaskId = bookPlanSubTask.IntBookPlanSubTaskId,
                StrBookCode = bookPlanSubTask.StrBookCode,
                IntSubTaskAssigneeUserId = bookPlanSubTask.IntSubTaskAssigneeUserId,
                IntBookPlanUnitId = bookPlanSubTask.IntBookPlanUnitId,
                NumAssignAmount = bookPlanSubTask.NumAssignAmount,
                StrCurrentStatus = bookPlanSubTask.StrCurrentStatus,
                StrActionType = actionType,
                StrPauseReason = subTaskStatus.PauseReason,
                IsDone = bookPlanSubTask.IsDone,
                IsPause = bookPlanSubTask.IsPause,
                IsAccept = bookPlanSubTask.IsAccept,
                IsStatus = bookPlanSubTask.IsStatus,
                IntUpdatedBy = subTaskStatus.UpdatedBy,
                IntCreatedBy = subTaskStatus.UpdatedBy,
                DteCreatedDate = DateTime.Now,
                DteUpdatedDate = DateTime.Now,
                IsActive = true
            };
        }
        private TblSubTaskProgressReport CreateSubtaskReport(TblBookPlanRowSubTask bookPlanSubTask, long UpdatedBy)
        {
            return new TblSubTaskProgressReport
            {
                IntBookPlanRowSubTaskId = bookPlanSubTask.IntBookPlanRowSubTaskId,
                IntBookPlanHeaderId = bookPlanSubTask.IntBookPlanHeaderId,
                IntBookPlanTaskId = bookPlanSubTask.IntBookPlanTaskId,
                IntBookPlanSubTaskId = bookPlanSubTask.IntBookPlanSubTaskId,
                StrBookCode = bookPlanSubTask.StrBookCode,
                IntSubTaskAssigneeUserId = bookPlanSubTask.IntSubTaskAssigneeUserId,
                DteStartTime = DateTime.Now,
                IntUpdatedBy = UpdatedBy,
                IntCreatedBy = UpdatedBy,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true
            };
        }

        #endregion

        public async Task<List<tblGetBookAllTaskByCodeDto>> GetBookAllTaskByCode(string? bookCode, long? businessUnitId)
        {
            try
            {    
                // Create base query for header information
                //var headerQuery = _dbContext.TblBookPlanHeader
                //    .AsNoTracking()
                //    .Where(h => h.IsActive == true)
                //    .Where(h => string.IsNullOrEmpty(bookCode) || h.StrBookCode == bookCode);

                // Join with required tables using proper navigation properties

                var query = from h in _dbContext.TblBookPlanHeader
                            join b in _dbContext.TblBookInfo.AsNoTracking() on h.StrBookCode equals b.StrBookCode into books
                            from b in books.DefaultIfEmpty()
                            join bs in _dbContext.TblBookSize.AsNoTracking() on h.IntBookSizeId equals bs.IntBookSizeId
                            //join ps in _dbContext.TblPaperSize.AsNoTracking() on h.IntPaperSizeId equals ps.IntPaperSizeId
                            where b.IsActive == true && (businessUnitId == 0 || b.IntBusinessUnitId == businessUnitId)
                            && (string.IsNullOrEmpty(bookCode) || b.StrBookCode == bookCode)
                            select new tblGetBookAllTaskByCodeDto
                            {
                                BookPlanHeaderId = h.IntBookPlanHeaderId,
                                BookCode = h.StrBookCode,
                                BookPlanId = h.StrPlanId,
                                BookPlannedForma = h.NumPlannedForma,
                                BookSizeId = h.IntBookSizeId,
                                BookSize = bs.StrBookSizeDimensions,
                                BookPlannedPage = h.IntPlannedPage,
                                BookPaperSizeId = h.IntPaperSizeId,
                                //BookPaperSize = ps.StrPaperSizeDimensions,
                                BookCurrentStatus = h.StrCurrentStatus,
                                BookPlanTasks = null
                            };

                var results = await query.ToListAsync();

                // Get all required IDs for subsequent queries
                var headerIds = results.Select(r => r.BookPlanHeaderId).ToList();
                var bookCodes = results.Select(r => r.BookCode).ToList();

                // Fetch plan rows with tasks in a separate query
                var planRows = await _dbContext.TblBookPlanRow
                    .AsNoTracking()
                    .Where(r => headerIds.Contains(r.IntBookPlanHeaderId)
                        //&& bookCodes.Contains(r.StrBookCode)
                        && r.IsActive == true)
                    .Select(r => new
                    {
                        r.IntBookPlanHeaderId,
                        r.IntBookPlanRowId,
                        r.StrBookCode,
                        r.IntBookPlanTaskId,
                        r.IntAssigneeUserId,
                        r.DteBookPlanStartTime,
                        r.DteBookPlanEndTime,
                        r.StrCurrentStatus,
                        r.IsDone,
                        r.IsPause,
                        r.IsAccept,
                        Task = _dbContext.TblBookPlanTask
                            .Where(t => t.IntBookPlanTaskId == r.IntBookPlanTaskId)
                            .Select(t => t.StrBookPlanTaskName)
                            .FirstOrDefault(),
                        User = _dbContext.TblUserInfo
                            .Where(u => u.IntUserId == r.IntAssigneeUserId)
                            .Select(u => u.StrUserFullName)
                            .FirstOrDefault()
                    }).OrderBy(r => r.IntBookPlanTaskId).ToListAsync();

                // Fetch subtasks in a separate query
                var subTasks = await _dbContext.TblBookPlanRowSubTask
                    .AsNoTracking()
                    .Where(s => headerIds.Contains(s.IntBookPlanHeaderId) 
                            //&& bookCodes.Contains(s.StrBookCode)
                            && s.IsActive == true)
                    .Select(s => new
                    {
                        s.IntBookPlanHeaderId,
                        s.IntBookPlanRowId,
                        s.IntBookPlanTaskId,
                        s.IntBookPlanRowSubTaskId,
                        s.IntBookPlanSubTaskId,
                        s.StrBookCode,
                        s.IntSubTaskAssigneeUserId,
                        s.NumAssignAmount,
                        s.IntBookPlanUnitId,
                        s.DteSubTaskStartTime,
                        s.DteSubTaskEndTime,
                        s.StrCurrentStatus,
                        s.IsDone,
                        s.IsPause,
                        s.IsAccept,
                        s.IsStatus,
                        SubTask = _dbContext.TblBookPlanSubTask
                            .Where(st => st.IntBookPlanSubTaskId == s.IntBookPlanSubTaskId)
                            .Select(st => st.StrBookPlanSubTaskName)
                            .FirstOrDefault(),
                        User = _dbContext.TblUserInfo
                            .Where(u => u.IntUserId == s.IntSubTaskAssigneeUserId)
                            .Select(u => u.StrUserFullName)
                            .FirstOrDefault(),
                        Unit = _dbContext.TblBookPlanUnit
                            .Where(u => u.IntBookPlanUnitId == s.IntBookPlanUnitId)
                            .Select(u => u.StrBookPlanUnitName)
                            .FirstOrDefault(),
                        RnDSection = _dbContext.TblBookInfo
                            .Where(b => b.StrBookCode == s.StrBookCode)
                            .Join(_dbContext.TblRnDsection,
                                b => b.IntRnDsectionId,
                                r => r.IntRnDsectionId,
                                (b, r) => r.StrRnDsectionName)
                            .FirstOrDefault()
                    }).OrderBy(r => r.IntBookPlanTaskId).ToListAsync();


                var workOrderSubTasks = await _dbContext.TblWorkOrderSubTask
                    .AsNoTracking()
                    .Where(w => headerIds.Contains(w.IntBookPlanHeaderId) 
                                //&& bookCodes.Contains(w.StrBookCode)
                                && w.IsActive == true)
                    .Select(w => new
                    {
                        w.IntBookPlanHeaderId,
                        w.IntBookPlanRowId,
                        w.IntWorkOrderSubTaskId,
                        w.IntBookPlanTaskId,
                        w.IntBookPlanSubTaskId,
                        w.StrBookCode,
                        w.StrWorkOrderNo,
                        w.IntSubTaskAssigneeUserId,
                        w.NumAssignAmount,
                        w.IntBookPlanUnitId,
                        w.DteSubTaskStartTime,
                        w.DteSubTaskEndTime,
                        w.StrCurrentStatus,
                        w.IsDone,
                        w.IsPause,
                        w.IsAccept,
                        w.IsStatus,
                        SubTask = _dbContext.TblBookPlanSubTask
                            .Where(st => st.IntBookPlanSubTaskId == w.IntBookPlanSubTaskId)
                            .Select(st => st.StrBookPlanSubTaskName)
                            .FirstOrDefault(),
                        User = _dbContext.TblUserInfo
                            .Where(u => u.IntUserId == w.IntSubTaskAssigneeUserId)
                            .Select(u => new
                            {
                                Name = u.StrUserFullName,
                                NatureOfEmployment = _dbContext.TblNatureOfEmployment
                                    .Where(n => n.IntNatureOfEmploymentId == u.IntNatureOfEmploymentId)
                                    .Select(n => n.StrNatureOfEmploymentName)
                                    .FirstOrDefault()
                            })
                            .FirstOrDefault(),
                        Unit = _dbContext.TblBookPlanUnit
                            .Where(u => u.IntBookPlanUnitId == w.IntBookPlanUnitId)
                            .Select(u => u.StrBookPlanUnitName)
                            .FirstOrDefault(),
                        RnDSection = _dbContext.TblBookInfo
                            .Where(b => b.StrBookCode == w.StrBookCode)
                            .Join(_dbContext.TblRnDsection,
                                b => b.IntRnDsectionId,
                                r => r.IntRnDsectionId,
                                (b, r) => r.StrRnDsectionName)
                            .FirstOrDefault()
                    }).OrderBy(r => r.IntBookPlanTaskId)
                    .ToListAsync();


                foreach (var result in results)
                {
                    var headerPlanRows = planRows
                        .Where(r => r.IntBookPlanHeaderId == result.BookPlanHeaderId)
                        .Select(r => new tblGetBookPlanTaskByCodeDto
                        {
                            BookPlanRowId = r.IntBookPlanRowId,
                            BookCode = r.StrBookCode,
                            BookPlanTaskId = r.IntBookPlanTaskId,
                            BookPlanTaskName = r.Task,
                            TaskAssigneeUserId = r.IntAssigneeUserId,
                            TaskAssigneeUserName = r.User,
                            BookPlanTaskStartTime = r.DteBookPlanStartTime,
                            BookPlanTaskEndTime = r.DteBookPlanEndTime,
                            TaskCurrentStatus = r.StrCurrentStatus,
                            IsDone = r.IsDone,
                            IsPause = r.IsPause,
                            IsAccept = r.IsAccept,
                            BookPlanSubTasks = subTasks
                                .Where(s => s.StrBookCode==r.StrBookCode && s.IntBookPlanTaskId==r.IntBookPlanTaskId)
                                .Select(s => new tblGetBookPlanSubTaskByCodeDto
                                {
                                    BookPlanRowSubTaskId = s.IntBookPlanRowSubTaskId,
                                    BookPlanSubTaskId = s.IntBookPlanSubTaskId,
                                    BookCode = s.StrBookCode,
                                    RnDsectionName = s.RnDSection,
                                    BookPlanSubTaskName = s.SubTask,
                                    SubTaskAssigneeUserId = s.IntSubTaskAssigneeUserId,
                                    SubTaskAssigneeUserName = s.User,
                                    AssignAmount = s.NumAssignAmount,
                                    BookPlanUnitId = s.IntBookPlanUnitId,
                                    BookPlanUnitName = s.Unit,
                                    SubTaskStartTime = s.DteSubTaskStartTime,
                                    SubTaskEndTime = s.DteSubTaskEndTime,
                                    SubTaskCurrentStatus = s.StrCurrentStatus,
                                    IsDone = s.IsDone,
                                    IsPause = s.IsPause,
                                    IsAccept = s.IsAccept,
                                    IsStatus = s.IsStatus
                                })
                                .ToList(),
                            WorkOrderSubTasks = workOrderSubTasks
                                .Where(w => w.StrBookCode == r.StrBookCode && w.IntBookPlanTaskId == r.IntBookPlanTaskId)
                                .Select(w => new tblGetWorkOrderSubTaskByCodeDto
                                {
                                    WorkOrderSubTaskId = w.IntWorkOrderSubTaskId,
                                    BookPlanWorkSubTaskId = (long)w.IntBookPlanSubTaskId,
                                    BookCode = w.StrBookCode,
                                    RnDsectionName = w.RnDSection,
                                    WorkOrderNo = w.StrWorkOrderNo,
                                    WorkOrderSubTaskName = w.SubTask,
                                    SubTaskAssigneeUserId = (long)w.IntSubTaskAssigneeUserId,
                                    SubTaskAssigneeUserName = w.User?.Name,
                                    UserNatureOfEmploymentName = w.User?.NatureOfEmployment,
                                    AssignAmount = w.NumAssignAmount,
                                    WorkOrderUnitId = w.IntBookPlanUnitId,
                                    WorkOrderUnitName = w.Unit,
                                    SubTaskStartTime = w.DteSubTaskStartTime,
                                    SubTaskEndTime = w.DteSubTaskEndTime,
                                    SubTaskCurrentStatus = w.StrCurrentStatus,
                                    IsDone = w.IsDone,
                                    IsPause = w.IsPause,
                                    IsAccept = w.IsAccept,
                                    IsStatus = w.IsStatus
                                })
                                .ToList()
                        })
                        .ToList();

                    result.BookPlanTasks = headerPlanRows;
                }

                return results;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<DropdownOptionModel>> GetPlanBookListByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId)
        {
            try
            {
                List<DropdownOptionModel> res = new List<DropdownOptionModel>();

                res = await (from bp in _dbContext.TblBookPlanHeader
                             join b in _dbContext.TblBookInfo on bp.StrBookCode equals b.StrBookCode
                             join bu in _dbContext.TblBusinessUnit on b.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                             from bu in buGroup.DefaultIfEmpty()
                             join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bmGroup
                             from bm in bmGroup.DefaultIfEmpty()
                             join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into psGroup
                             from ps in psGroup.DefaultIfEmpty()
                             join bc in _dbContext.TblBookClass on b.IntBookClassId equals bc.IntBookClassId into bcGroup
                             from bc in bcGroup.DefaultIfEmpty()
                             join bcat in _dbContext.TblBookCategory on b.IntBookCategoryId equals bcat.IntBookCategoryId into bcatGroup
                             from bcat in bcatGroup.DefaultIfEmpty()
                             join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into btGroup
                             from bt in btGroup.DefaultIfEmpty()
                             join e in _dbContext.TblYear on b.IntEditionYearId equals e.IntYearId into eGroup
                             from e in eGroup.DefaultIfEmpty()
                             join ey in _dbContext.TblYear on b.IntExamYearId equals ey.IntYearId into eyGroup
                             from ey in eyGroup.DefaultIfEmpty()
                             join s in _dbContext.TblSubject on b.IntSubjectId equals s.IntSubjectId into sGroup
                             from s in sGroup.DefaultIfEmpty()
                             join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into pGroup
                             from p in pGroup.DefaultIfEmpty()
                             join part in _dbContext.TblPart on b.IntPartId equals part.IntPartId into partGroup
                             from part in partGroup.DefaultIfEmpty()
                             join v in _dbContext.TblVolume on b.IntVolumeId equals v.IntVolumeId into vGroup
                             from v in vGroup.DefaultIfEmpty()
                             join o in _dbContext.TblBookOption on b.IntBookOptionId equals o.IntBookOptionId into oGroup
                             from o in oGroup.DefaultIfEmpty()
                             join rnd in _dbContext.TblRnDsection on b.IntRnDsectionId equals rnd.IntRnDsectionId into rndGroup
                             from rnd in rndGroup.DefaultIfEmpty()
                             join bs in _dbContext.TblBookGroup on b.IntBookGroupId equals bs.IntBookGroupId into bsGroup
                             from bs in bsGroup.DefaultIfEmpty()
                             join pro in _dbContext.TblProject on b.IntSubProjectId equals pro.IntProjectId into proGroup
                             from pro in proGroup.DefaultIfEmpty()
                             join bonus in _dbContext.TblBonusCategory on b.IntBonusCategoryId equals bonus.IntBonusCategoryId into bonusGroup
                             from bonus in bonusGroup.DefaultIfEmpty()

                             where (b.IsActive == true && b.IsStatus == true) && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                             && (bookClassId == null || b.IntBookClassId == bookClassId) && (bookCategoryId == null || b.IntBookCategoryId == bookCategoryId)
                             && (bookTypeId == null || b.IntBookTypeId == bookTypeId) && (editionYearId == null || b.IntEditionYearId == editionYearId)
                             && (examYearId == null || b.IntExamYearId == examYearId) && (subjectId == null || b.IntSubjectId == subjectId) && (paperId == null || b.IntPaperId == paperId)
                             && (volumeId == null || b.IntVolumeId == volumeId) && (partId == null || b.IntPartId == partId) && (bookGroupId == null || b.IntBookGroupId == bookGroupId)
                             && (bookOptionId == null || b.IntBookOptionId == bookOptionId) && (bookModeId == null || b.IntBookModeId == bookModeId)
                             && (rndSectionId == null || b.IntRnDsectionId == rndSectionId) && (projectSeriesId == null || b.IntProjectSeriesId == projectSeriesId)
                             && (subProjectId == null || b.IntSubProjectId == subProjectId) && (printColorId == null || b.IntPrintColor == printColorId)
                             && (bonusCategoryId == null || b.IntBonusCategoryId == bonusCategoryId) && bp.IsActive == true
                             orderby b.IntBookId descending
                             select new DropdownOptionModel
                             {
                                 //Book Name + Exam + Paper + Volume + Part
                                 id = b.IntBookId,
                                 label = b.StrBookNameEnglish + " | Exam:" + ey.StrYearNameEnglish + (p.StrPaperName != "N/A" ? " | " + p.StrPaperName : string.Empty)
                                        + (v.StrVolumeName != "N/A" ? " | " + v.StrVolumeName : string.Empty) + (part.StrPartName != "N/A" ? " | " + part.StrPartName : string.Empty),
                                 code = b.StrBookCode
                             }).AsNoTracking().ToListAsync();
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<tblUserTask>> GetUserTaskBoardById(long userId)
        {
            try
            {
                List<tblUserTask> allTasks = new List<tblUserTask>();

                //var userGroups = await (from gh in _dbContext.TblUserGroupHeader
                //                        join gr in _dbContext.TblUserGroupRow on gh.IntUserGroupHeaderId equals gr.IntUserGroupHeaderId
                //                        where gr.IntUserId == userId && gh.IsActive == true && gr.IsActive == true
                //                              && new[] { "G001", "G002", "G003", "G005", "G006" }.Contains(gh.StrGroupCode)
                //                        select new
                //                        {
                //                            UserId = gr.IntUserId,
                //                            GroupHeaderId = gr.IntUserGroupHeaderId,
                //                            GroupCode = gh.StrGroupCode
                //                        }).ToListAsync();

                //if (!userGroups.Any())
                //{
                //    return allTasks;
                //}

                var today = DateTime.Today;
                var endOfWeek = today.AddDays(7 - (int)today.DayOfWeek);
                var endOfMonth = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));



                var tasks = await (from bpt in _dbContext.TblBookPlanRow
                                   join bptask in _dbContext.TblBookPlanTask on bpt.IntBookPlanTaskId equals bptask.IntBookPlanTaskId
                                   where bpt.IsActive == true && bpt.IsStatus == true && bpt.IntAssigneeUserId == userId && bpt.IsAccept == false
                                   select new tblUserTask
                                   {
                                       Id = bpt.IntBookPlanRowId,
                                       TaskType = "BookPlanTask",
                                       BookCode = bpt.StrBookCode,
                                       TaskId = bpt.IntBookPlanTaskId,
                                       TaskName = bptask.StrBookPlanTaskName,
                                       TaskStatus = bpt.StrCurrentStatus,
                                       TaskAssignBy = (long)bpt.IntCreatedBy,
                                       TaskStartTime = bpt.DteBookPlanStartTime,
                                       TaskEndTime = bpt.DteBookPlanEndTime,
                                       CurrentStatus = bpt.StrCurrentStatus,
                                       IsDone = bpt.IsDone,
                                       IsPause = bpt.IsPause,
                                   }).AsNoTracking().ToListAsync();

                var subTasks = await (from sub in _dbContext.TblBookPlanRowSubTask
                                      join subtask in _dbContext.TblBookPlanSubTask on sub.IntBookPlanSubTaskId equals subtask.IntBookPlanSubTaskId
                                      join unit in _dbContext.TblBookPlanUnit on sub.IntBookPlanUnitId equals unit.IntBookPlanUnitId
                                      where sub.IsActive == true && sub.IsStatus == true && subtask.IsActive == true && unit.IsActive == true
                                            && sub.IntSubTaskAssigneeUserId == userId && sub.IsAccept == false
                                      select new tblUserTask
                                      {
                                          Id = sub.IntBookPlanRowSubTaskId,
                                          TaskType = "BookPlanSubTask",
                                          BookCode = sub.StrBookCode,
                                          TaskId = sub.IntBookPlanSubTaskId,
                                          TaskName = subtask.StrBookPlanSubTaskName,
                                          TaskStatus = sub.StrCurrentStatus,
                                          TaskAssignBy = (long)sub.IntCreatedBy,
                                          TaskStartTime = sub.DteSubTaskStartTime,
                                          TaskEndTime = sub.DteSubTaskEndTime,
                                          CurrentStatus = sub.StrCurrentStatus,
                                          AssignAmount = sub.NumAssignAmount,
                                          UnitName = unit.StrBookPlanUnitName,
                                          IsDone = sub.IsDone,
                                          IsPause = sub.IsPause,
                                          IsInprogress = sub.IsInprogress

                                      }).AsNoTracking().ToListAsync();

                allTasks = tasks.Concat(subTasks).ToList();
                var bookCodes = allTasks.Select(t => t.BookCode).Distinct().ToList();
                var bookInfo = await _dbContext.TblBookInfo.Where(b => bookCodes.Contains(b.StrBookCode)).ToDictionaryAsync(b => b.StrBookCode, b => b.StrBookNameEnglish);

                var userIds = allTasks.Select(t => t.TaskAssignBy).Distinct().ToList();
                var users = await _dbContext.TblUserInfo.Where(u => userIds.Contains(u.IntUserId)).ToDictionaryAsync(u => u.IntUserId, u => u.StrUserFullName);

                foreach (var task in allTasks)
                {
                    task.AssignByUserName = users.TryGetValue(task.TaskAssignBy, out var name) ? name : null;
                    task.BookName = bookInfo.TryGetValue(task.BookCode, out var bookName) ? bookName : null;
                }


                long slNo = 1;
                foreach (var task in allTasks)
                {
                    task.SL = slNo++;
                }
                //var result = new tblUserTaskBoardDto
                //{
                //    BookTaskDueToday = allTasks.Where(t => t.TaskEndTime.Date == today && t.IsDone==false && t.IsPause==false).ToList(),
                //    BookTaskDueThisWeek = allTasks.Where(t => t.TaskEndTime.Date > today && t.TaskEndTime.Date <= endOfWeek && t.IsDone==false && t.IsPause == false).ToList(),
                //    BookTaskDueThisMonth = allTasks.Where(t => t.TaskEndTime.Date > endOfWeek && t.TaskEndTime.Date <= endOfMonth && t.IsDone==false && t.IsPause == false).ToList(),
                //    BookTaskDone = allTasks.Where(t => t.IsDone == true ).ToList(),
                //    BookTaskPaused = allTasks.Where(t => t.IsPause == true).ToList()
                //};

                return allTasks;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}