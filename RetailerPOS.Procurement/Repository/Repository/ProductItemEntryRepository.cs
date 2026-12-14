

using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class ProductItemEntryRepository : IProductItemEntryRepository
    {
        private readonly ALFGRPDB _context;

        public ProductItemEntryRepository(ALFGRPDB context)
        {
            _context = context;
        }

        
        public async Task<ProductItemDto> AddAsync(ProductItemDto product)
        {
            var entity = ToEntity(product);

            try
            {
                await _context.TblProducts.AddAsync(entity);
                await _context.SaveChangesAsync();

               
                return ToDto(entity);
            }
            catch (Exception ex)
            {
               
                throw new Exception("An error occurred while adding the product item: " + ex.Message);
            }
        }

        public async Task<List<ProductItemDetailListDto>> GetAllAsync()
        {
            var entities = await _context.TblProducts.ToListAsync();
            return entities.Select(ToDtoDetail).ToList();
        }

        
        public async Task<ProductItemDto> GetByIdAsync(int id)
        {
            var entity = await _context.TblProducts.FindAsync(id);
            return ToDto(entity);
        }

        
        public async Task<ProductItemDto> UpdateAsync(ProductItemDto product)
        {
            var existingProduct = await _context.TblProducts.FindAsync(product.Id);

            if (existingProduct == null)
            {
                throw new Exception("Product item not found.");
            }

            
            existingProduct.ItemName = product.ItemName;
            
            existingProduct.Group = product.Group;
            existingProduct.Category = product.Category;
           
            existingProduct.Origin = product.Origin;
            existingProduct.Brand = product.Brand;
            existingProduct.Model = product.Model;
            existingProduct.Uom = product.Uom;

            try
            {
                _context.TblProducts.Update(existingProduct);
                await _context.SaveChangesAsync();
                return ToDto(existingProduct);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while updating the product item: " + ex.Message);
            }
        }

        
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.TblProducts.FindAsync(id);

            if (product == null)
            {
                throw new Exception("Product item not found.");
            }

            try
            {
                _context.TblProducts.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while deleting the product item: " + ex.Message);
            }
        }

        
        public static TblProducts ToEntity(ProductItemDto dto)
        {
            if (dto == null) return null;

            return new TblProducts
            {
                ItemName = dto.ItemName,
                
                Group = dto.Group,
                Category = dto.Category,
               
               
                Description = dto.Description,
               
                Origin = dto.Origin,
                Brand = dto.Brand,
                Model = dto.Model,
                Uom = dto.Uom,
               
            };
        }

        public ProductItemDto ToDto(TblProducts entity)
        {
            if (entity == null) return null;

            
            var uomIds = new List<int?> { entity.HeightUom, entity.LengthUom, entity.SizeUom, entity.VolumeUom, entity.WeightUom, entity.WidthUom }
                            .Where(id => id.HasValue)
                            .Select(id => id.Value)
                            .ToList();

            var itemMasterId = entity.ItemMaster;
            var itemGroupId = entity.Group;
            var itemCategoryId = entity.Category;
            var itemReqTypeId = entity.RequisitionType;

            
            var uomDict = _context.TblUnitOfMeasurement
                            .Where(u => uomIds.Contains(u.Id))
                            .ToDictionary(u => u.Id, u => u.Name);

            var itemMaster = itemMasterId.HasValue
                ? _context.TblItemMaster
                    .Where(im => im.IntItemMasterId == itemMasterId)
                    .Select(s => s.StrItemMasterName)
                    .FirstOrDefault()
                : null;

            var itemGroup = itemGroupId.HasValue
                ? _context.TblItemGroup
                    .Where(im => im.ItemGroupId == itemGroupId)
                    .Select(s => s.ItemGroupName)
                    .FirstOrDefault()
                : null;

            var itemCategory = itemCategoryId.HasValue
                ? _context.TblItemCategory
                    .Where(im => im.ItemCategoryId == itemCategoryId)
                    .Select(s => s.ItemCategoryName)
                    .FirstOrDefault()
                : null;

            var itemReqType = itemReqTypeId.HasValue
                ? _context.TblProcurementType
                    .Where(im => im.ProcurementTypeId == itemReqTypeId)
                    .Select(s => s.ProcurementTypeName)
                    .FirstOrDefault()
                : null;

            return new ProductItemDto
            {
                Id = entity.ProductItemId,
                ItemName = entity.ItemName,
                ProductCode = entity.ProductCode,
                
                Group = entity.Group,
                GroupName = itemGroup,
                Category = entity.Category,
                CategoryName = itemCategory,
                
                
                Description = entity.Description,
                
                Origin = entity.Origin,
                Brand = entity.Brand,
                Model = entity.Model,
                Uom = entity.Uom,
                UpdateBy = entity.UpdateBy,
                IsActive = entity.IsActive,
                
            };
        }

        //public ProductItemDto ToDto(TblProducts entity)
        //{
        //    if (entity == null) return null;


        //    var itemMaster = entity.ItemMaster.HasValue
        //        ? _context.TblProducts
        //              .Where(im => im.ProductItemId == entity.ItemMaster)
        //              .Select(s => s.ItemName)
        //              .FirstOrDefault()
        //        : null;

        //    var itemGroup = entity.Group.HasValue
        //        ? _context.TblItemGroup
        //              .Where(im => im.ItemGroupId == entity.Group)
        //              .Select(s => s.ItemGroupName)
        //              .FirstOrDefault()
        //        : null;
        //    var itemCategory = entity.Category.HasValue
        //        ? _context.TblItemCategory
        //              .Where(im => im.ItemCategoryId == entity.Category)
        //              .Select(s => s.ItemCategoryName)
        //              .FirstOrDefault()
        //        : null;
        //    var itemReqType = entity.RequisitionType.HasValue
        //        ? _context.TblProcurementType
        //              .Where(im => im.ProcurementTypeId == entity.RequisitionType)
        //              .Select(s => s.ProcurementTypeName)
        //              .FirstOrDefault()
        //        : null;
        //    var HeightUom = _context.TblUnitOfMeasurement
        //              .Where(im => im.Id == entity.HeightUom)
        //              .Select(s => s.Name)
        //              .FirstOrDefault();
        //    var LengthUom = _context.TblUnitOfMeasurement
        //            .Where(im => im.Id == entity.LengthUom)
        //            .Select(s => s.Name)
        //            .FirstOrDefault();
        //    var SizeUom = _context.TblUnitOfMeasurement
        //            .Where(im => im.Id == entity.SizeUom)
        //            .Select(s => s.Name)
        //            .FirstOrDefault();
        //    var VolumeUom = _context.TblUnitOfMeasurement
        //           .Where(im => im.Id == entity.VolumeUom)
        //           .Select(s => s.Name)
        //           .FirstOrDefault();
        //    var WeightUom = _context.TblUnitOfMeasurement
        //         .Where(im => im.Id == entity.WeightUom)
        //         .Select(s => s.Name)
        //         .FirstOrDefault();
        //    var WidthUom = _context.TblUnitOfMeasurement
        //         .Where(im => im.Id == entity.WidthUom)
        //         .Select(s => s.Name)
        //         .FirstOrDefault();



        //    return new ProductItemDto
        //    {
        //        Id = entity.ProductItemId,
        //        ItemName = entity.ItemName,
        //        ProductCode = entity.ProductCode,
        //        ItemMasterName = itemMaster,
        //        GroupName = itemGroup,
        //        CategoryName = itemCategory,
        //        RequisitionTypeName = itemReqType,
        //        ItemType = entity.ItemType,
        //        PaymentType = entity.PaymentType,
        //        Description = entity.Description,
        //        Height = entity.Height,
        //        HeightUom = entity.HeightUom,
        //        Width = entity.Width,
        //        WidthUom = entity.WidthUom,
        //        Length = entity.Length,
        //        LengthUom = entity.LengthUom,
        //        Weight = entity.Weight,
        //        WeightUom = entity.WeightUom,
        //        Volume = entity.Volume,
        //        VolumeUom = entity.VolumeUom,
        //        Size = entity.Size,
        //        SizeUom = entity.SizeUom,
        //        Unit = entity.Unit,
        //        Surface = entity.Surface,
        //        WorkingHour = entity.WorkingHour,
        //        Origin = entity.Origin,
        //        Brand = entity.Brand,
        //        Model = entity.Model,
        //        Uom = entity.Uom,
        //        DetailFeature = entity.DetailFeature,
        //        UpdateBy = entity.UpdateBy,
        //        IsActive = entity.IsActive
        //    };
        //}


        public ProductItemDetailListDto ToDtoDetail(TblProducts entity)
        {
            if (entity == null) return null;


            var itemMaster = entity.ItemMaster.HasValue
                ? _context.TblItemMaster
                      .Where(im => im.IntItemMasterId == entity.ItemMaster)
                      .Select(s => s.StrItemMasterName)
                      .FirstOrDefault()
                : null;

            var itemGroup = entity.Group.HasValue
                ? _context.TblItemGroup
                      .Where(im => im.ItemGroupId == entity.Group)
                      .Select(s => s.ItemGroupName)
                      .FirstOrDefault()
                : null;
            var itemCategory = entity.Category.HasValue
                ? _context.TblItemCategory
                      .Where(im => im.ItemCategoryId == entity.Category)
                      .Select(s => s.ItemCategoryName)
                      .FirstOrDefault()
                : null;
            var itemReqType = entity.RequisitionType.HasValue
                ? _context.TblProcurementType
                      .Where(im => im.ProcurementTypeId == entity.RequisitionType)
                      .Select(s => s.ProcurementTypeName)
                      .FirstOrDefault()
                : null;
            

            return new ProductItemDetailListDto
            {
                Id = entity.ProductItemId,
                ItemName = entity.ItemName,
                ProductCode = entity.ProductCode,
                ItemMaster = itemMaster,
                Group = itemGroup,
                Category = itemCategory,
                RequisitionType = itemReqType,
                ItemType = entity.ItemType,
                PaymentType = entity.PaymentType,
                Description = entity.Description,
                Height = entity.Height,
                HeightUom = entity.HeightUom,
                Width = entity.Width,
                WidthUom = entity.WidthUom,
                Length = entity.Length,
                LengthUom = entity.LengthUom,
                Weight = entity.Weight,
                WeightUom = entity.WeightUom,
                Volume = entity.Volume,
                VolumeUom = entity.VolumeUom,
                Size = entity.Size,
                SizeUom = entity.SizeUom,
                Unit = entity.Unit,
                Surface = entity.Surface,
                WorkingHour = entity.WorkingHour,
                Origin = entity.Origin,
                Brand = entity.Brand,
                Model = entity.Model,
                Uom = entity.Uom,
                DetailFeature = entity.DetailFeature,
                UpdateBy = entity.UpdateBy,
                IsActive = entity.IsActive
            };
        }

        Task IProductItemEntryRepository.AddAsync(ProductItemDto product)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(ProductItemDto product)
        {
            throw new NotImplementedException();
        }

        

    }
}
