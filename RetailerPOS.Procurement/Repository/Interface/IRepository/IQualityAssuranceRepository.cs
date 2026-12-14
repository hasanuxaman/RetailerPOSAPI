using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IQualityAssuranceRepository
    {
        Task<IEnumerable<QualityAssuranceDto>> GetAllAsync();
        Task<IEnumerable<QualityAssuranceDto>> GetAllByDepartmentAsync(int UserId);
        Task<QualityAssuranceDto> GetByIdAsync(int id);
        Task AddAsync(QualityAssuranceDto qa);
        Task UpdateAsync(QualityAssuranceDto qa);
        Task DeleteAsync(int id);
    }
}
