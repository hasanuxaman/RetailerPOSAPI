using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class AppFunctionsRepository :IAppFunctionsRepository
    {
        private readonly ALFGRPDB _context;
        public AppFunctionsRepository(ALFGRPDB context) { 
        _context = context;
        }

        public async Task<TblFunctions> AddAsync(TblFunctions tblFunction)
        {
            _context.TblFunctions.Add(tblFunction);
            await _context.SaveChangesAsync();
            return tblFunction;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tblFunction = await _context.TblFunctions.FindAsync(id);
            if (tblFunction == null) return false;

            _context.TblFunctions.Remove(tblFunction);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TblFunctions>> GetAllAsync()
        {
            return await _context.TblFunctions.ToListAsync();
        }

        public async Task<TblFunctions> GetByIdAsync(int id)
        {
            return await _context.TblFunctions.FindAsync(id);
        }
        public async Task<TblFunctions> UpdateAsync(TblFunctions tblFunction)
        {
            _context.Entry(tblFunction).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return tblFunction;
        }
    }
}
