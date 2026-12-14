using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IBookMatterArchiveRepository
    {
        public Task<MessageResponseModel> SaveBookMatterArchive(tblBookMatterArchiveDto bookMatterArchive);
        public Task<List<tblGetArchiveBookFileDetaileDto>> GetArchiveBookFileDetails(string? bookCode, long? businessUnitId);
        public Task<List<tblGetMatterByBookCodeDto>> GetMatterByBookCode(string bookCode);
        public Task<MessageResponseModel> DeleteBookArchiveMatter(tblDeleteBookArchiveMatterDto deleteMatter);
    }
}
