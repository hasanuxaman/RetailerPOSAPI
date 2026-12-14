using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AFP.Repository.IRepository.LogServiceRepository
{
    public class UserLogService : IUserLogService
    {
        private readonly ALFGRPDB _dbContext;
        
        public UserLogService(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<MessageResponseModel> CreateLog(LogModel logModel)
        {
            MessageResponseModel mes = new MessageResponseModel();

            TblUserLogs Log = new TblUserLogs
            {
                IntUserId = logModel.UpdatedBy,
                StrMessage = logModel.Message,
                StrJsonPayload = logModel.JsonPayload,
                StrActionType = logModel.ActionType,
                DteCreatedDate = DateTime.Now,
                IsActive = true
            };

            _dbContext.TblUserLogs.Add(Log);
            await _dbContext.SaveChangesAsync(); 

            if (Log != null) 
            {
                mes.message = "Successfully Log Created";
                mes.statuscode = 200;
            }
            else
            {
                mes.message = "Failed Log Creation";
                mes.statuscode = 400;
            }

            return mes;
        }
        public string UpdateDifference(dynamic Previous, dynamic New)
        {
            string res = string.Empty;

            Type type = Previous.GetType();

            foreach (PropertyInfo property in type.GetProperties())
            {
                object originalValue = property.GetValue(Previous, null);
                object newValue = property.GetValue(New, null);

                if (!object.Equals(originalValue, newValue))
                {
                    string? originalText = (originalValue != null) ? originalValue.ToString() : "[NULL]";
                    string? newText = (newValue != null) ? newValue.ToString() : "[NULL]";

                    res += $"{property.Name}: {originalText} Changed Into : {newText}\n";
                }
            }

            return res;
        }
        public async Task<List<tblGetUserLogs>> GetUserLogs(long userId)
        {
            try
            {
                List<tblGetUserLogs> logs = new List<tblGetUserLogs>();

                logs = await (from ul in _dbContext.TblUserLogs
                              where ul.IntUserId == userId
                              orderby ul.DteCreatedDate descending
                              select new tblGetUserLogs
                              {
                                  LogId = ul.IntLogId,
                                  Message = ul.StrMessage,
                                  //JsonPayload = ul.StrJsonPayload,
                                  ActionType = ul.StrActionType,
                                  CreatedDate = ul.DteCreatedDate
                              }).AsNoTracking().ToListAsync();

                return logs;

            }
            catch(Exception ex )
            {
                throw new Exception(ex.Message);
            }

        }
    }
}
