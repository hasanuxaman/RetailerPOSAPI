using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class VendorUploadedFileModelDto
    {
        public int intFileId { get; set; }
        public string? strVendorCode { get; set; }
        public string? strFilePath { get; set; }
        public string? strFileName { get; set; }

        public int CreateBy { get; set; }
        public int UpdateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsActive { get; set; }
    }
}
