namespace AFP.DTOS.DTOs.NotificationDtos
{
    public class NotificationDto
    {
        public long NotificationId { get; set; }

        public string Message { get; set; } = null!;

        public long? SentToUserId { get; set; }

        public long? SentToGroupId { get; set; }

        public bool IsRead { get; set; }

        public DateTime? SentAt { get; set; }

        public DateTime? ReadAt { get; set; }

        public long UpdatedBy { get; set; }

        public long? CreatedBy { get; set; }

        public DateTime UpdatedDate { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool? IsActive { get; set; }
        public string? SenderPhotoPath { get; set; }
    }
    
}
