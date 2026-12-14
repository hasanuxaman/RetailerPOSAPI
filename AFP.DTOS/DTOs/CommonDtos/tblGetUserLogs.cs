namespace AFP.DTOS.DTOs.CommonDtos
{
    public class tblGetUserLogs
    {
        public long LogId { get; set; }

        //public long? UserId { get; set; }

        public string? Message { get; set; }

        //public string? JsonPayload { get; set; }

        public string? ActionType { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
