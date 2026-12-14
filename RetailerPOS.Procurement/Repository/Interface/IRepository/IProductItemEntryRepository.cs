using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IProductItemEntryRepository
    {
        Task<List<ProductItemDetailListDto>> GetAllAsync();
        Task AddAsync(ProductItemDto product);
        Task<ProductItemDto> GetByIdAsync(int id);
        Task<ProductItemDto> UpdateAsync(ProductItemDto product);
        Task<bool> DeleteAsync(ProductItemDto product);
    }
}
