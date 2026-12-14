using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.Procurment
{
    public class PofilesDetailsDto
    {
        public int IntId { get; set; }

        public int? IntPoid { get; set; }

        public string? FileName { get; set; }

        public string? FilePath { get; set; }

        public int? CreateBy { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? CreateDate { get; set; }

        public DateTime? UpdateDate { get; set; }

        public bool? IsActive { get; set; }
    }
}
