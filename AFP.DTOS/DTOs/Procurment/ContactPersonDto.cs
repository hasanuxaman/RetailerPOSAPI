using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class ContactPersonDto
    {
        public int? Id { get; set; }
        public string? VendorSupplierCode { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Designation { get; set; }

        //public int? CreateBy { get; set; }

        public int? UpdateBy { get; set; }

        //public DateTime CreateDate { get; set; }

        //public DateTime UpdateDate { get; set; }

        public bool IsActive { get; set; }


    }
}
