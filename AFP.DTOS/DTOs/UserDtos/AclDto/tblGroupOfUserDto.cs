namespace AFP.DTOS.DTOs.UserDtos.AclDto
{
    public class tblGroupOfUserDto
    {
        public long GroupId { get; set; }
        public string? GroupName { get; set; } = null!;
        public string? GroupDescription { get; set; }
        public string? GroupCode { get; set; }
        public string? GroupType { get; set; }
        public bool? IsStatus { get; set; }
        public long UpdatedBy { get; set; }
        public tblGroupOfUsersDto? GroupLeader { get; set; }
    }

}
