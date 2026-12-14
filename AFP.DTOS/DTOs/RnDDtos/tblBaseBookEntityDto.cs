using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos
{
    public class tblBaseBookEntityDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BusinessUnitId { get; set; }
        public string? BusinessUnitName { get; set; }
        public long? SectionId { get; set; }
        public string? SectionName { get; set; }
        public string? Code { get; set; }
        public long UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
