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
    public interface IProcurementBillGenerateApprovalRepository
    {

        Task<MessageResponseModel> CreateBillApprovalFlow(string flowCode, TblGoodsReciveNumber Info);

        Task<MessageResponseModel> ApprovalProcessBillInfo(tblApprovalProcessDto Info);

        Task<List<BillGetUserFlowInstancesDto>> GetUserFlowBillInfo(long userId);
        public Task<List<BillGetUserFlowInstancesHistoryDto>> GetUserFlowBillInfoHistory(long userId);

        public Task<List<tblApprovalLogDto>> GetFlowBillInfoLog(long InstanceId);
        public Task<List<tblGetAllBillStatusDto>> GetAllBillStatus();
        public Task<List<BillGetUserFlowInstancesDto>> GetApprovedAllUnitBillInfoAsync();
        public Task<List<BillGetUserFlowInstancesDto>> GetApprovedByUnitBillInfoAsync(int? businessUnitId = null);
    }
}
