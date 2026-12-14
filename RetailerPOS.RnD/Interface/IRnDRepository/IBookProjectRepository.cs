using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;

namespace AFP.Fusion.RnD.Interface.IRnDRepository
{
    public interface IBookProjectRepository
    {
        public Task<MessageResponseModel> CreateProject(tblCreateProjetDto project);
        public Task<MessageResponseModel> UpdateProject(tblCreateProjetDto project);
        public Task<MessageResponseModel> DeleteProject(SoftDeleteModel project);
        public Task<List<tblGetProjecListDto>> GetProjectList(long? projectId,long? businessUnitId,long? financialYearId);
    }
}
