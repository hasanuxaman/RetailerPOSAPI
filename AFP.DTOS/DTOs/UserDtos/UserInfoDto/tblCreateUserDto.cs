using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.UserInfoDto
{
    public class tblCreateUserDto
    {
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(12, MinimumLength = 4, ErrorMessage = "Username must be between 4 and 12 characters.")]
        [RegularExpression(@"^\S{4,12}$", ErrorMessage = "Username must be between 4 and 12 characters without spaces.")]
        public string UserName { get; set; } = null!;

        public string UserFullName { get; set; } = null!;
        //[RegularExpression(@"^[\w\.-]+@alfatahbd\.com$", ErrorMessage = "Email must be a valid alfatahbd.com address.")]
        public string? UserEmail { get; set; }

        public string? PhotoPath { get; set; }

        [StringLength(8, MinimumLength = 6, ErrorMessage = "EmployeeId must be between 6 and 8 characters.")]
        public string EmployeeId { get; set; } = null!;

        [RegularExpression(@"^(017|015|019|016|013|014|018)\d{8}$", ErrorMessage = "Mobile number must need 11 digits long.")]
        public string UserMobileNo { get; set; } = null!;

        public long? NatureOfEmploymentId { get; set; }

        public long? UserPositionId { get; set; }

        public long BusinessUnitId { get; set; }

        public long? UserDivisionId { get; set; }

        [Required]
        public long? UserRoleId { get; set; }

        public long? DesignationId { get; set; }

        public long? DepartmentId { get; set; }

        public long? SectionId { get; set; }

        public long? SubSectionId { get; set; }

        public long? ReportingToId { get; set; }

        public string Gender { get; set; } = null!;

        public string? PresentAddress { get; set; }

        public DateTime? Dob { get; set; }

        public DateTime? DateOfJoining { get; set; }

        public bool? IsStatus { get; set; }

        public long? UpdatedBy { get; set; }

        public long? CreatedBy { get; set; }
        public string? BaseUrl { get; set; }
        public HashSet<long>? SystemRoleId { get; set; }
    }
}
