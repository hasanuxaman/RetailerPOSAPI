using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IStoreOrGodownRepository
    {
        Task<IEnumerable<StoreOrGodownDto>> GetAllAsync();
        Task<StoreOrGodownDto> GetByIdAsync(int id);
        Task<int> AddAsync(StoreOrGodownDto storeOrGodown);
        Task<int> UpdateAsync(StoreOrGodownDto storeOrGodown);
        Task<int> DeleteAsync(int id);
    }
}
