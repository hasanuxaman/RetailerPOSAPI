using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderBillDto;
using AFP.DTOS.DTOs.RnDDtos.WorkOrderDto;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IRndWriterBillRepository
    {
        public Task<MessageResponseModel> CreateWorkOrderBill(string flowCode, TblWorkOrderSubTask workOrderBill);
        public Task<MessageResponseModel> WriterBillApprovalProcess(tblGenerationWriterBillApprovalProcessDto writerPayment);
        public Task<List<tblGetWriterGeneratedBillFlowDto>> GetWriterBillGeneration(long userId, string flowCode);
        public Task<List<tblGetWriterGeneratedBillFlowDto>> GetWriterBillGenerationHistory(long userId, string flowCode);
        public Task<List<tblApprovalLogDto>> GetWriterBillApprovalLog(long billGenerationFlowId, string? workOrderNo);
    }
}
