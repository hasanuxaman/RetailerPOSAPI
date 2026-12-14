using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IProductsEntryService
    {
        Task<List<ProductItemDetailListDto>> GetAllAsync();
        Task<ProductItemDto> CreateProductAsync(ProductItemDto product);
        Task<ProductItemDto> GetProductByIdAsync(int id);
        Task<ProductItemDto> UpdateProductAsync(int id, ProductItemDto product);
        Task<bool> DeleteProductAsync(int id);

        //Task<ProductItemDto> GetProductAsync();











        //Task<ProductItemDto> CreateProductAsync(ProductItemDto product);
        //Task<ProductsDto> GetProductAsync(int id);
        //Task<IEnumerable<ProductsDto>> GetAllProductsAsync();
        //Task UpdateProductAsync(int id, ProductsDto product);
        //Task DeleteProductAsync(int id);
    }
}
