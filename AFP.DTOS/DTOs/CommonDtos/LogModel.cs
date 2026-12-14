using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.CommonDtos
{
    public class LogModel
    {
        public string? Message { get; set; }

        public string? JsonPayload { get; set; }

        public string? ActionType { get; set; }

        public long? UpdatedBy { get; set; }
    }
}
