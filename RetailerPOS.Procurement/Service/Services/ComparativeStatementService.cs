using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class ComparativeStatementService : IComparativeStatementService
    {
        private readonly IComparativeStatementRepository _repository;

        public ComparativeStatementService(IComparativeStatementRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ComparativeStatementDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<ComparativeStatementDto>> GetByCodeAsync(string CSCode)
        {
            return await _repository.GetByCodeAsync(CSCode);
        }

        public async Task<List<ComparativeStatementDto>> UpdateComparativeStatementAsync(string CSCode, List<ComparativeStatementDto> updateDto)
        {
            return await _repository.UpdateComparativeStatementAsync(CSCode , updateDto);
        }


        public async Task AddAsync(List<ComparativeStatementDto> statements)
        {
            
            await _repository.AddAsync(statements);
        }

        public async Task UpdateAsync(ComparativeStatementDto statement)
        {
            
            await _repository.UpdateAsync(statement);
        }

        public async Task DeleteAsync(int id)
        {
            
            await _repository.DeleteAsync(id);
        }

        public async Task<ComparativeStatementDto> GetCSByIdAsync(int CSId)
        {
            return await _repository.GetCSByIdAsync(CSId);
        }

        //public async Task<ComparativeStatementDto> GetRequsitionByID(int reqId)
        //{
        //    return await _repository.GetRequsitionByIdAsync(reqId);
        //}


    }
}
