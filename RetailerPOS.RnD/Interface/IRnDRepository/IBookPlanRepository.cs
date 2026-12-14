using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos.BookPlanDto;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IBookPlanRepository
    {
        public Task<List<CommonDDLModel>> GetPreFinalizeBookCode(string? bookCode, long? businessUnitId);
        public Task<List<CommonDDLModel>> GetTaskAssignUserList(long userId);
        public Task<MessageResponseModel> CreateBookPlan(tblCreateBookBookPlanHeaderDto bookPlan);
        public Task<MessageResponseModel> UpdateBookPlanTaskStatus(tblUpdateBookPlanTaskStatusDto bookPlanStatus);
        public Task<List<tblGetBookPlanTaskListDto>> GetBookPlanList(long? businessUnitId,long userId);
        public Task<List<tblGetBookPlanTaskListDto>> GetBookPlanHistoryList(long? businessUnitId, long userId);
        public Task<tblGetBookPlanTaskListDto> GetBookPlanByCode(string bookCode);
        public Task<List<tblSubTaskLogDto>> GetBookPlanTaskLogs(long BookPlanTaskId, string bookCode, long BookPlanRowId);
        public Task<List<CommonDDLModel>> GetSubTaskAssignUserList(long userId);
        public Task<List<tblGetSubTaskBookListDto>> GetSubTaskBookList(long userId);
        public Task<List<DropdownOptionModel>> GetSubTaskList(string bookCode, long userId);
        public Task<MessageResponseModel> CreateBookPlanSubTask(tblCreateBookPlanSubTaskDto bookPlanSubTask);
        public Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskList(long? businessUnitId, long userId);
        public Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskHistoryList(long? businessUnitId, long userId);
        public Task<List<tblGetBookPlanSubTaskDto>> GetBookPlanSubTaskByCode(string bookCode, long? userId);
        public Task<List<tblSubTaskLogDto>> GetSubTaskLogs(long bookPlanSubTaskId, string bookCode, long bookPlanRowSubTaskId);
        public Task<MessageResponseModel> UpdateSubTaskStatus(tblUpdateBookPlanSubTaskStatusDto subTaskStatus);
        public Task<List<tblGetBookAllTaskByCodeDto>> GetBookAllTaskByCode(string? bookCode, long? businessUnitId);
        public Task<List<DropdownOptionModel>> GetPlanBookListByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId);
        public Task<List<tblUserTask>> GetUserTaskBoardById(long userId);
    }
}
