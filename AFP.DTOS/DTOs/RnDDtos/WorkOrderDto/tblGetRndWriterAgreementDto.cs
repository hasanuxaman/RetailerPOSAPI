namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetRndWriterAgreementDto
    {
        public string AgreementId { get; set; } = null!;
        public DateTime AgreementDate { get; set; }
        public DateTime AgreementUpdateDate { get; set; }
        public List<tblAgreementUserDto>? UserId { get; set; }
        public List<tblGetAgreementDetailsRowDto> AgreementDetails { get; set; }= null!;
    }

    public class tblGetAgreementDetailsRowDto
    {
        public string? AgreementRuleId { get; set; }
        public long BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; } = null!;
        public long RndSectionId { get; set; }
        public string RndSectionName { get; set; } = null!;
        public tblBusnessUnitRndSection bookDetails { get; set; } = null!;
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal? Flexibility { get; set; }
    }

    public class tblAgreementUserDto
    {
        public long AgreementUserRowId { get; set; }
        public long UserId { get; set; }
        public string UserName { get; set; } = null!;
    }

    public class tblBusnessUnitRndSection
    {
        public string BookClass { get; set; } = null!;
        public string BookCategory { get; set; } = null!;
        public string BookType { get; set; } = null!;
        public string BookPlanSubTask { get; set; } = null!;
    }
}
