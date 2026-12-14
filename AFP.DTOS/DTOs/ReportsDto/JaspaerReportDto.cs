using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.ReportsDto
{
    public class JaspaerReportDto
    {
        public string? ReportId { get; set; }
        public string? ReportFormat { get; set; }
        public string? ReportName { get; set; }
        public string? ReportType { get; set; }
        public string? ReportPath { get; set; }
        public string? ReportParameter { get; set; }
    }
}
