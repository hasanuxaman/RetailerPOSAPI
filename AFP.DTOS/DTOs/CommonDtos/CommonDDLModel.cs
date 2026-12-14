namespace AFP.DTOS.DTOs.CommonDtos
{
    public class CommonDDLModel
    {
        public long id { get; set; }
        public string? label { get; set; }
    }
    public class CommonDDLModelProcurmentType
    {
        public long id { get; set; }
        public string? label { get; set; }
        public int departmentId { get; set; }
    }

    public class CommonProcurmentDDLDto
    {
        public int VendorId { get; set; }
        public string? VendorCode { get; set; }
        public string? VendorName { get; set; }
        public int PRId { get; set; }
        public string? PRCode { get; set; }
        public int? PRTypeOrFor { get; set; }
        public string? PRTypeOrForName { get; set; }
        public int BusinessUnitId {  get; set; }
        public string? BusinessUnitName {  get; set; }
        public int RFQId { get; set; }
        public string? RFQCode { get; set; }
        public int CSId { get; set; }
        public string? CSCode { get; set; }
        public int POId { get; set; }
        public string? POCode { get; set; }
        public int GRNId { get; set; }
        public string? GRNCode { get; set; }
        public int StoreId { get; set; }
        public string? StoreCode { get; set; }
        public string? StroreName { get; set; }

    }
}
