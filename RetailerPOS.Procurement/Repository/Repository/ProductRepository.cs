using AFP.DATA.DbContexts.Models;
using AFP.DATA.DbContexts;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ALFGRPDB _context;

        public ProductRepository(ALFGRPDB context)
        {
            _context = context;
        }

        
        public async Task<TblProduct> AddAsync(TblProduct entity)
        {
            await _context.Set<TblProduct>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public Task<IEnumerable<TblProduct>> AddRangeAsync(IEnumerable<TblProduct> entities)
        {
            throw new NotImplementedException();
        }

        
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Set<TblProduct>().FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Set<TblProduct>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        
        public async Task<IEnumerable<TblProduct>> FindAsync(Expression<Func<TblProduct, bool>> predicate)
        {
            return await _context.Set<TblProduct>().Where(predicate).ToListAsync();
        }

        
        public async Task<IEnumerable<TblProduct>> GetAllAsync()
        {
            return await _context.Set<TblProduct>().ToListAsync();
        }

        
        public async Task<TblProduct?> GetByIdAsync(int id)
        {
            return await _context.Set<TblProduct>().FindAsync(id);
        }

       
        public async Task<IEnumerable<TblProduct>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Set<TblProduct>()
                                 .Where(p => p.IntItemCategoryId == categoryId)
                                 .ToListAsync();
        }

 
        public async Task<TblProduct?> UpdateAsync(TblProduct entity)
        {
            var existingEntity = await _context.Set<TblProduct>().FindAsync(entity.IntItemCategoryId);
            if (existingEntity == null)
            {
                return null;
            }

            _context.Entry(existingEntity).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return existingEntity;
        }

    

       
    }
}
