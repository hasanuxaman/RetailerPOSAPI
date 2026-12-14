using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ComparativeStatementDto
    {

        public int CsId { get; set; } 
        public int RFQID { get; set; }
        public string? RFQCode { get; set; }
        public string? CsCode { get; set; }
        public string? VendorCode { get; set; } 
        public string? VendorName { get; set; } 
        public int CsRequsition { get; set; } 
        public string? RequsitionCode { get; set; }
        public int? CsRequsitionForOrType { get; set; } 
        public int BusinessType { get; set; } 
        public decimal UnitRate { get; set; } 
        public decimal Price { get; set; }
        public int VatType { get; set; } 
        public decimal Vat { get; set; } 
        public decimal? VatAmount { get; set; } 
        public decimal TotalPrice { get; set; } 
        public decimal AdditionalCost { get; set; } 
        public decimal Discount { get; set; } 
        public int PaymentMode { get; set; } 
        public bool IsActive { get; set; } 
        public string? Prefix { get; set; } 
        public string? BusinessUnitName { get; set; } 
        public string? DepartmentName { get; set; } 
        public string? SelectedVendor { get; set; }
        public List<ComparativeStatementFileDto>? Files { get; set; }
        public int UpdateBy { get; set; } 
        public int VatModeId { get; set; }



    }



    public class ComparativeStatementDetailsDto
    {
        public string? VatType { get; set; }
        public string? VendorCode { get; set; }
        public string? CsRequsitionFororType { get; set; }
        public string? BusinessType { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal? Discount { get; set; }
        public ICollection<ComparativeStatementFileDto>? Files { get; set; }
        public string? PaymentMode { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? Vat { get; set; }
        public decimal? VatAmount { get; set; }
        public string? VendorName { get; set; }
    }

    public class ComparativeStatementMasterDto
    {
        public List<ComparativeStatementDto>? ComparativeStatement { get; set; }
        public string? CsCode { get; set; }
        public int CsId { get; set; }
        public int CsRequsition { get; set; }
        public int UpdateBy { get; set; }
    }



}
