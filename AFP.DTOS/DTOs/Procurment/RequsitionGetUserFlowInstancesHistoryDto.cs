using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class RequsitionGetUserFlowInstancesHistoryDto
    {
        public long InstanceId { get; set; }
        public string? Product { get; set; }
        public bool? IsCs { get; set; }
        public string? BusinessUnit { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
        public string? ItemMaster { get; set; }
        public string? ItemGroup { get; set; }
        public string? ItemCategory { get; set; }
        public double CurrentStock { get; set; }
        public double RequesitionQnty { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
        public string? StoreOrGodown { get; set; }
        public string? DeliveryAt { get; set; }
        public int? UpdateBy { get; set; }
        public bool IsNewProduct { get; set; }
        public bool IsExist { get; set; }
        public bool IsActive { get; set; }
        public string? RequisitionCode { get; set; } = string.Empty;
        public string? PurposeReason { get; set; } = string.Empty;
        public long? FlowHeaderId { get; set; }
        public string? Status { get; set; } = string.Empty;

    }
}
