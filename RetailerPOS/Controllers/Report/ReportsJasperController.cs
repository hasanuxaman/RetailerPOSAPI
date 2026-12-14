using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http;
using AFP.Reports.Interface;
using AFP.DTOS.DTOs.ReportsDto;

namespace ALF_Fusion.Controllers.Report
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsJasperController : ControllerBase
    {




        private readonly IReportService _reportService;

        public ReportsJasperController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        [Route("GetReport")]
        public async Task<IActionResult> GetReport([FromQuery] JaspaerReportDto reportDto)
        {
            string format = reportDto.ReportFormat ?? "pdf"; // Default to pdf if no format is provided
            try
            {
                // Fetch report using the service
                byte[] reportBytes = await _reportService.GetReportAsync(reportDto);
                return File(reportBytes, $"application/{format}", $"report.{format}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


        







    }
}
