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
    public class QualityAssuranceService : IQualityAssuranceService
    {
        private readonly IQualityAssuranceRepository _repository;

        public QualityAssuranceService(IQualityAssuranceRepository repository)
        {
            _repository = repository;
        }

        public Task<IEnumerable<QualityAssuranceDto>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }
        Task<IEnumerable<QualityAssuranceDto>> GetAllByDepartmentAsync()
        {
            return _repository.GetAllAsync();
        }


        public Task<QualityAssuranceDto> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public Task AddAsync(QualityAssuranceDto qa)
        {
            return _repository.AddAsync(qa);
        }

        public Task UpdateAsync(QualityAssuranceDto qa)
        {
            return _repository.UpdateAsync(qa);
        }

        public Task DeleteAsync(int id)
        {
            return _repository.DeleteAsync(id);
        }

        Task<IEnumerable<QualityAssuranceDto>> IQualityAssuranceService.GetAllByDepartmentAsync(int UserId)
        {
            return _repository.GetAllByDepartmentAsync(UserId);
        }
    }
}
