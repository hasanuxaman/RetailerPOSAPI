namespace AFP.DTOS.DTOs.UserDtos.AuthDto
{
    public class tblPasswordResetDto
    {
        public long ResetUserId { get; set; }
        public long UpdatedBy { get; set; }
        public string? BaseUrl { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
