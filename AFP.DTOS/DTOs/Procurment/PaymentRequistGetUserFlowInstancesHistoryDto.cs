using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class PaymentRequistGetUserFlowInstancesHistoryDto
    {
        public long InstanceId { get; set; }
        public string? Product { get; set; }
       
        public string? BusinessUnit { get; set; }
        public int? BusinessUnitId { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
       
        public double CurrentStock { get; set; }
        public double RequesitionQnty { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
        public int? StoreOrGodown { get; set; }
        public string? DeliveryAt { get; set; }
        public int? UpdateBy { get; set; }
       
        public bool IsActive { get; set; }
        public string?  CSCode { get; set; } 
        public string?  PaymentCode { get; set; }
        public string? PurposeReason { get; set; } 
        public long? FlowHeaderId { get; set; }
        public string? Status { get; set; }
    }
}
