namespace AFP.DTOS.DTOs.RnDDtos
{
    public class tblGetAllBookInfoDto
    {
        public long BookId { get; set; }
        public string BookNameEnglish { get; set; } = null!;
        public string? BookNameBangla { get; set; }
        public string BookCode { get; set; } = null!;
        public long BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? BookModeName { get; set; }
        public string? ProjectSeriesName { get; set; }
        public string? BookClassName { get; set; }
        public string? BookCategoryName { get; set; }
        public string? BookTypeName { get; set; }
        public string? Edition { get; set; }
        public string? ExamYear { get; set; }
        public string? SubjectName { get; set; }
        public string? PaperName { get; set; }
        public string? VolumeName { get; set; }
        public string? BookGroupName { get; set; }
    }
}
