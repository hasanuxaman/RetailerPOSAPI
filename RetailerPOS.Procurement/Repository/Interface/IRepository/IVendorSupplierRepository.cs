using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IVendorSupplierRepository
    {


        Task<IEnumerable<VendorGetUserFlowInstancesDto>> GetAllAsync();
        Task<GUIDDtos> GetLastInsertedAsync();
        Task<bool> IsVendorCodeExistsAsync(string vendorCode);

        Task<VendorSupplierDto?> GetByIdAsync(string VendorCode);
        Task<VendorSupplierDto?> AddAsync(VendorSupplierDto vendorSupplier);
    
        Task<List<TblVendorSupplierFile>> AddRangePathContracAsync(string code,string uploadPath,VendorSupplierFileUploaderDto fileDto);
        Task<List<TblVendorSupplierFile>> AddRangePathTradeAsync(string code,string uploadPath,VendorSupplierFileUploaderDto fileDto);
        Task<IEnumerable<TblVendSupplItemGroup>> AddRangeAsync(IEnumerable<TblVendSupplItemGroup> entities);
        Task<IEnumerable<TblVendSuppProduct>> AddRangeAsync(IEnumerable<TblVendSuppProduct> entities);
        Task<IEnumerable<TblVendorSupItemMaster>> AddRangeAsync(IEnumerable<TblVendorSupItemMaster> entities);
        Task<IEnumerable<TblVendSupplItemCetagory>> AddRangeAsync(IEnumerable<TblVendSupplItemCetagory> entities);
        Task<bool> UpdateAsync(string vendorCode, VendorSupplierDto vendorSupplierDto);
        Task<bool> DeleteAsync(int id);
        Task<List<VendorUploadedFileModelDto>> GetUploadedFilesAsync(string VendorCode);

        Task<MessageResponseModel> GetFileDetailsByCodeAsync(string FilePath);
    }
}
