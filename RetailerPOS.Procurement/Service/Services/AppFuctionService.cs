using AFP.DATA.DbContexts.Models;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class AppFuctionService : IAppFunctionsService
    {
        private readonly IAppFunctionsRepository _repository;
        public AppFuctionService(IAppFunctionsRepository appFunctionsRepository) 
        {
            _repository=appFunctionsRepository;
        }

        public async Task<TblFunctions> CreateAsync(TblFunctions tblFunction)
        {
            
            var existingFunctions = await _repository.GetAllAsync();
            if (existingFunctions.Any(f => f.StrFunctionName == tblFunction.StrFunctionName))
            {
                throw new Exception("Function name must be unique.");
            }

            tblFunction.CreatedDate = DateTime.Now;
            tblFunction.UpdatedDate = DateTime.Now;
            return await _repository.AddAsync(tblFunction);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TblFunctions>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TblFunctions> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<TblFunctions> UpdateAsync(TblFunctions tblFunction)
        {
            tblFunction.UpdatedDate = DateTime.Now;
            return await _repository.UpdateAsync(tblFunction);
        }
    }
}
