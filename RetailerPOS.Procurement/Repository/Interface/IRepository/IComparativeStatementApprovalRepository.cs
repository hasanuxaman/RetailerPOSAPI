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
    public interface IComparativeStatementApprovalRepository
    {
        Task<MessageResponseModel> CreateCSApprovalFlow(string flowCode, TblComparativeStatementsMasterInfo Info);

        Task<MessageResponseModel> ApprovalProcessCSInfo(tblApprovalProcessCSDto Info);

        Task<List<CSGetUserFlowInstancesDto>> GetUserFlowCSInfo(long userId);
        public Task<List<CSGetUserFlowInstancesHistoryDto>> GetUserFlowCSInfoHistory(long userId);

        public Task<List<tblApprovalLogDto>> GetFlowCSInfoLog(long InstanceId);
        public Task<List<tblGetAllCSStatusDto>> GetAllCSStatus();
        public Task<List<ApprovedCSGetUserFlowInstancesDto>> GetApprovedAllUnitCSInfoAsync(int? busiUnitId=null);
        //public Task<List<ApprovedCSGetUserFlowInstancesDto>> GetApprovedByUnitCSInfoAsync(int? businessUnitId = null);
    }
}
