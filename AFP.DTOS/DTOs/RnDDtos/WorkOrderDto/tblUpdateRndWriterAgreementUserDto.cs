namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblUpdateRndWriterAgreementUserDto
    {
        public string AgreementId { get; set; } = null!;
        public List<long> Users { get; set; } = null!;
        public long UpdatedBy { get; set; }
    }
}
