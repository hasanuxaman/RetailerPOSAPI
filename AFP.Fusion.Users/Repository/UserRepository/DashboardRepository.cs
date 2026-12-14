using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.DashboardDtos;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.EntityFrameworkCore;


namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class DashboardRepository : IDashboardRepository
    {
        private ALFGRPDB _dbContext;
        private readonly IBookApprovalRepository _bookInfoApprovalFlow;
        private readonly IBookPlanRepository _bookPlan;
        private readonly IBookWorkOrderRepository _bookWorkOrder;
        public DashboardRepository(ALFGRPDB dbContext, IBookApprovalRepository bookApprovalRepository, IBookPlanRepository bookPlan, IBookWorkOrderRepository bookWorkOrderRepository)
        {
            _dbContext = dbContext;
            _bookInfoApprovalFlow = bookApprovalRepository;
            _bookPlan = bookPlan;
            _bookWorkOrder = bookWorkOrderRepository;
        }
        public async Task<tblGetRndDashboardDataDto> GetRndDashboardData(long userId)
        {
            try
            {
                tblGetRndDashboardDataDto result = new tblGetRndDashboardDataDto();

                var userInfo = await _dbContext.TblUserInfo
                    .Where(u => u.IntUserId == userId && u.IsActive == true)
                    .FirstOrDefaultAsync();

                if (userInfo == null)
                {
                    throw new Exception("User not found or inactive.");
                }

                result.RndBookPlan = await (from bp in _dbContext.TblBookPlanHeader
                                            join b in _dbContext.TblBookInfo on bp.StrBookCode equals b.StrBookCode
                                            where bp.IsActive == true && bp.IsActive == true && b.IsActive == true && b.IntBusinessUnitId == userInfo.IntBusinessUnitId
                                            group new { bp } by 1 into g
                                            select new tblRndBookPlanDto
                                            {
                                                CompletedBooks = g.Count(x => x.bp.IsPasting == true && x.bp.IsProduction == true),
                                                InprogressBooks = g.Count(x => x.bp.IsPasting == false && x.bp.IsProduction == false)
                                            }).FirstOrDefaultAsync();


                result.TotalIncluededBooks = await (from apruval in _dbContext.TblFlowInstance
                                                    join b in _dbContext.TblBookInfoBuffer on apruval.IntBookBufferId equals b.IntBookBufferId
                                                    where apruval.IsActive == true && b.IsActive == true && apruval.IsCancel == false && b.IntBusinessUnitId == userInfo.IntBusinessUnitId
                                                    group apruval by 1 into g
                                                    select new tblTotalIncluededBooksDto
                                                    {
                                                        ApprovedBooks = g.Count(x => x.IsComplete == true),
                                                        InprogressBooks = g.Count(x => x.IsComplete == false)
                                                    }).FirstOrDefaultAsync();

                result.YearlyProjects = await (from p in _dbContext.TblProject
                                                join y in _dbContext.TblFinancialYear on p.IntFinancialYearId equals y.IntFinancialYearId
                                                where p.IsActive == true && p.IntBusinessUnitId == userInfo.IntBusinessUnitId
                                                group y by y.StrFinancialYear into g
                                                select new tblYearlyProjectDto
                                                {
                                                    TotalProjects = g.Count(),
                                                    FiscalYear = g.Key
                                                }
                                            ).ToListAsync();


                //MyBookStatus

                List<string> flowCodeList = new List<string> { "f101","f107" };
                IEnumerable<tblGetUserFlowInstancesDto> userBookStatus = await _bookInfoApprovalFlow.GetUserFlowBookInfo(userInfo.IntUserId,flowCodeList);


                var statusCounts = userBookStatus
                    .GroupBy(u => u.Status)
                    .Select(g => new { Status = g.Key, Count = g.Count() })
                    .ToDictionary(x => x.Status, x => x.Count);

                result.DueTask = result.DueTask ?? new tblDueTaskDto();

                result.DueTask.MyBookStatus = result.DueTask.MyBookStatus ?? new tblStatusDto();
                result.DueTask.MyBookStatus.Status = statusCounts
                                                    .Select(sc => new tblStatusValueDto
                                                    {
                                                        labels = sc.Key,
                                                        value = sc.Value
                                                    }).ToList();
                if (result.DueTask.MyBookStatus.Status.Count() != 0)
                {
                    result.DueTask.MyBookStatus.Title = "My Book Status";
                    result.DueTask.MyBookStatus.Url = _dbContext.TblNavigationItem.Where(n => n.IntItemId == 17).Select(n => n.StrUrl)
                                                    .FirstOrDefault();
                }


                //taskScheduler task
                IEnumerable<tblGetBookPlanTaskListDto> task = await _bookPlan.GetBookPlanList(userInfo.IntBusinessUnitId,userInfo.IntUserId);

                
                var taskStatusCounts = task?.Where(t => t.BookPlanTasks != null)
                                        .SelectMany(t => t.BookPlanTasks) 
                                        .GroupBy(u => u.CurrentStatus)
                                        .Select(g => new { Status = g.Key, Count = g.Count() })
                                        .ToDictionary(x => x.Status, x => x.Count);

               

                result.DueTask = result.DueTask ?? new tblDueTaskDto();
                result.DueTask.TaskScheduler = result.DueTask.TaskScheduler ?? new tblStatusDto();

                result.DueTask.TaskScheduler.Status = taskStatusCounts.Select(sc => new tblStatusValueDto
                                                        {
                                                            labels = sc.Key,
                                                            value = sc.Value
                                                        }).ToList();

                


                var taskName = task?.Where(t => t.BookPlanTasks != null)?
                                       .SelectMany(t => t.BookPlanTasks)?
                                       .GroupBy(u => u.BookPlanTaskName)?
                                       .Select(g => new {TaskName = g.Key, Count = g.Count() })
                                       .ToDictionary(x => x.TaskName, x => x.Count);


                result.TaskDistribution = new tblTaskDistributionDto
                {
                    labels = taskName.Keys.ToList(),
                    CountTask = taskName.Values.ToList()
                };

                //item 21 is MyBookStatus
                if(result.DueTask.TaskScheduler.Status.Count() != 0)
                {
                    result.DueTask.TaskScheduler.Title = "Task Scheduler";
                    result.DueTask.TaskScheduler.Url = _dbContext.TblNavigationItem.Where(n => n.IntItemId == 21).Select(n => n.StrUrl).FirstOrDefault();
                }



                //subTaskScheduler 
                IEnumerable<tblGetBookPlanSubTaskDto> SubTask = await _bookPlan.GetBookPlanSubTaskList(userInfo.IntBusinessUnitId, userInfo.IntUserId);

                var subTaskStatusCounts = SubTask
                                        .GroupBy(st => st.CurrentStatus)
                                        .Select(g => new { Status = g.Key, Count = g.Count() })
                                        .ToDictionary(x => x.Status, x => x.Count);

                result.DueTask = result.DueTask ?? new tblDueTaskDto();
                result.DueTask.SubTaskScheduler = result.DueTask.SubTaskScheduler ?? new tblStatusDto();
                result.DueTask.SubTaskScheduler.Status = subTaskStatusCounts
                                                        .Select(sc => new tblStatusValueDto
                                                        {
                                                            labels = sc.Key,
                                                            value = sc.Value
                                                        }).ToList();

                
                    
                //item 22 is MyBookStatus
                if (result.DueTask.SubTaskScheduler.Status.Count() != 0)
                {
                    result.DueTask.SubTaskScheduler.Title = "Sub-Task Scheduler";
                    result.DueTask.SubTaskScheduler.Url = _dbContext.TblNavigationItem.Where(n => n.IntItemId == 21).Select(n => n.StrUrl).FirstOrDefault();
                }

                var subTaskName = SubTask?
                                    .GroupBy(st => st.BookPlanSubTaskName)
                                    .Select(g => new { subTaskName = g.Key, Count = g.Count() })
                                    .ToDictionary(x => x.subTaskName, x => x.Count);

                result.SubTaskDistribution = new tblTaskDistributionDto
                {
                    labels = subTaskName.Keys.ToList(),
                    CountTask = subTaskName.Values.ToList()
                };

                //PaymentRequest
                IEnumerable<tblGetPaymentRequestDto> paymentRequest = await _bookWorkOrder.GetPaymentRequest(userInfo.IntUserId,  userInfo.IntBusinessUnitId, "F099");


                var paymentRequestStatusCounts = paymentRequest
                                        .GroupBy(st => st.PaymentStatus)
                                        .Select(g => new { Status = g.Key, Count = g.Count() })
                                        .ToDictionary(x => x.Status, x => x.Count);

                result.DueTask = result.DueTask ?? new tblDueTaskDto();
                result.DueTask.PaymentRequest = result.DueTask.PaymentRequest ?? new tblStatusDto();
                //item 23 is MyBookStatus
                if (paymentRequestStatusCounts.Count() != 0)
                {
                    result.DueTask.PaymentRequest.Status = paymentRequestStatusCounts
                                        .Select(sc => new tblStatusValueDto
                                        {
                                            labels = sc.Key,
                                            value = sc.Value
                                        }).ToList();
                    result.DueTask.PaymentRequest.Title = "Payment Request";
                    result.DueTask.PaymentRequest.Url = _dbContext.TblNavigationItem.Where(n => n.IntItemId == 36).Select(n => n.StrUrl).FirstOrDefault();
                }

                //BillGenerate
                IEnumerable<tblGetBillGenereationSubTaskDto> billGenerate = await _bookWorkOrder.GetWorkOrderBillGeneration(userInfo.IntBusinessUnitId,userInfo.IntUserId);

                var billGenerateStatusCounts = billGenerate.Count();

                result.DueTask = result.DueTask ?? new tblDueTaskDto();

                result.DueTask.BillGenerate = result.DueTask.BillGenerate ?? new tblStatusDto();


                //item 24 is MyBookStatus
                if (billGenerateStatusCounts!=0)
                {
                    result.DueTask.BillGenerate.Status = new List<tblStatusValueDto>
                    {
                        new tblStatusValueDto
                        {
                            labels = "Awaiting Bill",
                            value = billGenerateStatusCounts
                        }
                    };


                    result.DueTask.BillGenerate.Title = "Bill Generate";
                    result.DueTask.BillGenerate.Url = _dbContext.TblNavigationItem.Where(n => n.IntItemId == 30).Select(n => n.StrUrl).FirstOrDefault();
                }

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
