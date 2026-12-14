using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;





namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemCategoryController : ControllerBase
    {
        private readonly IService<TblItemCategory, TblItemCategory> _itemCategoryService;

        public ItemCategoryController(IService<TblItemCategory, TblItemCategory> itemCategoryService)
        {
            _itemCategoryService = itemCategoryService;
        }

        
        [HttpGet]
        [Route("GetItemCategories")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetItemCategories()
        {
            var result = await _itemCategoryService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.ItemCategoryId, label = x.ItemCategoryName }));
        }

        
        [HttpPost]
        [Route("AddItemCategory")]
        public async Task<ActionResult<CommonDDLModel>> AddItemCategory([FromBody] TblItemCategory itemCategory)
        {
            var added = await _itemCategoryService.AddAsync(itemCategory);
            return CreatedAtAction(nameof(GetItemCategories), new { id = added.ItemCategoryId }, new CommonDDLModel { id = added.ItemCategoryId, label = added.ItemCategoryName });
        }

       
        [HttpPost]
        [Route("UpdateItemCategory")]
        public async Task<ActionResult<CommonDDLModel>> UpdateItemCategory(int id, [FromBody] TblItemCategory itemCategory)
        {
            itemCategory.ItemCategoryId = id;
            var updated = await _itemCategoryService.UpdateAsync(itemCategory);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.ItemCategoryId, label = updated.ItemCategoryName });
        }

        
        [HttpPost]
        [Route("DeleteItemCategory")]
        public async Task<IActionResult> DeleteItemCategory(int id)
        {
            var deleted = await _itemCategoryService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}






















