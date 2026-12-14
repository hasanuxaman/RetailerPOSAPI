using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblUpdateWriterPaymentDto
    {

        public long PaymentRequestId { get; set; }
        public long WriterUserId { get; set; }
        public long? SubjectId { get; set; }
        public decimal? ProposedAmount { get; set; }
        public long? WriterBankAccountId { get; set; }
        public string? Comment { get; set; }
        public long UpdatedBy { get; set; }
    }
}
