using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IItemMasterRepository
    {
        Task<IEnumerable<ItemMasterDto>> GetAllAsync();
        Task<IEnumerable<CommonDDLModel>> GetAllDDLAsync();
        Task<ItemMasterDto> GetByIdAsync(int id);
        Task AddAsync(ItemMasterDto itemMaster);
        Task UpdateAsync(ItemMasterDto itemMaster);
        Task DeleteAsync(int id);
    }
}
