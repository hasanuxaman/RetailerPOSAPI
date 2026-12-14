using AFP.DATA.DbContexts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IAppFunctionsRepository
    {
        Task<IEnumerable<TblFunctions>> GetAllAsync();
        Task<TblFunctions> GetByIdAsync(int id);
        Task<TblFunctions> AddAsync(TblFunctions tblFunction);
        Task<TblFunctions> UpdateAsync(TblFunctions tblFunction);
        Task<bool> DeleteAsync(int id);
    }
}
