namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblWriterCurrentBalanceDto
    {
        public long WriterUserId { get; set; }
        //public string WriterEmployeeId { get; set; } = null!;
        //public string WriterName { get; set; } = null!;
        public decimal WriterBalance { get; set; }
        public DateTime WriterLastPayDate { get; set; }
        public decimal WriterLastPayAmount { get; set; }
    }
}
