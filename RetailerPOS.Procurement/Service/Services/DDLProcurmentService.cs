using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class DDLProcurmentService : IDDLProcurmentService
    {
        private readonly ALFGRPDB _context;

        public DDLProcurmentService(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TblProduct>> GetProductsAsync()
        {
            return await _context.TblProduct.ToListAsync();

            
        }

        public async Task<IEnumerable<TblBusinessTypes>> GetBusinessTypesAsync()
        {
            return await _context.TblBusinessTypes.ToListAsync();
        }

        public async Task<IEnumerable<TblMarketplace>> GetMarketplacesAsync()
        {
            return await _context.TblMarketplace.ToListAsync();
        }

        public async Task<IEnumerable<TblProcurementType>> GetProcurementTypesAsync()
        {
            return await _context.TblProcurementType.ToListAsync();
        }

        public async Task<IEnumerable<TblItemGroup>> GetItemGroupsAsync()
        {
            return await _context.TblItemGroup.ToListAsync();
        }

        public async Task<IEnumerable<TblItemCategory>> GetItemCategoriesAsync()
        {
            return await _context.TblItemCategory.ToListAsync();
        }
    }
}
