using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;


namespace ALF_Fusion.Controllers.Procurment
{
    [ApiController]
    [Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IService<TblProduct, TblProduct> _productService;

        public ProductController(IService<TblProduct, TblProduct> productService)
        {
            _productService = productService;
        }

        
        [HttpGet]
        [Microsoft.AspNetCore.Mvc.Route("GetProducts")]
        public async Task<ActionResult<IEnumerable<CommonDDLModel>>> GetProducts()
        {
            var result = await _productService.GetAllAsync();
            return Ok(result.Select(x => new CommonDDLModel { id = x.ProductId, label = x.StrProductName }));
        }

        
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("AddProduct")]
        public async Task<ActionResult<CommonDDLModel>> AddProduct([FromBody] TblProduct product)
        {
            var added = await _productService.AddAsync(product);
            return CreatedAtAction(nameof(GetProducts), new { id = added.ProductId }, new CommonDDLModel { id = added.ProductId, label = added.StrProductName });
        }

        
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("UpdateProduct/{id}")]
        public async Task<ActionResult<CommonDDLModel>> UpdateProduct(int id, [FromBody] TblProduct product)
        {
            product.ProductId = id;
            var updated = await _productService.UpdateAsync(product);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(new CommonDDLModel { id = updated.ProductId, label = updated.StrProductName });
        }

       
        [HttpPost]
        [Microsoft.AspNetCore.Mvc.Route("DeleteProduct/{id}")] 
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}


