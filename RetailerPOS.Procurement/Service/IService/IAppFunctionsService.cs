using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IAppFunctionsService
    {
        Task<IEnumerable<TblFunctions>> GetAllAsync();
        Task<TblFunctions> GetByIdAsync(int id);
        Task<TblFunctions> CreateAsync(TblFunctions tblFunction);
        Task<TblFunctions> UpdateAsync(TblFunctions tblFunction);
        Task<bool> DeleteAsync(int id);
    }
}
