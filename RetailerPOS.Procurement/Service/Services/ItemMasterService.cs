using AFP.DTOS.DTOs.CommonDtos;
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
    public class ItemMasterService : IItemMasterService
    {
        private readonly IItemMasterRepository _repository;

        public ItemMasterService(IItemMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ItemMasterDto>> GetAllAsync()
            => await _repository.GetAllAsync();
        public Task<IEnumerable<CommonDDLModel>> GetAllDDLAsync() {  return _repository.GetAllDDLAsync(); }
        public async Task<ItemMasterDto> GetByIdAsync(int id)
            => await _repository.GetByIdAsync(id);

        public async Task AddAsync(ItemMasterDto dto)
        {
           
            await _repository.AddAsync(dto);
        }

        public async Task UpdateAsync(int id, ItemMasterDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
               
                await _repository.UpdateAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
            => await _repository.DeleteAsync(id);
    }

}
