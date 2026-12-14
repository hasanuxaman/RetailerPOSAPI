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
    public class GRNService : IGRNService
    {
        private readonly IGRNRepository _repository;

        public GRNService(IGRNRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(GRNDto grn) => await _repository.CreateAsync(grn);

        public async Task UpdateAsync(GRNDto grn) => await _repository.UpdateAsync(grn);

        public async Task<IEnumerable<GRNDto>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<IEnumerable<GRNToBillDto?>> GetAllGRNTOBillAsync() => await _repository.GetAllGRNTOBillAsync();
        public async Task<GRNDto> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}
