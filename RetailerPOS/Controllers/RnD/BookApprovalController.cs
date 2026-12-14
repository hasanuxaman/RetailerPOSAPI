using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookApprovalController : ControllerBase
    {
        private static IBookApprovalRepository _bookApproval = default!;
        public BookApprovalController(IBookApprovalRepository bookRepository)
        {
            _bookApproval = bookRepository;
        }

        /// <summary>
        /// Create Approval Flow For Book Code
        /// </summary>
        /// <param name="flowHeaderId"></param>
        /// <param name="updatedBy"></param>
        /// <param name="bookCode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookInfoApprovalFlow")]
        public async Task<IActionResult> CreateBookInfoApprovalFlow(string flowCode, TblBookInfoBuffer bookInfo)
        {
            try
            {
                var rusult = await _bookApproval.CreateBookInfoApprovalFlow(flowCode, bookInfo);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Approval Process For Book Info Using For Book Code
        /// and there usinng TblBookInfoBuffer sql Table
        /// </summary>
        /// <param name="book"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ApprovalProcessBookInfo")]
        public async Task<IActionResult> ApprovalProcessBookInfo(tblApprovalProcessDto book)
        {
            try
            {
                var rusult = await _bookApproval.ApprovalProcessBookInfo(book);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Flow Book Info
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserFlowBookInfo")]
        public async Task<IActionResult> GetUserFlowBookInfo(long userId, string flowCode)
        {
            try
            {
                List<string>? flowCodeList = string.IsNullOrWhiteSpace(flowCode)
                    ? null
                    : flowCode.Split(',').Select(code => code.Trim()).ToList();
                if (flowCodeList == null)
                {
                    return BadRequest("Flow Code is Required");
                }

                var rusult = await _bookApproval.GetUserFlowBookInfo(userId, flowCodeList);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Flow Book Info History
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="flowCode"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserFlowBookInfoHistory")]
        public async Task<IActionResult> GetUserFlowBookInfoHistory(long userId, string? flowCode)
        {
            try
            {
                List<string>? flowCodeList = string.IsNullOrWhiteSpace(flowCode)
                   ? null
                   : flowCode.Split(',').Select(code => code.Trim()).ToList();

                var rusult = await _bookApproval.GetUserFlowBookInfoHistory(userId, flowCodeList);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Info Log
        /// </summary>
        /// <param name="bookInstanceId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookInfoLog")]
        public async Task<IActionResult> GetBookInfoLog(long bookInstanceId)
        {
            try
            {
                var rusult = await _bookApproval.GetBookInfoLog(bookInstanceId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All Book Status for Approval
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllBookStatus")]
        public async Task<IActionResult> GetAllBookStatus()
        {
            try
            {
                var rusult = await _bookApproval.GetAllBookStatus();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
