namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblGetUsersWithPermissionByNavigationItemDto
    {
        public long Id { get; set; }
        public string UserName { get; set; } = null!;
        public string UserFullName { get; set; } = null!;
        public string? UserEmail { get; set; }
        public string? PhotoPath { get; set; }
        public string EmployeeId { get; set; } = null!;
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
}
