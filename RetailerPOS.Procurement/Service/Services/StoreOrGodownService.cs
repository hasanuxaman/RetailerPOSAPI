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
    public class StoreOrGodownService : IStoreOrGodownService
    {
        private readonly IStoreOrGodownRepository _repository;

        public StoreOrGodownService(IStoreOrGodownRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<StoreOrGodownDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<StoreOrGodownDto> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<int> AddAsync(StoreOrGodownDto storeOrGodown)
        {
            return await _repository.AddAsync(storeOrGodown);
        }

        public async Task<int> UpdateAsync(StoreOrGodownDto storeOrGodown)
        {
            return await _repository.UpdateAsync(storeOrGodown);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
