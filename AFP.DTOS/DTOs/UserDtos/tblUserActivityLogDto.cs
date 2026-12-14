namespace AFP.DTOS.DTOs.UserDtos
{
    public class tblUserActivityLogDto
    {
        public long IntUserActivityLogsId { get; set; }

        public string StrUserId { get; set; }

        public string? StrUserEmail { get; set; }

        public string? StrPath { get; set; }

        public string? StrMethod { get; set; }

        public string? StrRequestBody { get; set; }

        public string? StrResponseBody { get; set; }

        public long IntStatusCode { get; set; }

        public DateTime DteTimestamp { get; set; }

        public string? StrIpAddress { get; set; }
    }
}
