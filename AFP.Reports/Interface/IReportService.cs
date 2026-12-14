using AFP.DTOS.DTOs.ReportsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Reports.Interface
{
    public interface IReportService
    {
        Task<byte[]> GetReportAsync(JaspaerReportDto report);
    }
}
