using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Costing;
using AFP.Fusion.Costing.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Costing
{
    [ApiController]
    [Route("api/[controller]")]
    public class CostingDDLController : ControllerBase
    {
        private static ICostingRepositoryDDL _costingDDL = default!;

        public CostingDDLController(ICostingRepositoryDDL costingRepositoryDDL)
        {
            _costingDDL = costingRepositoryDDL;
        }

        [HttpGet]
        [Route("GetCostingAttributesDDL")]
        public async Task<IActionResult> GetCostingAttributesDDL(string attributeType,long? businessUnitId)
        {
            try
            {
                var rusult = await _costingDDL.GetCostingAttributesDDL( attributeType, businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetAllCostingAttributesDDL")]
        public async Task<IActionResult> GetAllCostingAttributesDDL(long? businessUnitId)
        {
            try
            {
                var rusult = await _costingDDL.GetAllCostingAttributesDDL(businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetPaperGsmByType")]
        public async Task<IActionResult>GetPaperGsmByType(string? gsmType)
        {
            try
            {
                var rusult = await _costingDDL.GetPaperGsmByType(gsmType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
