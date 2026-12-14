using AFP.DTOS.DTOs.Costing;
using AFP.Fusion.Costing.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Costing
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookGroupController : ControllerBase
    {
        private static IBookGroupRepository _bookGroup = default!;

        public BookGroupController(IBookGroupRepository bookGroupRepository)
        {
            _bookGroup = bookGroupRepository;
        }

        /// <summary>
        /// Book Ready For Costing
        /// </summary>
        /// <param name="infoBuffer"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetReadyForCostingBook")]
        public async Task<IActionResult> GetReadyForCostingBook(string? bookCode)
        {
            try
            {
                var rusult = await _bookGroup.GetReadyForCostingBook(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Costing Book Group and insert new record in tblBookGroup and tblbookInfo
        /// </summary>
        /// <param name="bookGroupDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateCostingBookGroup")]
        public async Task<IActionResult> CreateCostingBookGroup(tblBookGroupDto bookGroupDto)
        {
            try
            {
                var rusult = await _bookGroup.CreateCostingBookGroup(bookGroupDto);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}