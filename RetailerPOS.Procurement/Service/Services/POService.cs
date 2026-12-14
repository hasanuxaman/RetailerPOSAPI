using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class POService : IPOService
    {
        private readonly IPORepository _repository;

        public POService(IPORepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PurchaseOrderDto>> GetMyAsync(int UserId)
        {
            return await _repository.GetMyAsync(UserId);
        }
        public async Task<IEnumerable<PurchaseOrderDto>> GetAllPOsAsync( )
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PurchaseOrderDto> GetPOByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddPOAsync(PurchaseOrderDto PO)
        {
            await _repository.AddAsync(PO);
        }

        public async Task UpdatePOAsync(PurchaseOrderDto PO)
        {
            await _repository.UpdateAsync(PO);
        }

        public async Task DeletePOAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<VendorSupplierDtoForPO> GetAllVendorAsync(string CSCode)
        {
           return await _repository.GetAllVendorAsync(CSCode);
        }

       
    }
}
