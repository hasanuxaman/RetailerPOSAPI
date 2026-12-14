using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto
{
    public class tblBookMatterArchiveDto
    {
        [Required]
        public string BookCode { get; set; } = null!;
        public List<tblFileDetailsDto> FileDetails { get; set; } = new List<tblFileDetailsDto>();
        public long UpdatedBy { get; set; }
    }

    public class tblFileDetailsDto
    {
        public string UploadedFilePath { get; set; } = null!;
        public string OriginalFileName { get; set; } = null!;
    }
}
