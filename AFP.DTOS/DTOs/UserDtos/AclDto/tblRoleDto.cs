using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.AclDto
{
    public class tblRoleDto
    {
        public long RoleId { get; set; }
        [MaxLength(50)]
        public string? RoleName { get; set; }
        [MaxLength(255)]
        public string? RoleDescription { get; set; }
        public long UpdatedBy { get; set; }
    }

    public class tblGetRoleDto
    {
        public long RoleId { get; set; }
        public string? RoleName { get; set; }
        public string? RoleDescription { get; set; }
        public long MemberCount { get; set; }
        public List<tblRoleUserDto>? Users { get; set; }
    }
    public class tblRoleUserDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
    }
}
