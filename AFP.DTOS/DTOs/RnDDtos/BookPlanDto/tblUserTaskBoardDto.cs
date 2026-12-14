namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblUserTaskBoardDto
    {
        public List<tblUserTask>? BookTaskDueToday { get; set; }
        public List<tblUserTask>? BookTaskDueThisWeek { get; set; }
        public List<tblUserTask>? BookTaskDueThisMonth { get; set; }
        public List<tblUserTask>? BookTaskDone { get; set; }
        public List<tblUserTask>? BookTaskPaused { get; set; }
    }
    public class tblUserTask
    {
        public long SL { get; set; }
        public long Id { get; set; }
        public string? TaskType { get; set; }
        public string? BookCode { get; set; }
        public string? BookName { get; set; }
        public long TaskId { get; set; }
        public string? TaskName { get; set; }
        public string? TaskStatus { get; set; }
        public long TaskAssignBy { get; set; }
        public string? AssignByUserName { get; set; }
        public DateTime TaskStartTime { get; set; }
        public DateTime TaskEndTime { get; set; }
        public string? CurrentStatus { get; set; }
        public decimal? AssignAmount { get; set; }
        public string? UnitName { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsInprogress { get; set; }
    }
}
