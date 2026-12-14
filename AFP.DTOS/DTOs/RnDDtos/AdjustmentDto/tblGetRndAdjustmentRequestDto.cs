using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.DTOS.DTOs.RnDDtos.AdjustmentDto
{
    public class tblGetRndAdjustmentRequestDto
    {
        public long AdjustmentFlowId { get; set; }
        public long FlowHeaderId { get; set; }
        public long CurrentStepId { get; set; }
        public string AdjustmentStatus { get; set; }=null!;
        public long AdjustmentId { get; set; }
        public string AdjustmentType { get; set; } = null!;
        public dynamic AdjustmentData { get; set; } = null!;
        public bool IsComplete { get; set; }
        public string Comment { get; set; } = null!;
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
        public bool? IsUpdate { get; set; }
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }
    }

    public class tblGetAdjustmentTaskDto
    {
        public string BookCode { get; set; }= null!;
        public long BookPlanTaskId { get; set; }
        public string? BookPlanTaskName { get; set; }
        public long AssigneeUserId { get; set; }
        public string? AssigneeUserName { get; set; }
        public DateTime BookPlanStartTime { get; set; }
        public DateTime BookPlanEndTime { get; set; }
        public string AdjustnemtDateTime { get; set; }
    }


    public class tblGetAdjustmentSubTaskDto
    {
        public string BookCode { get; set; } = null!;
        public long BookPlanSubTaskId { get; set; }
        public string? BookPlanSubTaskName { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string? SubTaskAssigneeUserName { get; set; }
        public decimal? AssignAmount { get; set; }
        public DateTime SubTaskStartTime { get; set; }
        public DateTime SubTaskEndTime { get; set; }
        public string AdjustnemtDateTime { get; set; }
    }

}
