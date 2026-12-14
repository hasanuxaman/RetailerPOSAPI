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
    public interface IRequsitionApprovallRepository
    {
        Task<MessageResponseModel> CreateRequsitionApprovalFlow(string flowCode, TblRequisition Info);

        Task<MessageResponseModel> ApprovalProcessRequsiInfo(tblApprovalProcessPurchaseRequsitionDto Info);

        Task<List<RequsitionGetUserFlowInstancesDto>> GetUserFlowRequesitionInfo(long userId);
        public Task<List<RequsitionGetUserFlowInstancesHistoryDto>> GetUserFlowRequesitionInfoHistory(long userId);

        public Task<List<tblApprovalLogDto>> GetFlowRequesitionInfoLog(long InstanceId);
        public Task<List<tblGetAllRequsitionStatusDto>> GetAllRequsitionStatus();
        public Task<List<RequsitionGetUserFlowInstancesDto>> GetApprovedAllUnitRequsitionInfoAsync();
        public Task<List<RequsitionGetUserFlowInstancesDto>> GetApprovedByUnitRequsitionInfoAsync(int? businessUnitId = null);
    }
}
