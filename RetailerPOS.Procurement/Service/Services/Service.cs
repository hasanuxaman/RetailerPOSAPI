using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;


namespace AFP.Fusion.Procurment.Service.Services
{
    public class Service<TDto, TEntity> : IService<TDto, TEntity> where TEntity : class
    {
        private readonly IRepository<TEntity> _repository;
        private readonly Func<TEntity, TDto> _toDto;
        private readonly Func<TDto, TEntity> _toEntity;

        public Service(
            IRepository<TEntity> repository,
            Func<TEntity, TDto> toDto,
            Func<TDto, TEntity> toEntity)
        {
            _repository = repository;
            _toDto = toDto;
            _toEntity = toEntity;
        }

        public async Task<IEnumerable<TDto>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(_toDto);
        }

        public async Task<TDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? default : _toDto(entity);
        }

        public async Task<TDto> AddAsync(TEntity entity)
        {
            var addedEntity = await _repository.AddAsync(entity);
            return _toDto(addedEntity);
        }

        public async Task<TDto?> UpdateAsync(TEntity entity)
        {
            var updatedEntity = await _repository.UpdateAsync(entity);
            return updatedEntity == null ? default : _toDto(updatedEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TDto>> AddRangeAsync(int id, IEnumerable<TEntity> entities)
        {
            if (entities == null || !entities.Any())
                throw new ArgumentException("Entities collection cannot be null or empty.");

            var addedEntities = await _repository.AddRangeAsync(entities);

            return addedEntities.Select(entity => _toDto(entity));
        }

        
    }

}
