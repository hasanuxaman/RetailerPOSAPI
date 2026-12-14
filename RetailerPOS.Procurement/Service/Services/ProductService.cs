using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class ProductService : Service<ProductDto, TblProduct>, IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(
            IProductRepository productRepository)
            : base(productRepository,
                entity => new ProductDto
                {
                    ProductId = entity.ProductId,
                    ProductName = entity.StrProductName,
                    Price = (decimal)entity.DeciPrice
                },
                dto => new TblProduct
                {
                    ProductId = dto.ProductId,
                    StrProductName = dto.ProductName,
                    DeciPrice = dto.Price
                })
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            //var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
            //return products.Select(p => new ProductDto
            //{
            //    ProductId = p.ProductId,
            //    ProductName = p.ProductName,
            //    Price = p.Price
            //});
            //return new();
            throw new NotImplementedException();
        }
    }
}
