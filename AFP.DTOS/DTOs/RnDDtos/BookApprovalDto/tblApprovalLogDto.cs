namespace AFP.DTOS.DTOs.RnDDtos.BookApprovalDto
{
    public class tblApprovalLogDto
    {
        public int Id { get; set; }
        public string? ReviewedBy { get; set; }
        public DateTime ReviewedDate { get; set; }
        public string? ProcessingTime { get; set; }
        public string? CurrentStatus { get; set; }
        public string? NextStatus { get; set; }
        public string? Remarks { get; set; }
    }
}
