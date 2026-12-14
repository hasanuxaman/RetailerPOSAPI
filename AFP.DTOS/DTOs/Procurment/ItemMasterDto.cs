using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ItemMasterDto
    {
        public int Id { get; set; }               
        public int intReqositionFor { get; set; }
        public string? strItemMasterCode { get; set; }
        public string? strItemMasterName { get; set; }
        public string? strDescription { get; set; }
        public bool IsRFQ { get; set; }
        //public DateTime CreateDate { get; set; }
        //public string CreateBy { get; set; }
        //public DateTime UpdateDate { get; set; }
        public string? UpdateBy { get; set; }
        public bool IsActive { get; set; }
    }
}
