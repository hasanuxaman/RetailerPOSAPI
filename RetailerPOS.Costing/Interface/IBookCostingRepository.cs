using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Costing;

namespace AFP.Fusion.Costing.Interface
{
    public interface IBookCostingRepository
    {
        Task<MessageResponseModel> GetStartCostingBookInfo(string bookCode);
        Task<MessageResponseModel> CreateBookCosting(tblBookCostingDataDto costingData);
        Task<List<tblReadyForCostingBookDto>> GetCostingBookList(string? bookCode);
        Task<MessageResponseModel> GetBookCosting(string bookCode, string currentTab);
        //Task<MessageResponseModel> GetCostingCarryData(string bookCode, string currentTab);       
    }
}
