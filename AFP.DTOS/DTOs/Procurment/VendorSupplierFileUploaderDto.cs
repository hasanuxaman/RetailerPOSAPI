using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class VendorSupplierFileUploaderDto
    {

        public List<IFormFile>? UploadContractFile { get; set; } 

        public List<IFormFile>? UploadTradelicenceFile { get; set; }
        
        //public int BusinessUnit { get; set; } 
        public bool IsVendor { get; set; }
        //public string? UploadPath { get; set; }
        public string? Prefix { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? DepartmentName { get; set; }

    }
}
