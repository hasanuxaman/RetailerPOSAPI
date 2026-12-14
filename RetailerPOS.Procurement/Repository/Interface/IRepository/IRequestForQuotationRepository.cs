using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IRequestForQuotationRepository
    {

        Task<RequestForQutationDto> CreateAsync(RequestForQutationDto dto);

        Task<IEnumerable<RequestForQutationDto>> GetAllAsync();
        Task<RFQRequisitionDetailsDto?> GetByIdAsync(string RFQCode);
        Task<RFQRequisitionDetailsDto?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(RequestForQutationDto dto);
        //Task<bool> DeleteAsync(int id);

        Task<List<object>> GetByUserIdAsync(long userId);

        Task<List<PUrchaseRequsitionRQFListDto>> GetRFQHistoryAsync( int? depId,bool IsRFQCompleted, bool IsCSCompleted);
    }
}
