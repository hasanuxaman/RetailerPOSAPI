namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblMenuListDto
    {
        public long Id { get; set; }
        public string? Module { get; set; }
        public string? Item { get; set; }
        public bool IsCreate { get; set; }
        public bool IsRead { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsStatus { get; set; }
        public bool IsGroupFrom { get; set; }
    }

    public class tblUserMenuListDto
    {
        public long Id { get; set; }
        public string? Module { get; set; }
        public string? Item { get; set; }
        public bool IsCreate { get; set; }
        public bool IsFromGroupCreate { get; set; }
        public bool IsRead { get; set; }
        public bool IsFromGroupRead { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsFromGroupUpdate { get; set; }
        public bool IsDelete { get; set; }
        public bool IsFromGroupDelete { get; set; }
        public bool IsStatus { get; set; }
    }

    public class tblTotalUserMenuListDto
    {
        public long Id { get; set; }
        public string? Module { get; set; }
        public string? Item { get; set; }
        public string? Url { get; set; }
        public string? Icon { get; set; }
        public long TotalUsers { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
