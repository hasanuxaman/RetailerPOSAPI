using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarketplaceController : ControllerBase
    {
        private readonly IService<TblMarketplace, TblMarketplace> _marketplaceService;

        public MarketplaceController(IService<TblMarketplace, TblMarketplace> marketplaceService)
        {
            _marketplaceService = marketplaceService;
        }

       
        [HttpGet]
        [Route("GetMarketplaces")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetMarketplaces()
        {
            var result = await _marketplaceService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.MarketplaceId, label = x.MarketPalceName }));
        }

      
        [HttpPost]
        [Route("AddMarketplace")]
        public async Task<ActionResult<CommonDDLModel>> AddMarketplace([FromBody] TblMarketplace marketplace)
        {
            var added = await _marketplaceService.AddAsync(marketplace);
            return CreatedAtAction(nameof(GetMarketplaces), new { id = added.MarketplaceId }, new CommonDDLModel { id = added.MarketplaceId, label = added.MarketPalceName });
        }

       
        [HttpPost]
        [Route("UpdateMarketplace")]
        public async Task<ActionResult<CommonDDLModel>> UpdateMarketplace(int id, [FromBody] TblMarketplace marketplace)
        {
            marketplace.MarketplaceId = id;
            var updated = await _marketplaceService.UpdateAsync(marketplace);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.MarketplaceId, label = updated.MarketPalceName });
        }

        
        [HttpPost]
        [Route("DeleteMarketplace")]
        public async Task<IActionResult> DeleteMarketplace(int id)
        {
            var deleted = await _marketplaceService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}









