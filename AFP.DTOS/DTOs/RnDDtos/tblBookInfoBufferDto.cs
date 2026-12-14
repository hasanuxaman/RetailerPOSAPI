namespace AFP.DTOS.DTOs.RnDDtos
{
    public class tblBookInfoBufferDto
    {
        public long? BookId { get; set; }
        public string BookNameEnglish { get; set; } = null!;
        public string? BookNameBangla { get; set; }
        public string BookCode { get; set; } = null!;
        public string? MainBookCode { get; set; }
        public string? OldBookCode { get; set; }
        public long BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public long BookOptionId { get; set; }
        public long BookModeId { get; set; }
        public long? RndsectionId { get; set; }
        public string? RndsectionName { get; set; }
        public long? ProjectSeriesId { get; set; }
        public long? SubProjectId { get; set; }
        public long BookCategoryId { get; set; }
        public string? BookCategoryName { get; set; }
        public long? BookClassId { get; set; }
        public string? BookClassName { get; set; }
        public long BookTypeId { get; set; }
        public string? BookTypeName { get; set; }
        public long? BookGroupId { get; set; }
        public long PrintColorId { get; set; }
        public long? EditionVersion { get; set; }
        public long? EditionYearId { get; set; }
        public string? Edition { get; set; }
        public long? ExamYearId { get; set; }
        public long? SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public long? PaperId { get; set; }
        public string? PaperCode { get; set; }
        public long? VolumeId { get; set; }
        public string? VolumeCode { get; set; }
        public long? PartId { get; set; }
        public string? PartCode { get; set; }
        public long BookSourceId { get; set; }
        public long BonusCategoryId { get; set; }
        public long? PublisherId { get; set; }
        public long? CountryId { get; set; }
        public long UpdatedBy { get; set; }
    }
}
