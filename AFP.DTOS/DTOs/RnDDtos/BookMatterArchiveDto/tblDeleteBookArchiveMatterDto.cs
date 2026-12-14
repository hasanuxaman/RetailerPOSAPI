using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto
{
    public class tblDeleteBookArchiveMatterDto
    {
        [Required]
        public long MatterId { get; set; }
        [Required]
        public string BookCode { get; set; } = null!;
        [Required]
        public long UpdatedBy { get; set; }
    }
}
