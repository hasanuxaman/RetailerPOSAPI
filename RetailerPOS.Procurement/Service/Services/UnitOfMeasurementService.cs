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
    public class UnitOfMeasurementService : IUnitOfMeasurementService
    {
        private readonly IUnitOfMeasurementRepository _unitOfMeasurementRepository;

        public UnitOfMeasurementService(IUnitOfMeasurementRepository unitOfMeasurementRepository)
        {
            _unitOfMeasurementRepository = unitOfMeasurementRepository;
        }
        
        public async Task CreateAsync(UnitOfMeasurementDto unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            await _unitOfMeasurementRepository.CreateAsync(unit);
        }

       
        public async Task DeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid unit ID", nameof(id));

            await _unitOfMeasurementRepository.DeleteAsync(id);
        }

        
        public async Task<List<UnitOfMeasurementDto>> GetAllAsync()
        {
            return await _unitOfMeasurementRepository.GetAllAsync();
          
        }

        
        public async Task<UnitOfMeasurementDto> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid unit ID", nameof(id));

            var unit = await _unitOfMeasurementRepository.GetByIdAsync(id);
            if (unit == null)
                throw new Exception($"Unit with ID {id} not found");

            return unit;
        }

       
        public async Task UpdateAsync(int UOMId, UnitOfMeasurementDto unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            var existingUnit = await _unitOfMeasurementRepository.GetByIdAsync(unit.UOMId);
            if (existingUnit == null)
                throw new Exception($"Unit with ID {unit.UOMId} not found");

            await _unitOfMeasurementRepository.UpdateAsync(UOMId, unit);
        }

        

       

        
    }
}
