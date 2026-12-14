using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;



namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemGroupController : ControllerBase
    {
        private readonly IService<TblItemGroup, TblItemGroup> _itemGroupService;

        public ItemGroupController(IService<TblItemGroup, TblItemGroup> itemGroupService)
        {
            _itemGroupService = itemGroupService;
        }

       
        [HttpGet]
        [Route("GetItemGroups")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetItemGroups()
        {
            var result = await _itemGroupService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.ItemGroupId, label = x.ItemGroupName }));
        }

       
        [HttpPost]
        [Route("AddItemGroup")]
        public async Task<ActionResult<CommonDDLModel>> AddItemGroup([FromBody] TblItemGroup itemGroup)
        {
            var added = await _itemGroupService.AddAsync(itemGroup);
            return CreatedAtAction(nameof(GetItemGroups), new { id = added.ItemGroupId }, new CommonDDLModel { id = added.ItemGroupId, label = added.ItemGroupName });
        }

       
        [HttpPost]
        [Route("UpdateItemGroup")]
        public async Task<ActionResult<CommonDDLModel>> UpdateItemGroup(int id, [FromBody] TblItemGroup itemGroup)
        {
            itemGroup.ItemGroupId = id;
            var updated = await _itemGroupService.UpdateAsync(itemGroup);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.ItemGroupId, label = updated.ItemGroupName });
        }

        
        [HttpPost]
        [Route("DeleteItemGroup")]
        public async Task<IActionResult> DeleteItemGroup(int id)
        {
            var deleted = await _itemGroupService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}















