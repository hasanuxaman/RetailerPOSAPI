using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IRFQService
    {
        Task<IEnumerable<RequestForQutationDto>> GetAllRFQsAsync();
        Task<RFQRequisitionDetailsDto?> GetRFQByIdAsync(int id);
        Task<List<object>> GetByUserIdAsync(long userId);
        Task<RequestForQutationDto> CreateRFQAsync(RequestForQutationDto rfq);
        Task<RequestForQutationDto> UpdateRFQAsync(RequestForQutationDto rfq, IEnumerable<int> vendorIds);
        //Task<bool> DeleteRFQAsync(int id);

        Task<List<PUrchaseRequsitionRQFListDto>> GetRFQHistoryAsync( int? depId, bool IsRFQCompleted, bool IsCSCompleted);
    }
}
