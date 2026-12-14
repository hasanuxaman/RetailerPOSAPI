using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto
{
    public class tblCreateBookPastingOrderDto
    {
        public string BookCode { get; set; } = null!;
        public long BookSizeId { get; set; }
        public long BookSettingsId { get; set; }
        public decimal? PlanForma { get; set; }
        public decimal ReceivedForma { get; set; }
        [Required]
        public decimal? AcceptedForma { get; set; }
        public long? MachineInnerId { get; set; }
        public long MachineFormaId { get; set; }
        public long? MachinePostaniId { get; set; }
        public decimal NumTotalBookForma { get; set; }
        public long BookCoverId { get; set; }
        public long BookBindingTypeId { get; set; }
        public long? RunInfo { get; set; }
        public long? ZuriInfo { get; set; }
        public long PastingPartyId { get; set; }
        public decimal? PastingBillForma { get; set; }
        public decimal PastingBill { get; set; }
        public decimal? TotalPastingBill { get; set; }
        public long UpdatedBy { get; set; }
        public tblPageInfoDto PageInfo { get; set; }= null!;
        public tblInnerInfoDto InnerInfo { get; set; } = null!;
        public tblFormaInfoDto FormaInfo { get; set; } = null!;
        public tblPostaniInfoDto PostaniInfo { get; set; }= null!;
        public string? Comment { get; set; }
    }

    public class tblPageInfoDto
    {
        public decimal? PageInner1 { get; set; }
        public decimal? PageInner2 { get; set; }
        public decimal? PageSuggesttion { get; set; }
        public decimal? PageIndex { get; set; }
        public decimal  PageMainPart { get; set; }
        public decimal? PageLastPart { get; set; }
        public decimal? TotalPage { get; set; }
    }

    public class tblInnerInfoDto
    {
        public decimal? InnerBlackColor { get; set; }
        public decimal? InnerOneColor { get; set; }
        public decimal? InnerTwoColor { get; set; }
        public decimal? InnerThreeColor { get; set; }
        public decimal? InnerFourColor { get; set; }
        public decimal? InnerTotalColor { get; set; }
    }

    public class tblFormaInfoDto
    {
        public decimal? FormaBlackColor { get; set; }
        public decimal? FormaOneColor { get; set; }
        public decimal? FormaTwoColor { get; set; }
        public decimal? FormaThreeColor { get; set; }
        public decimal? FormaFourColor { get; set; }
        public decimal? FormaTotalColor { get; set; }
    }

    public class tblPostaniInfoDto
    {
        public decimal? PostaniBlackColor { get; set; }
        public decimal? PostaniOneColor { get; set; }
        public decimal? PostaniTwoColor { get; set; }
        public decimal? PostaniThreeColor { get; set; }
        public decimal? PostaniFourColor { get; set; }
        public decimal? PostaniTotalColor { get; set; }
    }
}
