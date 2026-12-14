using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{

 
        public interface IService<TDto, TEntity> where TEntity : class
        {
            Task<IEnumerable<TDto>> GetAllAsync();
            Task<TDto?> GetByIdAsync(int id);
            Task<TDto> AddAsync(TEntity entity);
            Task<IEnumerable<TDto>> AddRangeAsync(int Id, IEnumerable<TEntity> entities);
            Task<TDto?> UpdateAsync(TEntity entity);
            Task<bool> DeleteAsync(int id);
        }

    


}
