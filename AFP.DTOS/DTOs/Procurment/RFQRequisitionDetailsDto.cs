using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class RFQRequisitionDetailsDto
    {

        public int RequisitionId { get; set; }
        public string? RFQCode { get; set; }
        public int? ProcurerId {  get; set; }
        public string? Procurer {  get; set; }
        public List<VendorDto>? VendorDto {  get; set; }
      
        public int? ProductId { get; set; }
        public string? Product { get; set; }
        // public bool? IsCs { get; set; } = false;

        public int? BusinessUnitId { get; set; }
        public string? BusinessUnit { get; set; }

        public int? RequesitionTypeOrForId { get; set; }
        public string? RequesitionTypeOrFor { get; set; }

        public int? ItemMasterId { get; set; }
        public string? ItemMaster { get; set; }

        public int? ItemGroupId { get; set; }
        public string? ItemGroup { get; set; }

        public int? ItemCategoryId { get; set; }
        public string? ItemCategory { get; set; }

        public decimal? CurrentStock { get; set; }

        public decimal? RequesitionQnty { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public int? StoreOrGodown { get; set; }
        public string? StoreOrGodownName { get; set; }

        public string? DeliveryAt { get; set; }

        public int? UpdateBy { get; set; }

        //public bool? IsNewProduct { get; set; }

        //public bool? IsExist { get; set; }

        public bool? IsActive { get; set; }

        public string? RequisitionCode { get; set; }
        public string? PurposeReason { get; set; }
  
    }
    public class VendorDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

}
