using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;



namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcurementForController : ControllerBase
    {
        private readonly IService<TblProcurementType, TblProcurementType> _procurementTypeService;

        public ProcurementForController(IService<TblProcurementType, TblProcurementType> procurementTypeService)
        {
            _procurementTypeService = procurementTypeService;
        }

        
        [HttpGet]
        [Route("GetProcurementTypes")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetProcurementTypes()
        {
            var result = await _procurementTypeService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.ProcurementTypeId, label = x.ProcurementTypeName }));
        }

       
        [HttpPost]
        [Route("AddProcurementType")]
        public async Task<ActionResult<CommonDDLModel>> AddProcurementType([FromBody] TblProcurementType procurementType)
        {
            var added = await _procurementTypeService.AddAsync(procurementType);
            return CreatedAtAction(nameof(GetProcurementTypes), new { id = added.ProcurementTypeId }, new CommonDDLModel { id = added.ProcurementTypeId, label = added.ProcurementTypeName });
        }

       
        [HttpPost]
        [Route("UpdateProcurementType")]
        public async Task<ActionResult<CommonDDLModel>> UpdateProcurementType(int id, [FromBody] TblProcurementType procurementType)
        {
            procurementType.ProcurementTypeId = id;
            var updated = await _procurementTypeService.UpdateAsync(procurementType);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.ProcurementTypeId, label = updated.ProcurementTypeName });
        }

        
        [HttpPost]
        [Route("Delete/{id}")]
        public async Task<IActionResult> DeleteProcurementType(int id)
        {
            var deleted = await _procurementTypeService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}


