namespace AFP.DTOS.DTOs.CommonDtos
{
    public class MessageHelperModel
    {
        //public Guid _Id { get; set; } = Guid.NewGuid();
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public dynamic ?data { get; set; }
    }
}
