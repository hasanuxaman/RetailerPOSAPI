using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IProcurementBillGenerateRepository
    {

        Task<IEnumerable<ProcurementBillGenerateDto>> GetAll();
        Task<ProcurementBillGenerateDto> GetById(int id);
        Task Add(ProcurementBillGenerateDto entity);
        Task Update(ProcurementBillGenerateDto entity);
        Task Delete(int id);
    }
}
