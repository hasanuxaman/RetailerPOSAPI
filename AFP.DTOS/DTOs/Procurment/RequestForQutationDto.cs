using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class RequestForQutationDto
    { 
        public int? RFQId { get; set; }
        public string? RFQCode { get; set; }
        public string? PRCode { get; set; }
        public int? PurchaseRequisition { get; set; }
        public int? Procurer {  get; set; }
        public int? IsRFQ {  get; set; }

        //public bool IsActive { get; set; }
        //public int? CreateBy { get; set; }
        public  int? UpdateBy { get; set; }
        //public DateTime? CreateDate { get; set; }
        //public DateTime? UpdateDate { get; set; }

        public List<RequestForQuotationVendorListDto>? Vendor { get; set; }

    }
    public partial class RequestForQuotationVendorListDto
    {
        public int RfqVendorId { get; set; }
        public int VendorId { get; set; }
        public string? VendorName { get; set; }

        //public int? Rfqid { get; set; }

        //public string? StrRfqcode { get; set; }

        //public int? IntRequisitionId { get; set; }

       

        //public bool? IsActive { get; set; }

        //public int? IntCreatedBy { get; set; }

        //public int? IntUpdatedBy { get; set; }

        //public DateTime? CreatedDate { get; set; }

        //public DateTime? UpdatedDate { get; set; }
    }

    public class PUrchaseRequsitionRQFListDto
    {
        public int? RFQId { get; set; }
        public string? RFQCode { get; set; }
        public string? PRCode { get; set; }
        public int RequisitionId { get; set; }
        public int? ProcurerId { get; set; }
        public string? Procurer { get; set; }

        public int? Product { get; set; }
        public string? ProductName { get; set; }
        //public bool? IsCs { get; set; } 

        public int? BusinessUnit { get; set; }
        public string? BusinessUnitName { get; set; }

        public int? RequesitionTypeOrForId { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
        public string? PurposeReason { get; set; }

        //public int? ItemMaster { get; set; }

        //public int? ItemGroup { get; set; }

        //public int? ItemCategory { get; set; }

        public decimal? CurrentStock { get; set; }

        public decimal? RequesitionQnty { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public int? StoreOrGodown { get; set; }
        public string? StoreOrGodownName { get; set; }

        public string? DeliveryAt { get; set; }
        //public List<int>? Vendor { get; set; }
        //public int? UpdateBy { get; set; }

    }
}
