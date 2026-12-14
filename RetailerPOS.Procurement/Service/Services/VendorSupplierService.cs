using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.EntityFrameworkCore;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace AFP.Fusion.Procurment.Service.Service
{
    public class VendorSupplierService : IVendorSupplierService
    {
        private readonly IVendorSupplierRepository _repository;

        public VendorSupplierService(IVendorSupplierRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<VendorGetUserFlowInstancesDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<VendorSupplierDto?> GetByIdAsync(string VendorCode)
        {
            return await _repository.GetByIdAsync(VendorCode);
        }
    

        public async Task<VendorSupplierDto> AddAsync(VendorSupplierDto vendorSupplierDto)
        {
            
            
            return await _repository.AddAsync(vendorSupplierDto);

        }
        //public async Task<VendorSupplierDto> AddSuplierAsync(VendorSupplierDto vendorSupplierDto)
        //{


        //    return await _repository.AddSuplierAsync(vendorSupplierDto);

        //}




        public async Task<bool> UpdateAsync(string VendorCode, VendorSupplierDto vendorSupplierDto)
        {
            return await _repository.UpdateAsync(VendorCode, vendorSupplierDto);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public TblVendorSupplier MapToEntity(VendorSupplierDto dto)
        {
            return new TblVendorSupplier
            {
                //IntId = dto.Id,
                IsVendor = dto.IsVendor,
                IsSupplier = dto.IsSupplier,
                IntBusinessUnit = dto.BusinessUnit,
                StrBusinessName = dto.BusinessName,
                StrVendorCode = dto.VendorCode,
                IntBusinessType = dto.BusinessType,
                IntMarketPlace = dto.MarketPlace,
                StrAddress = dto.Address,
                StrPhoneNumber = dto.PhoneNumber,
                StrEmail = dto.Email,
                StrBankDetail = dto.BankDetail,
                StrTaxInfo = dto.TaxInfo,
                StrVatInfo = dto.VatInfo,
                StrServiceLength = dto.ServiceLength,
                StrContractOrAgreementNo = dto.ContractOrAgreementNo,
                StrTradeLicence = dto.TradeLicence,
                StrBusiOwnerName = dto.BusiOwnerName,
                StrBusiOwnerPhoneNumber = dto.BusiOwnerPhoneNumber,
                StrBusiOwnerEmail = dto.BusiOwnerEmail,
                IntProcurementFor = dto.ProcurementFor,
                
                CreateBy = dto.CreateBy,
                UpdateBy = dto.UpdateBy,
               
                IsActive = true
            };
        }
        public VendorSupplierDto MapToDto(TblVendorSupplier entity)
        {
            return new VendorSupplierDto
            {
                
                IsVendor = (bool)entity.IsVendor,
                IsSupplier = (bool)entity.IsSupplier,
                BusinessUnit = (int)entity.IntBusinessUnit,
                BusinessName = entity.StrBusinessName,
                VendorCode = entity.StrVendorCode,
                BusinessType = (int)entity.IntBusinessType,
                MarketPlace = (int)entity.IntMarketPlace,
                Address = entity.StrAddress,
                PhoneNumber = entity.StrPhoneNumber,
                Email = entity.StrEmail,
                BankDetail = entity.StrBankDetail ?? string.Empty,
                TaxInfo = entity.StrTaxInfo ?? string.Empty,
                VatInfo = entity.StrVatInfo ?? string.Empty,
                ServiceLength = entity.StrServiceLength ?? string.Empty,
                ContractOrAgreementNo = entity.StrContractOrAgreementNo ?? string.Empty,
                TradeLicence = entity.StrTradeLicence ?? string.Empty,
                BusiOwnerName = entity.StrBusiOwnerName ?? string.Empty,
                BusiOwnerPhoneNumber = entity.StrBusiOwnerPhoneNumber ?? string.Empty,
                BusiOwnerEmail = entity.StrBusiOwnerEmail ?? string.Empty,
                ProcurementFor = (int)entity.IntProcurementFor,
              
                CreateBy = (int)entity.CreateBy,
                UpdateBy = (int)entity.UpdateBy,
              
            };
        }



        public async Task<IEnumerable<TblVendSupplItemCetagoryDto>> AddRangeAsync(string VendorCode, IEnumerable<TblVendSupplItemCetagoryDto>? dtos)
        {
            // If dtos is null, initialize it as an empty collection
            dtos ??= Enumerable.Empty<TblVendSupplItemCetagoryDto>();

            // Map the input DTOs to entity models
            var entities = dtos
                .Where(dto => dto != null) // Skip null items (if any)
                .Select(dto => new TblVendSupplItemCetagory
                {
                    StrVendorSuplierCode = VendorCode,
                    IntItemCategoryId = dto?.Id, // Allow null
                    StrVendorItemCategoryName = dto?.Label ?? string.Empty, // Handle null gracefully
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                    IsActive = true
                })
                .ToList();

            // Check if entities list is empty; if so, return an empty list
            if (!entities.Any())
                return Enumerable.Empty<TblVendSupplItemCetagoryDto>();

            // Insert into the database
            var addedEntities = await _repository.AddRangeAsync(entities);

            // Map added entities back to DTOs
            return addedEntities.Select(entity => new TblVendSupplItemCetagoryDto
            {
                Id = entity.IntVendorItemCategoryId,
                Label = entity.StrVendorItemCategoryName
            });
        }
        public async Task<IEnumerable<TblVendorSupItemMasterDto>> AddRangeAsync(string VendorCode, IEnumerable<TblVendorSupItemMasterDto>? dtos)
        {
            // If dtos is null, initialize it as an empty collection
            dtos ??= Enumerable.Empty<TblVendorSupItemMasterDto>();

            // Map the input DTOs to entity models
            var entities = dtos.Select(dto => new TblVendorSupItemMaster
            {
                StrVendorSuplierCode = VendorCode,
                ItemMasterId = dto?.Id, // Allow null
                StrVendorItemMasterName = dto?.Label ?? string.Empty, // Handle null gracefully
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = true
            }).ToList();

            // Check if entities list is empty; if so, return an empty list
            if (!entities.Any())
                return Enumerable.Empty<TblVendorSupItemMasterDto>();

            // Insert into the database
            var addedEntities = await _repository.AddRangeAsync(entities);

            // Map added entities back to DTOs
            return addedEntities.Select(entity => new TblVendorSupItemMasterDto
            {
                Id = entity.IntVendorItemMasterId,
                Label = entity.StrVendorItemMasterName,
            });
        }

        public async Task<IEnumerable<TblVendSupplItemGroupDto>> AddRangeAsync(string VendorCode, IEnumerable<TblVendSupplItemGroupDto>? dtos)
        {
            // If dtos is null, initialize it as an empty collection
            dtos ??= Enumerable.Empty<TblVendSupplItemGroupDto>();

            // Map the input DTOs to entity models
            var entities = dtos.Select(dto => new TblVendSupplItemGroup
            {
                StrVendorSuplierCode = VendorCode,
                IntItemGroupId = dto.Id,
                StrVendorItemGroupName = dto.Label ?? string.Empty,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = true
            }).ToList();

            // Check if entities are empty; if so, return an empty list
            if (!entities.Any())
                return Enumerable.Empty<TblVendSupplItemGroupDto>();

            // Insert into the database
            var addedEntities = await _repository.AddRangeAsync(entities);

            // Map added entities back to DTOs
            return addedEntities.Select(entity => new TblVendSupplItemGroupDto
            {
                Id = entity.IntVendorItemGroupId,
                Label = entity.StrVendorItemGroupName
            });
        }


        public async Task<IEnumerable<TblVendSuppProductDto>> AddRangeAsync(string VendorCode, IEnumerable<TblVendSuppProductDto>? dtos)
        {
            // If dtos is null, initialize it as an empty collection
            dtos ??= Enumerable.Empty<TblVendSuppProductDto>();

            // Map the input DTOs to entity models (filtering out any null items)
            var entities = dtos
                .Where(dto => dto != null) // Skip null items
                .Select(dto => new TblVendSuppProduct
                {
                    StrVendorSuplierCode = VendorCode,
                    IntProductId = dto?.Id, // Allow null
                    StrVendorProductName = dto?.Label ?? string.Empty, // Handle null gracefully
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                    IsActive = true
                })
                .ToList();

            // Check if entities list is empty; if so, return an empty list
            if (!entities.Any())
                return Enumerable.Empty<TblVendSuppProductDto>();

            // Insert into the database
            var addedEntities = await _repository.AddRangeAsync(entities);

            // Map added entities back to DTOs
            return addedEntities.Select(entity => new TblVendSuppProductDto
            {
                Id = entity.IntVendorProductId,
                Label = entity.StrVendorProductName
            });
        }



        public async Task<GUIDDtos> GetLastInsertedAsync()
        {
            var entity = await _repository.GetLastInsertedAsync();
            if (entity == null) return null;

            return new GUIDDtos
            {
                Id = entity.Id,
                VendorCode = entity.VendorCode
               
            };
        }

        public async Task<bool> IsVendorCodeExistsAsync(string vendorCode)
        {
            return await _repository.IsVendorCodeExistsAsync(vendorCode);
        }

        public async Task<List<TblVendorSupplierFile>> AddRangePathContracAsync(string code,string uploadPath, VendorSupplierFileUploaderDto fileDto)
        {
            
            return await _repository.AddRangePathContracAsync(code, uploadPath, fileDto);
            
        }
        public async Task<List<TblVendorSupplierFile>> AddRangePathTradeAsync(string code, string uploadPath, VendorSupplierFileUploaderDto fileDto)
        {

            return await _repository.AddRangePathTradeAsync(code, uploadPath, fileDto);

        }

            public async Task<List<VendorUploadedFileModelDto>> GetUploadedFilesAsync(string VendorCode)
            {
            // Ensure that your DbContext is correctly injected into the service class
            return await _repository.GetUploadedFilesAsync(VendorCode);
        }

        public async Task<MessageResponseModel> GetFileDetailsByCodeAsync(string FilePath)
        {
          return  await _repository.GetFileDetailsByCodeAsync(FilePath);
        }

    }
}



