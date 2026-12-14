using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class UnitOfMeasurementRepository : IUnitOfMeasurementRepository
    {
        private readonly ALFGRPDB _context;

        public UnitOfMeasurementRepository(ALFGRPDB context)
        {
            _context = context;
        }

        // Get all units with manual mapping to DTO
        public async Task<List<UnitOfMeasurementDto>> GetAllAsync()
        {
            var units = await _context.TblUnitOfMeasurement.ToListAsync();

            // Manual mapping to DTO
            return units.Select(unit => new UnitOfMeasurementDto
            {
                UOMId = unit.Id,
                UOMName = unit.Name,
                Type=unit.Type,
                //Abbreviation = unit.Abbreviation,
                Description = unit.Description,
               
            }).ToList();
        }

        // Get a single unit by ID with manual mapping to DTO
        public async Task<UnitOfMeasurementDto> GetByIdAsync(int id)
        {
            var unit = await _context.TblUnitOfMeasurement.FindAsync(id);
            if (unit == null) return null;

            // Manual mapping to DTO
            return new UnitOfMeasurementDto
            {
                UOMId = unit.Id,
                UOMName = unit.Name,
                //Abbreviation = unit.Abbreviation,
                Description = unit.Description,
                Type = unit.Type
            };
        }

        // Create a new unit (mapping from DTO to Entity)
        public async Task CreateAsync(UnitOfMeasurementDto unitDto)
        {
            var unit = new TblUnitOfMeasurement
            {
                Name = unitDto.UOMName,
                //Abbreviation = unitDto.Abbreviation,
                Description = unitDto.Description,
                Type = unitDto.Type,
            };

            _context.TblUnitOfMeasurement.Add(unit);
            await _context.SaveChangesAsync();
        }

        // Update an existing unit (mapping from DTO to Entity)
        public async Task UpdateAsync(int UomId, UnitOfMeasurementDto unitDto)
        {
            var unit = await _context.TblUnitOfMeasurement
                         .Where(u => u.Id == UomId)
                         .FirstOrDefaultAsync();
            if (unit == null) throw new Exception("Unit not found");

            unit.Name = unitDto.UOMName;
           // unit.Abbreviation = unitDto.Abbreviation;
            unit.Description = unitDto.Description;
            unit.Type = unitDto.Type;

            _context.TblUnitOfMeasurement.Update(unit);
            await _context.SaveChangesAsync();
        }

        // Delete a unit by ID
        public async Task DeleteAsync(int id)
        {
            var unit = await _context.TblUnitOfMeasurement.FindAsync(id);
            if (unit != null)
            {
                _context.TblUnitOfMeasurement.Remove(unit);
                await _context.SaveChangesAsync();
            }
        }
    }
}
