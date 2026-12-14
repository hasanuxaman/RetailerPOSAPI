using AFP.DATA.DbContexts.Models;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppFunctionController : ControllerBase
    {
        private readonly IAppFunctionsService _service;

        public AppFunctionController(IAppFunctionsService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAll()
        {

            var functions = await _service.GetAllAsync();
            return Ok(functions);
        }

        [HttpGet]
        [Route("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var function = await _service.GetByIdAsync(id);
            if (function == null)
                return NotFound();

            return Ok(function);
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create([FromBody] TblFunctions tblFunction)
        {
            if (tblFunction == null)
                return BadRequest();

            try
            {
                var createdFunction = await _service.CreateAsync(tblFunction);
                return CreatedAtAction(nameof(GetById), new { id = createdFunction.IntFunctionId }, createdFunction);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("Update")]
        public async Task<IActionResult> Update(int id, [FromBody] TblFunctions tblFunction)
        {
            if (tblFunction == null || tblFunction.IntFunctionId != id)
                return BadRequest();

            try
            {
                var updatedFunction = await _service.UpdateAsync(tblFunction);
                return Ok(updatedFunction);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}










