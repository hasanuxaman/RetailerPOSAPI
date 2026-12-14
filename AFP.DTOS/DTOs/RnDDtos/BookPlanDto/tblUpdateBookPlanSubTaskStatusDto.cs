namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblUpdateBookPlanSubTaskStatusDto
    {
        public long BookPlanRowSubTaskId { get; set; }
        public string? BookCode { get; set; }
        public string? ActionType { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsActive { get; set; }
        public string? PauseReason { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public long UpdatedBy { get; set; }
    }
}
