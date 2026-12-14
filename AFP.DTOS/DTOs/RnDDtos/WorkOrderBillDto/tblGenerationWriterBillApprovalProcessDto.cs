using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto
{
    public class tblGenerationWriterBillApprovalProcessDto
    {
        public long Id { get; set; }
        public string action { get; set; }= null!;
        public decimal? AcceptedWork { get; set; }
        public decimal? BillAmountMax { get; set; }
        public decimal? BillAmountMin { get; set; }
        public decimal? AdvisedAmount { get; set; }
        public long updatedBy { get; set; }
        public string? comment { get; set; }
    }
}
