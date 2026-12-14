using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class CSGetUserFlowInstancesDto
    {
        public int InstanceId { get; set; }
        public int RequisitionId { get; set; }
        public int CSId { get; set; }

        public string? BusinessUnit { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
        public int? ProductId { get; set; }
        public string? ProductName { get; set; }

        public decimal? CurrentStock { get; set; }
        public decimal? RequesitionQnty { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? RequsitionDate { get; set; }
        public int? StoreOrGodown { get; set; }
        public string? StoreOrGodownName { get; set; }
        public string? DeliveryAt { get; set; }
        public int? UpdateBy { get; set; }
        
        
        public bool IsActive { get; set; }
        public string? CSCode { get; set; }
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
    public class ApprovedCSGetUserFlowInstancesDto
    {
        public int RequisitionId { get; set; }  // Change to long (Int64) if the DB column is BIGINT
        public long InstanceId { get; set; }     // Change to long (Int64) if the DB column is BIGINT
        public int CSId { get; set; }           // Change to long (Int64) if the DB column is BIGINT

        public string? CSCode { get; set; }
        public string? BusinessUnit { get; set; }
        public string? RequesitionTypeOrFor { get; set; }
        public int? StoreOrGodownId { get; set; }
        public decimal? CurrentStock { get; set; }
        public decimal? RequesitionQnty { get; set; }
        public DateTime? RequsitionDate { get; set; }
        public string? Product { get; set; }
         public string? StoreName { get; set; }

    }
}
