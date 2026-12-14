using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblCreateRndWriterAgreementDto
    {
        public string? AgreementId { get; set; }
        public string? AgreementType { get; set; }
        public string? AgreementName { get; set; }
        public string? AgreementDescription { get; set; }
        public long? UpdatedBy { get; set; }
        public List<long>? UserId { get; set; }
        public List<tblCreateAgreementDetailsRowDto>? AgreementDetails { get; set; }
    }

    public class tblCreateAgreementDetailsRowDto
    {
        public long BusinessUnitId { get; set; }
        public long RndSectionId { get; set; }
        public List<long>? BookClassId { get; set; } = new List<long>();
        public List<long>? BookCategoryId { get; set; } = new List<long>();
        public List<long>? BookTypeId { get; set; } = new List<long>();
        public List<long>? BookPlanSubTaskId { get; set; } = new List<long>();
        [Required]
        [Range(0, 999999999.99, ErrorMessage = "MaxAmount must be between 0 and 999,999,999.99")]
        public decimal MinAmount { get; set; }
        [Required]
        [Range(0, 999999999.99, ErrorMessage = "MinAmount must be between 0 and 999,999,999.99")]
        public decimal MaxAmount { get; set; }
        public decimal? Flexibility { get; set; }
    }

}
