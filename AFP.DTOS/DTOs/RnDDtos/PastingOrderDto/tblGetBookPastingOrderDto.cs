using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;
using AFP.DTOS.DTOs.RnDDtos.PastingOrderDto;

namespace AFP.DTOS.DTOs.RnDDtos.PastingOrderDto
{
    public class tblGetBookPastingOrderDto
    {
        public long PastingOrderId { get; set; }        
        public string BookCode { get; set; } = null!;
        public string? BookNameEnglish { get; set; }
        public string? BookNameBangla { get; set; }
        public long BookSizeId { get; set; }
        public string? BookSizeDimensions { get; set; }
        public long BookSettingsId { get; set; }
        public string? BookSettingsName { get; set; }
        public decimal? PlanForma { get; set; }
        public decimal ReceivedForma { get; set; }
        public decimal? AcceptedForma { get; set; }
        public long? MachineInnerId { get; set; }
        public long MachineFormaId { get; set; }
        public long? MachinePostaniId { get; set; }
        public decimal NumTotalBookForma { get; set; }
        public long BookCoverId { get; set; }
        public string? BookCoverName { get; set; }
        public long BookBindingTypeId { get; set; }
        public string? BookBindingTypeName { get; set; }
        
        public long? RunInfo { get; set; }
        public long? ZuriInfo { get; set; }
        public long PastingPartyId { get; set; }
        public decimal? PastingBillForma { get; set; }
        public decimal PastingBill { get; set; }
        public decimal? TotalPastingBill { get; set; }
        public long UpdatedBy { get; set; }
        public tblPageInfoDto PageInfo { get; set; } = null!;
        public tblInnerInfoDto InnerInfo { get; set; } = null!;
        public tblFormaInfoDto FormaInfo { get; set; } = null!;
        public tblPostaniInfoDto PostaniInfo { get; set; } = null!;
    }
}
