namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetPaymentRequestDto
    {
        public long? PaymentRequestId { get; set; }
        public string? PaymentRequestNo { get; set; }
        public long WriterUserId { get; set; }
        public string? WriterEmployeeId { get; set; }
        public string? WriterName { get; set; }
        public string? SubjectName { get; set; }
        public decimal ProposedAmount { get; set; }
        public tblWriterCurrentBalanceDto WriterCurrentBalance { get; set; }
        public decimal ApprovedAmount { get; set; }
        public long FlowHeaderId { get; set; }
        public long CurrentStepId { get; set; }
        public string PaymentStatus { get; set; } = null!;
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
        public bool? IsUpdate { get; set; }
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }

    }
}
