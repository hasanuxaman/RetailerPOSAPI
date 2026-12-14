
using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class VendorSupplierRepository : IVendorSupplierRepository
    {
        private readonly ILogger<VendorSupplierRepository> _logger;
        private readonly IConfiguration _configuration;
        private readonly ALFGRPDB _context;
        private readonly IVendorApprovallRepository _vendorApprovallRepository;

        public VendorSupplierRepository(ALFGRPDB context, IVendorApprovallRepository vendorApprovallRepository, ILogger<VendorSupplierRepository> logger, IConfiguration configuration)
        {
            _context = context;
            _vendorApprovallRepository = vendorApprovallRepository;
            _logger = logger;
            _configuration = configuration;

        }

       
        public async Task<VendorSupplierDto> AddAsync(VendorSupplierDto dto)
        {
            try
            {
                var entity = MapToEntity(dto);
                var Approvedentity = MapToApprovedEntity(dto);
                if (dto.IsVendor == true) 
                {
                    await _context.TblVendorSupplier.AddAsync(entity);
                    await _context.SaveChangesAsync();
                    await _vendorApprovallRepository.CreateVendorApprovalFlow("F106", entity);
                }
                else
                {
                    await _context.TblApprovedVendorSuppliers.AddAsync(Approvedentity);
                    await _context.SaveChangesAsync();
                }


                return MapToDto(entity);  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new ApplicationException("An error occurred while adding the vendor supplier.", ex);
            }
        }

        public async Task<List<VendorGetUserFlowInstancesDto>> GetUserFlowVendorInfoStoreProc(long userId, string? flowCode)
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = "GetUserFlowVendorInfo"; 
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                   
                    var userIdParameter = command.CreateParameter();
                    userIdParameter.ParameterName = "@UserId";
                    userIdParameter.Value = userId;
                    command.Parameters.Add(userIdParameter);

                    var flowCodeParameter = command.CreateParameter();
                    flowCodeParameter.ParameterName = "@FlowCode";
                    flowCodeParameter.Value = (object?)flowCode ?? DBNull.Value;
                    command.Parameters.Add(flowCodeParameter);

                    
                    if (connection.State != System.Data.ConnectionState.Open)
                    {
                        await connection.OpenAsync();
                    }

                   
                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        var result = new List<VendorGetUserFlowInstancesDto>();
                        while (await reader.ReadAsync())
                        {
                            var dto = new VendorGetUserFlowInstancesDto
                            {
                                InstanceId = (long)reader["InstanceId"],
                                FlowHeaderId = (long)reader["FlowHeaderId"],
                                VendorCode = reader["VendorCode"].ToString(),
                                BusinessName = reader["BusinessName"].ToString(),
                                BusinessUnit = reader["BusinessUnit"].ToString(),
                                BusinessType = reader["BusinessType"].ToString(),
                                Address = reader["Address"].ToString(),
                                ProcurementFor = reader["ProcurementFor"].ToString(),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                BankDetail = reader["BankDetail"].ToString(),
                                TaxInfo = reader["TaxInfo"].ToString(),
                                ContractOrAgreementNo = reader["ContractOrAgreementNo"].ToString(),
                                TradeLicence = reader["TradeLicence"].ToString(),
                                Status = reader["Status"].ToString(),
                                StatusLevel = (long)reader["StatusLevel"],
                                IsFinalLevel = (bool)reader["IsFinalLevel"],
                                IsApprove = (bool)reader["IsApprove"],
                                IsReject = (bool)reader["IsReject"],
                                IsCancel = (bool)reader["IsCancel"],

                            };
                            result.Add(dto);
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure: {ex.Message}", ex);
            }
        }


        public async Task<IEnumerable<VendorGetUserFlowInstancesDto>> GetAllAsync()
        {
            try
            {
                var connection = _context.Database.GetDbConnection();
                await using (connection)
                {
                    await using (var command = connection.CreateCommand())
                    {
                        
                        command.CommandText = "pro.GetAllVendorSuppliers";
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                       
                        if (connection.State != System.Data.ConnectionState.Open)
                        {
                            await connection.OpenAsync();
                        }

                        
                        await using (var reader = await command.ExecuteReaderAsync())
                        {
                            var result = new List<VendorGetUserFlowInstancesDto>();
                            while (await reader.ReadAsync())
                            {
                                var dto = new VendorGetUserFlowInstancesDto
                                {
                                    InstanceId = reader.GetInt64(reader.GetOrdinal("InstanceId")),
                                    FlowHeaderId = reader.GetInt64(reader.GetOrdinal("FlowHeaderId")),
                                    //VendorCode = reader["intId"]?.ToString(),
                                    VendorCode = reader["VendorCode"]?.ToString(),
                                    BusinessName = reader["BusinessName"]?.ToString(),
                                    BusinessUnit = reader["BusinessUnit"]?.ToString(),
                                    BusinessType = reader["BusinessType"]?.ToString(),
                                    Address = reader["Address"]?.ToString(),
                                    ProcurementFor = reader["ProcurementFor"]?.ToString(),
                                    PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                    BankDetail = reader["BankDetail"]?.ToString(),
                                    TaxInfo = reader["TaxInfo"]?.ToString(),
                                    ContractOrAgreementNo = reader["ContractOrAgreementNo"]?.ToString(),
                                    TradeLicence = reader["TradeLicence"]?.ToString(),
                                    Status = reader["Status"]?.ToString(),
                                    StatusLevel = reader.GetInt64(reader.GetOrdinal("StatusLevel")),
                                    IsFinalLevel = reader.GetBoolean(reader.GetOrdinal("IsFinalLevel")),
                                    IsApprove = reader.GetBoolean(reader.GetOrdinal("IsApprove")),
                                    IsReject = reader.GetBoolean(reader.GetOrdinal("IsReject")),
                                    IsCancel = reader.GetBoolean(reader.GetOrdinal("IsCancel"))
                                };
                                result.Add(dto);
                            }

                            return result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure: {ex.Message}", ex);
            }
        }



        public async Task<VendorSupplierDto?> GetByIdAsync(string VendorCode)
        {
            
            var vendorSupplier = await _context.TblVendorSupplier
                .FirstOrDefaultAsync(v => v.StrVendorCode == VendorCode);

           
            if (vendorSupplier == null)
                return null;

            
            var vendorSupItemMaster = await _context.TblVendorSupItemMaster
                .Where(x => x.StrVendorSuplierCode == vendorSupplier.StrVendorCode)
                .ToListAsync();
           
            var vendorSupplierDto = MapToDtoMasterDetails(vendorSupplier);

            
            vendorSupplierDto.ItemMaster = vendorSupItemMaster.Select(item => new TblVendorSupItemMasterDto
            {
                Id = item.IntVendorItemMasterId,
                Label=item.StrVendorItemMasterName
              
            }).ToList();


            
            var vendorSupItemGroup = await _context.TblVendSupplItemGroup
                .Where(x => x.StrVendorSuplierCode == vendorSupplier.StrVendorCode)
                .ToListAsync();


            

            vendorSupplierDto.Group = vendorSupItemGroup.Select(item => new TblVendSupplItemGroupDto
            {
                Id = item.IntVendorItemGroupId,
                Label = item.StrVendorItemGroupName

            }).ToList();

            var vendorSupItemCatagory = await _context.TblVendSupplItemCetagory
               .Where(x => x.StrVendorSuplierCode == vendorSupplier.StrVendorCode)
               .ToListAsync();


           


            vendorSupplierDto.Category = vendorSupItemCatagory.Select(itemCa => new TblVendSupplItemCetagoryDto
            {
                Id = itemCa.IntVendorItemCategoryId,
                Label = itemCa.StrVendorItemCategoryName

            }).ToList();

            var vendorSupItemProduct = await _context.TblVendSuppProduct
               .Where(x => x.StrVendorSuplierCode == vendorSupplier.StrVendorCode)
               .ToListAsync();


           


            vendorSupplierDto.Product = vendorSupItemProduct.Select(item => new TblVendSuppProductDto
            {
                Id = item.IntVendorProductId,
                Label = item.StrVendorProductName

            }).ToList();

               var vendorContactPerson = await _context.TblContactPerson
               .Where(x => x.StrVendorSupplierCode == vendorSupplier.StrVendorCode)
               .ToListAsync();


           

            vendorSupplierDto.ContactPersons = vendorContactPerson.Select(item => new ContactPersonDto
            {
                Id = item.IntContactPersonId,
                Name = item.StrName,
                PhoneNumber = item.StrPhoneNumber,  
                Designation=item.StrDesignation,
                Email=item.StrEmail,

            }).ToList();

            var vendorFile = await _context.TblVendorSupplierFile
           .Where(x => x.StrVendorCode == vendorSupplier.StrVendorCode)
           .ToListAsync();

            vendorSupplierDto.VendorFile = vendorFile.Select(item => new VendorSupplierFileDto
            {
                VendorSupplierCode =item.StrVendorCode,
                FileName = item.StrFileName,
                FilePath = item.StrFilePath
               
              

            }).ToList();



            return vendorSupplierDto;
        }


        public async Task<GUIDDtos?> GetLastInsertedAsync()
        {
            var lastRecord = await _context.TblVendorSupplier
                .OrderByDescending(v => v.IntId)
                .Select(v => new GUIDDtos
                {
                    Id = v.IntId,
                    VendorCode = v.StrVendorCode,
                    BusinessName = v.StrBusinessName
                })
                .FirstOrDefaultAsync();

           
            if (lastRecord != null)
            {
                lastRecord.Id = (lastRecord.Id ) == 0 ? 1 : lastRecord.Id;
            }

            return lastRecord;
        }

        public async Task<bool> UpdateAsync(string VenCode, VendorSupplierDto vendorSupplierDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                
                var entity = await _context.TblVendorSupplier.FirstOrDefaultAsync(v => v.StrVendorCode == VenCode);
                if (entity == null) return false;

                
                entity.IntBusinessUnit = vendorSupplierDto.BusinessUnit;
                entity.StrBusinessName = vendorSupplierDto.BusinessName;
                entity.IntBusinessType = vendorSupplierDto.BusinessType;
                entity.IntMarketPlace = vendorSupplierDto.MarketPlace;
                entity.StrAddress = vendorSupplierDto.Address;
                entity.StrPhoneNumber = vendorSupplierDto.PhoneNumber;
                entity.StrEmail = vendorSupplierDto.Email;
                entity.StrBankDetail = vendorSupplierDto.BankDetail;
                entity.StrTaxInfo = vendorSupplierDto.TaxInfo;
                entity.StrVatInfo = vendorSupplierDto.VatInfo;
                entity.StrServiceLength = vendorSupplierDto.ServiceLength;
                entity.StrContractOrAgreementNo = vendorSupplierDto.ContractOrAgreementNo;
                entity.StrTradeLicence = vendorSupplierDto.TradeLicence;
                entity.IntProcurementFor = vendorSupplierDto.ProcurementFor;
                entity.StrBusiOwnerName = vendorSupplierDto.BusiOwnerName;
                entity.StrBusiOwnerPhoneNumber = vendorSupplierDto.BusiOwnerPhoneNumber;
                entity.StrBusiOwnerEmail = vendorSupplierDto.BusiOwnerEmail;
                entity.UpdateBy = vendorSupplierDto.UpdateBy;

                _context.TblVendorSupplier.Update(entity);

                
                _context.TblVendorSupItemMaster.RemoveRange(
                    await _context.TblVendorSupItemMaster.Where(x => x.StrVendorSuplierCode == VenCode).ToListAsync());
                _context.TblVendSupplItemCetagory.RemoveRange(
                    await _context.TblVendSupplItemCetagory.Where(x => x.StrVendorSuplierCode == VenCode).ToListAsync());
                _context.TblVendSupplItemGroup.RemoveRange(
                    await _context.TblVendSupplItemGroup.Where(x => x.StrVendorSuplierCode == VenCode).ToListAsync());
                _context.TblVendSuppProduct.RemoveRange(
                    await _context.TblVendSuppProduct.Where(x => x.StrVendorSuplierCode == VenCode).ToListAsync());
                _context.TblContactPerson.RemoveRange(
                    await _context.TblContactPerson.Where(x => x.StrVendorSupplierCode == VenCode).ToListAsync());
                _context.TblVendorSupplierFile.RemoveRange(
                    await _context.TblVendorSupplierFile.Where(x => x.StrVendorCode == VenCode).ToListAsync());

               
                var newItemMasters = vendorSupplierDto.ItemMaster.Select(item => new TblVendorSupItemMaster
                {
                    ItemMasterId = item.Id,
                    StrVendorSuplierCode = VenCode,
                    StrVendorItemMasterName = item.Label
                });
                await _context.TblVendorSupItemMaster.AddRangeAsync(newItemMasters);

                var newCategories = vendorSupplierDto.Category.Select(item => new TblVendSupplItemCetagory
                {
                    IntItemCategoryId = item.Id,
                    StrVendorSuplierCode = VenCode,
                    StrVendorItemCategoryName = item.Label
                });
                await _context.TblVendSupplItemCetagory.AddRangeAsync(newCategories);

                var newGroups = vendorSupplierDto.Group.Select(item => new TblVendSupplItemGroup
                {
                    IntItemGroupId = item.Id,
                    StrVendorSuplierCode = VenCode,
                    StrVendorItemGroupName = item.Label
                });
                await _context.TblVendSupplItemGroup.AddRangeAsync(newGroups);

                var newProducts = vendorSupplierDto.Product.Select(item => new TblVendSuppProduct
                {
                    IntProductId = item.Id,
                    StrVendorSuplierCode = VenCode,
                    StrVendorProductName = item.Label
                });
                await _context.TblVendSuppProduct.AddRangeAsync(newProducts);

                var newContacts = vendorSupplierDto.ContactPersons.Select(contact => new TblContactPerson
                {
                    StrVendorSupplierCode = VenCode,
                    StrName = contact.Name,
                    StrPhoneNumber = contact.PhoneNumber,
                    StrEmail = contact.Email,
                    StrDesignation = contact.Designation
                });
                await _context.TblContactPerson.AddRangeAsync(newContacts);

               
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                
                await transaction.RollbackAsync();
                return false;
            }
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.TblVendorSupplier.FindAsync(id);
            if (entity == null) return false;

            _context.TblVendorSupplier.Remove(entity);
            await _context.SaveChangesAsync();

            return true; 
        }

      
        private TblVendorSupplier MapToEntity(VendorSupplierDto dto)
        {
            return new TblVendorSupplier
            {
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
                CreateBy = dto.UpdateBy,
                UpdateBy = dto.UpdateBy,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = true
            };
        }
        private TblApprovedVendorSuppliers MapToApprovedEntity(VendorSupplierDto dto)
        {
            return new TblApprovedVendorSuppliers
            {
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
                CreateBy = dto.UpdateBy,
                UpdateBy = dto.UpdateBy,
                CreateDate = DateTime.Now,
                UpdateDate = DateTime.Now,
                IsActive = true
            };
        }
        private VendorSupplierDto MapToDto(TblVendorSupplier entity)
        {
            return new VendorSupplierDto
            {
                //Id = entity.IntId,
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
                //CreateDate = entity.CreateDate,
                //UpdateDate = entity.UpdateDate
            };
        }



        public VendorSupplierDto MapToDtoMasterDetails(TblVendorSupplier entity)
        {
            return new VendorSupplierDto
            {
                //Id = entity.IntId,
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
                BankDetail = entity.StrBankDetail,
                TaxInfo = entity.StrTaxInfo,
                VatInfo = entity.StrVatInfo,
                ServiceLength = entity.StrServiceLength,
                ContractOrAgreementNo = entity.StrContractOrAgreementNo,
                TradeLicence = entity.StrTradeLicence,
                ProcurementFor = (int)entity.IntProcurementFor,
                BusiOwnerName = entity.StrBusiOwnerName,
                BusiOwnerPhoneNumber = entity.StrBusiOwnerPhoneNumber,
                BusiOwnerEmail = entity.StrBusiOwnerEmail,
                CreateBy = (int)entity.CreateBy,
                UpdateBy = (int)entity.UpdateBy,
                //CreateDate = entity.CreateDate,
                //UpdateDate = entity.UpdateDate,
             
                ItemMaster = new List<TblVendorSupItemMasterDto>(), 
                Group = new List<TblVendSupplItemGroupDto>(), 
                Category = new List<TblVendSupplItemCetagoryDto>(), 
                Product = new List<TblVendSuppProductDto>(), 
                ContactPersons = new List<ContactPersonDto>() 
            };
        }

        public async Task<IEnumerable<TblVendSupplItemGroup>> AddRangeAsync(IEnumerable<TblVendSupplItemGroup> entities)
{
    if (entities == null || !entities.Any())
        throw new ArgumentException("Entities collection cannot be null or empty.");

            await _context.Set<TblVendSupplItemGroup>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public async Task<IEnumerable<TblVendSuppProduct>> AddRangeAsync(IEnumerable<TblVendSuppProduct> entities)
        {
            if (entities == null || !entities.Any())
                throw new ArgumentException("Entities collection cannot be null or empty.");

            await _context.Set<TblVendSuppProduct>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public async Task<IEnumerable<TblVendorSupItemMaster>> AddRangeAsync(IEnumerable<TblVendorSupItemMaster> entities)
        {
            if (entities == null || !entities.Any())
                throw new ArgumentException("Entities collection cannot be null or empty.");

            await _context.Set<TblVendorSupItemMaster>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public async Task<IEnumerable<TblVendSupplItemCetagory>> AddRangeAsync(IEnumerable<TblVendSupplItemCetagory> entities)
        {
            if (entities == null || !entities.Any())
                throw new ArgumentException("Entities collection cannot be null or empty.");

    await _context.Set<TblVendSupplItemCetagory>().AddRangeAsync(entities);
    await _context.SaveChangesAsync();
    return entities;
}



                public async Task<bool> IsVendorCodeExistsAsync(string vendorCode)
                {
                    return await _context.TblVendorSupplier
                        .AnyAsync(v => v.StrVendorCode == vendorCode);
                }

        public async Task<List<TblVendorSupplierFile>> AddRangePathTradeAsync(
    string code,
    string uploadPath,
    VendorSupplierFileUploaderDto fileDto)
        {
            var fileRecords = new List<TblVendorSupplierFile>();

            try
            {
                
              

                
                if (fileDto.UploadTradelicenceFile != null)
                {
                    foreach (var file in fileDto.UploadTradelicenceFile)
                    {
                        fileRecords.Add(new TblVendorSupplierFile
                        {
                            StrFilePath = uploadPath,
                            StrFileName = file.FileName,
                            StrVendorCode = code,
                            CreateBy = 1,
                            UpdateBy = 1,
                            CreateDate = DateTime.Now,
                            UpdateDate = DateTime.Now,
                            IsActive = true
                        });
                    }
                }

                
                await _context.TblVendorSupplierFile.AddRangeAsync(fileRecords);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error in AddRangePathAsync: {ex.Message}");
               
                throw;
            }

            return fileRecords;
        }

        public async Task<List<TblVendorSupplierFile>> AddRangePathContracAsync(
    string code,
    string uploadPath,
    VendorSupplierFileUploaderDto fileDto)
        {
            var fileRecords = new List<TblVendorSupplierFile>();

            try
            {

                if (fileDto.UploadContractFile != null)
                {
                    foreach (var file in fileDto.UploadContractFile)
                    {
                        fileRecords.Add(new TblVendorSupplierFile
                        {
                            StrFilePath = uploadPath,
                            StrFileName = file.FileName,
                            StrVendorCode = code,
                            CreateBy = 1,
                            UpdateBy = 1,
                            CreateDate = DateTime.Now,
                            UpdateDate = DateTime.Now,
                            IsActive = true
                        });
                    }
                }



                await _context.TblVendorSupplierFile.AddRangeAsync(fileRecords);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error in AddRangePathAsync: {ex.Message}");

                throw;
            }

            return fileRecords;
        }

        public async Task<List<VendorUploadedFileModelDto>> GetUploadedFilesAsync(string VendorCode)
        {
            return await _context.TblVendorSupplierFile
         .Where(file => file.StrVendorCode== VendorCode) 
         .Select(file => new VendorUploadedFileModelDto
         {
             intFileId = file.IntFileId,
             strVendorCode = file.StrVendorCode,
             strFilePath = file.StrFilePath,
             strFileName = file.StrFileName,
             CreateBy = (int)file.UpdateBy,
             UpdateBy = (int)file.UpdateBy,
             CreateDate = DateTime.Now,
             UpdateDate = DateTime.Now, 
             IsActive = (bool)file.IsActive
         })
         .ToListAsync();
        }

        


        public async Task<MessageResponseModel> GetFileDetailsByCodeAsync(string filePath)
        {
            MessageResponseModel mes = new MessageResponseModel();

            
            if (string.IsNullOrWhiteSpace(filePath))
            {
                mes.message = "File path is required.";
                mes.success = false;
                mes.statuscode = 400;
                return mes;
            }

            try
            {
                string ftpServer = _configuration["FtpSettings:Server"];
                int ftpPort = int.Parse(_configuration["FtpSettings:Port"]);

                string fullFtpUrl = $"ftp://{ftpServer}:{ftpPort}{filePath}";

                _logger.LogInformation($"Attempting to download file from FTP server: {fullFtpUrl}");

                
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFtpUrl);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new NetworkCredential("anonymous", "anonymous@example.com");
                request.UsePassive = true;
                request.Timeout = 30000;
                request.ReadWriteTimeout = 60000;

                
                using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
                using (Stream responseStream = response.GetResponseStream())
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                       
                        await responseStream.CopyToAsync(memoryStream);

                       
                        byte[] fileBytes = memoryStream.ToArray();
                        string fileName = Path.GetFileName(filePath);

                       
                        mes.success = true;
                        mes.statuscode = 200;
                        mes.message = $"File {fileName} downloaded successfully.";
                        mes.data = new
                        {
                            FileName = fileName,
                            FileContent = fileBytes
                        };

                        return mes;
                    }
                }
            }
            catch (WebException webEx)
            {
                _logger.LogError($"WebException: {webEx.Message}, Status: {webEx.Status}");
                if (webEx.Response != null)
                {
                    using (var reader = new StreamReader(webEx.Response.GetResponseStream()))
                    {
                        string responseText = await reader.ReadToEndAsync();
                        _logger.LogError($"FTP server response: {responseText}");
                    }
                }

                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"FTP error: {webEx.Message}";
                return mes;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in FileDownloader: {ex}");
                mes.statuscode = 500;
                mes.success = false;
                mes.message = $"Internal server error: {ex.Message}";
                return mes;
            }
        }

    }

}
