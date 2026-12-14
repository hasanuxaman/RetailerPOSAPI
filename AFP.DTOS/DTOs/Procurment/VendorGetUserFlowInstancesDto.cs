using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class VendorGetUserFlowInstancesDto
    {
        public long InstanceId { get; set; }
        public long VendorId { get; set; }
        public string VendorCode { get; set; } = null!;
        public string? BusinessUnit { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessType { get; set; }
        public string? ProcurementTypeName { get; set; }
    
        public int MarketPlace { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
       
        public string? BankDetail { get; set; }
        public string? TaxInfo { get; set; }
       
        public string? ContractOrAgreementNo { get; set; }
        public string? TradeLicence { get; set; }
        public string? ProcurementFor { get; set; }
        public long FlowHeaderId { get; set; }
        public string Status { get; set; } = null!;
       
        public long CurrentStepId { get; set; }
       
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
   
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }
    
    }

    public class VendorGetUserFlowInstancesHistoryDto
    {
        public long InstanceId { get; set; }
        public string VendorCode { get; set; } = null!;
        public string? BusinessUnit { get; set; }
        public string? BusinessName { get; set; }
        public string? BusinessType { get; set; }
        public string? ProcurementTypeName { get; set; }

        public int MarketPlace { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
    
        public string? BankDetail { get; set; }
        public string? TaxInfo { get; set; }
   
        public string? ContractOrAgreementNo { get; set; }
        public string? TradeLicence { get; set; }
        public int ProcurementFor { get; set; }
        public long FlowHeaderId { get; set; }
        public string Status { get; set; } = null!;
    }
}
