using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto
{
    public class tblCreateWorkOrderBillDto
    {
        [Required]
        public string FlowCode { get; set; } = null!;
        [Required]
        public long WriterUserId { get; set; }
        public long? SubjectId { get; set; }
        public decimal? ProposedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public string? Comment { get; set; }
        public long UpdatedBy { get; set; }
    }
}
