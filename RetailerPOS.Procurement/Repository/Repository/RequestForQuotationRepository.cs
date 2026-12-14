using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class RequestForQuotationRepository : IRequestForQuotationRepository
    {
        private readonly ALFGRPDB _context;

        public RequestForQuotationRepository(ALFGRPDB context)
        {
            _context = context;
        }
        public async Task<RequestForQutationDto> CreateAsync(RequestForQutationDto dto)
        {
            if (dto.Vendor == null || !dto.Vendor.Any())
                throw new ArgumentException("Vendor list cannot be null or empty.");

            var requestForQuotation = new TblRequestForQuotation
            {
                Rfqid = dto.RFQId ?? 0,
                StrRfqcode = dto.RFQCode ?? string.Empty,
                IntRequisitionId = dto.PurchaseRequisition ?? 0,
                IntProcurrerId = dto.Procurer ?? 0,
                IsActive = true,
                IntCreatedBy = dto.UpdateBy ?? 0,
                IntUpdatedBy = dto.UpdateBy ?? 0,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };

            
            var requisitionApproved = await _context.TblRequisitionApproved
                .FirstOrDefaultAsync(r => r.IntRequisitionId == dto.PurchaseRequisition);

            _context.TblRequestForQuotation.Add(requestForQuotation);
            await _context.SaveChangesAsync();
            if (requisitionApproved != null)
            {
                requisitionApproved.IsRfqcompleted = true;
                _context.TblRequisitionApproved.Update(requisitionApproved);
            }


            var existingVendors = await _context.TblRequestForQuotationVendorList
                .Where(v => v.StrRfqcode == dto.RFQCode)
                .Select(v => v.IntVendorId)
                .ToListAsync();

            
            var newVendorEntries = dto.Vendor
                .Where(v => !existingVendors.Contains(v.VendorId)) 
                .Select(v => new TblRequestForQuotationVendorList
                {
                    Rfqid = requestForQuotation.Rfqid,
                    StrRfqcode = dto.RFQCode,
                    IntVendorId = v.VendorId, 
                    VendorName=v.VendorName,
                    IntUpdatedBy = dto.UpdateBy,
                    UpdatedDate = DateTime.Now,
                }).ToList();

            if (newVendorEntries.Any())
            {
                await _context.TblRequestForQuotationVendorList.AddRangeAsync(newVendorEntries);
            }

            await _context.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> UpdateAsync(RequestForQutationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RFQCode))
                throw new ArgumentException("RFQ Code cannot be null or empty.");

            if (dto.Vendor == null || !dto.Vendor.Any())
                throw new ArgumentException("Vendor list cannot be null or empty.");

            var existingRfq = await _context.TblRequestForQuotation
                .FirstOrDefaultAsync(r => r.StrRfqcode == dto.RFQCode);

            if (existingRfq == null)
                return false;

            existingRfq.IntProcurrerId = dto.Procurer ?? existingRfq.IntProcurrerId;
            existingRfq.IntUpdatedBy = dto.UpdateBy ?? existingRfq.IntUpdatedBy;
            existingRfq.UpdatedDate = DateTime.Now;

            
            var existingVendorEntries = await _context.TblRequestForQuotationVendorList
                .Where(v => v.StrRfqcode == dto.RFQCode)
                .ToListAsync();

            _context.TblRequestForQuotationVendorList.RemoveRange(existingVendorEntries);

            
            var newVendorEntries = dto.Vendor
                .Select(v => new TblRequestForQuotationVendorList
                {
                    Rfqid = existingRfq.Rfqid,
                    StrRfqcode = dto.RFQCode,
                    IntVendorId = v.VendorId, 
                    VendorName = v.VendorName,
                    IntUpdatedBy = dto.UpdateBy,
                    UpdatedDate = DateTime.Now,
                }).ToList();

            await _context.TblRequestForQuotationVendorList.AddRangeAsync(newVendorEntries);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<IEnumerable<RequestForQutationDto>> GetAllAsync()
        {
            return await _context.TblRequestForQuotation
                .Select(rfq => new RequestForQutationDto
                {
                    RFQId = rfq.Rfqid,
                    RFQCode = rfq.StrRfqcode,
                    PurchaseRequisition = rfq.IntRequisitionId,
                    Procurer = rfq.IntProcurrerId,
                    UpdateBy = rfq.IntUpdatedBy
                }).ToListAsync();
        }

        public async Task<RFQRequisitionDetailsDto?> GetByIdAsync(string RfqCode) //RFQRequisitionDetailsDto==RequestForQutationDto
        {
            var rfqRecord = await _context.TblRequestForQuotation
                .FirstOrDefaultAsync(r => r.StrRfqcode == RfqCode);

            if (rfqRecord == null)
                return null;

            var requisition = await _context.TblRequisitionApproved
                    .Where(req => req.IntRequisitionId == rfqRecord.IntRequisitionId)
                    .FirstOrDefaultAsync();

            if (requisition == null)
                return null;
            var rfqVendor = await _context.TblRequestForQuotationVendorList
               .Where(r => r.StrRfqcode == RfqCode).ToListAsync();
               


            //var rfqVendors = await _context.TblRequestForQuotationVendorList
            //    .Where(v => v.StrRfqcode == RfqCode)
            //    .Select(v => new RequestForQuotationVendorListDto
            //    {
            //        RfqVendorId = v.RfqVendorId,
            //        VendorId = v.IntVendorId,
            //        VendorName=v.VendorName

            //    })
            //    .ToListAsync();

            return new RFQRequisitionDetailsDto
            {
                RFQCode = rfqRecord.StrRfqcode,
                ProcurerId = rfqRecord.IntProcurrerId,
                Procurer = await _context.TblUserInfo
                    .Where(user => user.IntUserId == rfqRecord.IntProcurrerId)
                    .Select(user => user.StrUserName)
                    .FirstOrDefaultAsync(),
                VendorDto = await _context.TblApprovedVendorSuppliers
                            .Where(v => rfqVendor.Select(rv => rv.IntVendorId).Contains(v.IntId))
                            .Select(v => new VendorDto { Id = v.IntId, Name = v.StrBusinessName })
                            .ToListAsync(),
                RequisitionCode = requisition.StrRequisitionCode,
                ProductId= requisition.IntProductId,
                Product = await _context.TblProduct
                    .Where(product => product.ProductId == requisition.IntProductId)
                    .Select(product => product.StrProductName)
                    .FirstOrDefaultAsync(),
                BusinessUnitId= requisition.IntBusinessUnitId,
                BusinessUnit = await _context.TblBusinessUnit
                    .Where(product => product.IntBusinessUnitId == requisition.IntBusinessUnitId)
                    .Select(product => product.StrCompanyName)
                    .FirstOrDefaultAsync(),
                RequesitionTypeOrForId= requisition.IntRequesitionTypeOrForId,
                RequesitionTypeOrFor = await _context.TblProcurementType
                    .Where(product => product.ProcurementTypeId == requisition.IntRequesitionTypeOrForId)
                    .Select(product => product.ProcurementTypeName)
                    .FirstOrDefaultAsync(),
                ItemMasterId= requisition.IntItemMaster,
                ItemMaster = await _context.TblItemMaster
                    .Where(product => product.IntItemMasterId == requisition.IntItemMaster)
                    .Select(product => product.StrItemMasterName)
                    .FirstOrDefaultAsync(),
                ItemGroupId= requisition.IntItemGroup,
                ItemGroup = await _context.TblItemGroup
                    .Where(product => product.ItemGroupId == requisition.IntItemGroup)
                    .Select(product => product.ItemGroupName)
                    .FirstOrDefaultAsync(),
                ItemCategoryId = requisition.IntItemGroup,
                ItemCategory = await _context.TblItemCategory
                    .Where(product => product.ItemCategoryId == requisition.IntItemGroup)
                    .Select(product => product.ItemCategoryName)
                    .FirstOrDefaultAsync(),
                CurrentStock = requisition.DecCurrentStock,
                RequesitionQnty = requisition.RequesitionQnty,
                StoreOrGodown= requisition.IntStoreNameId,
                StoreOrGodownName = await GetStoreName(requisition.IntStoreNameId),
                DeliveryAt= requisition.DeliveryAt,
                ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
                PurposeReason= requisition.StrPurposeReasone
            };
        }


        public async Task<RFQRequisitionDetailsDto?> GetByIdAsync(int id)
        {
            var rfqRecord = await _context.TblRequestForQuotation
                .Where(r => r.Rfqid == id)
                .FirstOrDefaultAsync();
            var rfqVendor = await _context.TblRequestForQuotationVendorList
               .Where(r => r.Rfqid == id)
               .FirstOrDefaultAsync();

            if (rfqRecord == null)
                return null;

            var requisition = await _context.TblRequisition
                .Where(req => req.IntRequisitionId == rfqRecord.IntRequisitionId)
                .FirstOrDefaultAsync();

            if (requisition == null)
                return null;

            return new RFQRequisitionDetailsDto
            {
                RFQCode = rfqRecord.StrRfqcode,
                ProcurerId = rfqRecord.IntProcurrerId,
                Procurer = await _context.TblUserInfo
                    .Where(user => user.IntUserId == rfqRecord.IntProcurrerId)
                    .Select(user => user.StrUserName)
                    .FirstOrDefaultAsync(),
                VendorDto = await _context.TblApprovedVendorSuppliers
                    .Where(v => v.IntId == rfqVendor.IntVendorId)
                    .Select(v => new VendorDto { Id = v.IntId, Name = v.StrBusinessName })
                    .ToListAsync(),
                RequisitionCode = requisition.StrRequisitionCode,
                Product = await _context.TblProduct
                    .Where(product => product.ProductId == requisition.IntProductId)
                    .Select(product => product.StrProductName)
                    .FirstOrDefaultAsync(),
                CurrentStock = requisition.DecCurrentStock,
                ExpectedDeliveryDate = requisition.ExpectedDeliveryDate
            };
        }

      

        public async Task<bool> DeleteAsync(int id)
        {
            var rfq = await _context.TblRequestForQuotation
                .FirstOrDefaultAsync(r => r.Rfqid == id);

            if (rfq == null)
                return false;

            _context.TblRequestForQuotation.Remove(rfq);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<object>> GetByUserIdAsync(long userId)
        {

            var rfqDetailsList = await _context.TblRequestForQuotation
                .Where(r => r.IntCreatedBy == userId || r.IntUpdatedBy == userId)
                .Select(r => new
                {
                    r.Rfqid,
                    r.StrRfqcode,
                    r.IntRequisitionId,
                    r.IntProcurrerId,
                    r.IntUpdatedBy
                })
                .ToListAsync();


            if (!rfqDetailsList.Any())
                return new List<object>();


            var groupedRfqs = rfqDetailsList
                .GroupBy(r => r.StrRfqcode)
                .Select(g => g.First())
                .ToList();

            var result = new List<object>();

            foreach (var rfqDetails in groupedRfqs)
            {

                var requisition = await _context.TblRequisitionApproved
                    .Where(r => r.IntRequisitionId == rfqDetails.IntRequisitionId && r.IsRfqcompleted == true)
                    .Select(r => new
                    {
                        r.IntRequisitionId,
                        r.StrRequisitionCode,
                        r.IntRequesitionTypeOrForId,
                        r.DecCurrentStock,
                        r.RequesitionQnty,
                        r.StrPurposeReasone,
                        r.IntStoreNameId
                    })
                    .FirstOrDefaultAsync();


                if (requisition == null)
                    continue;


                result.Add(new
                {
                    id = requisition.IntRequisitionId,
                    requisitionCode = requisition.StrRequisitionCode,
                    rfqCode = rfqDetails.StrRfqcode,
                    procurer = rfqDetails.IntProcurrerId != null ? await GetProcurerName((int)rfqDetails.IntProcurrerId) : "NA",
                    requesitionTypeOrFor = await GetRequisitionTypeName(requisition.IntRequesitionTypeOrForId),
                    currentStock = requisition.DecCurrentStock ?? 0,
                    requesitionQnty = requisition.RequesitionQnty ?? 0,
                    purposeReason = requisition.StrPurposeReasone,
                    storeOrGodown = await GetStoreName(requisition.IntStoreNameId)
                });
            }

            return result;
        }
        private async Task<string> GetProcurerName(int procurerId)
        {
            return await _context.TblUserInfo
                .Where(u => u.IntUserId == procurerId)
                .Select(u => u.StrUserName)
                .FirstOrDefaultAsync() ?? "NA";
        }

    



        private async Task<string> GetRequisitionTypeName(int? typeId)
        {
            if (typeId == null) return "NA";
            return await _context.TblProcurementType
                .Where(t => t.ProcurementTypeId == typeId)
                .Select(t => t.ProcurementTypeName)
                .FirstOrDefaultAsync() ?? "NA";
        }

        private async Task<string> GetStoreName(int? storeId)
        {
            if (storeId == null) return "NA";
            return await _context.TblStoreOrGodown
                .Where(s => s.IntStoreOrGodownId == storeId)
                .Select(s => s.StrStoreName)
                .FirstOrDefaultAsync() ?? "NA";
        }




        public async Task<List<PUrchaseRequsitionRQFListDto>> GetRFQHistoryAsync(int? depId, bool IsRFQComplete, bool IsCSCompleted)
        {
            var query = _context.TblRequestForQuotation
                        .AsNoTracking()
                        .AsQueryable();

            if (IsRFQComplete)  // Get All RFQ Created Data RFQ=True
            {
                //if (depId.HasValue)
                //{
                    query = query.Where(r => _context.TblRequisitionApproved
                        .Where(req => req.IntRequisitionId == r.IntRequisitionId && 
                                      (depId == null || req.IntRequesitionTypeOrForId == depId))
                        .Any());
                //}
            }

           if (!IsCSCompleted) // Get CS Not Completed Data  RFQ=True and  IsCSCompleted=false
            {
                //if (depId.HasValue)
                //{
                    query = query.Where(r => _context.TblRequisitionApproved
                        .Where(req => req.IntRequisitionId == r.IntRequisitionId &&
                                      req.IntRequesitionTypeOrForId == depId && 
                                      req.IsCscompleted == false )
                        .Any());
               // }
            }

            var rfqs = await query
                .Select(r => new
                {
                    r.Rfqid,
                    r.StrRfqcode,
                    r.IntRequisitionId,
                    r.IntProcurrerId,
                    r.IntUpdatedBy
                })
                .ToListAsync();

            var groupedRfqs = rfqs
                .GroupBy(r => r.StrRfqcode)
                .Select(g => g.First())
                .ToList();

            var result = new List<PUrchaseRequsitionRQFListDto>();

            foreach (var rfqDetails in groupedRfqs)
            {
                var requisition = await _context.TblRequisitionApproved
                    .Where(req => req.IntRequisitionId == rfqDetails.IntRequisitionId)
                    .Select(req => new
                    {
                        req.IntRequisitionId,
                        req.StrRequisitionCode,
                        req.IntRequesitionTypeOrForId,
                        req.DecCurrentStock,
                        req.RequesitionQnty,
                        req.StrPurposeReasone,
                        req.IntStoreNameId,
                        req.IntBusinessUnitId,
                        req.UpdateDate,
                        req.CreateDate,
                        req.IntProductId,
                        req.ExpectedDeliveryDate
                    })
                    .FirstOrDefaultAsync();

                if (requisition == null)
                    continue;

                result.Add(new PUrchaseRequsitionRQFListDto
                {
                    RequisitionId = requisition.IntRequisitionId,
                    PRCode = requisition.StrRequisitionCode,
                    BusinessUnit = requisition.IntBusinessUnitId,
                    BusinessUnitName = await _context.TblBusinessUnit
                        .Where(dep => dep.IntBusinessUnitId == requisition.IntBusinessUnitId)
                        .Select(dep => dep.StrCompanyName)
                        .FirstOrDefaultAsync(),
                    RequesitionTypeOrForId = requisition.IntRequesitionTypeOrForId,
                    RequesitionTypeOrFor = await _context.TblProcurementType
                        .Where(dep => dep.ProcurementTypeId == requisition.IntRequesitionTypeOrForId)
                        .Select(dep => dep.ProcurementTypeName)
                        .FirstOrDefaultAsync(),
                    CurrentStock = requisition.DecCurrentStock ?? 0,
                    RequesitionQnty = requisition.RequesitionQnty ?? 0,
                    DeliveryAt = await GetStoreName(requisition.IntStoreNameId),
                    ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
                    RFQId = rfqDetails.Rfqid,
                    RFQCode = rfqDetails.StrRfqcode,
                    ProcurerId = rfqDetails.IntProcurrerId,
                    Procurer = await _context.TblUserInfo
                        .Where(user => user.IntUserId == rfqDetails.IntProcurrerId)
                        .Select(user => user.StrUserName)
                        .FirstOrDefaultAsync(),
                    PurposeReason = requisition.StrPurposeReasone,
                    StoreOrGodown = requisition.IntStoreNameId,
                    StoreOrGodownName = await GetStoreName(requisition.IntStoreNameId)
                });
            }

            return result;
        }

        //public async Task<List<PUrchaseRequsitionRQFListDto>> GetRFQHistoryAsync(int? depId, bool IsRFQ)
        //{
        //    //var query = _context.TblRequestForQuotation.AsQueryable();
        //    var query = _context.TblRequestForQuotation
        //               .AsNoTracking() 
        //               .AsQueryable();

        //    if (depId.HasValue && IsRFQ==false) // For CS CREATE
        //    {
        //        query = query.Where(r => _context.TblRequisitionApproved
        //            .Where(req => req.IntRequisitionId == r.IntRequisitionId && req.IntRequesitionTypeOrForId == depId)
        //            .Any());
        //    }
        //    else
        //    {
        //        if (depId.HasValue)
        //        {
        //            query = query.Where(r => _context.TblRequisitionApproved
        //                .Where(req => req.IntRequisitionId == r.IntRequisitionId && req.IntRequesitionTypeOrForId == depId && req.IsRfq == IsRFQ)
        //                .Any());
        //        }
        //    }


        //    var rfqs = await query
        //        .Select(r => new
        //        {
        //            r.Rfqid,
        //            r.StrRfqcode,
        //            r.IntRequisitionId,
        //            r.IntProcurrerId,
        //            r.IntUpdatedBy
        //        })
        //        .ToListAsync();


        //    var groupedRfqs = rfqs
        //        .GroupBy(r => r.StrRfqcode)
        //        .Select(g => g.First())
        //        .ToList();


        //    var result = new List<PUrchaseRequsitionRQFListDto>();

        //    foreach (var rfqDetails in groupedRfqs)
        //    {

        //        var requisition = await _context.TblRequisitionApproved
        //            .Where(req => req.IntRequisitionId == rfqDetails.IntRequisitionId)
        //            .Select(req => new
        //            {
        //                req.IntRequisitionId,
        //                req.StrRequisitionCode,
        //                req.IntRequesitionTypeOrForId,
        //                req.DecCurrentStock,
        //                req.RequesitionQnty,
        //                req.StrPurposeReasone,
        //                req.IntStoreNameId,
        //                req.IntBusinessUnitId,
        //                req.UpdateDate,
        //                req.CreateDate,
        //                req.IntProductId,
        //                req.ExpectedDeliveryDate,

        //            })
        //            .FirstOrDefaultAsync();

        //        if (requisition == null)
        //            continue;


        //        result.Add(new PUrchaseRequsitionRQFListDto
        //        {
        //            RequisitionId = requisition.IntRequisitionId,
        //            PRCode = requisition.StrRequisitionCode,
        //            BusinessUnit= requisition.IntBusinessUnitId,
        //            BusinessUnitName = await _context.TblBusinessUnit
        //                .Where(dep => dep.IntBusinessUnitId == requisition.IntBusinessUnitId)
        //                .Select(dep => dep.StrCompanyName)
        //                .FirstOrDefaultAsync(),
        //            RequesitionTypeOrForId = requisition.IntRequesitionTypeOrForId,
        //            RequesitionTypeOrFor = await _context.TblProcurementType
        //                .Where(dep => dep.IntDepartmentId == requisition.IntRequesitionTypeOrForId)
        //                .Select(dep => dep.StrDepartmentName)
        //                .FirstOrDefaultAsync(),
        //            CurrentStock = requisition.DecCurrentStock ?? 0,
        //            RequesitionQnty = requisition.RequesitionQnty ?? 0,
        //            DeliveryAt = await GetStoreName(requisition.IntStoreNameId),
        //            ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
        //            RFQId = rfqDetails.Rfqid,
        //            RFQCode = rfqDetails.StrRfqcode,
        //            ProcurerId= rfqDetails.IntProcurrerId,
        //            Procurer = await _context.TblUserInfo
        //                .Where(user => user.IntUserId == rfqDetails.IntProcurrerId)
        //                .Select(user => user.StrUserName)
        //                .FirstOrDefaultAsync(),
        //            PurposeReason = requisition.StrPurposeReasone,
        //            StoreOrGodown = requisition.IntStoreNameId,
        //            StoreOrGodownName = await GetStoreName(requisition.IntStoreNameId)
        //        });
        //    }

        //    return result;
        //}

    }
}
