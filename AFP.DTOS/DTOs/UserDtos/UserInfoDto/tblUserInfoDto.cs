
namespace AFP.DTOS.DTOs.UserDtos.UserInfoDto
{
    public class tblUserInfoDto
    {
        public long UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string UserFullName { get; set; } = null!;
        public string? UserEmail { get; set; }
        public string? PhotoPath { get; set; }
        public string EmployeeId { get; set; } = null!;
        public string UserMobileNo { get; set; } = null!;
        public long? NatureOfEmploymentId { get; set; }
        public string? NatureOfEmploymentName { get; set; }
        public long? UserPositionId { get; set; }
        public string? UserPositionName { get; set; }
        public long BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public long? UserDivisionId { get; set; }
        public string? UserDivisionName { get; set; }
        public long? UserRoleId { get; set; }
        public string? UserRole { get; set; }
        public long? DesignationId { get; set; }
        public string? Designation { get; set; }
        public long? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public long? SectionId { get; set; }
        public string? SectionName { get; set; }
        public long? SubSectionId { get; set; }
        public string? SubSectionName { get; set; }
        public long? ReportingToId { get; set; }
        public string? ReportingToName { get; set; }
        public string Gender { get; set; } = null!;
        public string? PresentAddress { get; set; }
        public DateTime? Dob { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public bool? IsStatus { get; set; }
        public long? UpdatedBy { get; set; }
        public List<string?>? UserTabGroup { get; set; }
        public HashSet<long>? SystemRoleId { get; set; }
        public List<string>? SystemRoleName { get; set; }
    }
}
