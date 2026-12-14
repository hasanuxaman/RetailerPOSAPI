using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemMasterController : ControllerBase
    {
        private readonly IItemMasterService _service;

        public ItemMasterController(IItemMasterService service)
        {
            _service = service;
        }

        [HttpGet]
        [Route("GetAllItemMaster")]
        public async Task<IActionResult> GetAllItemMaster()
            => Ok(await _service.GetAllAsync());

        [HttpGet]
        [Route("GetItemMasterDDL")]
        public async Task<IActionResult> GetAllItemMasterDDL()
        {
          var DLl=  await _service.GetAllDDLAsync();
            return Ok(DLl);
         }

        [HttpGet]
        [Route("GetItemMasterById")]
        public async Task<IActionResult> GetItemMasterById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        [Route("CreateItemMaster")]
        public async Task<IActionResult> CreateItemMaster([FromBody] ItemMasterDto dto)
        {
            await _service.AddAsync(dto);
            return Ok(new
            {
                success = true,
                message = "Item Master created successfully.",
                statusCode = 201
            });

        }

        [HttpPost]
        [Route("UpdateItemMaster")]
        public async Task<IActionResult> UpdateItemMaster(int id, [FromBody] ItemMasterDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new
            {
                success = true,
                message = "Item Master created successfully.",
                statusCode = 201
            });
        }

        [HttpPost]
        [Route("DeleteItemMaster")]
        public async Task<IActionResult> DeleteItemMaster(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
