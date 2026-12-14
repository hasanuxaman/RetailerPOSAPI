using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class StoreOrGodownDto
    {
        public int? StoreOrGodownId { get; set; }
        public string? StoreCode { get; set; }
        public string? StoreName { get; set; }
        public string? StoreAddress { get; set; }
        public int? BusinessUnit { get; set; }
        public string? StoreType { get; set; }
        public int? RequsitionTypeId { get; set; }
        public string? StoreArea { get; set; }
        public string? Description { get; set; }
        public decimal? CurrentStock { get; set; }
        public string? ProductCode { get; set; }
        //public DateTime? CreateDate { get; set; }
        //public int? CreateBy { get; set; }
        //public DateTime? UpdateDate { get; set; }
        public int? ProductId { get; set; }
        public int? UpdateBy { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
