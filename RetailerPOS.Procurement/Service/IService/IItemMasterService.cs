using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IItemMasterService
    {
        Task<IEnumerable<ItemMasterDto>> GetAllAsync();
        Task<IEnumerable<CommonDDLModel>> GetAllDDLAsync();
        Task<ItemMasterDto> GetByIdAsync(int id);
        Task AddAsync(ItemMasterDto dto);
        Task UpdateAsync(int id, ItemMasterDto dto);
        Task DeleteAsync(int id);
    }
}
