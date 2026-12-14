using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class RFQService : IRFQService
    {
        private readonly IRequestForQuotationRepository _rfqRepository;

        public RFQService(IRequestForQuotationRepository rfqRepository)
        {
            _rfqRepository = rfqRepository;
        }

        public async Task<RequestForQutationDto> CreateRFQAsync(RequestForQutationDto rfq)
        {
            return await _rfqRepository.CreateAsync(rfq);
        }

        //public async Task<bool> DeleteRFQAsync(int id)
        //{
        //    return await _rfqRepository.DeleteAsync(id);
        //}

        public async Task<IEnumerable<RequestForQutationDto>> GetAllRFQsAsync()
        {
            return await _rfqRepository.GetAllAsync();
        }

        public async Task<RFQRequisitionDetailsDto?> GetRFQByIdAsync(string rfqCode)
        {
            return await _rfqRepository.GetByIdAsync(rfqCode);
        }

        public async Task<RFQRequisitionDetailsDto?> GetRFQByIdAsync(int id)
        {
            return await _rfqRepository.GetByIdAsync(id);
        }

        public async Task<List<object>> GetByUserIdAsync(long userId)
        {
            return await _rfqRepository.GetByUserIdAsync(userId);
        }

        public async Task<List<PUrchaseRequsitionRQFListDto>> GetRFQHistoryAsync( int? DepId, bool IsRFQCompleted, bool IsCSCompleted)
        {
            return await _rfqRepository.GetRFQHistoryAsync(DepId, IsRFQCompleted, IsCSCompleted);
        }

        public async Task<bool> UpdateRFQAsync(RequestForQutationDto rfq)
        {
            return await _rfqRepository.UpdateAsync(rfq);
        }

        public Task<RequestForQutationDto> UpdateRFQAsync(RequestForQutationDto rfq, IEnumerable<int> vendorIds)
        {
            throw new NotImplementedException();
        }
    }
}
