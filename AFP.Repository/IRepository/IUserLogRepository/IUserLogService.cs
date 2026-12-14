using AFP.DTOS.DTOs.CommonDtos;

namespace AFP.Repository.IRepository.IUserLogRepository
{
    public interface IUserLogService
    {
        public Task<MessageResponseModel> CreateLog(LogModel logModel);
        public string UpdateDifference(dynamic Previous, dynamic New);
        public Task<List<tblGetUserLogs>> GetUserLogs(long userId);

        //public Task<MessageHelperModel> GetAllLog(GetLogModel logModel);
        //public Task<MessageHelperModel> GetUserLog(GetLogModel logModel);
    }
}
