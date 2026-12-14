using AFP.DTOS.DTOs.RnDDtos;

namespace AFP.OLD.ERP.IRepository
{
    public interface IOldERPBookRepository
    {
        Task ProcessAndSaveBookInfoAsync(tblBookInfoBufferDto bookInfo);
    }
}
