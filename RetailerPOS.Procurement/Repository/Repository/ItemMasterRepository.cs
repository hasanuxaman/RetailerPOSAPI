using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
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
    public class ItemMasterRepository : IItemMasterRepository
    {
        private readonly ALFGRPDB _context;

        public ItemMasterRepository(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ItemMasterDto>> GetAllAsync()
            => (IEnumerable<ItemMasterDto>)await _context.TblItemMaster.ToListAsync();

        public async Task<IEnumerable<CommonDDLModel>> GetAllDDLAsync()
        {
            return await _context.TblItemMaster
                .Select(item => new CommonDDLModel
                {
                    id = item.IntItemMasterId,
                    label = item.StrItemMasterName
                })
                .ToListAsync();
        }

        public async Task<ItemMasterDto> GetByIdAsync(int id)
        {
           var itemMaster=  await _context.TblItemMaster.Where(im=>im.IntItemMasterId==id).FirstOrDefaultAsync();
            return ToDto(itemMaster); 
            
        }
        public async Task AddAsync(ItemMasterDto itemMaster)
        {
            var itemMasters = ToEntity(itemMaster);
            await _context.TblItemMaster.AddAsync(itemMasters);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ItemMasterDto itemMaster)
        {
            var itemMasters = ToEntity(itemMaster);
            _context.TblItemMaster.Update(itemMasters);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.TblItemMaster.FindAsync(id);
            if (entity != null)
            {
                _context.TblItemMaster.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        public  TblItemMaster ToEntity( ItemMasterDto dto)
        {
            return new TblItemMaster
            {
                IntItemMasterId = dto.Id,
                IntReqositionFor = dto.intReqositionFor,
                StrItemMasterCode = dto.strItemMasterCode,
                StrItemMasterName = dto.strItemMasterName,
                StrDescription = dto.strDescription,
                //CreateDate = dto.CreateDate,
                UpdateBy = dto.UpdateBy,
                IsActive = dto.IsActive
            };
        }

        public  ItemMasterDto ToDto( TblItemMaster entity)
        {
            return new ItemMasterDto
            {
                Id = entity.IntItemMasterId,
                intReqositionFor = (int)entity.IntReqositionFor,
                strItemMasterCode = entity.StrItemMasterCode,
                strItemMasterName = entity.StrItemMasterName,
                strDescription = entity.StrDescription,
                //CreateBy = entity.CreateDate,
                //CreateDate = entity.CreateDate,
                UpdateBy = entity.UpdateBy,
                IsActive = entity.IsActive ?? false
            };
        }
    }
}
