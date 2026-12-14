namespace AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto
{
    public class tblGetArchiveBookFileDetaileDto
    {
        public string BookCode { get; set; } = null!;
        public string? BusinessUnitName { get; set; }
        public string? RnDsectionName { get; set; }
        public string? BookClassName { get; set; }
        public string? SubjectName { get; set; }
        public string? Edition { get; set; }
        public long TotalFile { get; set; }
        public DateTime LatestUpdateDate { get; set; }
    }
}
