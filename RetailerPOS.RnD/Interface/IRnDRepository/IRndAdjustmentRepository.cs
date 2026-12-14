
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.AdjustmentDto;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IRndAdjustmentRepository
    {
        Task<MessageResponseModel> CreateRndAdjustment(tblCreateAdjustmentDto adjustment);
        Task<MessageResponseModel> AdjustmentRequestApprovalProcess(tblAdjustmentApprovalProcessDto adjustmentProcess);
        Task<IEnumerable<dynamic>> GetRndAdjustmentRequest(long userId, long? businessUnitId, string? flowCode, string? adjustmentType);
        Task<List<tblApprovalLogDto>> GetAdjustmentLog(long adjustmentFlowId, string adjustmentType);

    }
}
