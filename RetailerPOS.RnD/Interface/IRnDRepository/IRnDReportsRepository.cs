namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IRnDReportsRepository
    {
        public Task<byte[]> GetRptBookWiseDetails(string bookCode, long businessUnitId, string reportFormat);
        public Task<byte[]> GetRptWorkBill(string writerBillGenerationNo, long businessUnitId, string? reportFormat);
        public Task<byte[]> GetRptWorkOrderDetails(string workOrderNo, long businessUnitId, string? reportFormat);
        public Task<byte[]> GetRptWriterWiseDetails(string writerUserId, long businessUnitId, long inHouse, string? reportFormat);
    }
}
