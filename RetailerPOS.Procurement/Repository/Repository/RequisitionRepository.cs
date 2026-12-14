using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class RequisitionRepository : IRequisitionRepository
    {
        private readonly ALFGRPDB _context;
        private readonly IRequsitionApprovallRepository _requsitionApprovallRepository;

        public RequisitionRepository(ALFGRPDB context, IRequsitionApprovallRepository requsitionApprovallRepository)
        {
            _context = context;
            _requsitionApprovallRepository = requsitionApprovallRepository;
        }

        public async Task<RequisitionDto> CreateRequisitionAsync(RequisitionDto requisitionDto)
        {
            var requisition = new TblRequisition
            {
                IntProductId = requisitionDto.Product,
                IntBusinessUnitId = requisitionDto.BusinessUnit,
                IntRequesitionTypeOrForId = requisitionDto.RequesitionTypeOrFor,
                IntItemMaster = requisitionDto.ItemMaster,
                IntItemGroup = requisitionDto.ItemGroup,
                IntItemCategoryId = requisitionDto.ItemCategory,
                DecCurrentStock = requisitionDto.CurrentStock,
                RequesitionQnty = requisitionDto.RequesitionQnty,
                ExpectedDeliveryDate = requisitionDto.ExpectedDeliveryDate,
                IntStoreNameId = requisitionDto.StoreOrGodown,
                StrDeliveryAt = requisitionDto.DeliveryAt,
                CreateBy = requisitionDto.UpdateBy,
                CreateDate = DateTime.Now,
                UpdateBy = requisitionDto.UpdateBy,
                UpdateDate = DateTime.Now,
                IsNewProduct = requisitionDto.IsNewProduct,
                IsExist = requisitionDto.IsExist,
                IsActive = requisitionDto.IsActive,
                StrRequisitionCode = requisitionDto.RequisitionCode,
                StrPurposeReasone = requisitionDto.PurposeReason,
                IsCs=requisitionDto.IsCs,
            };

            await _context.Set<TblRequisition>().AddAsync(requisition);
            await _context.SaveChangesAsync();

            if (requisitionDto.RequesitionTypeOrFor == 1)
            {
                await _requsitionApprovallRepository.CreateRequsitionApprovalFlow("F108", requisition);
            }
            else if (requisitionDto.RequesitionTypeOrFor == 2)
            {
                await _requsitionApprovallRepository.CreateRequsitionApprovalFlow("F109", requisition);
            }
            else if (requisitionDto.RequesitionTypeOrFor == 3)
            {
                await _requsitionApprovallRepository.CreateRequsitionApprovalFlow("F110", requisition);
            }

            return requisitionDto;
        }

        public async Task<IEnumerable<RequisitionDto>> GetAllRequisitionsAsync()
        {
            var requisitions = await _context.Set<TblRequisition>().ToListAsync();
            return requisitions.Select(r => new RequisitionDto
            {
                RequisitionId = r.IntRequisitionId,
                Product = r.IntProductId,
                BusinessUnit = r.IntBusinessUnitId,
                RequesitionTypeOrFor = r.IntRequesitionTypeOrForId,
                ItemMaster = r.IntItemMaster,
                ItemGroup = r.IntItemGroup,
                ItemCategory = r.IntItemCategoryId,
                CurrentStock = r.DecCurrentStock,
                RequesitionQnty = r.RequesitionQnty,
                ExpectedDeliveryDate = r.ExpectedDeliveryDate,
                StoreOrGodown = r.IntStoreNameId,
                DeliveryAt = r.StrDeliveryAt,
                UpdateBy = r.UpdateBy,
                IsNewProduct = r.IsNewProduct,
                IsExist = r.IsExist,
                IsActive = r.IsActive,
                RequisitionCode = r.StrRequisitionCode,
                PurposeReason = r.StrPurposeReasone
            });
        }


        public async Task<IEnumerable<RequisitionDto>> GetMyAllRequisitionsAsync(long userId)
        {
            var requisitions = await _context.Set<TblRequisitionApproved>()
                .Where(r => r.CreateBy == userId && r.IsCsrequired == true && r.IsRfqcompleted == false)
                .ToListAsync();

            var requisitionDtos = new List<RequisitionDto>();

            foreach (var r in requisitions)
            {
                var dto = new RequisitionDto
                {
                    RequisitionId = r.IntRequisitionId,
                    IsCs=r.IsCsrequired,
                    Product = r.IntProductId,
                    BusinessUnit = r.IntBusinessUnitId,
                    BusinessUnitName = await _context.TblBusinessUnit
                        .Where(d => d.IntBusinessUnitId == r.IntBusinessUnitId)
                        .Select(s => s.StrCompanyName)
                        .FirstOrDefaultAsync(), 

                    RequesitionTypeOrFor = r.IntRequesitionTypeOrForId,
                    RequesitionTypeOrForName = await _context.TblProcurementType
                        .Where(d => d.ProcurementTypeId == r.IntRequesitionTypeOrForId)
                        .Select(s => s.ProcurementTypeName)
                        .FirstOrDefaultAsync(),

                    ItemMaster = r.IntItemMaster,
                    ItemMasterName = await _context.TblItemMaster
                        .Where(d => d.IntItemMasterId == r.IntItemMaster)
                        .Select(s => s.StrItemMasterName)
                        .FirstOrDefaultAsync(),

                    ItemGroup = r.IntItemGroup,
                    ItemGroupName = await _context.TblItemGroup
                        .Where(d => d.ItemGroupId == r.IntItemMaster)
                        .Select(s => s.ItemGroupName)
                        .FirstOrDefaultAsync(),

                    ItemCategory = r.IntItemCategoryId,
                    CurrentStock = r.DecCurrentStock,
                    RequesitionQnty = r.RequesitionQnty,
                    ExpectedDeliveryDate = r.ExpectedDeliveryDate,
                    StoreOrGodown = r.IntStoreNameId,
                    DeliveryAt = r.DeliveryAt,
                    UpdateBy = r.UpdateBy,
                    IsNewProduct = r.IsNewProduct,
                    IsExist = r.IsExist,
                    IsActive = r.IsActive,
                    RequisitionCode = r.StrRequisitionCode,
                    PurposeReason = r.StrPurposeReasone,
                    UpdateDate = r.UpdateDate
                };

                requisitionDtos.Add(dto);
            }

            return requisitionDtos;
        }





        //public async Task<IEnumerable<RequisitionDto>> GetMyAllRequisitionsAsync(long userId)
        //{
        //    var requisitions = await _context.Set<TblRequisitionApproved>()
        //        .Where(r => r.CreateBy == userId && r.IsCs==true && r.IsRfq==false)

        //        .ToListAsync();

        //    return  requisitions.Select( r => new RequisitionDto
        //    {
        //        RequisitionId = r.IntRequisitionId,
        //        Product = r.IntProductId,
        //        BusinessUnit = r.IntBusinessUnitId,
        //        BusinessUnitName=  _context.TblBusinessUnit.Where(d => d.IntBusinessUnitId == r.IntBusinessUnitId).Select(s => s.StrCompanyName).FirstOrDefaultAsync(),
        //        RequesitionTypeOrFor =r.IntRequesitionTypeOrForId,
        //        RequesitionTypeOrForName =  _context.TblDepartment.Where(d=>d.IntDepartmentId==r.IntRequesitionTypeOrForId).Select(s=>s.StrDepartmentName).FirstOrDefaultAsync(),
        //        ItemMaster=r.IntItemMaster,
        //        ItemMasterName =  _context.TblItemMaster.Where(d => d.IntItemMasterId == r.IntItemMaster).Select(s => s.StrItemMasterName).FirstOrDefaultAsync(),
        //        ItemGroup=r.IntItemGroup,
        //        ItemGroupName =  _context.TblItemGroup.Where(d => d.ItemGroupId == r.IntItemMaster).Select(s => s.ItemGroupName).FirstOrDefaultAsync(),
        //        ItemCategory = r.IntItemCategoryId,
        //        CurrentStock = r.DecCurrentStock,
        //        RequesitionQnty = r.RequesitionQnty,
        //        ExpectedDeliveryDate = r.ExpectedDeliveryDate,
        //        StoreOrGodown = r.IntStoreNameId,
        //        DeliveryAt = r.DeliveryAt,
        //        UpdateBy = r.UpdateBy,
        //        IsNewProduct = r.IsNewProduct,
        //        IsExist = r.IsExist,
        //        IsActive = r.IsActive,
        //        RequisitionCode = r.StrRequisitionCode,
        //        PurposeReason = r.StrPurposeReasone,
        //        UpdateDate=r.UpdateDate,

        //    });
        //}


        public async Task<RequisitionDetailsDto> GetRequisitionByCodeAsync(string RequisitionCode)
        {
            var requisition = await _context.Set<TblRequisition>()
                .Where(c => c.StrRequisitionCode == RequisitionCode)
                .FirstOrDefaultAsync();

            if (requisition == null) return null;

            return new RequisitionDetailsDto
            {
                RequisitionId = requisition.IntRequisitionId,
                Product= requisition.IntProductId,
                ItemMaster= requisition.IntItemMaster,
                ItemGroup= requisition.IntItemGroup,
                ItemCategory=requisition.IntItemCategoryId,
                BusinessUnit=requisition.IntBusinessUnitId,
                RequesitionTypeOrFor=requisition.IntRequesitionTypeOrForId,
                ProductName = (await _context.TblProduct.FindAsync(requisition.IntProductId))?.StrProductName,
                BusinessUnitName = (await _context.TblBusinessUnit.FindAsync((long)requisition.IntBusinessUnitId))?.StrCompanyName,
                RequesitionTypeOrForName = (await _context.TblProcurementType.FindAsync((int)requisition.IntRequesitionTypeOrForId))?.ProcurementTypeName,
                ItemMasterName = (await _context.TblProduct.FindAsync(requisition.IntItemMaster))?.StrProductName,
                ItemGroupName = (await _context.TblItemGroup.FindAsync(requisition.IntItemGroup))?.ItemGroupName,
                ItemCategoryName = (await _context.TblItemCategory.FindAsync(requisition.IntItemCategoryId))?.ItemCategoryName,
                CurrentStock = requisition.DecCurrentStock,
                RequesitionQnty = requisition.RequesitionQnty,
                ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
                StoreOrGodown = requisition.IntStoreNameId,
                DeliveryAt = requisition.StrDeliveryAt,
                UpdateBy = requisition.UpdateBy,
                IsNewProduct = requisition.IsNewProduct,
                IsExist = requisition.IsExist,
                IsActive = requisition.IsActive,
                RequisitionCode = requisition.StrRequisitionCode,
                PurposeReason = requisition.StrPurposeReasone
            };
        }

        public async Task<RequisitionDto> GetRequisitionByIdAsync(int RequisitionId)
        {
            var requisition = await _context.Set<TblRequisitionApproved>().Where(c => c.IntRequisitionId == RequisitionId).FirstOrDefaultAsync();
            if (requisition == null) return null;

            return new RequisitionDto
            {
                RequisitionId = requisition.IntRequisitionId,
                Product = requisition.IntProductId,
                BusinessUnitName = (await _context.TblBusinessUnit.FindAsync((long)requisition.IntBusinessUnitId))?.StrCompanyName,
                DepartmentName = (await _context.TblProcurementType.FindAsync((int)requisition.IntRequesitionTypeOrForId))?.ProcurementTypeName,
                RequesitionTypeOrFor = requisition.IntRequesitionTypeOrForId,
                ItemMaster = requisition.IntItemMaster,
                ItemGroup = requisition.IntItemGroup,
                ItemCategory = requisition.IntItemCategoryId,
                CurrentStock = requisition.DecCurrentStock,
                RequesitionQnty = requisition.RequesitionQnty,
                ExpectedDeliveryDate = requisition.ExpectedDeliveryDate,
                StoreOrGodown = requisition.IntStoreNameId,
                //DeliveryAt = requisition.StrDeliveryAt,
                UpdateBy = requisition.UpdateBy,
                IsNewProduct = requisition.IsNewProduct,
                IsExist = requisition.IsExist,
                IsActive = requisition.IsActive,
                RequisitionCode = requisition.StrRequisitionCode,
                PurposeReason = requisition.StrPurposeReasone
            };
        }
        public async Task<List<CommonDDLModel>> DDLGetRequisitionForRFQ()
        {
            var requisitionList = await _context.Set<TblRequisitionApproved>()
                .Where(c => c.IsCsrequired == true)
                .ToListAsync();

            if (requisitionList == null || requisitionList.Count == 0)
                return new List<CommonDDLModel>();  

            return requisitionList.Select(requisition => new CommonDDLModel
            {
                id = requisition.IntRequisitionId,
                label = requisition.StrRequisitionCode
            }).ToList();  
        }

        public async Task<List<CommonDDLModel>> DDLGetVendorForRFQ()
        {
            var VendorList = await _context.Set<TblApprovedVendorSuppliers>()
                .Where(c => c.IsVendor == true)
                .ToListAsync();

            if (VendorList == null || VendorList.Count == 0)
                return new List<CommonDDLModel>();

            return VendorList.Select(Vendor => new CommonDDLModel
            {
                id = Vendor.IntId,
                label = Vendor.StrBusinessName
            }).ToList();
        }

        public async Task UpdateRequisitionAsync(RequisitionDto requisitionDto)
        {
            var requisition = await _context.Set<TblRequisition>().Where(c => c.StrRequisitionCode == requisitionDto.RequisitionCode).FirstOrDefaultAsync();  
            if (requisition == null) return;

            requisition.IntProductId = requisitionDto.Product;
            requisition.IntBusinessUnitId = requisitionDto.BusinessUnit;
            requisition.IntRequesitionTypeOrForId = requisitionDto.RequesitionTypeOrFor;
            requisition.IntItemMaster = requisitionDto.ItemMaster;
            requisition.IntItemGroup = requisitionDto.ItemGroup;
            requisition.IntItemCategoryId = requisitionDto.ItemCategory;
            requisition.DecCurrentStock = requisitionDto.CurrentStock;
            requisition.RequesitionQnty = requisitionDto.RequesitionQnty;
            requisition.ExpectedDeliveryDate = requisitionDto.ExpectedDeliveryDate;
            requisition.IntStoreNameId = requisitionDto.StoreOrGodown;
            requisition.StrDeliveryAt = requisitionDto.DeliveryAt;
            requisition.UpdateBy = requisitionDto.UpdateBy;
            requisition.UpdateDate = DateTime.Now;
            requisition.IsNewProduct = requisitionDto.IsNewProduct;
            requisition.IsExist = requisitionDto.IsExist;
            requisition.IsActive = requisitionDto.IsActive;
            requisition.StrRequisitionCode = requisitionDto.RequisitionCode;
            requisition.StrPurposeReasone = requisitionDto.PurposeReason;

            _context.Set<TblRequisition>().Update(requisition);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteRequisitionAsync(int id)
        {
            var requisition = await _context.Set<TblRequisition>().FindAsync(id);
            if (requisition != null)
            {
                _context.Set<TblRequisition>().Remove(requisition);
                await _context.SaveChangesAsync();
            }
        }

       
    }
}
