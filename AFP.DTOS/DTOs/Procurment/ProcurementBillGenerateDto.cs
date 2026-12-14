using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ProcurementBillGenerateDto
    {
        public int BillId { get; set; }
        public string? BillCode { get; set; }
        public string? PRCode { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public int RequisitionTypeOrFor { get; set; }
        public int ProductId { get; set; }
        public int StoreId { get; set; }
        public string? GRNCode { get; set; }
        public decimal ReceivedQty { get; set; }
        public decimal ReceivedAmount { get; set; }
        public bool IsActive { get; set; }
        //public bool Status { get; set; }
        public int UpdateBy { get; set; }
    }
}
