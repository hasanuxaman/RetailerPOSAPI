using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IComparativeStatementRepository
    {
        Task<IEnumerable<ComparativeStatementDto>> GetAllAsync();
        Task<List<ComparativeStatementDto>> GetByCodeAsync(string CSCode);
        Task<List<ComparativeStatementDto>> UpdateComparativeStatementAsync(string CSCode, List<ComparativeStatementDto> updateDto);
        Task AddAsync(List<ComparativeStatementDto> statements);
        Task UpdateAsync(ComparativeStatementDto statement);
        Task DeleteAsync(int id);
        Task<ComparativeStatementDto> GetCSByIdAsync(int CSId);
        //Task<ComparativeStatementDto> GetRequsitionByIdAsync(int ReqId);
    }
}
