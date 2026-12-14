namespace AFP.DTOS.DTOs.CommonDtos
{
    public class MessageResponseModel
    {
        public bool success { get; set; }
        public string? message { get; set; }
        public long? statuscode { get; set; }
        public dynamic? data { get; set; }
    }
}
