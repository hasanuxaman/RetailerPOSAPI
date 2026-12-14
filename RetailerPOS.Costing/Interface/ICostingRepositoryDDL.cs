using AFP.DTOS.DTOs.CommonDtos;

namespace AFP.Fusion.Costing.Interface
{
    public interface ICostingRepositoryDDL
    {
        Task<List<CommonDDLModel>> GetCostingAttributesDDL(string attributeType, long? businessUnitId);
        Task<Dictionary<string, Dictionary<string, List<CommonDDLModel>>>> GetAllCostingAttributesDDL(long? businessUnitId);
        Task<List<CommonDDLModel>> GetPaperGsmByType(string? gsmType);
    }
}
