using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class RequisitionDto
    {


        public int RequisitionId { get; set; }

        public int? Product { get; set; }
      
        public bool? IsCs { get; set; } = false;

        public int? BusinessUnit { get; set; }

        public int? RequesitionTypeOrFor { get; set; }
        public string? RequesitionTypeOrForName { get; set; }

        public int? ItemMaster { get; set; }
        public string? ItemMasterName { get; set; }


        public int? ItemGroup { get; set; }
        public string? ItemGroupName { get; set; }

        public int? ItemCategory { get; set; }

        public decimal? CurrentStock { get; set; }

        public decimal? RequesitionQnty { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public int? StoreOrGodown { get; set; }

        public string? DeliveryAt { get; set; }

        public int? UpdateBy { get; set; }

        public bool? IsNewProduct { get; set; }

        public bool? IsExist { get; set; }

        public bool? IsActive { get; set; }

        public string? RequisitionCode { get; set; }
        public string? PurposeReason { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string? Prefix { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? DepartmentName { get; set; }

    }

    public class RequisitionDetailsDto
    {


        public int RequisitionId { get; set; }

        public int? Product { get; set; }
        public string? ProductName { get; set; }
        public bool? IsCs { get; set; } = false;

        public int? BusinessUnit { get; set; }

        public int? RequesitionTypeOrFor { get; set; }
        public string? RequesitionTypeOrForName { get; set; }

        public int? ItemMaster { get; set; }
        public string? ItemMasterName { get; set; }

        public int? ItemGroup { get; set; }
        public string? ItemGroupName { get; set; }

        public int? ItemCategory { get; set; }
        public string? ItemCategoryName { get; set; }

        public decimal? CurrentStock { get; set; }

        public decimal? RequesitionQnty { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        public int? StoreOrGodown { get; set; }

        public string? DeliveryAt { get; set; }

        public int? UpdateBy { get; set; }

        public bool? IsNewProduct { get; set; }

        public bool? IsExist { get; set; }

        public bool? IsActive { get; set; }

        public string? RequisitionCode { get; set; }
        public string? PurposeReason { get; set; }
        //public string? Prefix { get; set; }
        public string? BusinessUnitName { get; set; }
        //public string? DepartmentName { get; set; }

    }
}
