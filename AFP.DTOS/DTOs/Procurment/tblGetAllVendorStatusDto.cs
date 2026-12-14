using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class tblGetAllVendorStatusDto
    {
        public long InstanceId { get; set; }
        public string VendorCode { get; set; } = null!;
        public string? BusinessName { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? BusinessUnit { get; set; }
        public string? BusinessType { get; set; }
        public string? BankDetails { get; set; }
        public string? TaxsInfo { get; set; }
        public string? AgreeContactNo { get; set; }
        public string? ProcurementFor { get; set; }

        public string Status { get; set; } = null!;
    }
}
