using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Repository.Repository;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace ALF_Fusion.Controllers.Procurment
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseRequisitionController : ControllerBase
    {
        private readonly IRequisitionService _service;
        private readonly ICodeGeneratorService _codeGeneratorService;

        public PurchaseRequisitionController(IRequisitionService service, ICodeGeneratorService codeGeneratorService)
        {
            _service = service;
            _codeGeneratorService = codeGeneratorService;
        }

       
        [HttpPost]
        [Route("CreateRequisition")]
        public async Task<IActionResult> CreateRequisition([FromBody] RequisitionDto requisition)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse.GenerateResponse<string>(false, "Invalid requisition data.", 400));

            try
            {
                requisition.RequisitionCode = await _codeGeneratorService.GenerateCodeAsync<TblRequisition>(requisition.Prefix,requisition.BusinessUnitName, requisition.DepartmentName);
                var createdRequisition = await _service.AddRequisitionAsync(requisition);

                return Ok(new
                {
                    success = true,
                    message = "Requisitions Create successfully.",
                    statuscode = 201,
                    data = createdRequisition
                });
                
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.GenerateResponse<string>(false, ex.Message, 400));
            }
        }

       
        [HttpGet("GetRequisitions")]
        public async Task<IActionResult> GetMyRequisitions([FromQuery] long userId)
        {
            try
            {
               
                var requisitions = await _service.GetMyRequisitionsAsync(userId);

              
                return Ok(new
                {
                    success = true,
                    message = "Requisitions retrieved successfully.",
                    statuscode = 200,
                    data = requisitions
                });
            }
            catch (Exception ex)
            {
                
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message,
                    statuscode = 400
                });
            }
        }


        [HttpGet]
        [Route("GetRequisitionByCode")]
        public async Task<IActionResult> GetRequisitionByCode(string RequisitionCode)
        {
            try
            {
                var requisition = await _service.GetRequisitionByCodeAsync(RequisitionCode);
                if (requisition == null)
                    return NotFound(ApiResponse.GenerateResponse<string>(false, "Requisition not found.", 404));

                return Ok(new
                {
                    success = true,
                    message = "Requisitions retrieved successfully.",
                    statuscode = 200,
                    data = requisition
                });

                
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.GenerateResponse<string>(false, ex.Message, 400));
            }
        }

        [HttpPost]
        [Route("UpdateRequisitionByCode")]
        public async Task<IActionResult> UpdateRequisition(string Code, [FromBody] RequisitionDto requisition)
        {
            if (Code != requisition.RequisitionCode)
                return BadRequest(ApiResponse.GenerateResponse<string>(false, "Requisition ID mismatch.", 400));

            if (!ModelState.IsValid)
                return BadRequest(ApiResponse.GenerateResponse<string>(false, "Invalid requisition data.", 400));

            try
            {
                await _service.UpdateRequisitionAsync(requisition);
                return Ok(ApiResponse.GenerateResponse<string>(true, "Requisition updated successfully.", 200));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.GenerateResponse<string>(false, ex.Message, 400));
            }
        }


        [HttpPost]
        [Route("DeleteRequisition/{id}")]
        public async Task<IActionResult> DeleteRequisition(int id)
        {
            try
            {
                await _service.DeleteRequisitionAsync(id);
                return Ok(ApiResponse.GenerateResponse<string>(true, "Requisition deleted successfully.", 200));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.GenerateResponse<string>(false, ex.Message, 400));
            }
        }
    }
}






