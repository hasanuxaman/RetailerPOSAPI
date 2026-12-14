using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IPORepository
    {
        Task<IEnumerable<PurchaseOrderDto>> GetMyAsync(int UserId);
        Task<VendorSupplierDtoForPO> GetAllVendorAsync(string CSCode);
        Task<IEnumerable<PurchaseOrderDto>> GetAllAsync();
        Task<PurchaseOrderDto> GetByIdAsync(int id);
        Task AddAsync(PurchaseOrderDto vendor);
        Task UpdateAsync(PurchaseOrderDto vendor);
        Task DeleteAsync(int id);
    }
}
