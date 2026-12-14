using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblCreateWriterPaymentDto
    {

        [Required]
        public string FlowCode { get; set; } = null!;
        [Required]
        public long WriterUserId { get; set; }
        public long? SubjectId { get; set; }
        public decimal? ProposedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public long? WriterBankAccountId { get; set; }
        public string? Comment { get; set; }
        [Required]
        public long BusinessUnitId { get; set; }
        public long UpdatedBy { get; set; }
    }
}
