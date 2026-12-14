using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.RnDDtos.AdjustmentDto
{
    public class tblAdjustmentApprovalProcessDto
    {
        public long Id { get; set; }
        public string action { get; set; } = null!;
        public string AdjustmentType { get; set; } = null!;
        public long updatedBy { get; set; }
        public string? comments { get; set; }
    }
}
