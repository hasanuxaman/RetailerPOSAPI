using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IGRNRepository
    {
        Task CreateAsync(GRNDto grn);
        Task UpdateAsync(GRNDto grn);
        Task<IEnumerable<GRNDto>> GetAllAsync(); 
        Task<IEnumerable<GRNToBillDto>?> GetAllGRNTOBillAsync();
        Task<GRNDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
