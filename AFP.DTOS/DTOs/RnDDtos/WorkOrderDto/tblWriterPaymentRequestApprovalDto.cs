namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblWriterPaymentRequestApprovalDto
    {
        public long Id { get; set; }
        public string action { get; set; }
        public decimal ApprovedAmount { get; set; }
        public long updatedBy { get; set; }
        public string? comments { get; set; }
    }
}
