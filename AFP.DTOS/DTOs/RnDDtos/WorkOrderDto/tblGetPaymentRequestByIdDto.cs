namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetPaymentRequestByIdDto
    {
        public long PaymentRequestId { get; set; }
        public string? PaymentRequestNo { get; set; }
        public long WriterUserId { get; set; }
        public string? WriterName { get; set; }
        public long SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public decimal ProposedAmount { get; set; }
        public long? BankId { get; set; }
        public long? WriterBankAccountId { get; set; }
        public string? WriterBankAccountNo { get; set; }
        public string? Comment { get; set; }
    }
}
