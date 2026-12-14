using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class CSFileUploadDto
    {
        public string? Name { get; set; }
        public long LastModified { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public string? WebkitRelativePath { get; set; }
        public long Size { get; set; }
        public string? Type { get; set; }
    }
}
