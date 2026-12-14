using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos;

namespace AFP.Repository.IRepository.IUserRepository
{
    public interface IUploderRepository
    {
        public Task<MessageResponseModel> FileUploader(tblFileUploaderDto fileInfo);
        public Task<MessageResponseModel> MatterArchiveUploader(tblFileUploaderDto fileInfo);
       

    }
}
