using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcurementBillGenerateController : ControllerBase
    {
        private readonly IProcurementBillGenerateService _service;

        public ProcurementBillGenerateController(IProcurementBillGenerateService service)
        {
            _service = service;
        }

       
        [HttpGet]
        [Route("GetAllBill")]
        public async Task<ActionResult<IEnumerable<ProcurementBillGenerateDto>>> GetAllBill()
        {
            var result = await _service.GetAll();
            return Ok(result);
        }

        
        [HttpGet]
        [Route("GetBillById")]
        public async Task<ActionResult<ProcurementBillGenerateDto>> GetBillById(int id)
        {
            var result = await _service.GetById(id);
            if (result == null)
            {
                return NotFound($"No record found with ID {id}");
            }
            return Ok(result);
        }

        
        [HttpPost]
        [Route("AddProcurmentBill")]
        public async Task<IActionResult> AddProcurmentBill([FromBody] ProcurementBillGenerateDto entity)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _service.Add(entity);
            return Ok();
        }

        
        [HttpPost]
        [Route("UpdateProcurmentBill")]
        public async Task<IActionResult> UpdateProcurmentBill(int id, [FromBody] ProcurementBillGenerateDto entity)
        {
            if (id != entity.BillId)
            {
                return BadRequest("ID mismatch");
            }

            var existing = await _service.GetById(id);
            if (existing == null)
            {
                return NotFound($"No record found with ID {id}");
            }

            await _service.Update(entity);
            return NoContent();
        }

        
        [HttpPost]
        [Route("DeleteProcurmentBill")]
        public async Task<IActionResult> DeleteProcurmentBill(int id)
        {
            var existing = await _service.GetById(id);
            if (existing == null)
            {
                return NotFound($"No record found with ID {id}");
            }

            await _service.Delete(id);
            return NoContent();
        }
    }
}
