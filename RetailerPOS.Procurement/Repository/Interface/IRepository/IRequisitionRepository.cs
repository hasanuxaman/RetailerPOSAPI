using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface IRequisitionRepository
    {
        
        Task<RequisitionDto> CreateRequisitionAsync(RequisitionDto requisition);
        Task<IEnumerable<RequisitionDto>> GetMyAllRequisitionsAsync(long UserId);
        Task<IEnumerable<RequisitionDto>> GetAllRequisitionsAsync();
        Task<RequisitionDetailsDto> GetRequisitionByCodeAsync(string RequisitionCode);
        Task<RequisitionDto> GetRequisitionByIdAsync(int RequisitionId);
        Task<List<CommonDDLModel>> DDLGetRequisitionForRFQ(); 
        Task<List<CommonDDLModel>> DDLGetVendorForRFQ(); 
        Task UpdateRequisitionAsync(RequisitionDto requisition);
        Task DeleteRequisitionAsync(int id);
    }
}
