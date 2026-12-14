using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class RequsitionGetUserFlowInstancesDto
    {
        public int InstanceId { get; set; }
        public int RequisitionId { get; set; }
        public string? Product { get; set; }
        public bool? IsCSRequired { get; set; }
        public string? BusinessUnit { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
        public int? ItemMaster { get; set; }
        public string? ItemGroup { get; set; }
        public string? ItemCategory { get; set; }
        public decimal? CurrentStock { get; set; }
        public decimal? RequesitionQnty { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public int? StoreOrGodown { get; set; }
        public string? DeliveryAt { get; set; }
        public int? UpdateBy { get; set; }
        public bool? IsNewProduct { get; set; }
        public bool? IsExist { get; set; }
        public bool IsActive { get; set; }
        public string? RequisitionCode { get; set; } 
        public string? PurposeReason { get; set; } 
        public int? FlowHeaderId { get; set; }
        public string? Status { get; set; } 
        public int? CurrentStepId { get; set; }
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }
    }
}
