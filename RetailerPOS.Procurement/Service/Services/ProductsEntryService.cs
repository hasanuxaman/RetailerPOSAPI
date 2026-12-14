using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class ProductsEntryService : IProductsEntryService
    {
        private readonly ALFGRPDB _context;
        private readonly IProductItemEntryRepository _productRepository;
 
        public ProductsEntryService(ALFGRPDB context, IProductItemEntryRepository productRepository)
        {
            _context = context;
            _productRepository = productRepository;


        }

     

        public async Task<ProductItemDto> CreateProductAsync(ProductItemDto productDto)
        {
            if (productDto == null)
            {
                throw new ArgumentNullException(nameof(productDto));
            }

            // Convert DTO to entity
            var product = ToEntity(productDto);

            // Add to DbContext
            _context.TblProducts.Add(product);
            await _context.SaveChangesAsync();

            // Return the mapped DTO
            return ToDto(product);
        }

        // Get Product by ID
        public async Task<ProductItemDto> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);

           
        }

        // Update Product
        public async Task<ProductItemDto> UpdateProductAsync(int id, ProductItemDto product)
        {
            

           return await _productRepository.UpdateAsync(product);

            
           
        }

        
        public async Task<bool> DeleteProductAsync(int id)
        {
            var productEntity = await _productRepository.GetByIdAsync(id);

            if (productEntity == null) return false;

           
            await _productRepository.DeleteAsync(productEntity);

            return true;
        }


        private ProductsDto MapToDto(TblProduct product)
        {
            return new ProductsDto
            {
                ProductID = product.ProductId,
                strProductName = product.StrProductName,
                strDescription = product.StrDescription,
                deciPrice = product.DeciPrice,
                decStockQuantity = product.DecStockQuantity,
                intItemCategoryId = product.IntItemCategoryId,
                intItemGroupId = product.IntItemGroupId,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                strProductCode = product.StrProductCode,
                intItemMasterId = product.IntItemMasterId,
                intProcurmentForOrTypeId = product.IntProcurmentForOrTypeId,
                intProductType = product.IntProductType,
                strTechnicalSpacification = product.StrTechnicalSpacification,
                CreateDate = product.CreateDate,
                CreateBy = product.CreateBy,
                UpdateBy = product.UpdateBy,
                UpdateDate = product.UpdateDate,
                IsActive = product.IsActive
            };
        }

        
        private TblProduct MapToEntity(ProductsDto productDto)
        {
            return new TblProduct
            {
                ProductId = productDto.ProductID,
                StrProductName = productDto.strProductName,
                StrDescription = productDto.strDescription,
                DeciPrice = productDto.deciPrice,
                DecStockQuantity = productDto.decStockQuantity,
                IntItemCategoryId = productDto.intItemCategoryId,
                IntItemGroupId = productDto.intItemGroupId,
                CreatedAt = productDto.CreatedAt,
                UpdatedAt = productDto.UpdatedAt,
                StrProductCode = productDto.strProductCode,
                IntItemMasterId = productDto.intItemMasterId,
                IntProcurmentForOrTypeId = productDto.intProcurmentForOrTypeId,
                IntProductType = productDto.intProductType,
                StrTechnicalSpacification = productDto.strTechnicalSpacification,
                CreateDate = productDto.CreateDate,
                CreateBy = productDto.CreateBy,
                UpdateBy = productDto.UpdateBy,
                UpdateDate = productDto.UpdateDate,
                IsActive = productDto.IsActive
            };
        }


        public static TblProducts ToEntity(ProductItemDto dto)
        {
            if (dto == null) return null;

            return new TblProducts
            {
                ProductCode = dto.ProductCode,
                ItemName = dto.ItemName,
                Group = dto.Group,
                Category = dto.Category,
                
                Origin = dto.Origin,
                Brand = dto.Brand,
                Model = dto.Model,
                Uom = dto.Uom,
                CreateBy=dto.UpdateBy,
                UpdateBy=dto.UpdateBy,
                UpdateDate =DateTime.Now,
                CreateDate= DateTime.Now,
                IsActive=true
            };
        }

        public static ProductItemDto ToDto(TblProducts entity)
        {
            if (entity == null) return null;

            return new ProductItemDto
            {
                ItemName = entity.ItemName,
               
                Group = entity.Group,
                Category = entity.Category,
               
                Description = entity.Description,
                
                Origin = entity.Origin,
                Brand = entity.Brand,
                Model = entity.Model,
                Uom = entity.Uom,
                //dUpdateBy=,
                //UpdateBy = dto.UpdateBy,
                //UpdateDate = DateTime.Now,
                //CreateDate = DateTime.Now,
            };
        }

        public async Task<List<ProductItemDetailListDto>> GetAllAsync()
        {
            return await _productRepository.GetAllAsync();
        }
    }
}
