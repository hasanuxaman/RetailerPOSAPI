using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessTypeController : ControllerBase
    {
        private readonly IService<TblBusinessTypes, TblBusinessTypes> _businessTypeService;

        public BusinessTypeController(IService<TblBusinessTypes, TblBusinessTypes> businessTypeService)
        {
            _businessTypeService = businessTypeService;
        }

      
        [HttpGet]
        [Route("GetBusinessTypes")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetBusinessTypes()
        {
            var result = await _businessTypeService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.BusinessTypeId, label = x.BusinessTypeName }));
        }

      
        [HttpPost]
        [Route("AddBusinessType")]
        public async Task<ActionResult<CommonDDLModel>> AddBusinessType([FromBody] TblBusinessTypes businessType)
        {
            var added = await _businessTypeService.AddAsync(businessType);
            return CreatedAtAction(nameof(GetBusinessTypes), new { id = added.BusinessTypeId },
                new CommonDDLModel { id = added.BusinessTypeId, label = added.BusinessTypeName });
        }

       
        [HttpPost]
        [Route("UpdateBusinessType/{id}")]
        public async Task<ActionResult<CommonDDLModel>> UpdateBusinessType(int id, [FromBody] TblBusinessTypes businessType)
        {
            businessType.BusinessTypeId = id;
            var updated = await _businessTypeService.UpdateAsync(businessType);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.BusinessTypeId, label = updated.BusinessTypeName });
        }

       
        [HttpPost]
        [Route("DeleteBusinessType/{id}")]
        public async Task<IActionResult> DeleteBusinessType(int id)
        {
            var deleted = await _businessTypeService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}

















