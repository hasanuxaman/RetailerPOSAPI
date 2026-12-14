using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookReportsController : ControllerBase
    {
        private readonly IRnDReportsRepository _bookReportsRepository;
        public BookReportsController(IRnDReportsRepository bookReportsRepository)
        {
            _bookReportsRepository = bookReportsRepository;
        }

        [HttpGet]
        [Route("GetRptBookWiseDetails")]
        public async Task<IActionResult> GetRptBookWiseDetails(string bookCode, long businessUnitId, string reportFormat)
        {
            try
            {
                var rusult = await _bookReportsRepository.GetRptBookWiseDetails(bookCode, businessUnitId, reportFormat);

                
                if (rusult == null || rusult.Length == 0)
                    return NotFound(new { message = "The requested report could not be generated or is empty." });

                Response.Headers.Add("Content-Disposition", $"attachment; filename=BookWiseDetails.{reportFormat}");

                return File(rusult, $"application/{reportFormat}", $"BookWiseDetails.{reportFormat}");
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRptWorkBill")]
        public async Task<IActionResult> GetRptWorkBill(string writerBillGenerationNo,long businessUnitId, string? reportFormat)
        {
            try
            {
                var rusult = await _bookReportsRepository.GetRptWorkBill(writerBillGenerationNo, businessUnitId, reportFormat);
                // Check if the result is valid
                if (rusult == null || rusult.Length == 0)
                    return NotFound(new { message = "The requested report could not be generated or is empty." });

                Response.Headers.Add("Content-Disposition", $"attachment; filename=WorkBill.{reportFormat}");
                return File(rusult, $"application/{reportFormat}", $"WorkBill.{reportFormat}");
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRptWorkOrderDetails")]
        public async Task<IActionResult> GetRptWorkOrderDetails(string workOrderNo, long businessUnitId, string? reportFormat)
        {
            try
            {
                var rusult = await _bookReportsRepository.GetRptWorkOrderDetails(workOrderNo, businessUnitId, reportFormat);
                // Check if the result is valid
                if (rusult == null || rusult.Length == 0)
                    return NotFound(new { message = "The requested report could not be generated or is empty." });

                Response.Headers.Add("Content-Disposition", $"attachment; filename=WorkOrder.{reportFormat}");
                return File(rusult, $"application/{reportFormat}", $"WorkOrder.{reportFormat}");
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRptWriterWiseDetails")]
        public async Task<IActionResult> GetRptWriterWiseDetails(string writerUserId, long businessUnitId, long inHouse, string? reportFormat)
        {
            try
            {
                var rusult = await _bookReportsRepository.GetRptWriterWiseDetails(writerUserId, businessUnitId, inHouse, reportFormat);
                // Check if the result is valid
                if (rusult == null || rusult.Length == 0)
                    return NotFound(new { message = "The requested report could not be generated or is empty." });

                Response.Headers.Add("Content-Disposition", $"attachment; filename=WriterWiseDetails.{reportFormat}");
                return File(rusult, $"application/{reportFormat}", $"WriterWiseDetails.{reportFormat}");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}