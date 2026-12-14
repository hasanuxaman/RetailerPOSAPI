using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class tblGetAllRequsitionStatusDto
    {

        public long InstanceId { get; set; } 
        public int Product { get; set; }
        public string? BusinessUnit { get; set; } 
        public string? RequesitionTypeOrFor { get; set; } 
        public int ItemMaster { get; set; } 
        public int ItemGroup { get; set; } 
        public int ItemCategory { get; set; } 
        public decimal CurrentStock { get; set; } 
        public decimal RequesitionQnty { get; set; } 
        public DateTime ExpectedDeliveryDate { get; set; } 
        public string? StoreOrGodown { get; set; } 
        public string? DeliveryAt { get; set; } 
        public int UpdateBy { get; set; } 
        public bool IsNewProduct { get; set; } 
        public bool IsExist { get; set; } 
        public bool IsActive { get; set; } 
        public string RequisitionCode { get; set; } = string.Empty; 
        public string PurposeReason { get; set; } = string.Empty; 
        public string Status { get; set; } = string.Empty; 
        public bool? IsCs { get; set; } 
    }
}
