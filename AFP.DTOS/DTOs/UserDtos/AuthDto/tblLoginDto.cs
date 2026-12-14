namespace AFP.DTOS.DTOs.UserDtos.AuthDto
{
    public class tblLoginDto
    {
        public string Token { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
