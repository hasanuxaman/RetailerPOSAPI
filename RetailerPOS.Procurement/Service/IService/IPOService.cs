using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IPOService
    {
        Task<IEnumerable<PurchaseOrderDto>> GetAllPOsAsync();
        Task<IEnumerable<PurchaseOrderDto>> GetMyAsync(int UserId);
        Task<VendorSupplierDtoForPO> GetAllVendorAsync(string CSCode);
        Task<PurchaseOrderDto> GetPOByIdAsync(int id);
        Task AddPOAsync(PurchaseOrderDto PO);
        Task UpdatePOAsync(PurchaseOrderDto PO);
        Task DeletePOAsync(int id);
    }
}
