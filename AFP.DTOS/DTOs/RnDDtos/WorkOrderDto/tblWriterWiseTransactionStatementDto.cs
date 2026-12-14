namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblWriterWiseTransactionStatementDto
    {
        public string WriterTransactionNo { get; set; }=null!;
        public DateTime TransactionDate { get; set; }
        public string? WriterBillNo { get; set; }
        public decimal BillAmount { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal BalanceAmount { get; set; }
        public string? RequestUserName { get; set; }
        public string? RequestBusinessUnitName { get; set; }
    }
}
