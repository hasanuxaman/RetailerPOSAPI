using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;
using AFP.DTOS.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Newtonsoft.Json;


namespace AFP.Fusion.RnD.REPOSITORY.IRnDRepository
{
    public class BookWorkOrderRepository : IBookWorkOrderRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IUserLogService _userLogService;
        private const int BatchSize = 1000;
        public readonly IRndWriterBillRepository _rndWriterBillRepository;
        public BookWorkOrderRepository(ALFGRPDB dbContext, IUserLogService userLogService, IRndWriterBillRepository rndWriterBillRepository)
        {
            _dbContext = dbContext;
            _userLogService = userLogService;
            _rndWriterBillRepository = rndWriterBillRepository;
        }

        public async Task<MessageResponseModel> CreateWorkOrder(tblCreateWorkOrderDto workOrder)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    if (workOrder == null || workOrder.WorkOrderSubTasks == null || !workOrder.WorkOrderSubTasks.Any())
                    {
                        return new MessageResponseModel
                        {
                            message = "Invalid input data.",
                            success = false,
                            statuscode = 400
                        };
                    }

                    char prefix = workOrder.BookCode[0];

                    List<string> newWorkOrderNos = await GenerateMultipleWorkOrderNumbers(workOrder.WorkOrderSubTasks.Count, prefix);
                    int index = 0;
                    foreach (var subTask in workOrder.WorkOrderSubTasks)
                    {
                        var newSubTask = new TblWorkOrderSubTask
                        {
                            StrWorkOrderNo = newWorkOrderNos[index++],
                            IntBookPlanHeaderId = workOrder.BookPlanHeaderId,
                            IntBookPlanRowId = workOrder.BookPlanRowId,
                            IntBookPlanTaskId = subTask.BookPlanTaskId,
                            IntBookPlanSubTaskId = subTask.BookPlanSubTaskId,
                            StrBookCode = workOrder.BookCode,
                            IntSubTaskAssigneeUserId = subTask.SubTaskAssigneeUserId,
                            NumAssignAmount = subTask.AssignAmount,
                            IntBookPlanUnitId = (long)subTask.BookPlanUnitId,
                            DteSubTaskStartTime = subTask.SubTaskStartTime,
                            DteSubTaskEndTime = subTask.SubTaskEndTime,
                            StrCurrentStatus = "Assigned",
                            IsDone = false,
                            IsPause = false,
                            IsAccept = false,
                            IntUpdatedBy = workOrder.UpdatedBy,
                            IntCreatedBy = workOrder.UpdatedBy,
                            DteCreatedDate = DateTime.Now,
                            DteUpdatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true,
                            IsBillGenerate = false,
                            StrComment = subTask.Comment,
                        };

                        _dbContext.TblWorkOrderSubTask.Add(newSubTask);
                        await _dbContext.SaveChangesAsync();

                        var subTaskLog = new TblWorkOrderSubTaskLog
                        {
                            IntWorkOrderSubTaskId = newSubTask.IntWorkOrderSubTaskId,
                            StrWorkOrderNo = newSubTask.StrWorkOrderNo,
                            IntBookPlanHeaderId = newSubTask.IntBookPlanHeaderId,
                            IntBookPlanRowId = newSubTask.IntBookPlanRowId,
                            IntBookPlanTaskId = newSubTask.IntBookPlanTaskId,
                            IntBookPlanSubTaskId = newSubTask.IntBookPlanSubTaskId,
                            StrBookCode = newSubTask.StrBookCode,
                            IntSubTaskAssigneeUserId = subTask.SubTaskAssigneeUserId,
                            IntBookPlanUnitId = subTask.BookPlanUnitId,
                            NumAssignAmount = subTask.AssignAmount,
                            StrCurrentStatus = "Assigned",
                            StrActionType = "Assigned",
                            IsDone = false,
                            IsPause = false,
                            IsAccept = false,
                            IntUpdatedBy = workOrder.UpdatedBy,
                            IntCreatedBy = workOrder.UpdatedBy,
                            DteCreatedDate = DateTime.Now,
                            DteUpdatedDate = DateTime.Now,
                            IsActive = true,
                            IsStatus = true,
                            IsBillGenerate = false,
                        };

                        _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);
                    }

                    await _dbContext.SaveChangesAsync();

                    await transaction.CommitAsync();
                    return new MessageResponseModel
                    {
                        message = "Book plan subtasks created successfully.",
                        success = true,
                        statuscode = 201
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Error creating work order: {ex.Message}", ex);
                }
            }
        }
        private async Task<List<string>> GenerateMultipleWorkOrderNumbers(int count, char prefix)
        {
            var currentYear = DateTime.Now.Year % 100;
            var currentMonth = DateTime.Now.Month;

            prefix = char.ToUpper(prefix);
            var newPrefix = $"{prefix}WO";

            string lastWorkOrder = null;
            try
            {
                lastWorkOrder = await _dbContext.TblWorkOrderSubTask
                    .FromSqlRaw($"SELECT TOP 1 StrWorkOrderNo FROM rnd.TblWorkOrderSubTask WITH (UPDLOCK) " +
                                $"WHERE StrWorkOrderNo LIKE '{newPrefix}{currentYear:D2}{currentMonth:D2}%' " +
                                $"ORDER BY StrWorkOrderNo DESC")
                    .Select(wo => wo.StrWorkOrderNo)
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

            List<string> workOrderNos = new List<string>();
            for (int i = 0; i < count; i++)
            {
                // Format the new work order number as PREFIX + YYMM + 3-digit sequence number
                string newWorkOrderNo = $"{newPrefix}{currentYear:D2}{currentMonth:D2}{(nextOrderNumber + i):D3}";
                workOrderNos.Add(newWorkOrderNo);
            }

            return workOrderNos;
        }
        public async Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskByCode(string bookCode, long? userId)
        {
            try
            {
                List<tblGetWorkOrderSubTaskDto> res = new List<tblGetWorkOrderSubTaskDto>();

                var bookPlanHeader = await _dbContext.TblBookPlanHeader.Where(b => b.StrBookCode == bookCode && b.IsActive == true && b.IsPasting == false).FirstOrDefaultAsync();

                if (bookPlanHeader != null)
                {
                    var subTasks = await (from subTask in _dbContext.TblWorkOrderSubTask
                                          join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                          join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                          join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                          from unit in units.DefaultIfEmpty()
                                          join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                          from subtasklist in subtasklists.DefaultIfEmpty()
                                          join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                          from bu in buGroup.DefaultIfEmpty()
                                          where subTask.StrBookCode == bookCode && subTask.IsActive == true && subTask.IsStatus == true && (userId == 0 || userId == null || subTask.IntCreatedBy == userId)
                                          orderby subTask.IntWorkOrderSubTaskId descending
                                          select new tblGetWorkOrderSubTaskDto
                                          {
                                              WorkOrderSubTaskId = subTask.IntWorkOrderSubTaskId,
                                              WorkOrderNo = subTask.StrWorkOrderNo,
                                              BookPlanSubTaskId = (long)subTask.IntBookPlanSubTaskId,
                                              BookCode = subTask.StrBookCode,
                                              BookNameEnglish = b.StrBookNameEnglish,
                                              BookNameBangla = b.StrBookNameBangla,
                                              BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                              SubTaskAssigneeUserId = (long)subTask.IntSubTaskAssigneeUserId,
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
                                              Comment = subTask.StrComment,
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
        public async Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskList(long? businessUnitId, long userId)
        {
            try
            {
                List<tblGetWorkOrderSubTaskDto> res = new List<tblGetWorkOrderSubTaskDto>();

                var subTasks = await (from subTask in _dbContext.TblWorkOrderSubTask
                                      join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                      join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                      join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                      from unit in units.DefaultIfEmpty()
                                      join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                      from subtasklist in subtasklists.DefaultIfEmpty()
                                      join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                      from bu in buGroup.DefaultIfEmpty()
                                      where subTask.IsActive == true && subTask.IsStatus == true
                                      //&& subTask.IntBookPlanUnitId == businessUnitId
                                      && subTask.IntCreatedBy == userId
                                      && subTask.IsStatus == true && subTask.IsAccept == false
                                      orderby subTask.DteUpdatedDate descending
                                      select new tblGetWorkOrderSubTaskDto
                                      {
                                          WorkOrderSubTaskId = subTask.IntWorkOrderSubTaskId,
                                          WorkOrderNo = subTask.StrWorkOrderNo,
                                          BookPlanSubTaskId = (long)subTask.IntBookPlanSubTaskId,
                                          BookCode = subTask.StrBookCode,
                                          BookNameEnglish = b.StrBookNameEnglish,
                                          BookNameBangla = b.StrBookNameBangla,
                                          BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                          SubTaskAssigneeUserId = (long)subTask.IntSubTaskAssigneeUserId,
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
                                          Comment = subTask.StrComment,
                                      }).AsNoTracking().ToListAsync();

                res = subTasks;

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public async Task<List<tblGetWorkOrderSubTaskDto>> GetWorkOrderSubTaskHistoryList(long? businessUnitId, long userId)
        {
            try
            {
                List<tblGetWorkOrderSubTaskDto> res = new List<tblGetWorkOrderSubTaskDto>();

                var subTasks = await (from subTask in _dbContext.TblWorkOrderSubTask
                                      join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                      join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                      join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                      from unit in units.DefaultIfEmpty()
                                      join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                      from subtasklist in subtasklists.DefaultIfEmpty()
                                      join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                      from bu in buGroup.DefaultIfEmpty()
                                      where subTask.IsActive == true
                                      && subTask.IntBookPlanUnitId == businessUnitId && subTask.IsStatus == false || subTask.IsAccept == true && subTask.IntCreatedBy == userId
                                      orderby subTask.DteUpdatedDate descending
                                      select new tblGetWorkOrderSubTaskDto
                                      {
                                          WorkOrderSubTaskId = subTask.IntWorkOrderSubTaskId,
                                          WorkOrderNo = subTask.StrWorkOrderNo,
                                          BookPlanSubTaskId = (long)subTask.IntBookPlanSubTaskId,
                                          BookCode = subTask.StrBookCode,
                                          BookNameEnglish = b.StrBookNameEnglish,
                                          BookNameBangla = b.StrBookNameBangla,
                                          BookPlanSubTaskName = subtasklist.StrBookPlanSubTaskName,
                                          SubTaskAssigneeUserId = (long)subTask.IntSubTaskAssigneeUserId,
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
                                          Comment = subTask.StrComment,
                                      }).AsNoTracking().ToListAsync();

                res = subTasks;

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #region UpdateWorkOrderSubTaskStatus
        public async Task<MessageResponseModel> UpdateWorkOrderSubTaskStatus(tblUpdateWorkOrderSubTaskStatusDto workOrderStatus)
        {
            try
            {
                var mes = new MessageResponseModel();

                if (!await IsUserAuthorized(workOrderStatus.UpdatedBy))
                {
                    return CreateUnauthorizedResponse();
                }

                var WorkOrderSubTask = await GetWorkOrderSubTask(workOrderStatus.WorkOrderSubTaskId, workOrderStatus.BookCode);

                if (WorkOrderSubTask == null)
                {
                    return CreateNotFoundResponse();
                }

                mes = await ProcessActionType(workOrderStatus, WorkOrderSubTask);

                return mes;
            }
            catch (Exception ex)
            {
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
        private async Task<TblWorkOrderSubTask> GetWorkOrderSubTask(long WorkOrderSubTaskId, string bookCode)
        {
            return await _dbContext.TblWorkOrderSubTask.FirstOrDefaultAsync(b => b.IntWorkOrderSubTaskId == WorkOrderSubTaskId && b.StrBookCode == bookCode && b.IsActive == true);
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
        private async Task<MessageResponseModel> ProcessActionType(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            switch (subTaskStatus.ActionType?.ToLower())
            {
                case "done":
                    return await DoneSubTask(subTaskStatus, workOrderSubTask);
                case "pause":
                    return await PauseSubTask(subTaskStatus, workOrderSubTask);
                case "resume":
                    return await ResumeSubTask(subTaskStatus, workOrderSubTask);
                case "accept":
                    return await AcceptSubTask(subTaskStatus, workOrderSubTask);
                case "deny":
                    return await DenySubTask(subTaskStatus, workOrderSubTask);
                case "delete":
                    return await DeleteSubTask(subTaskStatus, workOrderSubTask);
                default:
                    return new MessageResponseModel
                    {
                        success = false,
                        statuscode = 400,
                        message = "Invalid action."
                    };
            }
        }
        private async Task<MessageResponseModel> DoneSubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            workOrderSubTask.IsDone = true;
            workOrderSubTask.StrCurrentStatus = "Done";
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "done", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task marked as done successfully."
            };
        }
        private async Task<MessageResponseModel> DeleteSubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            workOrderSubTask.IsStatus = false;
            workOrderSubTask.StrCurrentStatus = "Deleted";
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "delete", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task marked as done successfully."
            };
        }
        private async Task<MessageResponseModel> PauseSubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            workOrderSubTask.IsPause = true;
            workOrderSubTask.StrCurrentStatus = "Paused";
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;


            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "pause", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task paused successfully."
            };
        }
        private async Task<MessageResponseModel> ResumeSubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            bool checkIsPuse = await _dbContext.TblBookPlanRow.AnyAsync(b => b.IntBookPlanRowId == workOrderSubTask.IntBookPlanRowId && b.IsActive == true && b.IsPause == true);

            if (checkIsPuse)
            {
                return new MessageResponseModel
                {
                    success = false,
                    statuscode = 400,
                    message = "The task is paused. Resume the task before resuming the work order."
                };
            }


            workOrderSubTask.IsPause = false;
            workOrderSubTask.IsDone = false;
            workOrderSubTask.IsAccept = false;
            workOrderSubTask.StrCurrentStatus = "Assigned";
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "resume", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task resumed successfully."
            };
        }
        private async Task<MessageResponseModel> AcceptSubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            workOrderSubTask.IsAccept = true;
            workOrderSubTask.IsDone = true;
            workOrderSubTask.StrCurrentStatus = "Accepted";
            workOrderSubTask.NumReceivedAmount = subTaskStatus.ReceivedAmount;
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "accept", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            await _rndWriterBillRepository.CreateWorkOrderBill("F111", workOrderSubTask);

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task accepted successfully."
            };
        }
        private async Task<MessageResponseModel> DenySubTask(tblUpdateWorkOrderSubTaskStatusDto subTaskStatus, TblWorkOrderSubTask workOrderSubTask)
        {
            workOrderSubTask.IsAccept = false;
            workOrderSubTask.IsDone = false;
            workOrderSubTask.IsPause = false;
            workOrderSubTask.StrCurrentStatus = "Assigned";
            workOrderSubTask.IntUpdatedBy = subTaskStatus.UpdatedBy;
            workOrderSubTask.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWorkOrderSubTask.Update(workOrderSubTask);

            var subTaskLog = CreateWorkOrderSubTaskLog(workOrderSubTask, "deny", subTaskStatus);
            _dbContext.TblWorkOrderSubTaskLog.Add(subTaskLog);

            await _dbContext.SaveChangesAsync();

            return new MessageResponseModel
            {
                success = true,
                statuscode = 200,
                message = "Sub-task deny successfully."
            };
        }
        private TblWorkOrderSubTaskLog CreateWorkOrderSubTaskLog(TblWorkOrderSubTask workOrderSubTask, string actionType, tblUpdateWorkOrderSubTaskStatusDto subTaskStatus)
        {
            return new TblWorkOrderSubTaskLog
            {
                IntWorkOrderSubTaskId = workOrderSubTask.IntWorkOrderSubTaskId,
                StrWorkOrderNo = workOrderSubTask.StrWorkOrderNo,
                IntBookPlanHeaderId = workOrderSubTask.IntBookPlanHeaderId,
                IntBookPlanRowId = workOrderSubTask.IntBookPlanRowId,
                IntBookPlanTaskId = workOrderSubTask.IntBookPlanTaskId,
                IntBookPlanSubTaskId = workOrderSubTask.IntBookPlanSubTaskId,
                StrBookCode = workOrderSubTask.StrBookCode,
                IntSubTaskAssigneeUserId = workOrderSubTask.IntSubTaskAssigneeUserId,
                NumAssignAmount = workOrderSubTask.NumAssignAmount,
                NumReceivedAmount = workOrderSubTask.NumReceivedAmount,
                IntBookPlanUnitId = workOrderSubTask.IntBookPlanUnitId,
                StrCurrentStatus = workOrderSubTask.StrCurrentStatus,
                StrActionType = actionType,
                StrPauseReason = subTaskStatus.PauseReason,
                IsDone = workOrderSubTask.IsDone,
                IsPause = workOrderSubTask.IsPause,
                IsAccept = workOrderSubTask.IsAccept,
                IntUpdatedBy = subTaskStatus.UpdatedBy,
                IntCreatedBy = subTaskStatus.UpdatedBy,
                DteCreatedDate = DateTime.Now,
                DteUpdatedDate = DateTime.Now,
                IsActive = true,
                IsStatus = workOrderSubTask.IsStatus,
            };
        }
        public async Task<List<tblSubTaskLogDto>> GetWorkOrderSubTaskLogs(long bookPlanWorkSubTaskId, string bookCode, long workOrderSubTaskId)//BookPlanSubTaskId
        {
            try
            {
                var query = await _dbContext.TblWorkOrderSubTaskLog
                                .Where(l => l.IntBookPlanSubTaskId == bookPlanWorkSubTaskId &&
                                            l.IntWorkOrderSubTaskId == workOrderSubTaskId &&
                                            l.StrBookCode == bookCode &&
                                            l.IsActive == true)
                                .OrderBy(l => l.DteCreatedDate)
                                .Select(l => new
                                {
                                    l.IntWorkOrderSubTaskLogId,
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
                        Id = (int)current.IntWorkOrderSubTaskLogId,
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
        #endregion

        #region Agreement

        #region Agreement create only
        public async Task<MessageResponseModel> CreateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement)
        {
            var response = new MessageResponseModel();

            try
            {
                // Validation checks
                var validationResult = await ValidateAgreement(agreement);
                if (!validationResult.IsValid)
                {
                    return new MessageResponseModel
                    {
                        message = validationResult.ErrorMessage,
                        success = false,
                        statuscode = 400
                    };
                }

                //Frontend send agreement type GA or WA there Genarel Agreement=GA or Writer Agreement=
                var agreementId = await GenerateAgreementId(agreement.AgreementType?.ToUpper() ?? "GA");


                using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    var header = await CreateAgreementHeader(agreement, agreementId);

                    if (agreement.AgreementDetails?.Any() == true)
                    {
                        await CreateAgreementDetails(agreement.AgreementDetails, header.IntAgreementHeaderId, agreement.UpdatedBy ?? 0);
                    }

                    if (agreement.UserId?.Any() == true)
                    {
                        await CreateUserAssignments(agreement.UserId, header.IntAgreementHeaderId, agreement.UpdatedBy ?? 0);
                    }

                    await transaction.CommitAsync();

                    return new MessageResponseModel
                    {
                        message = "Agreement created successfully",
                        success = true,
                        statuscode = 201
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new ApplicationException("Failed to save agreement", ex);
                }
            }
            catch (Exception ex)
            {
                return new MessageResponseModel
                {
                    message = $"Error creating RND Writer Agreement: {ex.Message}",
                    success = false,
                    statuscode = 500
                };
            }
        }
        private async Task<(bool IsValid, string ErrorMessage)> ValidateAgreement(tblCreateRndWriterAgreementDto agreement)
        {
            if (string.IsNullOrWhiteSpace(agreement.AgreementName))
            {
                return (false, "Agreement name is required");
            }

            var existingAgreement = await _dbContext.TblAgreementHeader.AnyAsync(x => x.StrAgreemenName.Trim().ToLower() == agreement.AgreementName.Trim().ToLower() && x.IsActive == true);

            if (existingAgreement)
            {
                return (false, "Agreement name already exists");
            }

            // 2. Validate user assignments
            if (agreement.UserId?.Any() == true)
            {
                var assignedUsers = await _dbContext.TblAgreementUserRow
                    .Where(x => x.IsActive == true && agreement.UserId.Contains(x.IntUserId))
                    .GroupBy(x => x.IntUserId).Select(g => new { UserId = g.Key, Count = g.Count() }).Where(x => x.Count > 0).ToListAsync();

                if (assignedUsers.Any())
                {
                    var conflictingUsers = string.Join(", ", assignedUsers.Select(u => u.UserId));
                    return (false, $"Users already assigned to other agreements: {conflictingUsers}");
                }
            }

            // 3. Validate agreement details for duplicates
            if (agreement.AgreementDetails?.Any() == true)
            {
                var ruleSet = new HashSet<string>();
                var duplicateRules = new List<string>();

                foreach (var detail in agreement.AgreementDetails)
                {
                    var combinations = GenerateRuleCombinations(detail);

                    foreach (var rule in combinations)
                    {
                        if (!ruleSet.Add(rule.Key))
                        {
                            duplicateRules.Add(rule.Description);
                        }
                    }
                }

                if (duplicateRules.Any())
                {
                    return (false, $"Duplicate rules found: {string.Join(" | ", duplicateRules)}");
                }
            }

            return (true, string.Empty);
        }
        private IEnumerable<(string Key, string Description)> GenerateRuleCombinations(tblCreateAgreementDetailsRowDto detail)
        {
            var bookClasses = detail.BookClassId?.Any() == true ? detail.BookClassId : new List<long> { 0 };
            var bookCategories = detail.BookCategoryId?.Any() == true ? detail.BookCategoryId : new List<long> { 0 };
            var bookTypes = detail.BookTypeId?.Any() == true ? detail.BookTypeId : new List<long> { 0 };
            var subTaskIds = detail.BookPlanSubTaskId?.Any() == true ? detail.BookPlanSubTaskId : new List<long> { 0 };

            return from classId in bookClasses
                   from categoryId in bookCategories
                   from typeId in bookTypes
                   from subTaskId in subTaskIds
                   select (
                       Key: $"{detail.BusinessUnitId}_{detail.RndSectionId}_{classId}_{categoryId}_{typeId}_{subTaskId}_{detail.MinAmount}_{detail.MaxAmount}",
                       Description: $"BU:{detail.BusinessUnitId},Section:{detail.RndSectionId}," +
                       $"Class:{classId},Category:{categoryId},Type:{typeId},Task:{subTaskId},MinAmount{detail.MinAmount},MaxAmount{detail.MaxAmount}"
                   );
        }
        private async Task<TblAgreementHeader> CreateAgreementHeader(tblCreateRndWriterAgreementDto agreement, string agreementId)
        {
            var header = new TblAgreementHeader
            {
                StrAgreementId = agreementId,
                StrAgreemenName = agreement.AgreementName,
                StrAgreementDescription = agreement.AgreementDescription,
                IntUpdatedBy = agreement.UpdatedBy,
                IntCreatedBy = agreement.UpdatedBy,
                DteCreatedDate = DateTime.Now,
                DteUpdatedDate = DateTime.Now,
                IsActive = true,
                IsStatus = true
            };

            _dbContext.TblAgreementHeader.Add(header);
            await _dbContext.SaveChangesAsync();
            return header;
        }
        private async Task CreateAgreementDetails(List<tblCreateAgreementDetailsRowDto> details, long headerId, long updatedBy)
        {
            var detailEntities = new List<TblAgreementDetailsRow>();

            foreach (var detail in details)
            {
                var ruleNo = GenerateAgreementRuleNo();
                var combinations = GenerateDetailCombinations(detail, headerId, updatedBy, ruleNo).ToList();
                detailEntities.AddRange(combinations);
            }

            // Process in batches to avoid memory issues with large datasets
            for (int i = 0; i < detailEntities.Count; i += BatchSize)
            {
                var batch = detailEntities.Skip(i).Take(BatchSize);
                _dbContext.TblAgreementDetailsRow.AddRange(batch);
                await _dbContext.SaveChangesAsync();
            }
        }
        private IEnumerable<TblAgreementDetailsRow> GenerateDetailCombinations(tblCreateAgreementDetailsRowDto detail, long headerId, long updatedBy, string ruleNo)
        {
            var bookClasses = detail.BookClassId?.Any() == true ? detail.BookClassId : new List<long> { 0 };
            var bookCategories = detail.BookCategoryId?.Any() == true ? detail.BookCategoryId : new List<long> { 0 };
            var bookTypes = detail.BookTypeId?.Any() == true ? detail.BookTypeId : new List<long> { 0 };
            var subTaskIds = detail.BookPlanSubTaskId?.Any() == true ? detail.BookPlanSubTaskId : new List<long> { 0 };

            var now = DateTime.Now;

            return from classId in bookClasses
                   from categoryId in bookCategories
                   from typeId in bookTypes
                   from subTaskId in subTaskIds
                   select new TblAgreementDetailsRow
                   {
                       IntAgreementHeaderId = headerId,
                       IntBusinessUnitId = detail.BusinessUnitId,
                       IntRnDsectionId = detail.RndSectionId,
                       IntBookClassId = classId,
                       IntBookCategoryId = categoryId,
                       IntBookTypeId = typeId,
                       IntBookPlanSubTaskId = subTaskId,
                       NumMinAmount = detail.MinAmount,
                       NumMaxAmount = detail.MaxAmount,
                       NumFlexibility = detail.Flexibility,
                       IntUpdatedBy = updatedBy,
                       IntCreatedBy = updatedBy,
                       DteCreatedDate = now,
                       DteUpdatedDate = now,
                       IsActive = true,
                       IsStatus = true,
                       StrAgreementRuleId = ruleNo
                   };
        }
        private async Task CreateUserAssignments(List<long> userIds, long headerId, long updatedBy)
        {
            var now = DateTime.Now;
            var userEntities = userIds.Select(userId => new TblAgreementUserRow
            {
                IntAgreementHeaderId = headerId,
                IntUserId = userId,
                IntUpdatedBy = updatedBy,
                IntCreatedBy = updatedBy,
                DteCreatedDate = now,
                IsActive = true,
                IsStatus = true
            }).ToList();

            for (int i = 0; i < userEntities.Count; i += BatchSize)
            {
                var batch = userEntities.Skip(i).Take(BatchSize);
                _dbContext.TblAgreementUserRow.AddRange(batch);
                await _dbContext.SaveChangesAsync();
            }
        }
        #endregion
        private string GenerateAgreementRuleNo()
        {
            string prefix = "AGR";
            string currentDate = DateTime.Now.ToString("yyMM");


            string uniqueDigits = (DateTime.Now.Ticks % 100000).ToString("D5");

            return $"{prefix}{currentDate}{uniqueDigits}";
        }
        public async Task<string> GenerateAgreementId(string prefix)
        {
            // Ensure prefix is only 2 characters
            if (prefix.Length > 2)
            {
                prefix = prefix.Substring(0, 2);
            }

            // Get year and month parts
            string yearPart = DateTime.Now.ToString("yy");
            string monthPart = DateTime.Now.ToString("MM");

            // Generate the base ID to search for
            string baseId = $"{prefix}{yearPart}{monthPart}";

            // Find the last agreement ID with the same prefix, year, and month
            var lastAgreementId = await _dbContext.TblAgreementHeader
                                    .Where(x => x.StrAgreementId.StartsWith(baseId))
                                    .OrderByDescending(x => x.StrAgreementId)
                                    .Select(x => x.StrAgreementId)
                                    .FirstOrDefaultAsync();

            int sequence = 1;

            // Extract and increment the sequence number if a previous ID exists
            if (!string.IsNullOrEmpty(lastAgreementId) && lastAgreementId.Length >= baseId.Length)
            {
                string numericPart = lastAgreementId.Substring(baseId.Length);
                if (int.TryParse(numericPart, out int lastSequence))
                {
                    sequence = lastSequence + 1;
                }
            }

            // Calculate the length of the sequence part
            int remainingDigits = 9 - baseId.Length;
            string formatString = new string('0', remainingDigits);

            // Return the final agreement ID
            return $"{baseId}{sequence.ToString(formatString)}";
        }
        public async Task<List<tblGetRndWriterAgreementDto>> GetRndWriterAgreementById(string? agreementId)
        {
            try
            {
                var query = from agreement in _dbContext.TblAgreementHeader
                            where string.IsNullOrEmpty(agreementId) || agreement.StrAgreementId == agreementId
                            select new tblGetRndWriterAgreementDto
                            {
                                AgreementId = agreement.StrAgreementId,
                                AgreementDate = (DateTime)agreement.DteCreatedDate,
                                AgreementUpdateDate = (DateTime)agreement.DteUpdatedDate,
                                UserId = (from user in _dbContext.TblAgreementUserRow
                                          join userInfo in _dbContext.TblUserInfo on user.IntUserId equals userInfo.IntUserId
                                          where user.IntAgreementHeaderId == agreement.IntAgreementHeaderId && user.IsActive == true && userInfo.IsActive == true
                                          select new tblAgreementUserDto
                                          {
                                              UserId = userInfo.IntUserId,
                                              UserName = userInfo.StrUserFullName
                                          }).ToList(),
                                AgreementDetails = (from detail in _dbContext.TblAgreementDetailsRow
                                                    join bc in _dbContext.TblBookClass on detail.IntBookClassId equals bc.IntBookClassId
                                                    join bcat in _dbContext.TblBookCategory on detail.IntBookCategoryId equals bcat.IntBookCategoryId
                                                    join bt in _dbContext.TblBookType on detail.IntBookTypeId equals bt.IntBookTypeId
                                                    join bps in _dbContext.TblBookPlanSubTask on detail.IntBookPlanSubTaskId equals bps.IntBookPlanSubTaskId
                                                    where detail.IntAgreementHeaderId == agreement.IntAgreementHeaderId && detail.IsActive == true
                                                    group new { detail, bc, bcat, bt, bps } by new { detail.IntBusinessUnitId, detail.IntRnDsectionId, detail.NumMinAmount, detail.NumMaxAmount, detail.StrAgreementRuleId } into grouped
                                                    select new tblGetAgreementDetailsRowDto
                                                    {
                                                        AgreementRuleId = grouped.Key.StrAgreementRuleId,
                                                        BusinessUnitId = grouped.Key.IntBusinessUnitId,
                                                        BusinessUnitName = (from bu in _dbContext.TblBusinessUnit
                                                                            where bu.IntBusinessUnitId == grouped.Key.IntBusinessUnitId
                                                                            select bu.StrCompanyName).FirstOrDefault() ?? string.Empty,
                                                        RndSectionId = grouped.Key.IntRnDsectionId,
                                                        RndSectionName = (from rnd in _dbContext.TblRnDsection
                                                                          where rnd.IntRnDsectionId == grouped.Key.IntRnDsectionId
                                                                          select rnd.StrRnDsectionName).FirstOrDefault() ?? string.Empty,
                                                        bookDetails = new tblBusnessUnitRndSection
                                                        {
                                                            BookClass = string.Join(" | ", grouped.Select(g => g.bc.StrBookClassName).Distinct().ToList()),
                                                            BookCategory = string.Join(" | ", grouped.Select(g => g.bcat.StrBookCategoryName).Distinct().ToList()),
                                                            BookType = string.Join(" | ", grouped.Select(g => g.bt.StrBookTypeName).Distinct().ToList()),
                                                            BookPlanSubTask = string.Join(" | ", grouped.Select(g => g.bps.StrBookPlanSubTaskName).Distinct().ToList())
                                                        },
                                                        MinAmount = grouped.Max(d => d.detail.NumMinAmount),
                                                        MaxAmount = grouped.Max(d => d.detail.NumMaxAmount),
                                                        Flexibility = grouped.Select(d => d.detail.NumFlexibility).FirstOrDefault()
                                                    }).ToList()
                            };

                List<tblGetRndWriterAgreementDto> res = await query.OrderByDescending(a => a.AgreementUpdateDate).ToListAsync();

                return res;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching RND Writer Agreements: {ex.Message}", ex);
            }
        }


        public async Task<MessageResponseModel> UpdateRndWriterAgreement(tblCreateRndWriterAgreementDto agreement)
        {
            var mes = new MessageResponseModel();
            try
            {
                var existingAgreement = await _dbContext.TblAgreementHeader
                    .FirstOrDefaultAsync(x => x.StrAgreementId == agreement.AgreementId && x.IsActive == true);

                if (existingAgreement == null)
                {
                    return new MessageResponseModel
                    {
                        message = "Agreement Id does not exist",
                        success = false,
                        statuscode = 404
                    };
                }

                using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    existingAgreement.IntUpdatedBy = agreement.UpdatedBy;
                    existingAgreement.DteUpdatedDate = DateTime.Now;

                    if (agreement.AgreementDetails?.Any() == true)
                    {
                        // Get existing details in one query
                        var existingDetails = await _dbContext.TblAgreementDetailsRow
                            .Where(x => x.IntAgreementHeaderId == existingAgreement.IntAgreementHeaderId && x.IsActive == true)
                            .ToListAsync();

                        // Create a more precise way to check combinations using a custom struct
                        var existingCombinations = new HashSet<AgreementCombination>(
                            existingDetails.Select(x => new AgreementCombination(
                                x.IntBusinessUnitId,
                                x.IntRnDsectionId,
                                x.IntBookClassId,
                                x.IntBookCategoryId,
                                x.IntBookTypeId,
                                x.IntBookPlanSubTaskId,
                                x.NumMinAmount,
                                x.NumMaxAmount
                            ))
                        );

                        // Create all new combinations and check for duplicates
                        var newDetailEntities = new List<TblAgreementDetailsRow>();
                        foreach (var detail in agreement.AgreementDetails)
                        {
                            var AgreementRuleNo = GenerateAgreementRuleNo();
                            var bookClasses = detail.BookClassId?.DefaultIfEmpty(0) ?? new[] { 0L };
                            var bookCategories = detail.BookCategoryId?.DefaultIfEmpty(0) ?? new[] { 0L };
                            var bookTypes = detail.BookTypeId?.DefaultIfEmpty(0) ?? new[] { 0L };
                            var subTaskIds = detail.BookPlanSubTaskId?.DefaultIfEmpty(0) ?? new[] { 0L };

                            var combinations =
                                from classId in bookClasses
                                from categoryId in bookCategories
                                from typeId in bookTypes
                                from subTaskId in subTaskIds
                                select new AgreementCombination(
                                    detail.BusinessUnitId,
                                    detail.RndSectionId,
                                    classId,
                                    categoryId,
                                    typeId,
                                    subTaskId,
                                    detail.MinAmount,
                                    detail.MaxAmount
                                );

                            foreach (var combo in combinations)
                            {
                                if (existingCombinations.Contains(combo))
                                {
                                    return new MessageResponseModel
                                    {
                                        message = "Duplicate agreement details exist. No changes saved.",
                                        success = false,
                                        statuscode = 409
                                    };
                                }

                                newDetailEntities.Add(new TblAgreementDetailsRow
                                {
                                    IntAgreementHeaderId = existingAgreement.IntAgreementHeaderId,
                                    IntBusinessUnitId = combo.BusinessUnitId,
                                    IntRnDsectionId = combo.RndSectionId,
                                    IntBookClassId = combo.BookClassId,
                                    IntBookCategoryId = combo.BookCategoryId,
                                    IntBookTypeId = combo.BookTypeId,
                                    IntBookPlanSubTaskId = combo.BookPlanSubTaskId,
                                    NumMinAmount = combo.MinAmount,
                                    NumMaxAmount = combo.MaxAmount,
                                    NumFlexibility = detail.Flexibility,
                                    IntUpdatedBy = agreement.UpdatedBy,
                                    IntCreatedBy = agreement.UpdatedBy,
                                    DteCreatedDate = DateTime.Now,
                                    DteUpdatedDate = DateTime.Now,
                                    IsActive = true,
                                    IsStatus = true,
                                    StrAgreementRuleId = AgreementRuleNo,
                                });
                            }
                        }

                        if (newDetailEntities.Any())
                        {
                            _dbContext.TblAgreementDetailsRow.AddRange(newDetailEntities);
                            await _dbContext.SaveChangesAsync();
                        }
                    }

                    // Rest of the code remains the same...

                    await transaction.CommitAsync();
                    return new MessageResponseModel
                    {
                        message = "Agreement updated successfully",
                        success = true,
                        statuscode = 200
                    };
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new MessageResponseModel
                    {
                        message = $"Error updating agreement: {ex.Message}",
                        success = false,
                        statuscode = 500
                    };
                }
            }
            catch (Exception ex)
            {
                return new MessageResponseModel
                {
                    message = $"Error updating RND Writer Agreement: {ex.Message}",
                    success = false,
                    statuscode = 500
                };
            }
        }

        // Custom struct for exact comparison
        public readonly struct AgreementCombination : IEquatable<AgreementCombination>
        {
            public readonly long BusinessUnitId;
            public readonly long RndSectionId;
            public readonly long BookClassId;
            public readonly long BookCategoryId;
            public readonly long BookTypeId;
            public readonly long BookPlanSubTaskId;
            public readonly decimal MinAmount;
            public readonly decimal MaxAmount;

            public AgreementCombination(
                long businessUnitId, long rndSectionId, long bookClassId,
                long bookCategoryId, long bookTypeId, long bookPlanSubTaskId,
                decimal minAmount, decimal maxAmount)
            {
                BusinessUnitId = businessUnitId;
                RndSectionId = rndSectionId;
                BookClassId = bookClassId;
                BookCategoryId = bookCategoryId;
                BookTypeId = bookTypeId;
                BookPlanSubTaskId = bookPlanSubTaskId;
                MinAmount = minAmount;
                MaxAmount = maxAmount;
            }

            public bool Equals(AgreementCombination other)
            {
                return BusinessUnitId == other.BusinessUnitId &&
                       RndSectionId == other.RndSectionId &&
                       BookClassId == other.BookClassId &&
                       BookCategoryId == other.BookCategoryId &&
                       BookTypeId == other.BookTypeId &&
                       BookPlanSubTaskId == other.BookPlanSubTaskId &&
                       MinAmount == other.MinAmount &&
                       MaxAmount == other.MaxAmount;
            }

            public override bool Equals(object obj)
            {
                return obj is AgreementCombination other && Equals(other);
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    var hashCode = BusinessUnitId.GetHashCode();
                    hashCode = (hashCode * 397) ^ RndSectionId.GetHashCode();
                    hashCode = (hashCode * 397) ^ BookClassId.GetHashCode();
                    hashCode = (hashCode * 397) ^ BookCategoryId.GetHashCode();
                    hashCode = (hashCode * 397) ^ BookTypeId.GetHashCode();
                    hashCode = (hashCode * 397) ^ BookPlanSubTaskId.GetHashCode();
                    hashCode = (hashCode * 397) ^ MinAmount.GetHashCode();
                    hashCode = (hashCode * 397) ^ MaxAmount.GetHashCode();
                    return hashCode;
                }
            }
        }
        public async Task<MessageResponseModel> RemoveRndWriterAgreementDetails(tblRemoveRndWriterAgreementDetailsDto removeAgreement)
        {
            var mes = new MessageResponseModel();

            try
            {
                // Find the agreement header ID first
                var agreementHeader = await _dbContext.TblAgreementHeader
                    .FirstOrDefaultAsync(x => x.StrAgreementId == removeAgreement.agreementId && x.IsActive == true);

                if (agreementHeader == null)
                {
                    mes.message = "Agreement not found";
                    mes.success = false;
                    mes.statuscode = 404;
                    return mes;
                }

                using (var transaction = await _dbContext.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Find all matching detail rows
                        var detailsToDeactivate = await _dbContext.TblAgreementDetailsRow
                            .Where(x => x.IntAgreementHeaderId == agreementHeader.IntAgreementHeaderId
                                   && x.StrAgreementRuleId.Trim().ToLower() == removeAgreement.AgreementRuleId.Trim().ToLower()
                                   && x.IsActive == true).AsNoTracking().ToListAsync();


                        if (!detailsToDeactivate.Any())
                        {
                            mes.message = "No matching agreement details found";
                            mes.success = false;
                            mes.statuscode = 404;
                            return mes;
                        }

                        // Deactivate all matching rows
                        foreach (var detail in detailsToDeactivate)
                        {
                            detail.IsActive = false;
                            detail.IntUpdatedBy = removeAgreement.UpdatedBy;
                            detail.DteUpdatedDate = DateTime.Now;
                        }

                        _dbContext.TblAgreementDetailsRow.UpdateRange(detailsToDeactivate);
                        await _dbContext.SaveChangesAsync();

                        bool existAgreement = await _dbContext.TblAgreementDetailsRow.AnyAsync(x => x.IntAgreementHeaderId == agreementHeader.IntAgreementHeaderId && x.IsActive == true);

                        if (!existAgreement)
                        {
                            agreementHeader.IsActive = false;
                            agreementHeader.IntUpdatedBy = removeAgreement.UpdatedBy;
                            agreementHeader.DteUpdatedDate = DateTime.Now;
                            _dbContext.TblAgreementHeader.Update(agreementHeader);

                            var agreementUsers = await _dbContext.TblAgreementUserRow
                                .Where(x => x.IntAgreementHeaderId == agreementHeader.IntAgreementHeaderId && x.IsActive == true)
                                .ToListAsync();

                            foreach (var user in agreementUsers)
                            {
                                user.IsActive = false;
                                user.IntUpdatedBy = removeAgreement.UpdatedBy;
                                user.DteUpdatedDate = DateTime.Now;
                            }
                            _dbContext.TblAgreementUserRow.UpdateRange(agreementUsers);
                        }


                        await _dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();

                        mes.message = $"Successfully deactivated  agreement detail.";//{detailsToDeactivate.Count} rows
                        mes.success = true;
                        mes.statuscode = 200;
                        return mes;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        mes.message = $"Error removing agreement details: {ex.Message}";
                        mes.success = false;
                        mes.statuscode = 500;
                        return mes;
                    }
                }
            }
            catch (Exception ex)
            {
                mes.message = $"Error: {ex.Message}";
                mes.success = false;
                mes.statuscode = 500;
                return mes;
            }
        }
        public async Task<MessageResponseModel> UpdateRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser)
        {
            try
            {
                var mes = new MessageResponseModel();


                var existingAgreement = await _dbContext.TblAgreementHeader.FirstOrDefaultAsync(x => x.StrAgreementId == agreementUser.AgreementId && x.IsActive == true);

                if (existingAgreement == null)
                {
                    mes.message = "Agreement not found";
                    mes.success = false;
                    mes.statuscode = 404;
                    return mes;
                }

                var activeUsersInAgreement = await _dbContext.TblAgreementUserRow.Where(x => x.IsActive == true).AsNoTracking().Select(x => x.IntUserId).ToListAsync();
                var duplicateUsers = agreementUser.Users.Where(id => activeUsersInAgreement.Contains(id)).ToList();

                if (duplicateUsers.Any())
                {
                    // Retrieve duplicate user names for better messaging
                    var duplicateUserNames = await _dbContext.TblUserInfo
                        .Where(user => duplicateUsers.Contains(user.IntUserId))
                        .Select(user => user.StrUserFullName).AsNoTracking().ToListAsync();

                    mes.message = $"The following users are already linked to an agreement: {string.Join(", ", duplicateUserNames)}";
                    mes.success = false;
                    mes.statuscode = 409;
                    return mes;
                }

                // Add new users that are not in any active agreement
                foreach (var userId in agreementUser.Users.Except(activeUsersInAgreement))
                {
                    var newAgreementUser = new TblAgreementUserRow
                    {
                        IntAgreementHeaderId = existingAgreement.IntAgreementHeaderId,
                        IntUserId = userId,
                        IntUpdatedBy = agreementUser.UpdatedBy,
                        IntCreatedBy = agreementUser.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        IsStatus = true
                    };
                    await _dbContext.TblAgreementUserRow.AddAsync(newAgreementUser);
                }

                await _dbContext.SaveChangesAsync();

                mes.message = "Agreement users updated successfully";
                mes.success = true;
                mes.statuscode = 200;
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating agreement users.", ex);
            }
        }
        public async Task<MessageResponseModel> RemoveRndWriterAgreementUser(tblUpdateRndWriterAgreementUserDto agreementUser)
        {
            try
            {
                var mes = new MessageResponseModel();

                // Check if AgreementId exists
                var existingAgreement = await _dbContext.TblAgreementHeader
                    .FirstOrDefaultAsync(x => x.StrAgreementId == agreementUser.AgreementId && x.IsActive == true);

                if (existingAgreement == null)
                {
                    mes.message = "Agreement not found";
                    mes.success = false;
                    mes.statuscode = 404;
                    return mes;
                }

                // Retrieve the users currently linked to the agreement
                var usersInAgreement = await _dbContext.TblAgreementUserRow
                    .Where(x => x.IntAgreementHeaderId == existingAgreement.IntAgreementHeaderId && x.IsActive == true)
                    .ToListAsync();

                // Identify users in the provided list who are part of the agreement
                var usersToRemove = usersInAgreement.Where(x => agreementUser.Users.Contains(x.IntUserId)).ToList();

                if (!usersToRemove.Any())
                {
                    mes.message = "No users found in the agreement for removal";
                    mes.success = false;
                    mes.statuscode = 404;
                    return mes;
                }

                // Deactivate the users and prepare their names for the response
                //var removedUserNames = new List<string>();
                foreach (var user in usersToRemove)
                {
                    user.IsActive = false;
                    user.IntUpdatedBy = agreementUser.UpdatedBy;
                    user.DteUpdatedDate = DateTime.Now;

                    //removedUserNames.Add((await _dbContext.TblUserInfo.FindAsync(user.IntUserId))?. ?? "Unknown User");
                    _dbContext.TblAgreementUserRow.Update(user);
                }

                await _dbContext.SaveChangesAsync();

                mes.message = $"Users removed successfully ";//{string.Join(", ", removedUserNames)}
                mes.success = true;
                mes.statuscode = 200;
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while removing users from the agreement.", ex);
            }
        }

        #endregion

        #region Pasting Order
        public async Task<List<tblGetPastingOrderBookListDto>> GetPastingOrderBookList(long? businessUnitId, long? userId)
        {
            try
            {

                string g = await _dbContext.TblGlobalSettings.Where(gs => gs.StrSettingkey == "psating_order_book").Select(gs => gs.StrSettingValue).FirstOrDefaultAsync();

                var pastingOrderBookList = JsonConvert.DeserializeObject<PastingOrderBookList>(g);

                var completedTaskIds = pastingOrderBookList?.PastingOrderBookCondition.FirstOrDefault(x => x.BusinessUnit == businessUnitId)?.TaskList;

                if (completedTaskIds == null || !completedTaskIds.Any())
                {
                    throw new Exception("No task list found for the specified business unit.");
                }

                //var completedTaskIds = new[] { 1, 2, 3, 4 };

                var booksWithCompletedTasks = await _dbContext.TblBookPlanRow
                                            .Where(bpr => bpr.IntBusinessUnitId == businessUnitId && bpr.IsActive == true && bpr.IsStatus == true)
                                            .GroupBy(bpr => bpr.StrBookCode).Where(g => completedTaskIds.All(id =>
                                                g.Any(bpr => bpr.IntBookPlanTaskId == id) && g.Where(bpr => bpr.IntBookPlanTaskId == id).All(bpr => bpr.IsDone == true && bpr.IsAccept == true)
                                            )).Select(g => g.Key).ToListAsync();


                List<tblGetPastingOrderBookListDto> res = new List<tblGetPastingOrderBookListDto>();

                res = await (from bph in _dbContext.TblBookPlanHeader
                                 //join bpr in _dbContext.TblBookPlanRow on bph.IntBookPlanHeaderId equals bpr.IntBookPlanHeaderId
                                 //join u in _dbContext.TblUserInfo on bpr.IntAssigneeUserId equals u.IntUserId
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
                             where bph.IsActive == true && bph.IsPasting == false
                                   && b.IsActive == true
                                   && booksWithCompletedTasks.Contains(bph.StrBookCode)
                                   && bph.IntCreatedBy == userId
                             group new { b, bu, bm, ps, bc, bcat, bt, e, ey, s, p, part, v, o, rnd, bs, pro, bonus, bph } by bph.StrBookCode into bookGroup
                             select new tblGetPastingOrderBookListDto
                             {
                                 id = bookGroup.First().b.IntBookId,
                                 label = bookGroup.Key,
                                 PlanId = bookGroup.First().bph.StrPlanId,
                                 BookPlanHeaderId = bookGroup.First().bph.IntBookPlanHeaderId,
                                 PlannedForma = bookGroup.First().bph.NumPlannedForma,
                                 BookInfo = new tblPastingOrderInfoDto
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

                return res;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting pasting order book list: {ex.Message}", ex);
            }
        }
        public async Task<MessageResponseModel> CreateBookPastingOrder(tblCreateBookPastingOrderDto pastingOrder)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                using (var transaction = await _dbContext.Database.BeginTransactionAsync())
                {
                    // Insert into TblBookPageInfo
                    var pageInfo = new TblBookPageInfo
                    {
                        StrBookCode = pastingOrder.BookCode,
                        NumPageInner1 = pastingOrder.PageInfo.PageInner1 ?? 0,
                        NumPageInner2 = pastingOrder.PageInfo.PageInner2 ?? 0,
                        NumPageSuggesttion = pastingOrder.PageInfo.PageSuggesttion ?? 0,
                        NumPageIndex = pastingOrder.PageInfo.PageIndex ?? 0,
                        NumPageMainPart = pastingOrder.PageInfo.PageMainPart,
                        NumPageLastPart = pastingOrder.PageInfo.PageLastPart ?? 0,
                        NumTotalPage = pastingOrder.PageInfo.TotalPage ?? 0,
                        IntUpdatedBy = pastingOrder.UpdatedBy,
                        IntCreatedBy = pastingOrder.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _dbContext.TblBookPageInfo.Add(pageInfo);
                    await _dbContext.SaveChangesAsync();

                    // Insert into TblPastingInnerInfo
                    var innerInfo = new TblPastingInnerInfo
                    {
                        StrBookCode = pastingOrder.BookCode,
                        NumBlackColor = pastingOrder.InnerInfo.InnerBlackColor ?? 0,
                        NumOneColor = pastingOrder.InnerInfo.InnerOneColor ?? 0,
                        NumTwoColor = pastingOrder.InnerInfo.InnerTwoColor ?? 0,
                        NumThreeColor = pastingOrder.InnerInfo.InnerThreeColor ?? 0,
                        NumFourColor = pastingOrder.InnerInfo.InnerFourColor ?? 0,
                        NumTotalColor = pastingOrder.InnerInfo.InnerTotalColor ?? 0,
                        IntUpdatedBy = pastingOrder.UpdatedBy,
                        IntCreatedBy = pastingOrder.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _dbContext.TblPastingInnerInfo.Add(innerInfo);
                    await _dbContext.SaveChangesAsync();

                    // Insert into TblPastingFormaInfo
                    var formaInfo = new TblPastingFormaInfo
                    {
                        StrBookCode = pastingOrder.BookCode,
                        NumBlackColor = pastingOrder.FormaInfo.FormaBlackColor ?? 0,
                        NumOneColor = pastingOrder.FormaInfo.FormaOneColor ?? 0,
                        NumTwoColor = pastingOrder.FormaInfo.FormaTwoColor ?? 0,
                        NumThreeColor = pastingOrder.FormaInfo.FormaThreeColor ?? 0,
                        NumFourColor = pastingOrder.FormaInfo.FormaFourColor ?? 0,
                        NumTotalColor = pastingOrder.FormaInfo.FormaTotalColor ?? 0,
                        IntUpdatedBy = pastingOrder.UpdatedBy,
                        IntCreatedBy = pastingOrder.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _dbContext.TblPastingFormaInfo.Add(formaInfo);
                    await _dbContext.SaveChangesAsync();

                    // Insert into TblPastingPostaniInfo
                    var postaniInfo = new TblPastingPostaniInfo
                    {
                        StrBookCode = pastingOrder.BookCode,
                        NumBlackColor = pastingOrder.PostaniInfo.PostaniBlackColor ?? 0,
                        NumOneColor = pastingOrder.PostaniInfo.PostaniOneColor ?? 0,
                        NumTwoColor = pastingOrder.PostaniInfo.PostaniTwoColor ?? 0,
                        NumThreeColor = pastingOrder.PostaniInfo.PostaniThreeColor ?? 0,
                        NumFourColor = pastingOrder.PostaniInfo.PostaniFourColor ?? 0,
                        NumTotalColor = pastingOrder.PostaniInfo.PostaniTotalColor ?? 0,
                        IntUpdatedBy = pastingOrder.UpdatedBy,
                        IntCreatedBy = pastingOrder.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    _dbContext.TblPastingPostaniInfo.Add(postaniInfo);
                    await _dbContext.SaveChangesAsync();

                    string orderNumber = await GenerateOrderNumberAsync(pastingOrder.BookCode[0]);
                    // Insert into TblPastingOrder
                    var pastingOrderEntity = new TblPastingOrder
                    {
                        StrPastingOrderNo = orderNumber,
                        StrBookCode = pastingOrder.BookCode,
                        IntBookSizeId = pastingOrder.BookSizeId,
                        IntBookSettingsId = pastingOrder.BookSettingsId,
                        NumPlanForma = pastingOrder.PlanForma ?? 0,
                        NumReceivedForma = pastingOrder.ReceivedForma,
                        NumAcceptedForma = pastingOrder.AcceptedForma ?? 0,
                        IntBookPageInfoId = pageInfo.IntBookPageInfoId,
                        IntPastingInnerInfoId = innerInfo.IntPastingInnerInfoId,
                        IntPastingFormaInfoId = formaInfo.IntPastingFormaInfoId,
                        IntPastingPostaniInfoId = postaniInfo.IntPastingPostaniInfoId,
                        IntMachineInnerId = pastingOrder.MachineInnerId,
                        IntMachineFormaId = pastingOrder.MachineFormaId,
                        IntMachinePostaniId = pastingOrder.MachinePostaniId,
                        NumTotalBookForma = pastingOrder.NumTotalBookForma,
                        IntBookCoverId = pastingOrder.BookCoverId,
                        IntBookBindingTypeId = pastingOrder.BookBindingTypeId,
                        IntRunInfo = pastingOrder.RunInfo ?? 0,
                        IntZuriInfo = pastingOrder.ZuriInfo ?? 0,
                        IntPastingPartyId = pastingOrder.PastingPartyId,
                        NumPastingBillForma = pastingOrder.PastingBillForma,
                        NumPastingBill = pastingOrder.PastingBill,
                        NumTotalPastingBill = pastingOrder.TotalPastingBill,
                        IntUpdatedBy = pastingOrder.UpdatedBy,
                        IntCreatedBy = pastingOrder.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        StrComment = pastingOrder.Comment,
                    };
                    _dbContext.TblPastingOrder.Add(pastingOrderEntity);

                    var sendForPastingOrder = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == pastingOrder.BookCode && b.IsPasting == false && b.IsActive == true).FirstOrDefaultAsync();
                    var bookPlanHeader = await _dbContext.TblBookPlanHeader.Where(b => b.StrBookCode == pastingOrder.BookCode && b.IsPasting == false && b.IsActive == true).FirstOrDefaultAsync();

                    if (sendForPastingOrder != null && bookPlanHeader != null)
                    {
                        bookPlanHeader.IsPasting = true;
                        bookPlanHeader.StrCurrentStatus = "Send For Pasting";
                        bookPlanHeader.IntUpdatedBy = pastingOrder.UpdatedBy;
                        bookPlanHeader.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblBookPlanHeader.Update(bookPlanHeader);

                        sendForPastingOrder.IsPasting = true;
                        sendForPastingOrder.IntUpdatedBy = pastingOrder.UpdatedBy;
                        sendForPastingOrder.DteUpdatedDate = DateTime.Now;
                        _dbContext.TblBookInfo.Update(sendForPastingOrder);
                    }


                    await _dbContext.SaveChangesAsync();

                    LogModel Userlog = new LogModel
                    {
                        Message = $"{pastingOrderEntity.StrBookCode} Book Pasting order complete ",
                        JsonPayload = System.Text.Json.JsonSerializer.Serialize(pastingOrderEntity),
                        ActionType = "Pasting order",
                        UpdatedBy = pastingOrderEntity.IntUpdatedBy,
                    };

                    await _userLogService.CreateLog(Userlog);

                    // Commit transaction
                    await transaction.CommitAsync();

                    mes.success = true;
                    mes.message = "Pasting order created successfully.";
                    mes.statuscode = 201;
                }

                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating book pasting order: {ex.Message}", ex);
            }
        }

        private async Task<string> GenerateOrderNumberAsync(char companyPrefix)
        {

            string prefix = $"{companyPrefix}PS";

            string currentDate = DateTime.Now.ToString("yyMM");


            string pastingOrder = _dbContext.TblPastingOrder
                .Where(w => w.StrPastingOrderNo.StartsWith(prefix + currentDate) && w.IsActive == true)
                .OrderByDescending(w => w.IntPastingOrderId)
                .Select(w => w.StrPastingOrderNo)
                .FirstOrDefault();

            int nextSequence = 1;
            if (!string.IsNullOrEmpty(pastingOrder))
            {

                string last3Digits = pastingOrder.Substring(pastingOrder.Length - 3);
                if (int.TryParse(last3Digits, out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }

            string incrementalLast3Digits = nextSequence.ToString("D3");

            return $"{prefix}{currentDate}{incrementalLast3Digits}";
        }
        /*        public async Task<string> GenerateOrderNumberAsync(string bookCode)
        {
            string prefix = "PS";
            string yearMonth = DateTime.Now.ToString("yyMM");
            string shortBookCode = bookCode.Length >= 3 ? bookCode.Substring(0, 3).ToUpper() : bookCode.ToUpper();


            string sequence = await GetNextSequenceForCurrentMonthAsync(yearMonth);

            return $"{prefix}-{yearMonth}-{shortBookCode}-{sequence}";
        }
        private async Task<string> GetNextSequenceForCurrentMonthAsync(string yearMonth)
        {

            var lastOrder = await _dbContext.TblPastingOrder.Where(o => o.StrPastingOrderNo.Contains($"PST-{yearMonth}")).OrderByDescending(o => o.StrPastingOrderNo).FirstOrDefaultAsync();

            int nextSequence = 1;

            if (lastOrder != null)
            {
                string[] parts = lastOrder.StrPastingOrderNo.Split('-');
                if (parts.Length == 4 && int.TryParse(parts[3], out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }
            return nextSequence.ToString("D3");
        }*/
        public async Task<List<tblReleaseForProductionDto>> GetReleaseForProductionBookInfo(long? businessUnitId, long? userId)
        {
            try
            {
                List<tblReleaseForProductionDto> productionReleaseableBook = await (from bph in _dbContext.TblBookPlanHeader
                                                                                    join pasting in _dbContext.TblPastingOrder on bph.StrBookCode equals pasting.StrBookCode
                                                                                    join bpr in _dbContext.TblBookPlanRow on bph.IntBookPlanHeaderId equals bpr.IntBookPlanHeaderId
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
                                                                                    where bph.IsActive == true && bph.IsPasting == true && pasting.IsActive == true && bph.IsProduction == false
                                                                                    && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                                                                    && (userId == null || bpr.IntCreatedBy == userId)
                                                                                    group new { b, bu, bm, ps, bc, bcat, bt, e, ey, s, p, part, v, o, rnd, bs, pro, bonus, bpr } by b.IntBookId into g
                                                                                    select new tblReleaseForProductionDto
                                                                                    {
                                                                                        BookId = g.Key,
                                                                                        BookNameEnglish = g.First().b.StrBookNameEnglish,
                                                                                        BookNameBangla = g.First().b.StrBookNameBangla,
                                                                                        BookCode = g.First().b.StrBookCode,
                                                                                        MainBookCode = g.First().b.StrMainBookCode,
                                                                                        OldBookCode = g.First().b.StrOldBookCode,
                                                                                        BusinessUnitName = g.First().bu != null ? g.First().bu.StrCompanyName : null,
                                                                                        BookOptionName = g.First().o != null ? g.First().o.StrEditionTypeName : null,
                                                                                        BookModeName = g.First().bm != null ? g.First().bm.StrBookModeName : null,
                                                                                        RnDsectionName = g.First().rnd != null ? g.First().rnd.StrRnDsectionName : null,
                                                                                        SubProjectNameEnglish = g.First().pro != null ? g.First().pro.StrProjectNameEnglish : null,
                                                                                        SubProjectNameBangla = g.First().pro != null ? g.First().pro.StrProjectNameBangla : null,
                                                                                        BookGroupName = g.First().bs != null ? g.First().bs.StrBookGroupName : null,
                                                                                        PrintColor = g.First().b.IntPrintColor,
                                                                                        ProjectSeriesName = g.First().ps.StrProjectSeriesName,
                                                                                        BookClassName = g.First().bc.StrBookClassName,
                                                                                        BookCategoryName = g.First().bcat.StrBookCategoryName,
                                                                                        BookTypeName = g.First().bt.StrBookTypeName,
                                                                                        EditionVersion = g.First().b.IntEditionVersion,
                                                                                        Edition = g.First().e.StrYearNameEnglish,
                                                                                        ExamYear = g.First().ey.StrYearNameEnglish,
                                                                                        SubjectName = g.First().s.StrSubjectName,
                                                                                        PaperName = g.First().p.StrPaperName,
                                                                                        PartName = g.First().part.StrPartName,
                                                                                        VolumeName = g.First().v.StrVolumeName,
                                                                                        BonusCategoryName = g.First().bonus.StrBonusCategoryName,
                                                                                        PublisherId = g.First().b.IntPublisherId,
                                                                                        CountryId = g.First().b.IntCountryId ?? 0,
                                                                                        BookSourceId = g.First().b.IntBookSourceId,

                                                                                        CoverAndInnerDesignStatus = (from task in g
                                                                                                                     where (task.bpr.IntBookPlanTaskId == 5 || task.bpr.IntBookPlanTaskId == 11)
                                                                                                                     orderby task.bpr.IntBookPlanRowId descending
                                                                                                                     select task.bpr.IsDone == false ? task.bpr.StrCurrentStatus :
                                                                                                                            task.bpr.IsPause == false ? task.bpr.StrCurrentStatus :
                                                                                                                            task.bpr.IsAccept == false ? task.bpr.StrCurrentStatus :
                                                                                                                            !string.IsNullOrEmpty(task.bpr.StrCurrentStatus) ? task.bpr.StrCurrentStatus :
                                                                                                                            task.bpr.StrCurrentStatus).FirstOrDefault() ?? "",

                                                                                        TracingAndDeliveryStatus = (from task in g
                                                                                                                    where (task.bpr.IntBookPlanTaskId == 6 || task.bpr.IntBookPlanTaskId == 12)
                                                                                                                    orderby task.bpr.IntBookPlanRowId descending
                                                                                                                    select task.bpr.IsDone == false ? task.bpr.StrCurrentStatus :
                                                                                                                           task.bpr.IsPause == false ? task.bpr.StrCurrentStatus :
                                                                                                                           task.bpr.IsAccept == false ? task.bpr.StrCurrentStatus :
                                                                                                                           !string.IsNullOrEmpty(task.bpr.StrCurrentStatus) ? task.bpr.StrCurrentStatus :
                                                                                                                           task.bpr.StrCurrentStatus).FirstOrDefault() ?? "",

                                                                                        IsFinalized = g.Any(task => (task.bpr.IntBookPlanTaskId == 5 || task.bpr.IntBookPlanTaskId == 11) && task.bpr.IsAccept == true)
                                                                                                      && g.Any(task => (task.bpr.IntBookPlanTaskId == 6 || task.bpr.IntBookPlanTaskId == 12) && task.bpr.IsAccept == true)
                                                                                    }).ToListAsync();

                return productionReleaseableBook;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting release for production book list: {ex.Message}", ex);
            }
        }
        public async Task<MessageResponseModel> UpdateReleaseForProduction(tblUpdateReleaseForProductionDto releaseBook)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                using (var transaction = await _dbContext.Database.BeginTransactionAsync())
                {
                    try
                    {

                        var bookInfo = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == releaseBook.BookCode && b.IsActive == true && b.IsPasting == true).FirstOrDefaultAsync();

                        if (bookInfo == null)
                        {
                            mes.success = false;
                            mes.message = "Book not found.";
                            mes.statuscode = 404;
                            return mes;
                        }

                        bookInfo.IsProduction = true;
                        bookInfo.IntUpdatedBy = releaseBook.UpdatedBy;
                        bookInfo.DteUpdatedDate = DateTime.Now;

                        await _dbContext.SaveChangesAsync();

                        // Update TblBookPlanHeader
                        var bookPlanHeader = await _dbContext.TblBookPlanHeader.Where(b => b.StrBookCode == releaseBook.BookCode && b.IsActive == true && b.IsPasting == true).FirstOrDefaultAsync();

                        if (bookPlanHeader == null)
                        {
                            mes.success = false;
                            mes.message = "Book not found.";
                            mes.statuscode = 404;
                            return mes;
                        }
                        bookPlanHeader.IsProduction = true;
                        bookPlanHeader.StrCurrentStatus = "Complete";
                        bookPlanHeader.IntUpdatedBy = releaseBook.UpdatedBy;
                        bookPlanHeader.DteUpdatedDate = DateTime.Now;

                        await _dbContext.SaveChangesAsync();

                        LogModel Userlog = new LogModel
                        {
                            Message = $"{bookInfo.StrBookCode} Book Release for production complete successfully",
                            JsonPayload = System.Text.Json.JsonSerializer.Serialize(bookInfo),
                            ActionType = "Release production",
                            UpdatedBy = bookInfo.IntUpdatedBy,
                        };

                        await _userLogService.CreateLog(Userlog);

                        await transaction.CommitAsync();

                        mes.success = true;
                        mes.message = "Release for production updated successfully.";
                        mes.statuscode = 200;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        mes.success = false;
                        mes.message = $"Error updating release for production: {ex.Message}";
                        mes.statuscode = 500;
                    }
                }
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating release for production: {ex.Message}", ex);
            }
        }
        public async Task<List<tblGetPastingOrderBookInfoDto>> GetMyFinalizedBookInfo(long? businessUnitId, long? userId)
        {
            try
            {
                List<tblGetPastingOrderBookInfoDto> pastingOrderBookList = new List<tblGetPastingOrderBookInfoDto>();

                pastingOrderBookList = await (from po in _dbContext.TblPastingOrder
                                              join bph in _dbContext.TblBookPlanHeader on po.StrBookCode equals bph.StrBookCode
                                              join b in _dbContext.TblBookInfo on po.StrBookCode equals b.StrBookCode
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
                                              where b.IsActive == true && po.IsActive == true && bu.IsActive == true && bm.IsActive == true && ps.IsActive == true
                                              //&& bc.IsActive == true && bcat.IsActive == true && bt.IsActive == true && e.IsActive == true && ey.IsActive == true 
                                              //&& s.IsActive == true && p.IsActive == true && part.IsActive == true && v.IsActive == true && o.IsActive == true 
                                              //&& rnd.IsActive == true && bs.IsActive == true && pro.IsActive == true && bonus.IsActive == true
                                              && bph.IsActive == true && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId)
                                              //&& bph.IsPasting == true 
                                              && (userId == 0 || userId == null || bph.IntCreatedBy == userId)
                                              select new tblGetPastingOrderBookInfoDto
                                              {
                                                  PastingOrderId = po.IntPastingOrderId,
                                                  PastingOrderNo = po.StrPastingOrderNo,
                                                  BookCode = po.StrBookCode,
                                                  BookNameEnglish = b.StrBookNameEnglish,
                                                  BookNameBangla = b.StrBookNameBangla,
                                                  MainBookCode = b.StrMainBookCode,
                                                  OldBookCode = b.StrOldBookCode,
                                                  BusinessUnitName = bu.StrCompanyName,
                                                  BookOptionName = o.StrEditionTypeName,
                                                  BookModeName = bm.StrBookModeName,
                                                  RnDsectionName = rnd.StrRnDsectionName,
                                                  ProjectSeriesName = ps.StrProjectSeriesName,
                                                  SubProjectNameEnglish = pro.StrProjectNameEnglish,
                                                  SubProjectNameBangla = pro.StrProjectNameBangla,
                                                  PrintColor = b.IntPrintColor,
                                                  EditionVersion = b.IntEditionVersion == 0 ? null : b.IntEditionVersion,
                                                  BookGroupName = bs.StrBookGroupName,
                                                  BookClassName = bc.StrBookClassName,
                                                  BookCategoryName = bcat.StrBookCategoryName,
                                                  BookTypeName = bt.StrBookTypeName,
                                                  Edition = e.StrYearNameEnglish,
                                                  ExamYear = ey.StrYearNameEnglish,
                                                  SubjectName = s.StrSubjectName,
                                                  PaperName = p.StrPaperName,
                                                  PartName = part.StrPartName,
                                                  VolumeName = v.StrVolumeName,
                                                  BonusCategoryName = bonus.StrBonusCategoryName,
                                                  BookSourceId = b.IntBookSourceId,
                                                  CountryId = b.IntCountryId,
                                                  PublisherId = b.IntPublisherId,
                                                  CurrentStates = bph.StrCurrentStatus

                                              }).AsNoTracking().ToListAsync();

                return pastingOrderBookList;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting pasting order book info: {ex.Message}", ex);
            }
        }

        public async Task<List<tblGetBookPastingOrderDto>> GetBookPastingOrderById(string? bookCode, long? pastingOrderId)
        {
            try
            {
                List<tblGetBookPastingOrderDto> pastingOrderList = new List<tblGetBookPastingOrderDto>();

                pastingOrderList = await (from po in _dbContext.TblPastingOrder
                                          join bpi in _dbContext.TblBookPageInfo on po.IntBookPageInfoId equals bpi.IntBookPageInfoId
                                          join pii in _dbContext.TblPastingInnerInfo on po.IntPastingInnerInfoId equals pii.IntPastingInnerInfoId
                                          join pfi in _dbContext.TblPastingFormaInfo on po.IntPastingFormaInfoId equals pfi.IntPastingFormaInfoId
                                          join ppi in _dbContext.TblPastingPostaniInfo on po.IntPastingPostaniInfoId equals ppi.IntPastingPostaniInfoId
                                          join bc in _dbContext.TblBookCover on po.IntBookCoverId equals bc.IntBookCoverId
                                          join bbt in _dbContext.TblBookBindingType on po.IntBookBindingTypeId equals bbt.IntBookBindingTypeId
                                          join bps in _dbContext.TblBookSize on po.IntBookSizeId equals bps.IntBookSizeId
                                          join bss in _dbContext.TblBookSettings on po.IntBookSettingsId equals bss.IntBookSettingsId
                                          join b in _dbContext.TblBookInfo on po.StrBookCode equals b.StrBookCode
                                          where po.IsActive == true && (string.IsNullOrEmpty(bookCode) || po.StrBookCode == bookCode)
                                          && (pastingOrderId == null || po.IntPastingOrderId == pastingOrderId)
                                          && bpi.IsActive == true && pii.IsActive == true && pfi.IsActive == true
                                          && ppi.IsActive == true && bc.IsActive == true && bbt.IsActive == true
                                          && bps.IsActive == true && bss.IsActive == true
                                          //&& new[] { bpi, pii, pfi, ppi, bc, bbt, bps, bss }.All(x => x.IsActive)
                                          orderby po.IntPastingOrderId descending
                                          select new tblGetBookPastingOrderDto
                                          {

                                              PastingOrderId = po.IntPastingOrderId,
                                              BookCode = po.StrBookCode,
                                              BookNameEnglish = b.StrBookNameEnglish,
                                              BookNameBangla = b.StrBookNameBangla,
                                              BookSizeId = po.IntBookSizeId,
                                              BookSizeDimensions = bps.StrBookSizeDimensions,
                                              BookSettingsId = po.IntBookSettingsId,
                                              BookSettingsName = bss.StrBookSettingsName,
                                              PlanForma = po.NumPlanForma,
                                              ReceivedForma = po.NumReceivedForma,
                                              AcceptedForma = po.NumAcceptedForma,
                                              MachineInnerId = po.IntMachineInnerId,
                                              MachineFormaId = po.IntMachineFormaId,
                                              MachinePostaniId = po.IntMachinePostaniId,
                                              NumTotalBookForma = po.NumTotalBookForma,
                                              BookCoverName = bc.StrBookCoverName,
                                              BookBindingTypeId = po.IntBookBindingTypeId,
                                              RunInfo = po.IntRunInfo,
                                              ZuriInfo = po.IntZuriInfo,
                                              PastingPartyId = po.IntPastingPartyId,
                                              PastingBillForma = po.NumPastingBillForma,
                                              PastingBill = po.NumPastingBill,
                                              TotalPastingBill = po.NumTotalPastingBill,
                                              PageInfo = new tblPageInfoDto
                                              {
                                                  PageInner1 = bpi.NumPageInner1,
                                                  PageInner2 = bpi.NumPageInner2,
                                                  PageSuggesttion = bpi.NumPageSuggesttion,
                                                  PageIndex = bpi.NumPageIndex,
                                                  PageMainPart = bpi.NumPageMainPart,
                                                  PageLastPart = bpi.NumPageLastPart,
                                                  TotalPage = bpi.NumTotalPage
                                              },
                                              InnerInfo = new tblInnerInfoDto
                                              {
                                                  InnerBlackColor = pii.NumBlackColor,
                                                  InnerOneColor = pii.NumOneColor,
                                                  InnerTwoColor = pii.NumTwoColor,
                                                  InnerThreeColor = pii.NumThreeColor,
                                                  InnerFourColor = pii.NumFourColor,
                                                  InnerTotalColor = pii.NumTotalColor
                                              },
                                              FormaInfo = new tblFormaInfoDto
                                              {
                                                  FormaBlackColor = pfi.NumBlackColor,
                                                  FormaOneColor = pfi.NumOneColor,
                                                  FormaTwoColor = pfi.NumTwoColor,
                                                  FormaThreeColor = pfi.NumThreeColor,
                                                  FormaFourColor = pfi.NumFourColor,
                                                  FormaTotalColor = pfi.NumTotalColor
                                              },
                                              PostaniInfo = new tblPostaniInfoDto
                                              {
                                                  PostaniBlackColor = ppi.NumBlackColor,
                                                  PostaniOneColor = ppi.NumOneColor,
                                                  PostaniTwoColor = ppi.NumTwoColor,
                                                  PostaniThreeColor = ppi.NumThreeColor,
                                                  PostaniFourColor = ppi.NumFourColor,
                                                  PostaniTotalColor = ppi.NumTotalColor
                                              }
                                          }).AsNoTracking().ToListAsync();


                return pastingOrderList;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<tblGetPastingOrderBookInfoDto>> GetAllFinalizedBookInfo(string? bookCode)
        {
            try
            {
                List<tblGetPastingOrderBookInfoDto> finalizeBookList = new List<tblGetPastingOrderBookInfoDto>();

                finalizeBookList = await (from po in _dbContext.TblPastingOrder
                                          join bph in _dbContext.TblBookPlanHeader on po.StrBookCode equals bph.StrBookCode into bphGroup
                                          from bph in bphGroup.DefaultIfEmpty()
                                          join b in _dbContext.TblBookInfo on po.StrBookCode equals b.StrBookCode into bGroup
                                          from b in bGroup.DefaultIfEmpty()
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
                                          where b.IsActive == true && po.IsActive == true && bu.IsActive == true && bm.IsActive == true && ps.IsActive == true
                                          //&& bc.IsActive == true && bcat.IsActive == true && bt.IsActive == true && e.IsActive == true && ey.IsActive == true 
                                          //&& s.IsActive == true && p.IsActive == true && part.IsActive == true && v.IsActive == true && o.IsActive == true 
                                          //&& rnd.IsActive == true && bs.IsActive == true && pro.IsActive == true && bonus.IsActive == true
                                          && bph.IsActive == true && (bph.IsPasting == true || bph.IsProduction == true)
                                          && (string.IsNullOrEmpty(bookCode) || bph.StrBookCode == bookCode)

                                          select new tblGetPastingOrderBookInfoDto
                                          {
                                              PastingOrderId = po.IntPastingOrderId,
                                              PastingOrderNo = po.StrPastingOrderNo,
                                              BookCode = po.StrBookCode,
                                              BookNameEnglish = b.StrBookNameEnglish,
                                              BookNameBangla = b.StrBookNameBangla,
                                              MainBookCode = b.StrMainBookCode,
                                              OldBookCode = b.StrOldBookCode,
                                              BusinessUnitName = bu.StrCompanyName,
                                              BookOptionName = o.StrEditionTypeName,
                                              BookModeName = bm.StrBookModeName,
                                              RnDsectionName = rnd.StrRnDsectionName,
                                              ProjectSeriesName = ps.StrProjectSeriesName,
                                              SubProjectNameEnglish = pro.StrProjectNameEnglish,
                                              SubProjectNameBangla = pro.StrProjectNameBangla,
                                              PrintColor = b.IntPrintColor,
                                              EditionVersion = b.IntEditionVersion == 0 ? null : b.IntEditionVersion,
                                              BookGroupName = bs.StrBookGroupName,
                                              BookClassName = bc.StrBookClassName,
                                              BookCategoryName = bcat.StrBookCategoryName,
                                              BookTypeName = bt.StrBookTypeName,
                                              Edition = e.StrYearNameEnglish,
                                              ExamYear = ey.StrYearNameEnglish,
                                              SubjectName = s.StrSubjectName,
                                              PaperName = p.StrPaperName,
                                              PartName = part.StrPartName,
                                              VolumeName = v.StrVolumeName,
                                              BonusCategoryName = bonus.StrBonusCategoryName,
                                              BookSourceId = b.IntBookSourceId,
                                              CountryId = b.IntCountryId,
                                              PublisherId = b.IntPublisherId,
                                              CurrentStates = bph.StrCurrentStatus

                                          }).AsNoTracking().ToListAsync();

                return finalizeBookList;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting pasting order book info: {ex.Message}", ex);
            }
        }
        #endregion

        #region Bill Generation
        public async Task<List<tblGetBillGenereationSubTaskDto>> GetWorkOrderBillGeneration(long? businessUnitId, long userId)
        {
            try
            {
                var userInfo = await (from u in _dbContext.TblUserInfo
                                      join s in _dbContext.TblSection on u.IntSectionId equals s.IntSectionId into section
                                      from s in section.DefaultIfEmpty()
                                      join p in _dbContext.TblPosition on u.IntUserPositionId equals p.IntPositionId into position
                                      from p in position.DefaultIfEmpty()
                                      join sysu in _dbContext.TblSystemUserRolePermission on u.IntUserId equals sysu.IntUserId into sysuser
                                      from sysu in sysuser.DefaultIfEmpty()
                                      join sys in _dbContext.TblSystemRoleName on sysu.IntSysRoleId equals sys.IntSysRoleId into sysrole
                                      from sys in sysrole.DefaultIfEmpty()
                                      where u.IntUserId == userId && u.IsActive == true && s.IsActive == true && p.IsActive == true && sys.IsActive == true && sysu.IsActive == true
                                      select new
                                      {
                                          u.IntUserId,
                                          u.IntBusinessUnitId,
                                          u.IntSectionId,
                                          s.StrSectionName,
                                          u.IntUserPositionId,
                                          p.StrPositionName,
                                          sysu.IntSysRoleId,
                                      }).AsNoTracking().FirstOrDefaultAsync();

                if (userInfo == null)
                {
                    return new List<tblGetBillGenereationSubTaskDto>();
                }

                // Load agreement details into memory
                var agreementDetails = await (from au in _dbContext.TblAgreementUserRow
                                              join ah in _dbContext.TblAgreementDetailsRow on au.IntAgreementHeaderId equals ah.IntAgreementHeaderId
                                              where au.IsActive == true && ah.IsActive == true
                                              select new
                                              {
                                                  au.IntUserId,
                                                  ah.IntBusinessUnitId,
                                                  ah.IntRnDsectionId,
                                                  ah.IntBookClassId,
                                                  ah.IntBookCategoryId,
                                                  ah.IntBookTypeId,
                                                  ah.IntBookPlanSubTaskId,
                                                  ah.NumMinAmount,
                                                  ah.NumMaxAmount
                                              }).ToListAsync();

                // Fetch sub-tasks from the database
                var subTasks = await (from subTask in _dbContext.TblWorkOrderSubTask
                                      join b in _dbContext.TblBookInfo on subTask.StrBookCode equals b.StrBookCode
                                      join assignee in _dbContext.TblUserInfo on subTask.IntSubTaskAssigneeUserId equals assignee.IntUserId
                                      join unit in _dbContext.TblBusinessUnit on subTask.IntBookPlanUnitId equals unit.IntBusinessUnitId into units
                                      from unit in units.DefaultIfEmpty()
                                      join subtasklist in _dbContext.TblBookPlanSubTask on subTask.IntBookPlanSubTaskId equals subtasklist.IntBookPlanSubTaskId into subtasklists
                                      from subtasklist in subtasklists.DefaultIfEmpty()
                                      join bu in _dbContext.TblBookPlanUnit on subTask.IntBookPlanUnitId equals bu.IntBookPlanUnitId into buGroup
                                      from bu in buGroup.DefaultIfEmpty()
                                      where subTask.IsActive == true && subTask.IsBillGenerate == false
                                            && b.IntBusinessUnitId == userInfo.IntBusinessUnitId && userInfo.IntSysRoleId == 3 //RND manager=3
                                            && subTask.IsStatus == true
                                            && subTask.IsAccept == true
                                      orderby subTask.IntWorkOrderSubTaskId descending
                                      select new
                                      {
                                          subTask.IntWorkOrderSubTaskId,
                                          subTask.StrWorkOrderNo,
                                          SubTaskName = subtasklist.StrBookPlanSubTaskName,
                                          subTask.StrBookCode,
                                          b.StrBookNameEnglish,
                                          b.StrBookNameBangla,
                                          subTask.IntSubTaskAssigneeUserId,
                                          assignee.StrUserFullName,
                                          subTask.DteSubTaskStartTime,
                                          subTask.DteSubTaskEndTime,
                                          subTask.IntBookPlanUnitId,
                                          bu.StrBookPlanUnitName,
                                          b.IntBusinessUnitId,
                                          b.IntRnDsectionId,
                                          b.IntBookClassId,
                                          b.IntBookCategoryId,
                                          b.IntBookTypeId,
                                          subTask.IntBookPlanSubTaskId
                                      }).AsNoTracking().ToListAsync();

                // Calculate BillableAmountMin and BillableAmountMax in-memory
                var result = subTasks.Select(subTask => new tblGetBillGenereationSubTaskDto
                {
                    WorkOrderSubTaskId = subTask.IntWorkOrderSubTaskId,
                    WorkOrderNo = subTask.StrWorkOrderNo,
                    WorkOrderSubTaskName = subTask.SubTaskName,
                    BookCode = subTask.StrBookCode,
                    BookNameEnglish = subTask.StrBookNameEnglish,
                    BookNameBangla = subTask.StrBookNameBangla,
                    SubTaskAssigneeUserId = (long)subTask.IntSubTaskAssigneeUserId,
                    AssigneeUserName = subTask.StrUserFullName,
                    WorkOrderStartTime = subTask.DteSubTaskStartTime,
                    WorkOrderEndTime = subTask.DteSubTaskEndTime,
                    BookPlanUnitId = subTask.IntBookPlanUnitId,
                    BookPlanUnitName = subTask.StrBookPlanUnitName,

                    // Calculate BillableAmountMin and BillableAmountMax based on the agreement details in memory
                    BillableAmountMin = (decimal)agreementDetails
                                .Where(ad => ad.IntUserId == subTask.IntSubTaskAssigneeUserId &&
                                              ad.IntBusinessUnitId == subTask.IntBusinessUnitId &&
                                              ad.IntRnDsectionId == subTask.IntRnDsectionId &&
                                              ad.IntBookClassId == subTask.IntBookClassId &&
                                              ad.IntBookCategoryId == subTask.IntBookCategoryId &&
                                              ad.IntBookTypeId == subTask.IntBookTypeId &&
                                              ad.IntBookPlanSubTaskId == subTask.IntBookPlanSubTaskId)
                                .Select(ad => (decimal)ad.NumMinAmount)  // Cast to decimal?
                                .FirstOrDefault(),

                    BillableAmountMax = (decimal)agreementDetails
                                .Where(ad => ad.IntUserId == subTask.IntSubTaskAssigneeUserId &&
                                              ad.IntBusinessUnitId == subTask.IntBusinessUnitId &&
                                              ad.IntRnDsectionId == subTask.IntRnDsectionId &&
                                              ad.IntBookClassId == subTask.IntBookClassId &&
                                              ad.IntBookCategoryId == subTask.IntBookCategoryId &&
                                              ad.IntBookTypeId == subTask.IntBookTypeId &&
                                              ad.IntBookPlanSubTaskId == subTask.IntBookPlanSubTaskId)
                                .Select(ad => (decimal)ad.NumMaxAmount)  // Cast to decimal?
                                .FirstOrDefault(),

                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting bill generation sub task: {ex.Message}", ex);
            }

        }
        public async Task<MessageResponseModel> GenerateWriterBill(tblWriterBillGenerationDto generatBill)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    var workOrder = await _dbContext.TblWorkOrderSubTask
                        .Where(w => w.StrWorkOrderNo == generatBill.WorkOrderNo && w.IsActive == true && w.IsBillGenerate == false)
                        .FirstOrDefaultAsync();

                    if (workOrder == null)
                    {
                        return new MessageResponseModel
                        {
                            success = false,
                            message = "Work order not found or already bill generated.",
                            statuscode = 404,
                            data = null
                        };
                    }
                    var writerBillGenaratedSBU = await _dbContext.TblBookInfo.Where(b => b.StrBookCode == generatBill.BookCode && b.IsActive == true).FirstOrDefaultAsync();

                    char prefix = generatBill.BookCode[0];
                    string GenerationBillNo = await BillGenerateNo(prefix);

                    TblWriterBillGeneration newBill = new TblWriterBillGeneration
                    {
                        StrWriterBillGenerationNo = GenerationBillNo,
                        StrWorkOrderNo = generatBill.WorkOrderNo,
                        StrBookCode = generatBill.BookCode,
                        NumAcceptedWork = generatBill.AcceptedWork,
                        NumBillAmountMin = generatBill.BillAmountMin,
                        NumBillAmountMax = generatBill.BillAmountMax,
                        NumAdvisedAmount = generatBill.AdvisedAmount,
                        StrComment = generatBill.Comment,
                        IntUpdatedBy = generatBill.UpdatedBy,
                        IntCreatedBy = generatBill.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        IntWriterUserId = generatBill.WriterUserId,
                    };
                    _dbContext.TblWriterBillGeneration.Add(newBill);
                    await _dbContext.SaveChangesAsync();

                    TblWriterBillGenerationLog log = new TblWriterBillGenerationLog
                    {
                        IntWriterBillGenerationId = newBill.IntWriterBillGenerationId,
                        StrWriterBillGenerationNo = newBill.StrWriterBillGenerationNo,
                        StrWorkOrderNo = newBill.StrWorkOrderNo,
                        StrBookCode = newBill.StrBookCode,
                        NumAcceptedWork = newBill.NumAcceptedWork,
                        NumBillAmountMin = newBill.NumBillAmountMin,
                        NumBillAmountMax = newBill.NumBillAmountMax,
                        NumAdvisedAmount = newBill.NumAdvisedAmount,
                        StrComment = newBill.StrComment,
                        IntUpdatedBy = newBill.IntUpdatedBy,
                        IntCreatedBy = newBill.IntCreatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                    };
                    _dbContext.TblWriterBillGenerationLog.Add(log);

                    workOrder.IsBillGenerate = true;
                    workOrder.IntUpdatedBy = generatBill.UpdatedBy;
                    workOrder.DteUpdatedDate = DateTime.Now;

                    _dbContext.TblWorkOrderSubTask.Update(workOrder);

                    TblWriterTransaction trns = new TblWriterTransaction
                    {
                        StrWriterTransactionNo = GenerateTransactionNo(writerBillGenaratedSBU.IntBusinessUnitId),
                        IntWriterId = generatBill.WriterUserId,
                        StrWriterBillNo = newBill.StrWriterBillGenerationNo,
                        StrTransactionType = "bill",
                        NumBillAmount = newBill.NumAdvisedAmount,
                        DteTransactionDate = DateTime.Now,
                        StrDescription = "Writer Bill Generation",
                        IntUpdatedBy = generatBill.UpdatedBy,
                        IntCreatedBy = generatBill.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true,
                        IntBusinessUnitId = writerBillGenaratedSBU.IntBusinessUnitId
                    };
                    _dbContext.TblWriterTransaction.Add(trns);
                    await _dbContext.SaveChangesAsync();

                    TblWriterTransactionLog trnsLog = new TblWriterTransactionLog
                    {
                        IntWriterTransactionId = trns.IntWriterTransactionId,
                        StrWriterTransactionNo = trns.StrWriterTransactionNo,
                        IntWriterId = trns.IntWriterId,
                        StrWriterBillNo = trns.StrWriterBillNo,
                        StrTransactionType = trns.StrTransactionType,
                        NumBillAmount = trns.NumBillAmount,
                        DteTransactionDate = trns.DteTransactionDate,
                        StrDescription = trns.StrDescription,
                        IntUpdatedBy = trns.IntUpdatedBy,
                        IntCreatedBy = trns.IntCreatedBy,
                        DteUpdatedDate = trns.DteUpdatedDate,
                        DteCreatedDate = trns.DteCreatedDate,
                        IsActive = trns.IsActive,
                        IntBusinessUnitId = trns.IntBusinessUnitId
                    };

                    _dbContext.TblWriterTransactionLog.Add(trnsLog);

                    int savedChanges = await _dbContext.SaveChangesAsync();

                    if (savedChanges > 0)
                    {
                        var writer = await _dbContext.TblUserInfo.Where(u => u.IntUserId == generatBill.WriterUserId && u.IsActive == true).FirstOrDefaultAsync();

                        LogModel Userlog = new LogModel
                        {
                            Message = $" Generated new bill for {newBill.StrWorkOrderNo} and writer is {writer.StrUserFullName} [{writer.StrEmployeeId}] ",
                            JsonPayload = System.Text.Json.JsonSerializer.Serialize(trns),
                            ActionType = "Pasting order complete",
                            UpdatedBy = trns.IntUpdatedBy,
                        };

                        await _userLogService.CreateLog(Userlog);

                        await transaction.CommitAsync();

                        return new MessageResponseModel
                        {
                            success = true,
                            message = "Writer bill generated successfully.",
                            statuscode = 201,
                            data = newBill.StrWriterBillGenerationNo
                        };
                    }
                    else
                    {

                        await transaction.RollbackAsync();

                        return new MessageResponseModel
                        {
                            success = false,
                            message = "Failed to save writer bill. No changes were saved to the database.",
                            statuscode = 400,
                            data = null
                        };
                    }
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    return new MessageResponseModel
                    {
                        success = false,
                        message = $"Error generating writer bill: {ex.Message}",
                        statuscode = 500,
                        data = null
                    };
                }
            }
        }
        private async Task<string> BillGenerateNo(char prefix)
        {
            string bill = "WB";
            string currentDate = DateTime.Now.ToString("yyMM");

            // Get the last bill number
            var lastBill = await _dbContext.TblWriterBillGeneration
                .OrderByDescending(b => b.IntWriterBillGenerationId)
                .FirstOrDefaultAsync();

            int sequenceNumber = 1;

            if (lastBill != null)
            {

                string lastSequence = lastBill.StrWriterBillGenerationNo.Substring(lastBill.StrWriterBillGenerationNo.Length - 3);
                sequenceNumber = int.Parse(lastSequence) + 1;
            }

            string formattedSequence = sequenceNumber.ToString("D3");

            string billNumber = $"{prefix}{bill}{currentDate}{formattedSequence}";

            return billNumber;
        }
        public async Task<List<tblGetWriterBillGenerationDto>> GetGeneratedWriterBill(long? businessUnitId, long? userId)
        {
            try
            {
                List<tblGetWriterBillGenerationDto> writerBillGeneration = new List<tblGetWriterBillGenerationDto>();

                writerBillGeneration = await (from wb in _dbContext.TblWriterBillGeneration
                                              join b in _dbContext.TblBookInfo on wb.StrBookCode equals b.StrBookCode
                                              join wsubTask in _dbContext.TblWorkOrderSubTask on wb.StrWorkOrderNo equals wsubTask.StrWorkOrderNo
                                              join subTask in _dbContext.TblBookPlanSubTask on wsubTask.IntBookPlanSubTaskId equals subTask.IntBookPlanSubTaskId
                                              join bpu in _dbContext.TblBookPlanUnit on wsubTask.IntBookPlanUnitId equals bpu.IntBookPlanUnitId
                                              join u in _dbContext.TblUserInfo on wsubTask.IntSubTaskAssigneeUserId equals u.IntUserId

                                              where wb.IsActive == true && wsubTask.IsAccept == true && wsubTask.IsActive == true && wsubTask.IsBillGenerate == true
                                              && (businessUnitId == null || b.IntBusinessUnitId == businessUnitId) && (userId == null || wb.IntCreatedBy == userId)
                                              orderby wb.IntWriterBillGenerationId descending
                                              select new tblGetWriterBillGenerationDto
                                              {
                                                  BookCode = wb.StrBookCode,
                                                  WorkOrderNo = wb.StrWorkOrderNo,
                                                  WorkOrderSubTaskName = subTask.StrBookPlanSubTaskName,
                                                  BillNo = wb.StrWriterBillGenerationNo,
                                                  AssigneeUserName = u.StrUserFullName,
                                                  WorkOrderStartTime = wsubTask.DteSubTaskStartTime,
                                                  WorkOrderEndTime = wsubTask.DteSubTaskEndTime,
                                                  BookPlanUnitName = bpu.StrBookPlanUnitName,
                                                  AcceptedWork = wb.NumAcceptedWork,
                                                  BillAmountMin = wb.NumBillAmountMin,
                                                  BillAmountMax = wb.NumBillAmountMax,
                                                  AdvisedAmount = wb.NumAdvisedAmount,
                                                  Comment = wb.StrComment
                                              }
                                        ).ToListAsync();

                return writerBillGeneration;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting writer bill generation: {ex.Message}", ex);
            }
        }

        #endregion

        #region Bill Payment Request

        /// <summary>
        /// Get Writer Current Balance this need to writer wise payment request create
        /// </summary>
        /// <param name="writerUserId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<tblWriterCurrentBalanceDto> GetWriterCurrentBalance(long writerUserId, long? businessUnitId)
        {
            try
            {
                DateTime firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                var runningMonthSummary = await (from t in _dbContext.TblWriterTransaction
                                                 where t.IsActive == true && t.DteTransactionDate >= firstDayOfMonth
                                                     && t.IntWriterId == writerUserId && (businessUnitId == null || businessUnitId == 0 || t.IntBusinessUnitId == businessUnitId)
                                                 group new { t } by new { t.IntWriterId } into g
                                                 select new
                                                 {
                                                     WriterId = g.Key.IntWriterId,
                                                     RunningMonthBalance = g.Sum(x => x.t.NumBillAmount - x.t.NumPaymentAmount ?? 0),
                                                     RunningMonthLastPayDate = g.Max(x => x.t.DteTransactionDate),
                                                     RunningMonthLastPayAmount = g.Where(x => x.t.StrTransactionType == "paid")
                                                                                  .OrderByDescending(x => x.t.DteTransactionDate)
                                                                                  .Select(x => x.t.NumPaymentAmount ?? 0)
                                                                                  .FirstOrDefault()
                                                 }).FirstOrDefaultAsync();

                // Default to zero if runningMonthSummary is null
                var runningBalance = runningMonthSummary?.RunningMonthBalance ?? 0;
                var lastPayDate = runningMonthSummary?.RunningMonthLastPayDate ?? DateTime.MinValue;
                var lastPayAmount = runningMonthSummary?.RunningMonthLastPayAmount ?? 0;

                var previousMonthSummary = _dbContext.TblWriterTransactionSummary
                                            .Where(s => s.IntWriterId == writerUserId && (businessUnitId == null || businessUnitId == 0 || s.IntBusinessUnitId == businessUnitId))
                                            .AsEnumerable()
                                            .Where(s => s.DteMonthYear.ToDateTime(TimeOnly.MinValue) < firstDayOfMonth.Date)
                                            .GroupBy(s => s.IntWriterId)
                                            .Select(g => new
                                            {
                                                WriterId = g.Key,
                                                TotalBalancePreviousMonth = g.OrderByDescending(x => x.DteMonthYear)
                                                                             .Select(x => x.NumTotalBalance)
                                                                             .FirstOrDefault(),
                                                TotalGeneratedBalancePreviousMonth = g.OrderByDescending(x => x.DteMonthYear)
                                                                             .Select(x => x.NumTotalGeneratedBalance)
                                                                             .FirstOrDefault(),
                                                TotalPaymentAmountPreviousMonth = g.OrderByDescending(x => x.DteMonthYear)
                                                                                   .Select(x => x.NumTotalPaymentAmount)
                                                                                   .FirstOrDefault()
                                            }).FirstOrDefault();


                var totalBalancePreviousMonth = previousMonthSummary?.TotalBalancePreviousMonth ?? 0;

                var result = new tblWriterCurrentBalanceDto
                {
                    WriterUserId = writerUserId,
                    WriterBalance = totalBalancePreviousMonth + runningBalance,
                    WriterLastPayDate = lastPayDate,
                    WriterLastPayAmount = lastPayAmount
                };

                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting writer current balance: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// There Payment Request List
        /// there Apply Flow for Payment Request and payment Flow code "F099"
        /// </summary>
        /// <param name="writerPayment"></param>
        /// <paeam name="Flowcode==F099"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> CreateWriterPayment(tblCreateWriterPaymentDto writerPayment)//long flowHeaderId, long updatedBy, string bookCode
        {
            MessageResponseModel mes = new MessageResponseModel();

            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {

                    // Fetch the payment flow based on FlowCode="F099"
                    var paymentFlow = await _dbContext.TblFlowHeader
                        .FirstOrDefaultAsync(fh => fh.StrFlowCode.Trim().ToLower() == writerPayment.FlowCode.Trim().ToLower() && fh.IsActive == true);

                    if (paymentFlow == null)
                    {
                        mes.success = false;
                        mes.statuscode = 404;
                        mes.message = "Flow not found or inactive.";
                        return mes;
                    }

                    // Get the initial step for the flow
                    var initialStep = await _dbContext.TblFlowStepsListRow
                        .Where(s => s.IntFlowHeaderId == paymentFlow.IntFlowHeaderId && s.IsActive == true)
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

                    var writerPaymentFlow = new TblWriterPaymentFlow
                    {
                        IntFlowHeaderId = paymentFlow.IntFlowHeaderId,
                        IntCurrentStepId = initialStep.IntFlowStepsListRowId,
                        StrWriterPaymentRequestNo = GeneratePaymentRequestNo(writerPayment.UpdatedBy),
                        IntWriterUserId = writerPayment.WriterUserId,
                        IntSubjectId = writerPayment.SubjectId,
                        StrStatus = ss,
                        NumProposedAmount = writerPayment.ProposedAmount,
                        IntUserBankId = writerPayment.WriterBankAccountId,
                        StrComment = writerPayment.Comment,
                        IntCreatedBy = writerPayment.UpdatedBy,
                        DteCreatedDate = DateTime.Now,
                        IntUpdatedBy = writerPayment.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        IsCancel = false,
                        IsActive = true,
                        IsComplete = false,
                        IntBusinessUnitId = writerPayment.BusinessUnitId
                    };

                    _dbContext.TblWriterPaymentFlow.Add(writerPaymentFlow);
                    await _dbContext.SaveChangesAsync();


                    var historyEntry = new TblWriterPaymentFlowHistory
                    {
                        IntWriterPaymentFlowId = writerPaymentFlow.IntWriterPaymentFlowId,
                        IntFlowStepId = initialStep.IntFlowStepsListRowId,
                        StrAction = ss,
                        IntCreatedBy = writerPayment.UpdatedBy,
                        DteUpdatedDate = DateTime.Now,
                        DteCreatedDate = DateTime.Now,
                        IsActive = true
                    };

                    _dbContext.TblWriterPaymentFlowHistory.Add(historyEntry);
                    await _dbContext.SaveChangesAsync();

                    var writer = await _dbContext.TblUserInfo.Where(u => u.IntUserId == writerPayment.WriterUserId && u.IsActive == true).FirstOrDefaultAsync();

                    LogModel Userlog = new LogModel
                    {
                        Message = $"New payment request for employee {writer.StrUserFullName} [{writer.StrEmployeeId}] ",
                        JsonPayload = System.Text.Json.JsonSerializer.Serialize(writerPaymentFlow),
                        ActionType = "Create Payment Request",
                        UpdatedBy = writerPaymentFlow.IntUpdatedBy,
                    };

                    await _userLogService.CreateLog(Userlog);

                    await transaction.CommitAsync();

                    mes.success = true;
                    mes.statuscode = 201;
                    mes.message = $"Writer payment request created successfully.";
                    return mes;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    throw new Exception($"Error creating writer payment request: {ex.Message}", ex);
                }
            }
        }

        /// <summary>
        /// Get Payment Request List
        /// </summary>
        /// <param name="paymentRequestId"></param>
        /// <param name="paymentRequestNo"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<tblGetPaymentRequestByIdDto> GetPaymentRequestById(long paymentRequestId, string? paymentRequestNo)
        {
            try
            {
                var paymentRequest = await (from p in _dbContext.TblWriterPaymentFlow
                                            join u in _dbContext.TblUserInfo on p.IntWriterUserId equals u.IntUserId
                                            join s in _dbContext.TblSubject on p.IntSubjectId equals s.IntSubjectId into sGroup
                                            from s in sGroup.DefaultIfEmpty()
                                            join bku in _dbContext.TblUserBankInfo on p.IntUserBankId equals bku.IntUserBankId into bkuGroup
                                            from bku in bkuGroup.DefaultIfEmpty()
                                            where p.IntWriterPaymentFlowId == paymentRequestId
                                                && p.IsActive == true
                                                && p.IsCancel == false
                                                && p.IsComplete == false
                                                && (string.IsNullOrEmpty(paymentRequestNo) || p.StrWriterPaymentRequestNo == paymentRequestNo)
                                            select new tblGetPaymentRequestByIdDto
                                            {
                                                PaymentRequestId = p.IntWriterPaymentFlowId,
                                                PaymentRequestNo = p.StrWriterPaymentRequestNo,
                                                WriterUserId = p.IntWriterUserId,
                                                WriterName = u.StrUserFullName,
                                                SubjectId = p.IntSubjectId ?? 0,
                                                SubjectName = s.StrSubjectName ?? "",
                                                ProposedAmount = p.NumProposedAmount ?? 0,
                                                BankId = bku.IntBankId,
                                                WriterBankAccountId = p.IntUserBankId ?? 0,
                                                WriterBankAccountNo = bku.StrBankAccountNumber ?? "",
                                                Comment = p.StrComment ?? "",
                                            })
                                            .AsNoTracking().FirstOrDefaultAsync();

                return paymentRequest ?? throw new Exception("Payment request not found or conditions not met.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting payment request by id: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// There Writer Payment updated
        /// </summary>
        /// <param name="writerPaymentDto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> UpdateWriterPayment(tblUpdateWriterPaymentDto writerPaymentDto)
        {
            try
            {
                MessageResponseModel mes = new MessageResponseModel();

                var writerPayment = await _dbContext.TblWriterPaymentFlow
                    .FirstOrDefaultAsync(w => w.IntWriterPaymentFlowId == writerPaymentDto.PaymentRequestId && w.IntWriterUserId == writerPaymentDto.WriterUserId && w.IsActive == true && w.IsCancel == false && w.IsComplete == false);

                if (writerPayment == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Writer payment request not found or already cancelled/completed.";
                    return mes;
                }

                writerPayment.NumProposedAmount = writerPaymentDto.ProposedAmount;
                writerPayment.IntUserBankId = writerPaymentDto.WriterBankAccountId;
                writerPayment.StrComment = writerPaymentDto.Comment;
                writerPayment.IntUpdatedBy = writerPaymentDto.UpdatedBy;

                _dbContext.TblWriterPaymentFlow.Update(writerPayment);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = "Writer payment request updated successfully.";
                return mes;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating writer payment request: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// There Genarate Transaction No Like "AWT2105000001"
        /// </summary>
        /// <param name="businessUnitId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private string GenerateTransactionNo(long businessUnitId)
        {
            // Get the company prefix fist character

            var companyPrefix = _dbContext.TblBusinessUnit
                .Where(b => b.IntBusinessUnitId == businessUnitId && b.IsActive == true)
                .Select(b => b.StrCompanyName)
                .FirstOrDefault();

            if (string.IsNullOrEmpty(companyPrefix))
            {
                throw new InvalidOperationException("Business unit not found or inactive.");
            }

            var prefixCompany = companyPrefix[0];

            string prefix = $"{prefixCompany}WT";
            string currentDate = DateTime.Now.ToString("yyMM");


            string uniqueDigits = (DateTime.Now.Ticks % 100000).ToString("D5");

            return $"{prefix}{currentDate}{uniqueDigits}";
        }

        /// <summary>
        /// There Generate Payment Request No Like "AWP2412000"
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public string GeneratePaymentRequestNo(long userId)
        {

            var user = _dbContext.TblUserInfo
                .Where(u => u.IntUserId == userId && u.IsActive == true)
                .Join(
                    _dbContext.TblBusinessUnit,
                    u => u.IntBusinessUnitId,
                    b => b.IntBusinessUnitId,
                    (u, b) => new { u.StrEmployeeId, u.StrUserFullName, CompanyName = b.StrCompanyName }
                )
                .FirstOrDefault();

            if (user == null || string.IsNullOrEmpty(user.CompanyName))
            {
                throw new InvalidOperationException("User or associated business unit not found.");
            }

            char companyPrefix = user.CompanyName[0];
            string prefix = $"{companyPrefix}WP";

            string currentDate = DateTime.Now.ToString("yyMM");


            string lastRequestNo = _dbContext.TblWriterPaymentFlow
                .Where(w => w.StrWriterPaymentRequestNo.StartsWith(prefix + currentDate) && w.IsActive == true)
                .OrderByDescending(w => w.IntWriterPaymentFlowId)
                .Select(w => w.StrWriterPaymentRequestNo)
                .FirstOrDefault();

            int nextSequence = 1;
            if (!string.IsNullOrEmpty(lastRequestNo))
            {

                string last3Digits = lastRequestNo.Substring(lastRequestNo.Length - 3);
                if (int.TryParse(last3Digits, out int lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }

            string incrementalLast3Digits = nextSequence.ToString("D3");

            return $"{prefix}{currentDate}{incrementalLast3Digits}";
        }

        /// <summary>
        /// Payment Request Approval Process there are three actions: Approve, Reject, Cancel
        /// </summary>
        /// <param name="process"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageResponseModel> PaymentRequestApprovalProcess(tblWriterPaymentRequestApprovalDto writerPayment)
        {


            var mes = new MessageResponseModel();

            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var flowInstance = await _dbContext.TblWriterPaymentFlow.FirstOrDefaultAsync(fi => fi.IntWriterPaymentFlowId == writerPayment.Id && fi.IsActive);

                if (flowInstance == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Flow instance not found or inactive.";
                    return mes;
                }

                var currentStep = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == flowInstance.IntCurrentStepId);

                if (currentStep == null)
                {
                    mes.success = false;
                    mes.statuscode = 404;
                    mes.message = "Current step not found.";
                    return mes;
                }

                if (!await HasPermissionForAction(flowInstance.IntFlowHeaderId, currentStep.IntFlowStepsListRowId, writerPayment.updatedBy))
                {
                    mes.success = false;
                    mes.statuscode = 403;
                    mes.message = "You do not have permission to perform this action.";
                    return mes;
                }

                switch (writerPayment.action.ToLower())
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
                            mes = await ApproveStep(flowInstance, currentStep, writerPayment.ApprovedAmount, writerPayment.updatedBy, writerPayment.comments, flowInstance.IntWriterPaymentFlowId);
                        }
                        break;
                    case "reject":
                        mes = await RejectStep(flowInstance, currentStep, writerPayment.updatedBy, writerPayment.comments, flowInstance.IntWriterPaymentFlowId);
                        break;
                    case "cancel":
                        mes = await CancelFlow(flowInstance, currentStep, writerPayment.updatedBy, writerPayment.comments);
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

        /// <summary>
        /// There Chack Approval Process User Permission for Action Like Approve, Reject, Cancel
        /// </summary>
        /// <param name="flowHeaderId "></param>
        /// <param name="flowCode=F099"></param>
        /// <param name="stepId"></param>
        /// <param name="actorId"></param>
        /// <returns></returns>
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
        private async Task<MessageResponseModel> ApproveStep(TblWriterPaymentFlow flowInstance, TblFlowStepsListRow currentStep, decimal approvedAmount, long actorId, string? comments, long WriterPaymentFlowId)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true && s.IsStatus == true);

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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, WriterPaymentFlowId, actorId, currentStep.IntFlowStepsListRowId);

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
                        if (approvedAmount > 0)
                        {
                            flowInstance.NumApprovedAmount = Math.Abs(approvedAmount);
                        }
                        flowInstance.DteUpdatedDate = DateTime.Now;
                        flowInstance.IsComplete = true;

                        var flowHistory = await _dbContext.TblWriterPaymentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntWriterPaymentFlowHistoryId)
                                .FirstOrDefaultAsync();

                        flowHistory.StrComment = comments;
                        flowHistory.StrActionType = "approve";
                        flowHistory.StrNextAction = "Completed";
                        flowHistory.IntUpdatedBy = actorId;
                        flowHistory.DteUpdatedDate = DateTime.Now;

                        _dbContext.TblWriterPaymentFlowHistory.Update(flowHistory);

                        //var infoBuffer = await _dbContext.TblBookInfoBuffer.FirstOrDefaultAsync(b => b.StrBookCode == WriterPaymentFlowId && b.IsActive == true);
                        var userBuinessUnit = await _dbContext.TblUserInfo.Where(b => b.IntUserId == flowInstance.IntCreatedBy && b.IsActive == true).FirstOrDefaultAsync();

                        #region Payment Request

                        TblWriterTransaction p = new TblWriterTransaction
                        {
                            StrWriterTransactionNo = GenerateTransactionNo(userBuinessUnit.IntBusinessUnitId),
                            IntWriterId = flowInstance.IntWriterUserId,
                            StrTransactionType = "paid",
                            NumPaymentAmount = flowInstance.NumApprovedAmount,
                            DteTransactionDate = DateTime.Now,
                            StrDescription = "Payment given succesfull",
                            IntUpdatedBy = actorId,
                            IntCreatedBy = flowInstance.IntCreatedBy,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IntBusinessUnitId = userBuinessUnit.IntBusinessUnitId
                        };

                        await _dbContext.TblWriterTransaction.AddAsync(p);
                        await _dbContext.SaveChangesAsync();

                        TblWriterTransactionLog plog = new TblWriterTransactionLog
                        {
                            IntWriterTransactionId = p.IntWriterTransactionId,
                            StrWriterTransactionNo = p.StrWriterTransactionNo,
                            IntWriterId = p.IntWriterId,
                            StrWriterBillNo = p.StrWriterBillNo,
                            StrTransactionType = p.StrTransactionType,
                            NumBillAmount = p.NumBillAmount,
                            NumPaymentAmount = p.NumPaymentAmount,
                            DteTransactionDate = p.DteTransactionDate,
                            StrDescription = p.StrDescription,
                            IntUpdatedBy = actorId,
                            IntCreatedBy = actorId,
                            DteUpdatedDate = DateTime.Now,
                            DteCreatedDate = DateTime.Now,
                            IsActive = true,
                            IntBusinessUnitId = p.IntBusinessUnitId
                        };
                        await _dbContext.TblWriterTransactionLog.AddAsync(plog);
                        await _dbContext.SaveChangesAsync();

                        #endregion

                        mes.message = "Final approval reached. payment completed.";

                    }
                    else
                    {
                        var ss = await (from i in _dbContext.TblFlowStepsListRow
                                        join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                                        where i.IntFlowStepsListRowId == nextStep.IntNextFlowStepsListRowId && i.IsActive == true
                                        select s.StrFlowStatusName).FirstOrDefaultAsync();

                        // This is the final step

                        flowInstance.StrStatus = ss;
                        if (approvedAmount > 0)
                        {
                            flowInstance.NumApprovedAmount = Math.Abs(approvedAmount);
                        }
                        flowInstance.IntCurrentStepId = nextStep.IntNextFlowStepsListRowId;
                        mes.message = "Final approval reached.";

                        var isPresent = await _dbContext.TblWriterPaymentFlowHistory
                            .AnyAsync(h => h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId &&
                                                              h.IntFlowStepId == nextStep.IntNextFlowStepsListRowId && h.IsActive == true && h.StrActionType != "reject");
                        if (!isPresent)
                        {
                            flowInstance.IntUpdatedBy = actorId;
                            if (approvedAmount > 0)
                            {
                                flowInstance.NumApprovedAmount = Math.Abs(approvedAmount);
                            }
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblWriterPaymentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntWriterPaymentFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = comments;
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblWriterPaymentFlowHistory.Update(flowHistory);

                            var historyEntry = new TblWriterPaymentFlowHistory
                            {
                                IntWriterPaymentFlowId = flowInstance.IntWriterPaymentFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                                //StrComments = comments
                            };


                            _dbContext.TblWriterPaymentFlowHistory.Add(historyEntry);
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
                            if (approvedAmount > 0)
                            {
                                flowInstance.NumApprovedAmount = Math.Abs(approvedAmount);
                            }
                            flowInstance.StrStatus = ss;
                            flowInstance.IntUpdatedBy = actorId;
                            flowInstance.DteUpdatedDate = DateTime.Now;

                            var flowHistory = await _dbContext.TblWriterPaymentFlowHistory
                                .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                && h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId && h.IsActive == true)
                                .OrderByDescending(h => h.IntWriterPaymentFlowHistoryId)
                                .FirstOrDefaultAsync();

                            flowHistory.StrComment = comments ?? "";
                            flowHistory.StrActionType = "approve";
                            flowHistory.StrNextAction = ss;
                            flowHistory.IntUpdatedBy = actorId;
                            flowHistory.DteUpdatedDate = DateTime.Now;

                            _dbContext.TblWriterPaymentFlowHistory.Update(flowHistory);



                            var historyEntry = new TblWriterPaymentFlowHistory
                            {
                                IntWriterPaymentFlowId = flowInstance.IntWriterPaymentFlowId,
                                IntFlowStepId = nextStep.IntNextFlowStepsListRowId,
                                StrAction = ss,
                                //IntUpdatedBy = actorId,
                                IntCreatedBy = actorId,
                                DteUpdatedDate = DateTime.Now,
                                DteCreatedDate = DateTime.Now,
                                IsCancel = false,
                                IsActive = true
                            };

                            _dbContext.TblWriterPaymentFlowHistory.Add(historyEntry);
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
        private async Task CreateResetFlowHistoryEntry(TblWriterPaymentFlow flowInstance, TblFlowStepsListRow firstStep, long WriterPaymentFlowId, long actorId, long currentStep)
        {
            var ss = await (from i in _dbContext.TblFlowStepsListRow
                            join s in _dbContext.TblFlowStatus on i.IntFlowStatusId equals s.IntFlowStatusId
                            where i.IntFlowStepsListRowId == firstStep.IntFlowStepsListRowId && i.IsActive == true
                            select s.StrFlowStatusName).FirstOrDefaultAsync();

            flowInstance.IntCurrentStepId = firstStep.IntFlowStepsListRowId;
            flowInstance.StrStatus = ss;
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblWriterPaymentFlowHistory
                            .Where(h => h.IntFlowStepId == currentStep
                            && h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId && h.IsActive == true)
                            .OrderByDescending(h => h.IntWriterPaymentFlowHistoryId)
                            .FirstOrDefaultAsync();

            flowHistory.StrComment = "Reset due to missing current step";
            flowHistory.StrActionType = "reset";
            flowHistory.StrNextAction = ss;
            flowHistory.IntUpdatedBy = actorId;
            flowHistory.DteUpdatedDate = DateTime.Now;

            _dbContext.TblWriterPaymentFlowHistory.Update(flowHistory);

            var historyEntry = new TblWriterPaymentFlowHistory
            {
                IntWriterPaymentFlowId = flowInstance.IntWriterPaymentFlowId,
                IntFlowStepId = firstStep.IntFlowStepsListRowId,
                StrAction = ss,
                //IntUpdatedBy = updatedBy,
                IntCreatedBy = actorId,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true,
                //StrComments = initialData
            };

            _dbContext.TblWriterPaymentFlowHistory.Add(historyEntry);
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
        private async Task<MessageResponseModel> RejectStep(TblWriterPaymentFlow flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments, long WriterPaymentFlowId)
        {
            var mes = new MessageResponseModel();

            var currentStep1 = await _dbContext.TblFlowStepsListRow.FirstOrDefaultAsync(s => s.IntFlowStepsListRowId == currentStep.IntFlowStepsListRowId && s.IsActive == true);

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

                await CreateResetFlowHistoryEntry(flowInstance, firstStep, WriterPaymentFlowId, actorId, currentStep.IntFlowStepsListRowId);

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

                var flowHistory = _dbContext.TblWriterPaymentFlowHistory
                                   .Where(h => h.IntFlowStepId == currentStep.IntFlowStepsListRowId
                                   && h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId && h.IsActive == true)
                                   .OrderByDescending(h => h.IntWriterPaymentFlowHistoryId)
                                   .FirstOrDefault();

                flowHistory.StrComment = comments;
                flowHistory.StrActionType = "reject";
                flowHistory.StrNextAction = "Rejected";
                flowHistory.IntUpdatedBy = actorId;
                flowHistory.DteUpdatedDate = DateTime.Now;

                _dbContext.TblWriterPaymentFlowHistory.Update(flowHistory);

                var historyEntry = new TblWriterPaymentFlowHistory
                {
                    IntWriterPaymentFlowId = flowInstance.IntWriterPaymentFlowId,
                    IntFlowStepId = previousStep.IntCurrentFlowStepsListRowId,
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

                _dbContext.TblWriterPaymentFlowHistory.Add(historyEntry);
                await _dbContext.SaveChangesAsync();

                mes.success = true;
                mes.statuscode = 200;
                mes.message = $"Rejected {ss}";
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
        private async Task<MessageResponseModel> CancelFlow(TblWriterPaymentFlow flowInstance, TblFlowStepsListRow currentStep, long actorId, string comments)
        {
            var mes = new MessageResponseModel();

            flowInstance.StrStatus = "Canceled";
            flowInstance.IntUpdatedBy = actorId;
            flowInstance.IsCancel = true;
            flowInstance.DteUpdatedDate = DateTime.Now;

            var flowHistory = await _dbContext.TblWriterPaymentFlowHistory
                .Where(h => h.IntWriterPaymentFlowId == flowInstance.IntWriterPaymentFlowId)
                .OrderByDescending(s => s.IntWriterPaymentFlowHistoryId)
                .ToListAsync();

            bool isFirstMatchUpdated = false;

            foreach (var item in flowHistory)
            {
                if (!isFirstMatchUpdated && item.IntFlowStepId == currentStep.IntFlowStepsListRowId)
                {
                    item.StrComment = comments;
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

            _dbContext.TblWriterPaymentFlowHistory.UpdateRange(flowHistory);
            await _dbContext.SaveChangesAsync();

            mes.success = true;
            mes.statuscode = 200;
            mes.message = "Flow canceled.";
            return mes;
        }

        #endregion

        #region Payment Request List

        /// <summary>
        /// Get Payment Request List Which are already created
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="businessUnitId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetPaymentRequestDto>> GetPaymentRequest(long userId, long? businessUnitId, string? flowCode)
        {
            try
            {
                var flowId = await _dbContext.TblFlowHeader.Where(n => n.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

                var user = await _dbContext.TblFlowUserStepsRow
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
                                         ugs.IsFinalLevel,
                                         ugs.IsUpdate,
                                         ugs.IsApprove,
                                         ugs.IsReject,
                                         ugs.IsCancel,
                                         ugs.StrAssignType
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



                List<tblGetPaymentRequestDto> currentApprove = new List<tblGetPaymentRequestDto>();

                currentApprove = (from fus in flowUserStepsList
                                  join wp in _dbContext.TblWriterPaymentFlow on fus.IntFlowHeaderId equals wp.IntFlowHeaderId
                                  join u in _dbContext.TblUserInfo on wp.IntWriterUserId equals u.IntUserId
                                  join fs in _dbContext.TblFlowStepsListRow on wp.IntCurrentStepId equals fs.IntFlowStepsListRowId
                                  where (wp.IntCurrentStepId == fus.IntFlowStepsListRowId && wp.IsActive == true && wp.IsCancel == false && wp.IsComplete == false && fs.IsActive == true)
                                  && (fs.IntFlowStatusLevel == 0 ? wp.IntBusinessUnitId == businessUnitId : true)
                                  orderby wp.DteUpdatedDate descending
                                  select new tblGetPaymentRequestDto
                                  {
                                      PaymentRequestId = wp.IntWriterPaymentFlowId,
                                      PaymentRequestNo = wp.StrWriterPaymentRequestNo,
                                      WriterUserId = wp.IntWriterUserId,
                                      WriterEmployeeId = u.StrEmployeeId,
                                      WriterName = u.StrUserFullName,
                                      FlowHeaderId = wp.IntFlowHeaderId,
                                      CurrentStepId = wp.IntCurrentStepId,
                                      SubjectName = _dbContext.TblSubject.Where(n => n.IntSubjectId == wp.IntSubjectId && n.IsActive == true).Select(n => n.StrSubjectName).FirstOrDefault(),
                                      ProposedAmount = (decimal)wp.NumProposedAmount,
                                      ApprovedAmount = (decimal)(decimal?)(wp.NumApprovedAmount ?? 0),
                                      PaymentStatus = wp.StrStatus,
                                      StatusLevel = fs.IntFlowStatusLevel,
                                      IsFinalLevel = fus.IsFinalLevel,
                                      IsUpdate = fus.IsUpdate,
                                      IsApprove = fus.IsApprove,
                                      IsReject = fus.IsReject,
                                      IsCancel = fus.IsCancel
                                  }).ToList();

                var result = new List<tblGetPaymentRequestDto>();
                foreach (var current in currentApprove)
                {
                    var writerCurrentBalance = await GetWriterCurrentBalance(current.WriterUserId, businessUnitId = 0);

                    // Step 3: Construct the tblGetPaymentRequestDto object
                    result.Add(new tblGetPaymentRequestDto
                    {
                        PaymentRequestId = current.PaymentRequestId,
                        PaymentRequestNo = current.PaymentRequestNo,
                        WriterUserId = current.WriterUserId,
                        WriterEmployeeId = current.WriterEmployeeId,
                        WriterName = current.WriterName,
                        FlowHeaderId = current.FlowHeaderId,
                        CurrentStepId = current.CurrentStepId,
                        SubjectName = current.SubjectName,
                        ProposedAmount = current.ProposedAmount,
                        ApprovedAmount = current.ApprovedAmount,
                        PaymentStatus = current.PaymentStatus,
                        StatusLevel = current.StatusLevel,
                        IsFinalLevel = current.IsFinalLevel,
                        IsUpdate = current.IsUpdate,
                        IsApprove = current.IsApprove,
                        IsReject = current.IsReject,
                        IsCancel = current.IsCancel,
                        WriterCurrentBalance = writerCurrentBalance
                    });
                }

                return result;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get All Payment Request Status
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblGetPaymentRequestDto>> GetAllPaymentRequestStatus()
        {
            try
            {
                List<tblGetPaymentRequestDto> currentApprove = new List<tblGetPaymentRequestDto>();

                currentApprove = await (from wp in _dbContext.TblWriterPaymentFlow
                                        join u in _dbContext.TblUserInfo on wp.IntWriterUserId equals u.IntUserId
                                        join fs in _dbContext.TblFlowStepsListRow on wp.IntCurrentStepId equals fs.IntFlowStepsListRowId
                                        where wp.IsActive == true && wp.IsCancel == false && wp.IsComplete == false && fs.IsActive == true && wp.IsComplete == false
                                        orderby wp.DteUpdatedDate descending
                                        select new tblGetPaymentRequestDto
                                        {
                                            PaymentRequestId = wp.IntWriterPaymentFlowId,
                                            PaymentRequestNo = wp.StrWriterPaymentRequestNo,
                                            WriterUserId = wp.IntWriterUserId,
                                            WriterEmployeeId = u.StrEmployeeId,
                                            WriterName = u.StrUserFullName,
                                            FlowHeaderId = wp.IntFlowHeaderId,
                                            CurrentStepId = wp.IntCurrentStepId,
                                            SubjectName = _dbContext.TblSubject.Where(n => n.IntSubjectId == wp.IntSubjectId && n.IsActive == true).Select(n => n.StrSubjectName).FirstOrDefault(),
                                            ProposedAmount = (decimal)wp.NumProposedAmount,
                                            ApprovedAmount = (decimal)(decimal?)(wp.NumApprovedAmount ?? 0),
                                            PaymentStatus = wp.StrStatus
                                        }).ToListAsync();

                return currentApprove;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get Payment Request when Any action are perform Approval History
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>

        public async Task<List<tblGetBookPaymentRequestHistoryDto>> GetPaymentRequestHistory(long userId, string flowCode)
        {
            try
            {
                var flowId = await _dbContext.TblFlowHeader.Where(n => n.StrFlowCode.Trim().ToLower() == flowCode.Trim().ToLower() && n.IsActive == true).Select(n => n.IntFlowHeaderId).FirstOrDefaultAsync();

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
                }

                List<tblGetBookPaymentRequestHistoryDto> currentApprove = new List<tblGetBookPaymentRequestHistoryDto>();

                currentApprove = (from fus in flowUserStepsList
                                  join fh in _dbContext.TblWriterPaymentFlowHistory on fus.IntFlowStepsListRowId equals fh.IntFlowStepId
                                  join fi in _dbContext.TblWriterPaymentFlow on fh.IntWriterPaymentFlowId equals fi.IntWriterPaymentFlowId
                                  join u in _dbContext.TblUserInfo on fi.IntWriterUserId equals u.IntUserId
                                  where fi.IsActive == true && fh.IsActive == true && fh.IntUpdatedBy == userId
                                  orderby fh.DteUpdatedDate descending
                                  group new { fi, u } by fi.IntWriterPaymentFlowId into grouped
                                  select new tblGetBookPaymentRequestHistoryDto
                                  {
                                      PaymentRequestId = grouped.Key,
                                      PaymentRequestNo = grouped.First().fi.StrWriterPaymentRequestNo,
                                      WriterEmployeeId = grouped.First().u.StrEmployeeId,
                                      WriterName = grouped.First().u.StrUserFullName,
                                      SubjectName = _dbContext.TblSubject
                                                      .Where(n => n.IntSubjectId == grouped.First().fi.IntSubjectId && n.IsActive == true)
                                                      .Select(n => n.StrSubjectName)
                                                      .FirstOrDefault(),
                                      ProposedAmount = grouped.First().fi.NumProposedAmount ?? 0m,
                                      ApprovedAmount = grouped.First().fi.NumApprovedAmount ?? 0m,
                                      FlowHeaderId = grouped.First().fi.IntFlowHeaderId,
                                      PaymentStatus = grouped.First().fi.StrStatus,
                                  }).ToList();

                return currentApprove;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get Payment Request InfoLog
        /// </summary>
        /// <param name="bookInstanceId"></param>
        /// <returns></returns>
        public async Task<List<tblApprovalLogDto>> GetPaymentRequestInfoLog(long paymentRequestId)
        {
            //Get the flow header id for this instance

            var flowInstance = await _dbContext.TblWriterPaymentFlow
                .Where(fi => fi.IntWriterPaymentFlowId == paymentRequestId && fi.IsActive)
                .Select(fi => new { fi.IntFlowHeaderId, fi.IsCancel, fi.IntCurrentStepId, fi.IsComplete })
                .FirstOrDefaultAsync();

            //Get all history entries

            var historyEntries = await _dbContext.TblWriterPaymentFlowHistory
                .Where(h => h.IntWriterPaymentFlowId == paymentRequestId && h.IsActive)
                .OrderByDescending(h => h.DteCreatedDate)
                .Select(h => new
                {
                    h.IntWriterPaymentFlowHistoryId,
                    h.IntFlowStepId,
                    h.StrAction,
                    h.StrActionType,
                    h.StrNextAction,
                    h.StrComment,
                    h.IntUpdatedBy,
                    h.DteCreatedDate,
                    h.DteUpdatedDate,
                }).ToListAsync();

            //Get user information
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
                    ReviewedBy = users.TryGetValue(currentEntry.IntUpdatedBy, out var name) ? name : "TBD",
                    ReviewedDate = (DateTime)currentEntry.DteUpdatedDate,
                    ProcessingTime = FormatDuration((TimeSpan)duration),
                    CurrentStatus = currentEntry.StrAction,
                    NextStatus = currentEntry.StrActionType == null ? "Pending" : currentEntry.StrNextAction,
                    Remarks = currentEntry.StrComment ?? "TBD"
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

        #endregion

        #region Writer payment transaction statement

        /// <summary>
        /// Get Writer Transaction Statement for the current month and previous month
        /// </summary>
        /// <param name="businessUnitId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblWriterTransactionStatementDto>> GetWriterTransactionStatement(long? businessUnitId)
        {
            try
            {
                var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                var lastDayOfPreviousMonth = DateOnly.FromDateTime(firstDayOfMonth.AddDays(-1));
                var firstDayOfPreviousMonth = new DateTime(lastDayOfPreviousMonth.Year, lastDayOfPreviousMonth.Month, 1);

                // Calculate running month summary
                var runningMonthSummary = await (from t in _dbContext.TblWriterTransaction
                                                 join u in _dbContext.TblUserInfo on t.IntWriterId equals u.IntUserId
                                                 where t.IsActive == true && t.DteTransactionDate >= firstDayOfMonth
                                                       && (businessUnitId == null || businessUnitId == 0 || t.IntBusinessUnitId == businessUnitId)
                                                 group new { t, u } by t.IntWriterId into g
                                                 select new
                                                 {
                                                     WriterId = g.Key,
                                                     WriterEmployeeId = g.FirstOrDefault().u.StrEmployeeId,
                                                     WriterName = g.FirstOrDefault().u.StrUserFullName,
                                                     RunningMonthBalance = g.Sum(x => (x.t.NumBillAmount ?? 0) - (x.t.NumPaymentAmount ?? 0)),
                                                     RunningMonthLastPayDate = g.Where(x => x.t.StrTransactionType == "paid")
                                                                                .Max(x => (DateTime?)x.t.DteTransactionDate),
                                                     RunningMonthLastPayAmount = g.Where(x => x.t.StrTransactionType == "paid")
                                                                                 .OrderByDescending(x => x.t.DteTransactionDate)
                                                                                 .Select(x => x.t.NumPaymentAmount ?? 0)
                                                                                 .FirstOrDefault()
                                                 }).ToListAsync();

                // Calculate previous month summary
                var previousMonthSummary = await (from ts in _dbContext.TblWriterTransactionSummary
                                                  join u in _dbContext.TblUserInfo on ts.IntWriterId equals u.IntUserId
                                                  where ts.DteMonthYear == lastDayOfPreviousMonth
                                                        && ts.IsActive
                                                        && (businessUnitId == null || businessUnitId == 0 || ts.IntBusinessUnitId == businessUnitId)
                                                  group new { ts, u } by new { ts.IntWriterId, u.StrEmployeeId, u.StrUserFullName } into g
                                                  select new
                                                  {
                                                      WriterId = g.Key.IntWriterId,
                                                      WriterEmployeeId = g.Key.StrEmployeeId,
                                                      WriterName = g.Key.StrUserFullName,
                                                      TotalBalance = g.Sum(x => x.ts.NumTotalBalance),
                                                      TotalGeneratedBalance = g.Sum(x => x.ts.NumTotalGeneratedBalance),
                                                      TotalPaymentAmount = g.Sum(x => x.ts.NumTotalPaymentAmount),
                                                      LastPaymentDate = g.Max(x => x.ts.DteLastPaymentDate),
                                                      LastPaymentAmount = g.Sum(x => x.ts.NumLastPaymentAmount)
                                                  }).ToListAsync();

                // Combine summaries
                var summaryDictionary = new Dictionary<long, tblWriterTransactionStatementDto>();

                foreach (var prev in previousMonthSummary)
                {
                    summaryDictionary[prev.WriterId] = new tblWriterTransactionStatementDto
                    {
                        WriterUserId = prev.WriterId,
                        WriterEmployeeId = prev.WriterEmployeeId,
                        WriterName = prev.WriterName,
                        WriterBalance = prev.TotalBalance,
                        WriterLastPayDate = prev.LastPaymentDate ?? DateTime.MinValue,
                        WriterLastPayAmount = prev.LastPaymentAmount ?? 0
                    };
                }

                foreach (var curr in runningMonthSummary)
                {
                    if (summaryDictionary.TryGetValue(curr.WriterId, out var existingSummary))
                    {
                        existingSummary.WriterBalance += curr.RunningMonthBalance;
                        existingSummary.WriterLastPayDate = curr.RunningMonthLastPayDate ?? existingSummary.WriterLastPayDate;
                        existingSummary.WriterLastPayAmount = curr.RunningMonthLastPayAmount > 0 ? curr.RunningMonthLastPayAmount : existingSummary.WriterLastPayAmount;
                    }
                    else
                    {
                        summaryDictionary[curr.WriterId] = new tblWriterTransactionStatementDto
                        {
                            WriterUserId = curr.WriterId,
                            WriterEmployeeId = curr.WriterEmployeeId,
                            WriterName = curr.WriterName,
                            WriterBalance = curr.RunningMonthBalance,
                            WriterLastPayDate = curr.RunningMonthLastPayDate ?? DateTime.MinValue,
                            WriterLastPayAmount = curr.RunningMonthLastPayAmount
                        };
                    }
                }

                return summaryDictionary.Values.OrderByDescending(x => x.WriterLastPayDate).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Get Writer Transaction Statement by Writer Id and Date Range
        /// </summary>
        /// <param name="writerId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<tblWriterWiseTransactionStatementDto>> GetWriterTransactionStatementById(long writerId, long? businessUnitId, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {

                var transactionQuery = await (from t in _dbContext.TblWriterTransaction
                                              join u in _dbContext.TblUserInfo on t.IntCreatedBy equals u.IntUserId
                                              join b in _dbContext.TblBusinessUnit on u.IntBusinessUnitId equals b.IntBusinessUnitId
                                              where t.IsActive == true && t.IntWriterId == writerId
                                              && (businessUnitId == null || businessUnitId == 0 || t.IntBusinessUnitId == businessUnitId)
                                              select new
                                              {
                                                  t,
                                                  u,
                                                  b
                                              }).AsNoTracking().ToListAsync();


                //if (startDate.HasValue)
                //    transactionQuery = transactionQuery.Where(t => t.t.DteTransactionDate >= startDate.Value);

                //if (endDate.HasValue)
                //    transactionQuery = transactionQuery.Where(t => t.DteTransactionDate <= endDate.Value);

                // Retrieve transactions, ordered by date
                var transactionStatement = transactionQuery
                    .OrderBy(t => t.t.DteTransactionDate)
                    .Select(t => new tblWriterWiseTransactionStatementDto

                    {
                        WriterTransactionNo = t.t.StrWriterTransactionNo,
                        TransactionDate = t.t.DteTransactionDate,
                        WriterBillNo = t.t.StrWriterBillNo,
                        BillAmount = t.t.NumBillAmount ?? 0,
                        PaymentAmount = t.t.NumPaymentAmount ?? 0,
                        RequestUserName = t.u.StrUserFullName,
                        RequestBusinessUnitName = t.b.StrCompanyName,

                    }).ToList();

                // Calculate running balance
                decimal runningBalance = 0;
                foreach (var transaction in transactionStatement)
                {
                    runningBalance += transaction.BillAmount - transaction.PaymentAmount;
                    transaction.BalanceAmount = runningBalance;
                }
                return transactionStatement.OrderByDescending(t => t.TransactionDate).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}


