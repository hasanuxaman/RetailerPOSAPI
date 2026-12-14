using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class tblGetAllPaymentRequistStatusDto
    {

        public long InstanceId { get; set; }
       
        public string? BusinessUnit { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
       
        public decimal CurrentStock { get; set; }
        public decimal RequesitionQnty { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
        public int? StoreOrGodown { get; set; }
        public string? DeliveryAt { get; set; }
        public int UpdateBy { get; set; }
      
        public bool IsActive { get; set; }
        public string? PaymentCode { get; set; } 
        public string? PurposeReason { get; set; } 
        public string? Status { get; set; } 
        public bool? IsCs { get; set; }
    }
}
