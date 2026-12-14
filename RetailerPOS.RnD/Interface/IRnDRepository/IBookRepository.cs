using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;

namespace AFP.Fusion.User.Interface.RND
{
    public interface IBookRepository
    {
        public Task<MessageResponseModel> AddBookInfo(tblBookInfoBufferDto infoBuffer);
        public Task<List<tblGetAllBookInfoDto>> GetAllBookInfo(long? businessUnitId);
        public Task<List<tblGetBookInfoDto>> GetBookInfoByCode(string bookCode);
        public Task<List<tblGetBookInfoDto>> GetFinalBookInfoByCode(string bookCode);
        public Task<MessageResponseModel> UpdateBookInfo(tblBookInfoBufferDto updateBookInfoDto);
        public Task<List<DropdownOptionModel>> GetBookNameByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId, string? IsPasting);
        public Task<MessageResponseModel> CreateBookOption(tblBaseBookEntityDto editionType);
        public Task<MessageResponseModel> UpdateBookOption(tblBaseBookEntityDto editionType);
        public Task<MessageResponseModel> DeleteBookOption(tblBaseBookEntityDto editionType);
        public Task<List<tblBaseBookEntityDto>> GetBookOptionList();
        public Task<MessageResponseModel> CreateBookMode(tblBaseBookEntityDto bookMode);
        public Task<MessageResponseModel> UpdateBookMode(tblBaseBookEntityDto bookMode);
        public Task<MessageResponseModel> DeleteBookMode(tblBaseBookEntityDto bookMode);
        public Task<List<tblBaseBookEntityDto>> GetBookModeList();
        public Task<MessageResponseModel> CreateRnDSection(tblBaseBookEntityDto rndSection);
        public Task<MessageResponseModel> UpdateRnDSection(tblBaseBookEntityDto rndSection);
        public Task<MessageResponseModel> DeleteRnDSection(tblBaseBookEntityDto rndSection);
        public Task<List<tblBaseBookEntityDto>> GetRnDSectionList();

        public Task<MessageResponseModel> CreateBookCategory(tblBaseBookEntityDto bookCategory);
        public Task<MessageResponseModel> UpdateBookCategory(tblBaseBookEntityDto bookCategory);
        public Task<MessageResponseModel> DeleteBookCategory(tblBaseBookEntityDto bookCategory);
        public Task<List<tblBaseBookEntityDto>> GetBookCategoryList();

        public Task<MessageResponseModel> CreateBookClass(tblBaseBookEntityDto bookClass);
        public Task<MessageResponseModel> UpdateBookClass(tblBaseBookEntityDto bookClass);
        public Task<MessageResponseModel> DeleteBookClass(tblBaseBookEntityDto bookClass);
        public Task<List<tblBaseBookEntityDto>> GetBookClassList();

        public Task<MessageResponseModel> CreateBookType(tblBaseBookEntityDto bookType);
        public Task<MessageResponseModel> UpdateBookType(tblBaseBookEntityDto bookType);
        public Task<MessageResponseModel> DeleteBookType(tblBaseBookEntityDto bookType);
        public Task<List<tblBaseBookEntityDto>> GetBookTypeList();

        public Task<MessageResponseModel> CreateBookGroup(tblBaseBookEntityDto bookGroup);
        public Task<MessageResponseModel> UpdateBookGroup(tblBaseBookEntityDto bookGroup);
        public Task<MessageResponseModel> DeleteBookGroup(tblBaseBookEntityDto bookGroup);
        public Task<List<tblBaseBookEntityDto>> GetBookGroupList();

        public Task<MessageResponseModel> CreateBookSubject(tblBaseBookEntityDto bookSubject);
        public Task<MessageResponseModel> UpdateBookSubject(tblBaseBookEntityDto bookSubject);
        public Task<MessageResponseModel> DeleteBookSubject(tblBaseBookEntityDto bookSubject);
        public Task<List<tblBaseBookEntityDto>> GetBookSubjectList();

        public Task<MessageResponseModel> CreateBookPaper(tblBaseBookEntityDto paper);
        public Task<MessageResponseModel> UpdateBookPaper(tblBaseBookEntityDto paper);
        public Task<MessageResponseModel> DeleteBookPaper(tblBaseBookEntityDto paper);
        public Task<List<tblBaseBookEntityDto>> GetBookPaperList();

        public Task<MessageResponseModel> CreateBookVolume(tblBaseBookEntityDto volume);
        public Task<MessageResponseModel> UpdateBookVolume(tblBaseBookEntityDto volume);
        public Task<MessageResponseModel> DeleteBookVolume(tblBaseBookEntityDto volume);
        public Task<List<tblBaseBookEntityDto>> GetBookVolumeList();

        public Task<MessageResponseModel> CreateBookPart(tblBaseBookEntityDto bookPart);
        public Task<MessageResponseModel> UpdateBookPart(tblBaseBookEntityDto bookPart);
        public Task<MessageResponseModel> DeleteBookPart(tblBaseBookEntityDto bookPart);
        public Task<List<tblBaseBookEntityDto>> GetBookPartList();

        public Task<MessageResponseModel> CreateBonusCategory(tblBaseBookEntityDto bonus);
        public Task<MessageResponseModel> UpdateBonusCategory(tblBaseBookEntityDto bonus);
        public Task<MessageResponseModel> DeleteBonusCategory(tblBaseBookEntityDto bonus);
        public Task<List<tblBaseBookEntityDto>> GetBonusCategoryList();

        public Task<MessageResponseModel> CreateProjectSeries(tblBaseBookEntityDto projectSeries);
        public Task<MessageResponseModel> UpdateProjectSeries(tblBaseBookEntityDto projectSeries);
        public Task<MessageResponseModel> DeleteProjectSeries(tblBaseBookEntityDto projectSeries);
        public Task<List<tblBaseBookEntityDto>> GetProjectSeriesList();
    }
}
