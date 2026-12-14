using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Costing.Interface;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.Costing.Repository
{
    public class CostingRepositoryDDL : ICostingRepositoryDDL
    {
        private ALFGRPDB _dbContext;
        public CostingRepositoryDDL(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<CommonDDLModel>> GetCostingAttributesDDL(string attributeType, long? businessUnitId)
        {
            try
            {
                return await _dbContext.TblCostingAttribute
                    .AsNoTracking()
                    .Where(ca => ca.IsActive == true
                                 && ca.StrType == attributeType
                                 && (businessUnitId == null || businessUnitId == 0 || ca.IntBusinessUnitId == businessUnitId))
                    .Select(ca => new CommonDDLModel
                    {
                        id = ca.IntCostingAttributeId,
                        label = ca.NumAttribute.ToString()
                    })
                    .ToListAsync() ?? new List<CommonDDLModel>();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Dictionary<string, Dictionary<string, List<CommonDDLModel>>>> GetAllCostingAttributesDDL(long? businessUnitId)
        {
            try
            {
                // Define Pre-Production and Production attribute types
                var preProductionAttributes = new List<string>
                                            {
                                                "ComputerPhotocopy", "DesigningCover", "Editing", "InnerDesign",
                                                "LetterSetting", "Pasting", "ProofReading", "Writing"
                                            };

                var productionAttributes = new List<string>
                                            {
                                                "ComputerPhotocopy", "CoverPlate", "CoverPlateProcessing", "DesigningCover", "Editing", "InnerDesign",
                                                "InnerPlate1Color", "InnerPlate4Color", "InnerPlateProcessing1Color", "InnerPlateProcessing4Color",
                                                "LetterSetting", "PaperForFormaCarrying", "PaperForFormaMainContent", "Pasting", "PlateForForma4Color",
                                                "PlateForFormaBlack", "PlateProcessing4Color", "PlateProcessingBlack", "PrintingOfFormaBlack",
                                                "ProofReading", "Writing","Binding", "CoverCarrying", "CoverPaper", "CoverPaperCarrying", "CreasingOfCover",
                                                "InnerPaper", "InnerPaperCarrying", "LaminationOfCover", "MainForma4ColorPaper",
                                                "MainForma4ColorPaperCarrying", "NumberingOfCover", "PostaniPaper", "PostaniPaperCarrying",
                                                "PrintingOfCover4Color", "PrintingOfForma4Color", "PrintingOfInner1Color", "PrintingOfInner4Color","FinishedBooksCarrying"
                                            };

                // Fetch all relevant records in a single query (Pre-Production + Production)
                var records = await _dbContext.TblCostingAttribute
                    .AsNoTracking()
                    .Where(ca => ca.IsActive == true
                                 && (preProductionAttributes.Contains(ca.StrType) || productionAttributes.Contains(ca.StrType))
                                 && (businessUnitId == null || businessUnitId == 0 || ca.IntBusinessUnitId == businessUnitId))
                    .Select(ca => new
                    {
                        ca.StrType,
                        id = ca.IntCostingAttributeId,
                        label = ca.StrType == "LaminationOfCover"
                                ? ca.NumAttribute.ToString("F2")
                                : Math.Floor(ca.NumAttribute).ToString(),
                        stage = preProductionAttributes.Contains(ca.StrType) ? "PreProduction" : "Production"
                    })
                    .ToListAsync();

                // Group results by stage and then by attribute type
                var groupedResults = records
                    .GroupBy(ca => ca.stage)
                    .ToDictionary(
                        g => g.Key,
                        g => g
                            .GroupBy(ca => ca.StrType)
                            .ToDictionary(
                                gg => gg.Key,
                                gg => gg.Select(ca => new CommonDDLModel { id = ca.id, label = ca.label }).ToList()
                            )
                    );

                // Ensure that both Pre-Production and Production stages are included in the result, even if empty
                if (!groupedResults.ContainsKey("PreProduction"))
                {
                    groupedResults["PreProduction"] = new Dictionary<string, List<CommonDDLModel>>();
                }
                if (!groupedResults.ContainsKey("Production"))
                {
                    groupedResults["Production"] = new Dictionary<string, List<CommonDDLModel>>();
                }

                return groupedResults;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<CommonDDLModel>> GetPaperGsmByType(string? gsmType)
        {
            try
            {
                List<CommonDDLModel> result = new List<CommonDDLModel>();

                result = await (from bz in _dbContext.TblPaperGsm
                                where bz.IsActive == true
                                && (string.IsNullOrEmpty(gsmType) || bz.StrType.Trim().ToLower() == gsmType.Trim().ToLower())
                                orderby bz.IntPaperGsmId ascending
                                select new CommonDDLModel
                                {
                                    id = bz.IntPaperGsmId,
                                    label = bz.IntGsmValue.ToString(),
                                }).AsNoTracking().ToListAsync();

                if (!result.Any())
                    throw new Exception("Paper Gsm not found");

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
