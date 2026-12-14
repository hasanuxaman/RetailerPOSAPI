namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblCreateNavigationDto
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public long ParentId { get; set; }
        public long UpdatedBy { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
