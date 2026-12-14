using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IVendorSupplierService
    {

        Task<IEnumerable<VendorGetUserFlowInstancesDto>> GetAllAsync();

        Task<List<VendorUploadedFileModelDto>> GetUploadedFilesAsync(string VendorCode);

        Task<MessageResponseModel> GetFileDetailsByCodeAsync(string FilePath);

        Task<GUIDDtos> GetLastInsertedAsync();
        Task<bool> IsVendorCodeExistsAsync(string vendorCode);
        Task<VendorSupplierDto?> GetByIdAsync(string VendorCode);

        Task<bool> UpdateAsync(string vendorCode, VendorSupplierDto vendorSupplierDto);
        Task<VendorSupplierDto> AddAsync(VendorSupplierDto vendorSupplierDto); 
        //Task<VendorSupplierDto> AddSuplierAsync(VendorSupplierDto vendorSupplierDto); //AddSuplierAsync


        Task<List<TblVendorSupplierFile>> AddRangePathContracAsync(string code, string uploadPath, VendorSupplierFileUploaderDto fileDto);
        Task<List<TblVendorSupplierFile>> AddRangePathTradeAsync(string code, string uploadPath, VendorSupplierFileUploaderDto fileDto);
        Task<IEnumerable<TblVendSupplItemGroupDto>>? AddRangeAsync(string VendorCode, IEnumerable<TblVendSupplItemGroupDto> dtos);
        Task<IEnumerable<TblVendSupplItemCetagoryDto>>? AddRangeAsync(string VendorCode, IEnumerable<TblVendSupplItemCetagoryDto> dtos);
        Task<IEnumerable<TblVendorSupItemMasterDto>>? AddRangeAsync(string VendorCode, IEnumerable<TblVendorSupItemMasterDto> dtos);
        Task<IEnumerable<TblVendSuppProductDto>>? AddRangeAsync(string VendorCode, IEnumerable<TblVendSuppProductDto> dtos);

        Task<bool> DeleteAsync(int id);


    }
}
