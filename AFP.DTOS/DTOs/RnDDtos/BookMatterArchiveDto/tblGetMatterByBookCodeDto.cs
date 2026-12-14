namespace AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto
{
    public class tblGetMatterByBookCodeDto
    {
        public long MatterId { get; set; }
        public string UploadedFilePath { get; set; } = null!;
        public string OriginalFileName { get; set; } = null!;
        public DateTime FileStoreDate { get; set; }
    }
}
