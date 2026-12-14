using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto
{
    public class tblGetWriterGeneratedBillFlowDto
    {
        public long BillGenerationFlowId { get; set; }
        public long WorkOrderSubTaskId { get; set; }
        public string WorkOrderNo { get; set; } = null!;
        public string WorkOrderSubTaskName { get; set; } = null!;
        public string BookCode { get; set; } = null!;
        public string BookNameEnglish { get; set; } = null!;
        public string? BookNameBangla { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string AssigneeUserName { get; set; } = null!;
        public DateTime WorkOrderStartTime { get; set; }
        public DateTime WorkOrderEndTime { get; set; }
        public long? BookPlanUnitId { get; set; }
        public string? BookPlanUnitName { get; set; }

        //public decimal BillableAmountMin { get; set; }
        //public decimal BillableAmountMax { get; set; }
        public string? Comment { get; set; }
        public decimal? AcceptedWork { get; set; }
        public decimal? BillAmountMax { get; set; }
        public decimal? BillAmountMin { get; set; }
        public decimal? AdvisedAmount { get; set; }        
        public long FlowHeaderId { get; set; }
        public long CurrentStepId { get; set; }
        public string Status { get; set; } = null!;
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
        public bool? IsUpdate { get; set; }
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }
        public bool? IsBillGenerate { get; set; }
        public bool? IsBillStart { get; set; }
    }
}
