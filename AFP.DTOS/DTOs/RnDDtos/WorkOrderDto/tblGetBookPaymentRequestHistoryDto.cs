namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetBookPaymentRequestHistoryDto
    {
        public long? PaymentRequestId { get; set; }
        public string? PaymentRequestNo { get; set; }
        public string? WriterEmployeeId { get; set; }
        public string? WriterName { get; set; }
        public string? SubjectName { get; set; }
        public decimal ProposedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public long FlowHeaderId { get; set; }
        public string PaymentStatus { get; set; } = null!;
    }
}
