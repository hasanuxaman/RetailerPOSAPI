using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IBillPaymentRequestService
    {
        Task<IEnumerable<BillPaymentRequestDto>> GetAllAsync();
        Task<BillPaymentRequestDto> GetByIdAsync(int id);
        Task<BillPaymentRequestDto> CreateAsync(BillPaymentRequestDto entity);
        Task<bool> UpdateAsync(BillPaymentRequestDto entity);
        Task<bool> DeleteAsync(int id);
    }
}
