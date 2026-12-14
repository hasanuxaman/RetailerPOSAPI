using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.RnDDtos.BookApprovalDto;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IStoreOrGodownApprovalRepository
    {
        Task<MessageResponseModel> CreateStoreApprovalFlow(string flowCode, TblStoreOrGodown Info);

        Task<MessageResponseModel> ApprovalProcessStoreOrGodownInfo(tblApprovalProcessDto Info);

        Task<List<StoreGetUserFlowInstancesDto>> GetUserFlowStoreInfo(long userId);
        public Task<List<StoreGetUserFlowInstancesHistoryDto>> GetUserFlowStroeInfoHistory(long userId);

        public Task<List<tblApprovalLogDto>> GetFlowStoreInfoLog(long InstanceId);
        public Task<List<tblGetAllStoreStatusDto>> GetAllStoreStatus();
        //public Task<List<StoreGetUserFlowInstancesDto>> GetApprovedAllUnitStoreInfoAsync();
        //public Task<List<StoreGetUserFlowInstancesDto>> GetApprovedByUnitSyroeInfoAsync(int? businessUnitId = null);
    }
}
