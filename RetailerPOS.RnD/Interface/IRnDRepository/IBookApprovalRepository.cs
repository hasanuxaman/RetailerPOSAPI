using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IBookApprovalRepository
    {
        public Task<MessageResponseModel> CreateBookInfoApprovalFlow(string flowCode, TblBookInfoBuffer bookInfo);
        public Task<MessageResponseModel> ApprovalProcessBookInfo(tblApprovalProcessDto book);
        public Task<List<tblGetUserFlowInstancesDto>> GetUserFlowBookInfo(long userId, List<string> flowCode);
        public Task<List<tblGetUserFlowInstancesHistoryDto>> GetUserFlowBookInfoHistory(long userId, List<string>? flowCode);
        public Task<List<tblApprovalLogDto>> GetBookInfoLog(long bookInstanceId);
        public Task<List<tblGetAllBookStatusDto>> GetAllBookStatus();
    }
}
