using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IComparativeStatementFileRepository
    {

        Task<IEnumerable<ComparativeStatementFileDto>> GetByStatementIdAsync(int statementId);
        Task AddAsync(ComparativeStatementFileDto file);
        Task DeleteByStatementIdAsync(int statementId);
    }
}
