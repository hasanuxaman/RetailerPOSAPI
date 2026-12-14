namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblCreateNavigationModuleDto
    {
        public string Title { get; set; }
        public string Type { get; set; }
        public string? Icon { get; set; }
        public string BaseUrl { get; set; }
        public long UpdatedBy { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
