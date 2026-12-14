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
    public interface IVendorApprovallRepository
    {
       Task<MessageResponseModel> CreateVendorApprovalFlow(string flowCode, TblVendorSupplier Info);

        Task<MessageResponseModel> ApprovalProcessVendorInfo(tblApprovalProcessDto Info);
        Task<List<VendorGetUserFlowInstancesDto>> GetUserFlowVendorInfo(long userId, string? flowCode);
        Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllUnitVendorOrSupplierInfoAsync(bool isVendor, int? businessUnitId = null);
        Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllByUnitVendorOrSupplierInfoAsync(bool isVendor, int? businessUnitId = null);
        Task<List<VendorGetUserFlowInstancesDto>> GetApprovedAllVendorAndSupplierInfo(bool IsVendor);
        public Task<List<VendorGetUserFlowInstancesHistoryDto>> GetUserFlowVendorInfoHistory(long userId, string? flowCode);
        

        public Task<List<tblApprovalLogDto>> GetVendorInfoLog(long bookInstanceId);
        public Task<List<tblGetAllVendorStatusDto>> GetAllVendorStatus();
    }
}
