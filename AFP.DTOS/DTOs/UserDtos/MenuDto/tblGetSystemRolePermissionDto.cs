namespace AFP.DTOS.DTOs.UserDtos.MenuDto
{
    public class tblGetSystemRolePermissionDto
    {
        public long SysRoleId {get;set;}
        public string SysRoleName { get;set; }=null!;
        public long UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string UserFullName { get; set; } = null!;
        public string? UserEmail { get; set; }
        public string? PhotoPath { get; set; }
        public string EmployeeId { get; set; } = null!;
        //public string? NatureOfEmploymentName { get; set; }
        //public string? UserPositionName { get; set; }
        public string? BusinessUnitName { get; set; }
        //public string? UserDivisionName { get; set; }
        //public string? UserRole { get; set; }
        //public string? Designation { get; set; }
        //public string? DepartmentName { get; set; }
        //public string? SectionName { get; set; }
        //public string? SubSectionName { get; set; }
        //public long? ReportingToId { get; set; }
        //public string? ReportingToName { get; set; }
        public bool? IsStatus { get; set; }
        //public List<string?>? UserTabGroup { get; set; }

    }
}
