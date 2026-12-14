using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookPlanController : ControllerBase
    {
        private static IBookPlanRepository _bookPlan = default!;

        public BookPlanController(IBookPlanRepository bookPlanRepository)
        {
            _bookPlan = bookPlanRepository;
        }

        [HttpGet]
        [Route("GetPreFinalizeBookCode")]
        public async Task<IActionResult> GetPreFinalizeBookCode(string? bookCode, long? businessUnitId)
        {
            try
            {
                var rusult = await _bookPlan.GetPreFinalizeBookCode(bookCode, businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetTaskAssignUserList")]
        public async Task<IActionResult> GetTaskAssignUserList(long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetTaskAssignUserList(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateBookPlan")]
        public async Task<IActionResult> CreateBookPlan(tblCreateBookBookPlanHeaderDto bookPlan)
        {
            try
            {
                var rusult = await _bookPlan.CreateBookPlan(bookPlan);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBookPlanTaskStatus")]
        public async Task<IActionResult> UpdateBookPlanTaskStatus(tblUpdateBookPlanTaskStatusDto bookPlanStatus)
        {
            try
            {
                var rusult = await _bookPlan.UpdateBookPlanTaskStatus(bookPlanStatus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanList")]
        public async Task<IActionResult> GetBookPlanList(long? businessUnitId, long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanList(businessUnitId, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanHistoryList")]
        public async Task<IActionResult> GetBookPlanHistoryList(long? businessUnitId, long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanHistoryList(businessUnitId, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanByCode")]
        public async Task<IActionResult> GetBookPlanByCode(string bookCode)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanByCode(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanTaskLogs")]
        public async Task<IActionResult> GetBookPlanTaskLogs(long BookPlanTaskId, string bookCode, long BookPlanRowId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanTaskLogs(BookPlanTaskId, bookCode, BookPlanRowId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubTaskAssignUserList")]
        public async Task<IActionResult> GetSubTaskAssignUserList(long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetSubTaskAssignUserList(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubTaskBookList")]
        public async Task<IActionResult> GetSubTaskBookList(long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetSubTaskBookList(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubTaskList")]
        public async Task<IActionResult> GetSubTaskList(string bookCode, long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetSubTaskList(bookCode, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateBookPlanSubTask")]
        public async Task<IActionResult> CreateBookPlanSubTask(tblCreateBookPlanSubTaskDto bookPlanSubTask)
        {
            try
            {
                var rusult = await _bookPlan.CreateBookPlanSubTask(bookPlanSubTask);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanSubTaskList")]
        public async Task<IActionResult> GetBookPlanSubTaskList(long? businessUnitId, long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanSubTaskList(businessUnitId, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanSubTaskHistoryList")]
        public async Task<IActionResult> GetBookPlanSubTaskHistoryList(long? businessUnitId, long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanSubTaskHistoryList(businessUnitId, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPlanSubTaskByCode")]
        public async Task<IActionResult> GetBookPlanSubTaskByCode(string bookCode, long? userId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookPlanSubTaskByCode(bookCode, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSubTaskLogs")]
        public async Task<IActionResult> GetSubTaskLogs(long bookPlanSubTaskId, string bookCode, long bookPlanRowSubTaskId)
        {
            try
            {
                var rusult = await _bookPlan.GetSubTaskLogs(bookPlanSubTaskId, bookCode, bookPlanRowSubTaskId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("UpdateSubTaskStatus")]
        public async Task<IActionResult> UpdateSubTaskStatus(tblUpdateBookPlanSubTaskStatusDto subTaskStatus)
        {
            try
            {
                var rusult = await _bookPlan.UpdateSubTaskStatus(subTaskStatus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookAllTaskByCode")]
        public async Task<IActionResult> GetBookAllTaskByCode(string? bookCode, long? businessUnitId)
        {
            try
            {
                var rusult = await _bookPlan.GetBookAllTaskByCode(bookCode,businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetPlanBookListByParameters")]
        public async Task<IActionResult> GetPlanBookListByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId)
        {
            try
            {
                var rusult = await _bookPlan.GetPlanBookListByParameters(businessUnitId,  bookClassId, bookCategoryId,  bookTypeId, editionYearId,  examYearId, subjectId, paperId,  volumeId,  partId, bookGroupId, bookOptionId, bookModeId,  rndSectionId,  projectSeriesId,  subProjectId, printColorId, bonusCategoryId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserTaskBoardById")]
        public async Task<IActionResult> GetUserTaskBoardById(long userId)
        {
            try
            {
                var rusult = await _bookPlan.GetUserTaskBoardById(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
