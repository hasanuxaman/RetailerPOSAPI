using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class GRNController : ControllerBase
    {
        private readonly IGRNService _service;

        public GRNController(IGRNService service)
        {
            _service = service;
        }

        
        [HttpPost]
        [Route("CreateGRN")]
        public async Task<IActionResult> CreateGRN([FromBody] GRNDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid payload." });

            await _service.CreateAsync(dto);
            return Ok(new { message = "GRN created successfully." });
        }

       

        [HttpPost]
        [Route("UpdateGRN")]
        public async Task<IActionResult> UpdateGRN([FromBody] GRNDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid payload." });

            await _service.UpdateAsync(dto);
            return Ok(new { message = "GRN updated successfully." });
        }
        [HttpGet]
        [Route("GetAllGRN")]
        public async Task<IActionResult> GetAllGRN() => Ok(await _service.GetAllAsync());

        [HttpGet]
        [Route("GetAllGRNToBill")]
        public async Task<IActionResult> GetAllGRNToBill() => Ok(await _service.GetAllGRNTOBillAsync());


        [HttpPost]
        [Route("GetGRNById")]
        public async Task<IActionResult> GetGRNById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result == null ? NotFound(new { message = "GRN not found." }) : Ok(result);
        }

        [HttpPost]
        [Route("DeleteGRN")]
        public async Task<IActionResult> DeleteGRN(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "GRN deleted successfully." });
        }
    }
}
