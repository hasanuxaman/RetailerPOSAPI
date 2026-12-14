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
    public class BillPaymentRequestService : IBillPaymentRequestService
    {
        private readonly IBillPaymentRequestRepository _repository;

        public BillPaymentRequestService(IBillPaymentRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<BillPaymentRequestDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<BillPaymentRequestDto> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<BillPaymentRequestDto> CreateAsync(BillPaymentRequestDto entity)
        {
            return await _repository.CreateAsync(entity);
        }

        public async Task<bool> UpdateAsync(BillPaymentRequestDto entity)
        {
            return await _repository.UpdateAsync(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
