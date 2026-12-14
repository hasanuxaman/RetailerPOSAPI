using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Service.Services
{
    public class RequisitionService : IRequisitionService
    {
        private readonly IRequisitionRepository _repository;
        private readonly IRequisitionRepository _requisitionRepository;

        public RequisitionService(IRequisitionRepository repository)
        {
            _repository = repository;
        }

        // CREATE
        public async Task<RequisitionDto> AddRequisitionAsync(RequisitionDto requisition)
        {
            return await _repository.CreateRequisitionAsync(requisition);
        }

        // READ ALL
        public async Task<IEnumerable<RequisitionDto>> GetMyRequisitionsAsync(long UserId )
        {
            return await _repository.GetMyAllRequisitionsAsync( UserId );
        }

        // READ BY ID
        public async Task<RequisitionDetailsDto> GetRequisitionByCodeAsync(string RequisitionCode)
        {
            return await _repository.GetRequisitionByCodeAsync(RequisitionCode);
        }

        public async Task<RequisitionDto> GetRequisitionByIdAsync(int RequisitionId)
        {
            return await _repository.GetRequisitionByIdAsync(RequisitionId);
        }
        public async Task<List<CommonDDLModel>> DDLGetRequisitionForRFQ()
        {
            return await _repository.DDLGetRequisitionForRFQ();
        }
        public async Task<List<CommonDDLModel>> DDLGetVendorForRFQ()
        {
            return await _repository.DDLGetVendorForRFQ();
        }

        // UPDATE
        public async Task UpdateRequisitionAsync(RequisitionDto requisition)
        {
            await _repository.UpdateRequisitionAsync(requisition);
        }

        // DELETE
        public async Task DeleteRequisitionAsync(int id)
        {
            await _repository.DeleteRequisitionAsync(id);
        }

        //public Task<IEnumerable<RequestForQutationDto>> GetMyRFQByIDAsync(long ID)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<IEnumerable<RequisitionDto>> GetMyRFQAsync(long UserId)
        //{
        //    throw new NotImplementedException();
        //}
        //public Task<IEnumerable<RequestForQutationDto>> GetMyRFQByIdAsync(long UserId)
        //{
        //    await _repository.DeleteRequisitionAsync(id);
        //}
    }
}
