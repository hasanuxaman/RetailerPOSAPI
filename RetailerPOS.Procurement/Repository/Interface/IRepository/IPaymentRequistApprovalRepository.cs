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
    public interface IPaymentRequistApprovalRepository
    {
        Task<MessageResponseModel> CreatePaymentRequistApprovalFlow(string flowCode, TblBillPaymentRequest Info);

        Task<MessageResponseModel> ApprovalProcessPaymentRequistInfo(tblApprovalProcessDto Info);

        Task<List<PaymentRequistGetUserFlowInstancesDto>> GetUserFlowPaymentRequistInfo(long userId);
        public Task<List<PaymentRequistGetUserFlowInstancesHistoryDto>> GetUserFlowPaymentRequistInfoHistory(long userId);

        public Task<List<tblApprovalLogDto>> GetFlowPaymentRequistInfoLog(long InstanceId);
        public Task<List<tblGetAllPaymentRequistStatusDto>> GetAllPaymentRequistStatus();
        public Task<List<PaymentRequistGetUserFlowInstancesDto>> GetApprovedAllUnitPaymentRequistInfoAsync();
        public Task<List<PaymentRequistGetUserFlowInstancesDto>> GetApprovedByUnitPaymentRequistInfoAsync(int? businessUnitId = null);
    }
}
