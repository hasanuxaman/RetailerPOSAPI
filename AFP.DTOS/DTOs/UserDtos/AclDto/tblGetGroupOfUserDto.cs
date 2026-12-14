using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.AclDto
{
    public class tblAllGroupOfUserDto
    {
        public long GroupId { get; set; }
        public string? GroupName { get; set; }
        public string? GroupDescription { get; set; }
       
        [RegularExpression(@"^G\d{3}$", ErrorMessage = "Group Code must start with 'G' followed by 3 digits")]
        public string? GroupCode { get; set; }
        public string? GroupType { get; set; }
        public long MemberCount { get; set; }
        public long UpdatedBy { get; set; }
        public tblGroupOfUsersDto? GroupLeader { get; set; }
        public List<tblGroupOfUsersDto>? Users { get; set; }
    }
    public class tblGroupOfUsersDto
    {
        public long GroupRowId { get; set; }
        public long Id { get; set; }
        public string? Name { get; set; }
        public bool? IsGroupLeader { get; set; }

    }

}
