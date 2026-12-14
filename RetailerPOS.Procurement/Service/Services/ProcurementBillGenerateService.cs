using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class ProcurementBillGenerateService : IProcurementBillGenerateService
    {
        private readonly IProcurementBillGenerateRepository _repository;

        public ProcurementBillGenerateService(IProcurementBillGenerateRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProcurementBillGenerateDto>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<ProcurementBillGenerateDto> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task Add(ProcurementBillGenerateDto entity)
        {
            await _repository.Add(entity);
        }

        public async Task Update(ProcurementBillGenerateDto entity)
        {
            await _repository.Update(entity);
        }

        public async Task Delete(int id)
        {
            await _repository.Delete(id);
        }
    }
}
