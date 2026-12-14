using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsEntryController : ControllerBase
    {
        private readonly IProductsEntryService _productService;
        private readonly ICodeGeneratorService _codeGeneratorService;

        public ProductsEntryController(IProductsEntryService productService, ICodeGeneratorService codeGeneratorService)
        {
            _productService = productService;
            _codeGeneratorService = codeGeneratorService;
        }

        
        [HttpGet]
        [Route("GetProduct")]
        public async Task<IActionResult> GetProductAll()
        {
            try
            {
                var productsAll = await _productService.GetAllAsync();

                if (productsAll == null || !productsAll.Any())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "No products found.",
                        statuscode = 404,
                        data = (object)null
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Products retrieved successfully.",
                    statuscode = 200,
                    data = productsAll
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = $"An error occurred: {ex.Message}",
                    statuscode = 500,
                    data = (object)null
                });
            }
        }

        
        [HttpPost]
        [Route("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromBody] ProductItemDto product)
        {
            if (product == null)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: "Product cannot be null.",
                    statuscode: 400,
                    data: null
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            try
            {
                var Prefix = "PC";
                product.ProductCode = "PC";//await _codeGeneratorService.GenerateCodeAsync<TblProducts>(Prefix,"","");
                var createdProduct = await _productService.CreateProductAsync(product);

                var successResponse = ApiResponse.GenerateResponse(
                    success: true,
                    message: "Product created successfully.",
                    statuscode: 201,
                    data: createdProduct
                );

                return new ContentResult
                {
                    Content = successResponse,
                    ContentType = "application/json",
                    StatusCode = 201
                };
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: $"An error occurred: {ex.Message}",
                    statuscode: 500
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 500
                };
            }
        }

        
        [HttpGet]
        [Route("GetProductById")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null)
                {
                    var errorResponse = ApiResponse.GenerateResponse<object>(
                        success: false,
                        message: "Product not found.",
                        statuscode: 404,
                        data: null
                    );

                    return new ContentResult
                    {
                        Content = errorResponse,
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }

                var successResponse = ApiResponse.GenerateResponse(
                    success: true,
                    message: "Product retrieved successfully.",
                    statuscode: 200,
                    data: product
                );

                return new ContentResult
                {
                    Content = successResponse,
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: $"An error occurred: {ex.Message}",
                    statuscode: 500
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 500
                };
            }
        }

       
        [HttpPost]
        [Route("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductItemDto product)
        {
            if (product == null)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: "Product cannot be null.",
                    statuscode: 400,
                    data: null
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            try
            {
                var updatedProduct = await _productService.UpdateProductAsync(id, product);
                if (updatedProduct == null)
                {
                    var errorResponse = ApiResponse.GenerateResponse<object>(
                        success: false,
                        message: "Product not found.",
                        statuscode: 404,
                        data: null
                    );

                    return new ContentResult
                    {
                        Content = errorResponse,
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }

                var successResponse = ApiResponse.GenerateResponse(
                    success: true,
                    message: "Product updated successfully.",
                    statuscode: 200,
                    data: updatedProduct
                );

                return new ContentResult
                {
                    Content = successResponse,
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: $"An error occurred: {ex.Message}",
                    statuscode: 500
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 500
                };
            }
        }

        
        [HttpPost]
        [Route("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var success = await _productService.DeleteProductAsync(id);
                if (!success)
                {
                    var errorResponse = ApiResponse.GenerateResponse<object>(
                        success: false,
                        message: "Product not found.",
                        statuscode: 404,
                        data: null
                    );

                    return new ContentResult
                    {
                        Content = errorResponse,
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }

                var successResponse = ApiResponse.GenerateResponse<object>(
                    success: true,
                    message: "Product deleted successfully.",
                    statuscode: 200,
                    data: null
                );

                return new ContentResult
                {
                    Content = successResponse,
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                var errorResponse = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: $"An error occurred: {ex.Message}",
                    statuscode: 500,
                    data: null
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 500
                };
            }
        }
    }
}



