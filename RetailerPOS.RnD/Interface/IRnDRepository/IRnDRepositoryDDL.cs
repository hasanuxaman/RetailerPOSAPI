using AFP.DTOS.DTOs.CommonDtos;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IRnDRepositoryDDL
    {
        public Task<List<CommonDDLModel>> GetBufferBookCodeDDL(string? bookCode,long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBusinessUnitByTypeIdDDL(long? sbuTypeId);
        public Task<List<CommonDDLModel>> GetBookOptionDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookModeDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetRnDSectionDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetProjectSeriesDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookCategoryDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookClassDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookTypeDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookGroupDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetYearDDL();
        public Task<List<CommonDDLModel>> GetSubjectDDL(long? businessUnitId);
        public Task<List<DropdownOptionModel>> GetPaperDDL();
        public Task<List<DropdownOptionModel>> GetVolumeDDL();
        public Task<List<DropdownOptionModel>> GetPartDDL();
        public Task<List<CommonDDLModel>> GetBonusCategoryDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetFinancialYearDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetSubProjectDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetCountryDDL(long? countryId);
        public Task<List<CommonDDLModel>> GetPublisherDDL(long? countryId, long? bookSourceId);
        public Task<List<CommonDDLModel>> GetBookSizeDDL();
        public Task<List<CommonDDLModel>> GetPaperSizeDDL();
        public Task<List<CommonDDLModel>> GetBookPlanTaskDDL(long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookPlanSubTaskDDL(long? businessUnitId, long? bookPlanTaskId);
        public Task<List<CommonDDLModel>> GetPauseReasonDDL();
        public Task<List<CommonDDLModel>> GetBookPlanUnitDDL();
        public Task<List<DropdownOptionModel>> GetAgreementIdDDL();
        public Task<List<DropdownOptionModel>> GetWorkOrderUserDDL(long? agreementId, long? businessUnitId);
        public Task<List<CommonDDLModel>> GetBookCoverDDL(string? type);
        public Task<List<CommonDDLModel>> GetBookBindingTypeDDL();
        public Task<List<CommonDDLModel>> GetBookSettingsDDL();
        public Task<List<DropdownOptionModel>> GetAllBookByParameters(string? bookCode, string? mainBookCode, long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId);
        public Task<List<CommonDDLModel>> GetWriterBillNoDDL(long? writerUserId, long? businessUnitId);
        public Task<List<CommonDDLModel>> GetWorkorderNoDDL(long? writerUserId, long? businessUnitId);
    }
}
