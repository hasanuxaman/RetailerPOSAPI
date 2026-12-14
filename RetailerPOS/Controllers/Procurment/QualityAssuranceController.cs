using AFP.DTOS.DTOs.Procurment;
using AFP.Fusion.Procurment.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
  
        public class QualityAssuranceController : ControllerBase
        {
            private readonly IQualityAssuranceService _qaservice;

            public QualityAssuranceController(IQualityAssuranceService service)
            {
                _qaservice = service;
            }

        [HttpPost]
        [Route("CreateQA")] 
        public async Task<IActionResult> CreateQA([FromBody] QualityAssuranceDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid data." });

            try
            {
                await _qaservice.AddAsync(dto);
                return Ok(new { message = "Quality assurance record created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the record.", error = ex.Message });
            }
        }


        [HttpPost]
            [Route("UpdateQualityAssurance")]
            public async Task<IActionResult> UpdateQualityAssurance([FromBody] QualityAssuranceDto dto)
            {
                if (dto == null)
                    return BadRequest(new { message = "Invalid data." });

                try
                {
                    await _qaservice.UpdateAsync(dto);
                    return Ok(new { message = "Quality assurance record processed successfully." });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
                }
            }

        
            [HttpGet]
            [Route("GetAllQA")]
            public async Task<IActionResult> GetAllQA()
            {
                try
                {
                    var records = await _qaservice.GetAllAsync();
                    return Ok(records);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
                }
            }


        [HttpGet]
        [Route("GetAllQAMyAndByDepartment")]
        public async Task<IActionResult> GetAllQAMyAndByDepartment(int UserId)
        {
            try
            {
                var records = await _qaservice.GetAllByDepartmentAsync(UserId);
                return Ok(records);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }


        [HttpGet]
            [Route("GetQAById")]
            public async Task<IActionResult> GetQAById(int id)
            {
                try
                {
                    var record = await _qaservice.GetByIdAsync(id);
                    if (record == null)
                        return NotFound(new { message = "Record not found." });

                    return Ok(record);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
                }
            }

        
            [HttpPost]
            [Route("DeleteQA")]
            public async Task<IActionResult> DeleteQA(int id)
            {
                try
                {
                    await _qaservice.DeleteAsync(id);
                    return Ok(new { message = "Quality assurance record deleted successfully." });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
                }
            }
        }

    
}
