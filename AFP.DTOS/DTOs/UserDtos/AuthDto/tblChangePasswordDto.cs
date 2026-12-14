namespace AFP.DTOS.DTOs.UserDtos.AuthDto
{
    public class tblChangePasswordDto
    {
        public long UserId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public long UpdatedBy { get; set; }
    }
}
