using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using AFP.Fusion.Procurment.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.X509.Qualified;

namespace ALF_Fusion.Controllers.Procurment
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoreOrGodownController : ControllerBase
    {
        private readonly IStoreOrGodownService _service;
        private readonly IRequisitionService _requisitionservice;
        private readonly ICodeGeneratorService _codeGeneratorService;

        public StoreOrGodownController(IStoreOrGodownService service, IRequisitionService requisitionService, ICodeGeneratorService codeGeneratorService)
        {
            _service = service;
            _requisitionservice = requisitionService;
            _codeGeneratorService= codeGeneratorService;
        }

        
        [HttpGet]
        [Route("GetAllStores")]
        public async Task<IActionResult> GetAllStores()
        {
            var result = await _service.GetAllAsync();
            var response = ApiResponse.GenerateResponse(true, "Stores retrieved successfully", 200, result);
            return Ok(response);
        }

        
        [HttpGet]
        [Route("GetStoreById/{id}")]
        public async Task<IActionResult> GetStoreById([FromRoute] int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
            {
                var errorResponse = ApiResponse.GenerateResponse(false, "Store not found", 404, result);
                return NotFound(errorResponse);
            }

            var response = ApiResponse.GenerateResponse(true, "Store retrieved successfully", 200, result);
            return Ok(response);
        }

       
        [HttpPost]
        [Route("CreateStoreOrGodown")]
        public async Task<IActionResult> AddStore([FromBody] StoreOrGodownDto dto)
        {
           
            if (!ModelState.IsValid)
            {
                var validationErrors = ModelState.Values
                                                 .SelectMany(v => v.Errors)
                                                 .Select(e => e.ErrorMessage)
                                                 .ToList();

                var validationResponse = ApiResponse.GenerateResponse(
                    false,
                    "Validation failed",
                    400,
                    validationErrors
                );

                return BadRequest(validationResponse);
            }
            var prefix = "SC";
            //var requisitionDetails = await _requisitionservice.GetRequisitionByIdAsync((int)dto.RequsitionTypeId);
            dto.StoreCode = await _codeGeneratorService.GenerateCodeAsync<TblStoreOrGodown>(prefix, dto.BusinessUnitName, dto.DepartmentName);
            var result = await _service.AddAsync(dto);

            if (result > 0)
            {
                var successResponse = ApiResponse.GenerateResponse(
                    true,
                    "Store created successfully",
                    201,
                    new { id = result }
                );

                return CreatedAtAction(nameof(GetStoreById), new { id = result }, successResponse);
            }

            
            var errorResponse = ApiResponse.GenerateResponse(
                false,
                "Failed to create store",
                400,result
            );

            return BadRequest(errorResponse);
        }


        [HttpPost]
        [Route("UpdateStore/{id}")]
        public async Task<IActionResult> UpdateStore([FromRoute] int id, [FromBody] StoreOrGodownDto dto)
        {
            if (id != dto.StoreOrGodownId)
            {
                var errorResponse = ApiResponse.GenerateResponse(false, "Mismatched Store ID", 400, new { providedId = id, dtoId = dto.StoreOrGodownId });
                return BadRequest(errorResponse);
            }

            var result = await _service.UpdateAsync(dto);
            if (result > 0)
            {
                var successResponse = ApiResponse.GenerateResponse(true, "Store updated successfully", 200, new { id = dto.StoreOrGodownId });
                return Ok(successResponse);
            }

            var notFoundResponse = ApiResponse.GenerateResponse(false, "Store not found", 404, new { id = dto.StoreOrGodownId });
            return NotFound(notFoundResponse);
        }


        [HttpPost]
        [Route("DeleteStore/{id}")]
        public async Task<IActionResult> DeleteStore([FromRoute] int id)
        {
            var result = await _service.DeleteAsync(id);
            if (result > 0)
            {
                var response = ApiResponse.GenerateResponse(true, "Store deleted successfully", 204, result);
                return NoContent();
            }

            var notFoundResponse = ApiResponse.GenerateResponse(false, "Store not found", 404, result);
            return NotFound(notFoundResponse);
        }
    }
}
