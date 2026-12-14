using AFP.DTOS.DTOs.DTOs.RnDDtos.PastingOrderDto;

namespace AFP.DTOS.DTOs.Costing
{
    public class tblGetCostingFirstPhaseDto
    {
        public string BookCode { get; set; } = null!;
        public tblInnerInfoDto InnerInfo { get; set; } = null!;
        public tblFormaInfoDto FormaInfo { get; set; } = null!;
        public tblPostaniInfoDto PostaniInfo { get; set; } = null!;
    }
}
