using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblWriterBillGenerationDto
    {
        [Required(ErrorMessage = "Work Order Number is required.")]
        public string WorkOrderNo { get; set; } = null!;
        [Required(ErrorMessage = "Book Code is required.")]
        public string BookCode { get; set; } = null!;
        [Required(ErrorMessage = "Writer Id is required.")]
        public long WriterUserId { get; set; }
        public decimal? AcceptedWork { get; set; }
        public decimal? BillAmountMin { get; set; }
        public decimal? BillAmountMax { get; set; }
        public decimal AdvisedAmount { get; set; }
        public string? Comment { get; set; }
        public long UpdatedBy { get; set; }
    }
}