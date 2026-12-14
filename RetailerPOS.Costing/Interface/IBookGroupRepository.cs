using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Costing;

namespace AFP.Fusion.Costing.Interface
{
    public interface IBookGroupRepository
    {
        Task<List<tblReadyForCostingBookDto>> GetReadyForCostingBook(string? bookCode);
        Task<MessageResponseModel> CreateCostingBookGroup(tblBookGroupDto bookGroupDto);
    }
}
