using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AFP.DTOS.DTOs.RnDDtos.AdjustmentDto
{
    public class tblCreateAdjustmentDto
    {
        [Required]
        public string FlowCode { get; set; } = null!;
        [Required]
        public long AdjustmentId { get; set; }
        [Required]
        public string AdjustmentType { get; set; } = null!;
        public List<tblAdjustmentKeyValueDto>? AdjustmentTask { get; set; }
        public string? Comment { get; set; }
        public long UpdatedBy { get; set; }
    }

    public class tblAdjustmentKeyValueDto
    {
        public string? AdjustmentKey { get; set; }
        public string? AdjustmentValue { get; set; }
    }
}
