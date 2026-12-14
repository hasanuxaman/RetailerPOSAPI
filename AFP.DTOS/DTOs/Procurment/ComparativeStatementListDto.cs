using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ComparativeStatementListDto
    {
        public int? SupplierCode { get; set; }
        public int? BusinessType { get; set; }
        public int? SupplierName { get; set; }
        public decimal? UnitRate { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal? Discount { get; set; }
        public int? PaymentMode { get; set; }
        public List<CSFileUploadDto> UploadComparativeStatementFilePath { get; set; }
        public string CSCode { get; set; }
        public int CsRequisition { get; set; } // Assumed property for requisition ID
        public int CSId { get; set; } // Assumes a generated ID exists
    }
}
