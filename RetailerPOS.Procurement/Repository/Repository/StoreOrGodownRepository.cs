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
    public class StoreOrGodownRepository : IStoreOrGodownRepository
    {
        private readonly ALFGRPDB _context;
        private readonly IStoreOrGodownApprovalRepository _storeOrGodownApprovalRepository;

        public StoreOrGodownRepository(ALFGRPDB context, IStoreOrGodownApprovalRepository storeOrGodownApprovalRepository)
        {
            _context = context;
            _storeOrGodownApprovalRepository = storeOrGodownApprovalRepository;
        }

        public async Task<IEnumerable<StoreOrGodownDto>> GetAllAsync()
        {
            return await _context.TblStoreOrGodown
                                 .Select(s => new StoreOrGodownDto
                                 {
                                     StoreOrGodownId = s.IntStoreOrGodownId,
                                     StoreCode = s.StrStoreCode,
                                     StoreName = s.StrStoreName,
                                     
                                 })
                                 .ToListAsync();
        }

        public async Task<StoreOrGodownDto> GetByIdAsync(int id)
        {
            var store = await _context.TblStoreOrGodown.FindAsync(id);
            if (store == null) return null;

            return new StoreOrGodownDto
            {
                StoreOrGodownId = store.IntStoreOrGodownId,
                StoreCode = store.StrStoreCode,
                StoreName = store.StrStoreName,
                
            };
        }

        public async Task<int> AddAsync(StoreOrGodownDto storeOrGodown)
        {
            
            var entity = ToEntity(storeOrGodown);
            _context.TblStoreOrGodown.Add(entity);

           
            int result = await _context.SaveChangesAsync();

            
            if (result > 0)
            {
                switch (storeOrGodown.RequsitionTypeId)
                {
                    case 1:
                        await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F115", entity);
                        break;
                    case 2:
                        await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F116", entity);
                        break;
                    case 3:
                        await _storeOrGodownApprovalRepository.CreateStoreApprovalFlow("F117", entity);
                        break;
                    default:
                        throw new InvalidOperationException("Invalid RequisitionTypeId.");
                }
            }

            return result;
        }

        public async Task<int> UpdateAsync(StoreOrGodownDto storeOrGodown)
        {
            var entity = await _context.TblStoreOrGodown.FindAsync(storeOrGodown.StoreOrGodownId);
            if (entity == null) return 0;

            entity.StrStoreCode = storeOrGodown.StoreCode;
            entity.StrStoreName = storeOrGodown.StoreName;
            entity.IntBusinessUnit = storeOrGodown.BusinessUnit;
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(int id)
        {
            var entity = await _context.TblStoreOrGodown.FindAsync(id);
            if (entity == null) return 0;

            _context.TblStoreOrGodown.Remove(entity);
            return await _context.SaveChangesAsync();
        }


        public  TblStoreOrGodown ToEntity(StoreOrGodownDto dto)
        {
            if (dto == null) return null;

            return new TblStoreOrGodown
            {
                IntStoreOrGodownId = dto.StoreOrGodownId ?? 0,
                StrStoreCode = dto.StoreCode,
                StrStoreName = dto.StoreName,
                StrStoreAddress = dto.StoreAddress,
                IntBusinessUnit = dto.BusinessUnit,
                StrStoreType = dto.StoreType,
                IntRequsitionTypeId = dto.RequsitionTypeId,
                StrStoreArea = dto.StoreArea,
                StrDescription = dto.Description,
                CreateDate =DateTime.Now,
                IntCreateBy = dto.UpdateBy,
                UpdateDate = DateTime.Now,
                UpdateBy = dto.UpdateBy,
                IsActive=true,
                ProductCode=dto.ProductCode,
                ProductId=dto.ProductId,
                CurrentStock=dto.CurrentStock
            };
        }

        // Map from Entity to DTO
        public  StoreOrGodownDto ToDto(TblStoreOrGodown entity, string? businessUnitName = null, string? departmentName = null)
        {
            if (entity == null) return null;

            return new StoreOrGodownDto
            {
                StoreOrGodownId = entity.IntStoreOrGodownId,
                StoreCode = entity.StrStoreCode,
                StoreName = entity.StrStoreName,
                StoreAddress = entity.StrStoreAddress,
                BusinessUnit = entity.IntBusinessUnit,
                StoreType = entity.StrStoreType,
                RequsitionTypeId = entity.IntRequsitionTypeId,
                StoreArea = entity.StrStoreArea,
                Description = entity.StrDescription,
                //CreateDate = entity.CreateDate,
                //CreateBy = entity.IntCreateBy,
                //UpdateDate = entity.UpdateDate,
                UpdateBy = entity.UpdateBy,
                BusinessUnitName = businessUnitName,
                DepartmentName = departmentName
            };
        }
    }
}
