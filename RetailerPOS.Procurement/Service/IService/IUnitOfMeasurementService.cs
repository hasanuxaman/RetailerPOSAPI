using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IUnitOfMeasurementService
    {
        Task<List<UnitOfMeasurementDto>> GetAllAsync();
        Task<UnitOfMeasurementDto> GetByIdAsync(int id);
        Task CreateAsync(UnitOfMeasurementDto unit);
        Task UpdateAsync(int UOMId, UnitOfMeasurementDto unit);
        Task DeleteAsync(int id);
    }
}
