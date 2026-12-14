using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommonDropdownController : ControllerBase
    {
        private readonly ICommonDropdownListRepository _service;

        public CommonDropdownController(ICommonDropdownListRepository service)
        {
            _service = service;
        }

        [HttpGet("GetCommonDropdownList")]
        public async Task<IActionResult> GetCommonDropdownList()
        {
            try
            {
                var result = await _service.GetCommonDropdownDataAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }
    }
}
