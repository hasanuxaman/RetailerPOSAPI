using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.Services;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class ComparativeStatementRepository : IComparativeStatementRepository
    {
        private readonly ALFGRPDB _context;
        private readonly IComparativeStatementApprovalRepository _comparativeStatementApprovalRepository;

        public ComparativeStatementRepository(ALFGRPDB context, IComparativeStatementApprovalRepository comparativeStatementApprovalRepository)
        {
            _context = context;
            _comparativeStatementApprovalRepository = comparativeStatementApprovalRepository;
        }

        public async Task<IEnumerable<ComparativeStatementDto>> GetAllAsync()
        {
            var entities = await _context.TblComparativeStatements.ToListAsync();

            var statementDtos = new List<ComparativeStatementDto>();

            foreach (var entity in entities)
            {
                var files = await _context.TblComparativeStatementFiles
                    .Where(file => file.IntComparativeStatementId == entity.IntCsid)
                    .Select(file => new ComparativeStatementFileDto
                    {
                        IntId = file.IntId,
                        IntComparativeStatementId = (int)file.IntComparativeStatementId,
                        FileName = file.FileName,
                      
                    }).ToListAsync();

                var dto = new ComparativeStatementDto
                {
                    CsId = entity.IntCsid,
                    VendorCode = entity.StrVendorCode,
                    BusinessType = (int)entity.IntBusinessType,
                    VendorName = entity.StrVendorName,
                    UnitRate = (decimal)entity.DecUnitRate,
                    TotalPrice = (decimal)entity.DecTotalPrice,
                    AdditionalCost = (decimal)entity.DecAdditionalCost,
                    Discount = (decimal)entity.DecDiscount,
                    PaymentMode = (int)entity.IntPaymentMode,
                    //CreateBy = entity.UpdatedBy,
                    UpdateBy = (int)entity.UpdateBy,
                    //CreateDate = DateTime.Now,
                    //UpdateDate = DateTime.Now,
                    IsActive = true,
                    Files = files
                };

                statementDtos.Add(dto);
            }

            return statementDtos;
        }

        public async Task<List<ComparativeStatementDto>> GetByCodeAsync(string CSCode)
        {
            // Fetch comparative statements matching the CSCode
            var entities = await _context.TblComparativeStatements
                .Where(cs => cs.Cscode == CSCode)
                .ToListAsync();

            if (entities == null || !entities.Any())
                return null;

            var selectedVendor = await _context.TblCsflowInstance
                .Where(cs => cs.StrCscode == CSCode).Select(s => s.VendorCode).FirstOrDefaultAsync();
                //.ToListAsync();


            var result = new List<ComparativeStatementDto>();

            //foreach(var Vendor in entities)
            //{
                
            //}

            foreach (var entity in entities)
            {
                // Fetch files related to the current comparative statement
                var files = await _context.TblComparativeStatementFiles
                    .Where(file => file.IntComparativeStatementId == entity.IntCsid)
                    .Select(file => new ComparativeStatementFileDto
                    {
                        IntId = file.IntId,
                        IntComparativeStatementId = (int)file.IntComparativeStatementId,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                    })
                    .ToListAsync();

                // Map entity to DTO
                var dto = new ComparativeStatementDto
                {
                    CsId = entity.IntCsid,
                    VendorCode = entity.StrVendorCode,
                    CsCode = entity.Cscode,
                    RFQCode = entity.Rfqcode,
                    BusinessType = (int)entity.IntBusinessType,
                    VendorName = entity.StrVendorName,
                    UnitRate = (decimal)entity.DecUnitRate,
                    TotalPrice = (decimal)entity.DecTotalPrice,
                    AdditionalCost = (decimal)entity.DecAdditionalCost,
                    Discount = (decimal)entity.DecDiscount,
                    PaymentMode = (int)entity.IntPaymentMode,
                    UpdateBy = (int)entity.UpdateBy,
                    Vat= (decimal)entity.DecVatPercent,
                    VatAmount = (decimal)entity.DecVatAmount,
                    Price = (decimal)entity.DecTotalPrice,
                    SelectedVendor= selectedVendor,
                    IsActive = true,
                    Files = files
                };

                result.Add(dto);
            }

            return result;
        }

        public async Task<List<ComparativeStatementDto>> UpdateComparativeStatementAsync(string CSCode, List<ComparativeStatementDto> updateDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Fetch comparative statements by CSCode
                var entities = await _context.TblComparativeStatements
                    .Where(cs => cs.Cscode == CSCode)
                    .ToListAsync();

                if (entities == null || !entities.Any())
                    return null; // No records found with the provided CSCode

                var updatedResult = new List<ComparativeStatementDto>();

                foreach (var entity in entities)
                {
                    // Find the corresponding updateDto for the current entity
                    var dto = updateDto.FirstOrDefault(u => u.CsId == entity.IntCsid);

                    if (dto == null) continue; // Skip if no matching DTO is found

                    // Handle nullable types with ?? operator
                    entity.StrVendorCode = dto.VendorCode ?? entity.StrVendorCode;
                    entity.StrVendorName = dto.VendorName ?? entity.StrVendorName;

                    // Handle fields with nullable decimal values
                    entity.DecUnitRate = dto.UnitRate;
                    entity.DecTotalPrice = dto.TotalPrice;
                    entity.DecAdditionalCost = dto.AdditionalCost;
                    entity.DecDiscount = dto.Discount;

                    // Handle nullable integer values
                    entity.IntPaymentMode = dto.PaymentMode;
                    entity.UpdateBy = dto.UpdateBy;

                    _context.TblComparativeStatements.Update(entity);

                    // Update files if provided
                    if (dto.Files != null && dto.Files.Any())
                    {
                        var existingFiles = await _context.TblComparativeStatementFiles
                            .Where(file => file.IntComparativeStatementId == entity.IntCsid)
                            .ToListAsync();

                        // Files to remove
                        var filesToRemove = existingFiles
                            .Where(file => !dto.Files.Any(f => f.FileName == file.FileName && f.FilePath == file.FilePath))
                            .ToList();
                        _context.TblComparativeStatementFiles.RemoveRange(filesToRemove);

                        // Files to add
                        var newFiles = dto.Files
                            .Where(f => !existingFiles.Any(file => file.FileName == f.FileName && file.FilePath == f.FilePath))
                            .Select(f => new TblComparativeStatementFiles
                            {
                                IntComparativeStatementId = entity.IntCsid,
                                FileName = f.FileName,
                                FilePath = f.FilePath,
                                UpdatedBy = dto.UpdateBy, // Use GetValueOrDefault for nullable fields
                                CreateDate = DateTime.Now,
                                UpdateDate = DateTime.Now,
                                IsActive = true
                            });
                        await _context.TblComparativeStatementFiles.AddRangeAsync(newFiles);
                    }

                    // Add the updated entity to the result
                    updatedResult.Add(new ComparativeStatementDto
                    {
                        CsId = entity.IntCsid,
                        VendorCode = entity.StrVendorCode,
                        CsCode = entity.Cscode,
                        RFQCode = entity.Rfqcode,
                        BusinessType = (int)entity.IntBusinessType,
                        VendorName = entity.StrVendorName,
                        UnitRate = (decimal)entity.DecUnitRate,
                        TotalPrice = (decimal)entity.DecTotalPrice,
                        AdditionalCost = (decimal)entity.DecAdditionalCost,
                        Discount = (decimal)entity.DecDiscount,
                        PaymentMode = (int)entity.IntPaymentMode,
                        UpdateBy = (int)entity.UpdateBy,
                        IsActive = true,
                        Files = dto.Files
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return updatedResult; // Return the updated records
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // You can log the exception here if needed
                throw; // Rethrow the exception for higher-level handling
            }
        }


        public async Task AddAsync(List<ComparativeStatementDto> statements)
        {
            if (statements == null || !statements.Any())
            {
                throw new ArgumentException("Comparative Statement list cannot be empty.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var firstStatement = statements.First();

                // Create Master Entity
                var masterEntity = new TblComparativeStatementsMasterInfo
                {
                    Cscode = firstStatement.CsCode,
                    PurchaseRequsitionId = firstStatement.CsRequsition,
                    PurchaseRequsitionCode = firstStatement.RequsitionCode,
                    Rfqid = firstStatement.RFQID,
                    Rfqcode = firstStatement.RFQCode,
                    CreateBy = firstStatement.UpdateBy,
                    UpdateBy = firstStatement.UpdateBy,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                    IsActive = true,
                };

                await _context.TblComparativeStatementsMasterInfo.AddAsync(masterEntity);
                await _context.SaveChangesAsync();

                // Update Requisition Approval
                var requisitionApproved = await _context.TblRequisitionApproved
                    .FirstOrDefaultAsync(r => r.IntRequisitionId == masterEntity.PurchaseRequsitionId);

                if (requisitionApproved != null)
                {
                    requisitionApproved.IsCscompleted = true;
                    _context.TblRequisitionApproved.Update(requisitionApproved);
                }

                // Create Comparative Statement Entities
                var entities = statements.Select(statement => new TblComparativeStatements
                {
                    Cscode = masterEntity.Cscode,
                    PurchaseRequsitionId = statement.CsRequsition,
                    PurchaseRequsitionCode = _context.TblRequisitionApproved
                        .Where(dep => dep.IntRequisitionId == statement.CsRequsition)
                        .Select(dep => dep.StrRequisitionCode)
                        .FirstOrDefault(),
                    Rfqid = statement.RFQID,
                    Rfqcode = statement.RFQCode,
                    StrVendorCode = statement.VendorCode,
                    StrVendorName = statement.VendorName,
                    IntBusinessType = statement.BusinessType,
                    DecUnitRate = statement.UnitRate,
                    DecTotalPrice = statement.TotalPrice,
                    DecAdditionalCost = statement.AdditionalCost,
                    DecDiscount = statement.Discount,
                    IntPaymentMode = statement.PaymentMode,
                    CreateBy = statement.UpdateBy,
                    UpdateBy = statement.UpdateBy,
                    CreateDate = DateTime.Now,
                    UpdateDate = DateTime.Now,
                    IsActive = statement.IsActive,
                    IntVatType = statement.VatType,
                    DecVatPercent = statement.Vat,
                    DecVatAmount = statement.VatAmount,
                }).ToList();

                await _context.TblComparativeStatements.AddRangeAsync(entities);
                await _context.SaveChangesAsync();

                // Insert Files if Exists
                var fileEntities = statements
                    .Where(s => s.Files != null && s.Files.Any())
                    .SelectMany(statement => statement.Files.Select(file => new TblComparativeStatementFiles
                    {
                        IntComparativeStatementId = entities.FirstOrDefault(e => e.Cscode == statement.CsCode)?.IntCsid ?? 0,
                        FileName = file.FileName,
                        FilePath = file.FilePath,
                        CreateBy = statement.UpdateBy,
                        UpdatedBy = statement.UpdateBy,
                        CreateDate = DateTime.Now,
                        UpdateDate = DateTime.Now,
                        IsActive = true
                    }))
                    .ToList();

                if (fileEntities.Any())
                {
                    await _context.TblComparativeStatementFiles.AddRangeAsync(fileEntities);
                    await _context.SaveChangesAsync();
                }

                // Approval Flow Processing
                //var groupedStatements = statements.GroupBy(s => s.CsRequsitionForOrType);
                //foreach (var group in groupedStatements)
                //{
                    string approvalFlowCode = requisitionApproved.IntRequesitionTypeOrForId switch
                    {
                        1 => "F112",
                        2 => "F113",
                        3 => "F114",
                        _ => throw new InvalidOperationException("Invalid CsRequsitionForOrType.")
                    };

                    var firstEntity = entities.FirstOrDefault(e => e.Cscode == masterEntity.Cscode);
                    if (firstEntity != null)
                    {
                        await _comparativeStatementApprovalRepository.CreateCSApprovalFlow(approvalFlowCode, masterEntity);
                    }
                //}

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException($"Error during add operation: {ex.Message}");
            }
        }


        //public async Task AddAsync(List<ComparativeStatementDto> statements)
        //{
        //    try
        //    {
        //        var firstStatement = statements.FirstOrDefault(); 

        //        if (firstStatement == null)
        //        {
        //            throw new ArgumentException("Comparative Statement list cannot be empty.");
        //        }

        //        var masterEntity = new TblComparativeStatementsMasterInfo
        //        {


        //            Cscode = firstStatement.CsCode,
        //            PurchaseRequsitionId = firstStatement.CsRequsition,
        //            Rfqid = firstStatement.RFQID,
        //            Rfqcode = firstStatement.RFQCode,
        //            CreateBy = firstStatement.UpdateBy,
        //            UpdateBy = firstStatement.UpdateBy,
        //            CreateDate = DateTime.Now,
        //            UpdateDate = DateTime.Now,
        //            IsActive = firstStatement.IsActive,

        //        };

        //        await _context.TblComparativeStatementsMasterInfo.AddAsync(masterEntity);
        //        await _context.SaveChangesAsync();
        //        var requisitionApproved = await _context.TblRequisitionApproved
        //     .FirstOrDefaultAsync(r => r.IntRequisitionId == masterEntity.PurchaseRequsitionId);

        //        if (requisitionApproved != null)
        //        {
        //            requisitionApproved.IsCscompleted = true;
        //            _context.TblRequisitionApproved.Update(requisitionApproved);
        //        }


        //        var entities = new List<TblComparativeStatements>();
        //        foreach (var statement in statements)
        //        {
        //            var entity = new TblComparativeStatements
        //            {
        //                Cscode = masterEntity.Cscode,
        //                PurchaseRequsitionId = statement.CsRequsition,
        //                PurchaseRequsitionCode = await _context.TblRequisitionApproved
        //                .Where(dep => dep.IntRequisitionId == statement.CsRequsition)
        //                .Select(dep => dep.StrRequisitionCode)
        //                .FirstOrDefaultAsync(),
        //                Rfqid = statement.RFQID,
        //                Rfqcode= statement.RFQCode,
        //                StrVendorCode = statement.VendorCode,
        //                StrVendorName = statement.VendorName,
        //                IntBusinessType = statement.BusinessType,
        //                DecUnitRate = statement.UnitRate,
        //                DecTotalPrice = statement.TotalPrice,
        //                DecAdditionalCost = statement.AdditionalCost,
        //                DecDiscount = statement.Discount,
        //                IntPaymentMode = statement.PaymentMode,
        //                CreateBy = statement.UpdateBy,
        //                UpdateBy = statement.UpdateBy,
        //                CreateDate = DateTime.Now,
        //                UpdateDate = DateTime.Now,
        //                IsActive = statement.IsActive,
        //                IntVatType = statement.VatType,
        //                DecVatPercent = statement.Vat,
        //                DecVatAmount = statement.VatAmount,

        //            };

        //            entities.Add(entity);
        //        }


        //        await _context.TblComparativeStatements.AddRangeAsync(entities);
        //        await _context.SaveChangesAsync();



        //        foreach (var statement in statements)
        //        {
        //            if (statement.Files != null && statement.Files.Any())
        //            {
        //                var fileEntities = statement.Files.Select(file => new TblComparativeStatementFiles
        //                {
        //                    IntComparativeStatementId = entities.First(e => e.Cscode == statement.CsCode).IntCsid,
        //                    FileName = file.FileName,
        //                    FilePath=file.FilePath,
        //                    CreateBy = statement.UpdateBy,
        //                    UpdatedBy = statement.UpdateBy,
        //                    CreateDate = DateTime.Now,
        //                    UpdateDate = DateTime.Now,
        //                    IsActive = true
        //                }).ToList();

        //                await _context.TblComparativeStatementFiles.AddRangeAsync(fileEntities);
        //                await _context.SaveChangesAsync();
        //            }
        //        }


        //        foreach (var statement in statements)
        //        {
        //            switch (statement.CsRequsitionForOrType)
        //            {
        //                case 1:
        //                    await _comparativeStatementApprovalRepository.CreateCSApprovalFlow("F112", entities.First(e => e.Cscode == statement.CsCode));
        //                    break;
        //                case 2:
        //                    await _comparativeStatementApprovalRepository.CreateCSApprovalFlow("F113", entities.First(e => e.Cscode == statement.CsCode));
        //                    break;
        //                case 3:
        //                    await _comparativeStatementApprovalRepository.CreateCSApprovalFlow("F114", entities.First(e => e.Cscode == statement.CsCode));
        //                    break;
        //                default:
        //                    throw new InvalidOperationException("Invalid CsRequsitionForOrType.");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle exceptions accordingly
        //        throw new InvalidOperationException($"Error during add operation: {ex.Message}");
        //    }
        //}

        public async Task UpdateAsync(ComparativeStatementDto statement)
            {
                var entity = await _context.TblComparativeStatements.FindAsync(statement.CsId);

                if (entity == null) return;

                entity.StrVendorCode = statement.VendorCode;
                entity.IntBusinessType = statement.BusinessType;
                entity.StrVendorName = statement.VendorName;
                entity.DecUnitRate = statement.UnitRate;
                entity.DecTotalPrice = statement.TotalPrice;
                entity.DecAdditionalCost = statement.AdditionalCost;
                entity.DecDiscount = statement.Discount;
                entity.IntPaymentMode = statement.PaymentMode;
                entity.UpdateBy = statement.UpdateBy;
                entity.UpdateDate = DateTime.Now;
                entity.IsActive = statement.IsActive;

                _context.TblComparativeStatements.Update(entity);
                await _context.SaveChangesAsync();


                if (statement.Files != null)
                {
                    foreach (var file in statement.Files)
                    {
                        var fileEntity = new TblComparativeStatementFiles
                        {
                            IntComparativeStatementId = entity.IntCsid,
                            FileName = file.FileName,
                        
                            CreateBy = (int)statement.UpdateBy,
                            UpdatedBy = (int)statement.UpdateBy,
                            CreateDate = DateTime.Now,
                            UpdateDate = DateTime.Now,
                            IsActive = true
                        };
                        await _context.TblComparativeStatementFiles.AddAsync(fileEntity);
                    }
                    await _context.SaveChangesAsync();
                }
            }

        public async Task DeleteAsync(int id)
            {
                var entity = await _context.TblComparativeStatements.FindAsync(id);
                if (entity == null) return;


                var files = _context.TblComparativeStatementFiles.Where(f => f.IntComparativeStatementId == id);
                _context.TblComparativeStatementFiles.RemoveRange(files);

                _context.TblComparativeStatements.Remove(entity);
                await _context.SaveChangesAsync();
            }

        public async Task<ComparativeStatementDto> GetCSByIdAsync(int CSId)
            {
            var cs = await _context.Set<TblComparativeStatementsApproved>()
                .Where(c => c.IntCsid == CSId)
                .FirstOrDefaultAsync();

            if (cs == null) return null;

                var businessUnitAndType = await _context.TblRequisitionApproved
                    .Where(r => r.IntRequisitionId == cs.PurchaseRequsitionId)
                    .Select(r => new
                    {
                        BunitName = r.IntBusinessUnitId,
                        ReqType = r.IntRequesitionTypeOrForId
                    })
                    .FirstOrDefaultAsync();

                var businessUnitName = businessUnitAndType != null
                    ? await _context.TblBusinessUnit
                        .Where(b => b.IntBusinessUnitId == businessUnitAndType.BunitName)
                        .Select(b => b.StrCompanyName)
                        .FirstOrDefaultAsync()
                    : null;

                var departmentName = businessUnitAndType != null
                    ? await _context.TblProcurementType
                        .Where(d => d.ProcurementTypeId == businessUnitAndType.ReqType)
                        .Select(d => d.ProcurementTypeName)
                        .FirstOrDefaultAsync()
                    : null;

                return new ComparativeStatementDto
                {
                    CsId = cs.IntCsid,
                    CsCode = cs.Cscode,
                    //VendorCode = cs.StrVendorCode,
                    //CsRequsition = (int)cs.PurchaseRequsitionId,
                    //BusinessUnitName = businessUnitName,
                    //DepartmentName = departmentName,
                    //CsRequsitionForOrType = cs.IntBusinessType,
                    //BusinessType = (int)cs.IntBusinessType,
                    //VendorName = cs.StrVendorName,
                    //UnitRate = (decimal)cs.DecUnitRate,
                    //TotalPrice = (decimal)cs.DecTotalPrice,
                    //AdditionalCost = (decimal)cs.DecAdditionalCost,
                    //Discount = (decimal)cs.DecDiscount,
                    //PaymentMode = (int)cs.IntPaymentMode,
                    //UpdateBy = (int)cs.UpdateBy,
                    IsActive = (bool)cs.IsActive
                };
            }

        //public async Task<ComparativeStatementDto> GetCSByIdAsync(int CSId)
        //{
        //    var cs = await _context.Set<TblComparativeStatementsApproved>()
        //        .Where(c => c.IntCsid == CSId)
        //        .FirstOrDefaultAsync();

        //    if (cs == null) return null;

        //    var businessUnitAndType = await _context.TblRequisitionApproved
        //        .Where(r => r.IntRequisitionId == cs.PurchaseRequsitionId)
        //        .Select(r => new
        //        {
        //            BunitName = r.IntBusinessUnitId,
        //            ReqType = r.IntRequesitionTypeOrForId
        //        })
        //        .FirstOrDefaultAsync();

        //    var businessUnitName = businessUnitAndType != null
        //        ? await _context.TblBusinessUnit
        //            .Where(b => b.IntBusinessUnitId == businessUnitAndType.BunitName)
        //            .Select(b => b.StrCompanyName)
        //            .FirstOrDefaultAsync()
        //        : null;

        //    var departmentName = businessUnitAndType != null
        //        ? await _context.TblProcurementType
        //            .Where(d => d.ProcurementTypeId == businessUnitAndType.ReqType)
        //            .Select(d => d.ProcurementTypeName)
        //            .FirstOrDefaultAsync()
        //        : null;

        //    return new ComparativeStatementDto
        //    {
        //        CsId = cs.IntCsid,
        //        CsCode = cs.Cscode,
        //        //VendorCode = cs.StrVendorCode,
        //        //CsRequsition = (int)cs.PurchaseRequsitionId,
        //        //BusinessUnitName = businessUnitName,
        //        //DepartmentName = departmentName,
        //        //CsRequsitionForOrType = cs.IntBusinessType,
        //        //BusinessType = (int)cs.IntBusinessType,
        //        //VendorName = cs.StrVendorName,
        //        //UnitRate = (decimal)cs.DecUnitRate,
        //        //TotalPrice = (decimal)cs.DecTotalPrice,
        //        //AdditionalCost = (decimal)cs.DecAdditionalCost,
        //        //Discount = (decimal)cs.DecDiscount,
        //        //PaymentMode = (int)cs.IntPaymentMode,
        //        //UpdateBy = (int)cs.UpdateBy,
        //        IsActive = (bool)cs.IsActive
        //    };
        //}


        public Task AddAsync(ComparativeStatementDto statement)
        {
            throw new NotImplementedException();
        }
    }
}

