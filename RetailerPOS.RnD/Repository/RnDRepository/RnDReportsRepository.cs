using AFP.DTOS.DTOs.ReportsDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Reports.Interface;

namespace AFP.Fusion.RnD.Repository.RnDRepository
{
    public class RnDReportsRepository : IRnDReportsRepository
    {
        private readonly IReportService _reportService;

        public RnDReportsRepository(IReportService reportService)
        {
            _reportService = reportService;
        }

        public async Task<byte[]> GetRptBookWiseDetails(string bookCode,long businessUnitId,string reportFormat)
        {
            try
            {
                // Fetch report using the service
                byte[] reportBytes = await _reportService.GetReportAsync(new JaspaerReportDto
                {
                    ReportPath = "/reports/rnd/Book_Wise_Details_Report",
                    ReportFormat = reportFormat,
                    ReportParameter = $"?P_BOOK_CODE={bookCode}&P_BUSINESS_UNIT={businessUnitId}"
                });
                return reportBytes;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching report: " + ex.Message);
            }
        }

        public async Task<byte[]> GetRptWorkBill(string WriterBillGenerationNo, long businessUnitId, string? reportFormat)
        {
            try
            {
                // Fetch report using the service
                byte[] reportBytes = await _reportService.GetReportAsync(new JaspaerReportDto
                {
                    ReportPath = "/reports/rnd/Work_Bill_Report",
                    ReportFormat = reportFormat,
                    ReportParameter = $"?P_WRITER_BILL_GENERATION_NO={WriterBillGenerationNo}&P_BUSINESS_UNIT={businessUnitId}"
                });
                return reportBytes;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching report: " + ex.Message);
            }
        }

        public async Task<byte[]> GetRptWorkOrderDetails(string workOrderNo, long businessUnitId, string? reportFormat)
        {
            try
            {
                // Fetch report using the service
                byte[] reportBytes = await _reportService.GetReportAsync(new JaspaerReportDto
                {
                    ReportPath = "/reports/rnd/Work_Order_Details_Report",
                    ReportFormat = reportFormat,
                    ReportParameter = $"?P_WORK_ORDER_NO={workOrderNo}&P_BUSINESS_UNIT={businessUnitId}"
                });
                return reportBytes;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching report: " + ex.Message);
            }
        }

        public async Task<byte[]> GetRptWriterWiseDetails(string writerUserId, long businessUnitId,long inHouse, string? reportFormat)
        {
            try
            {
                // Fetch report using the service
                byte[] reportBytes = await _reportService.GetReportAsync(new JaspaerReportDto
                {
                    ReportPath = "/reports/rnd/Writer_Wise_Details_Report",
                    ReportFormat = reportFormat,
                    ReportParameter = $"?P_WRITER_USER_ID={writerUserId}&P_BUSINESS_UNIT={businessUnitId}&P_InHouse={inHouse}"
                });
                return reportBytes;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching report: " + ex.Message);
            }
        }
    }
}