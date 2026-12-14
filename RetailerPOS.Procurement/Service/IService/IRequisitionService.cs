using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.IService
{
    public interface IRequisitionService
    {

     
        Task<RequisitionDto> AddRequisitionAsync(RequisitionDto requisition);
        Task<IEnumerable<RequisitionDto>> GetMyRequisitionsAsync(long UserId);
        //Task<IEnumerable<RequestForQutationDto>> GetMyRFQByIDAsync(long ID);
        //Task<IEnumerable<RequisitionDto>> GetMyRFQAsync(long UserId);
        Task<RequisitionDetailsDto> GetRequisitionByCodeAsync(string id);
        Task<RequisitionDto> GetRequisitionByIdAsync(int RequisitionId);
        Task<List<CommonDDLModel>> DDLGetRequisitionForRFQ();
        Task<List<CommonDDLModel>> DDLGetVendorForRFQ();
        Task UpdateRequisitionAsync(RequisitionDto requisition);
        Task DeleteRequisitionAsync(int id);
    }
}
