namespace AFP.DTOS.DTOs.UserDtos.AuthDto
{
    public class tblUserStatusUpdateDto
    {
        public long UserId { get; set; }
        public long UpdatedBy { get; set; }
        public bool? IsStatus { get; set; }
        public bool? IsActive { get; set; }
    }
}
