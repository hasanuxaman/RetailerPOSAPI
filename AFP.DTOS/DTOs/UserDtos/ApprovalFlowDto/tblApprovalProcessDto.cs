namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblApprovalProcessDto
    {
        public long Id { get; set; }
        public string? action { get; set; }
        public long updatedBy { get; set; }
        public string? comments { get; set; }
    }

    public class tblApprovalProcessPurchaseRequsitionDto
    {
        public long Id { get; set; }
        public string? action { get; set; }
        public long updatedBy { get; set; }
        public string? comments { get; set; }
        public bool? IsCS { get; set; }=false;
    }
    public class tblApprovalProcessCSDto
    {
        public long Id { get; set; }
        public string? action { get; set; }
        public long updatedBy { get; set; }
        public string? comments { get; set; }
        public bool? IsCS { get; set; } = false;
        public string? strVendorCode { get; set; }
        public string? strVendorName { get; set; }
        public bool? strVendorRecomanded { get; set; }
        public bool? IsFinalVendor { get; set; }
        
    }
}
