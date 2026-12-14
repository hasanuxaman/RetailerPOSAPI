using AFP.DTOS.DTOs.Costing;
using AFP.Fusion.Costing.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Costing
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookCostingController : ControllerBase
    {
        private static IBookCostingRepository _bookCosting = default!;

        public BookCostingController(IBookCostingRepository bookCostingRepository)
        {
            _bookCosting = bookCostingRepository;
        }

        [HttpGet]
        [Route("GetStartCostingBookInfo")]
        public async Task<IActionResult> GetStartCostingBookInfo(string bookCode)
        {
            try
            {
                var rusult = await _bookCosting.GetStartCostingBookInfo(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateBookCosting")]
        public async Task<IActionResult> CreateBookCosting(tblBookCostingDataDto costingData)
        {
            try
            {
                var rusult = await _bookCosting.CreateBookCosting(costingData);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetCostingBookList")]
        public async Task<IActionResult> GetCostingBookList(string? bookCode)
        {
            try
            {
                var rusult = await _bookCosting.GetCostingBookList(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookCosting")]
        public async Task<IActionResult> GetBookCosting(string bookCode, string currentTab)
        {
            try
            {
                var rusult = await _bookCosting.GetBookCosting(bookCode, currentTab);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //[HttpGet]
        //[Route("GetCostingCarryData")]
        //public async Task<IActionResult> GetCostingCarryData(string bookCode, string currentTab)
        //{
        //    try
        //    {
        //        var rusult = await _bookCosting.GetCostingCarryData(bookCode, currentTab);
        //        return Ok(rusult);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}


    }
}
