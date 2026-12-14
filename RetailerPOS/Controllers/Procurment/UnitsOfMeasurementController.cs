using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitsOfMeasurementController : ControllerBase
    {
        private readonly IUnitOfMeasurementRepository _service;

        public UnitsOfMeasurementController(IUnitOfMeasurementRepository service)
        {
            _service = service;
        }

        
        [HttpGet]
        [Route("GetAllUOM")]
        public async Task<IActionResult> GetAllUOM()
        {
            var units = await _service.GetAllAsync();
            return Ok(units);
        }

        
        [HttpGet]
        [Route("GetByIdUOM")]
        public async Task<IActionResult> GetByIdUOM(int id)
        {
            var unit = await _service.GetByIdAsync(id);
            if (unit == null)
            {
                return NotFound();
            }
            return Ok(unit);
        }

        
        [HttpPost]
        [Route("CreateUOM")]
        public async Task<IActionResult> CreateUOM([FromBody] UnitOfMeasurementDto unit)
        {
            if (unit == null)
            {
                return BadRequest();
            }

            await _service.CreateAsync(unit);
            return Ok(new
            {
                success = true,
                message = "UOM created successfully.",
                statusCode = 201
            });
        }

       
        [HttpPost]
        [Route("UpdateUOM")]
        public async Task<IActionResult> UpdateUOM(int UOMId, [FromBody] UnitOfMeasurementDto unit)
        {
            if (UOMId == null)
            {
                return BadRequest();
            }

            await _service.UpdateAsync( UOMId, unit);
            return Ok(new
            {
                success = true,
                message = "UOM Update successfully.",
                statusCode = 201
            });
        }

       
        [HttpPost]
        [Route("DeleteUOM")]
        public async Task<IActionResult> DeleteUOM(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new
            {
                success = true,
                message = "UOM Deactive successfully.",
                statusCode = 201
            });
        }
    }
}

