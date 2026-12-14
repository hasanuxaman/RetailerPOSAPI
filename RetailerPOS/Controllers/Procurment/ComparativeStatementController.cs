
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using AFP.Repository.IRepository.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComparativeStatementController : ControllerBase
    {
        private readonly IComparativeStatementService _service;
        private readonly ICodeGeneratorService _codeGeneratorService;
        private readonly IRequisitionService _requisitionservice;
        private static IUploderRepository _uploder = default!;

        public ComparativeStatementController(IUploderRepository uploder, IComparativeStatementService service, ICodeGeneratorService codeGeneratorService, IRequisitionService requisitionService)
        {
            _service = service;
            _codeGeneratorService = codeGeneratorService;
            _requisitionservice = requisitionService;
            _uploder=uploder;
        }

        
        [HttpGet]
        public async Task<IEnumerable<ComparativeStatementDto>> GetAll()
        {
            return await _service.GetAllAsync();
        }

        [HttpGet]
        [Route("GetCSByCode")]
        public async Task<List<ComparativeStatementDto>> GetCSByCode(string CSCode)
        {
            return await _service.GetByCodeAsync(CSCode);
        }

        [HttpPut]
        [Route("UpdateCSByCode")]
        public async Task<IActionResult> UpdateComparativeStatement(string CSCode, [FromBody] List<ComparativeStatementDto> updateDtos)
        {
            if (updateDtos == null || !updateDtos.Any())
                return BadRequest("Invalid data provided.");

            var updatedStatements = await _service.UpdateComparativeStatementAsync(CSCode, updateDtos);

            if (updatedStatements == null || !updatedStatements.Any())
                return NotFound("No records found to update.");

            return Ok(new
            {
                success = true,
                message = "CS Updated successfully.",
                statusCode = 201
            });
        }


        [HttpPost]
        [Route("UploadCSFile")]
        public async Task<IActionResult> CSFileUpload([FromForm] CSFileDto files)
        {
            if (files == null || files.CSFile == null || !files.CSFile.Any())
            {
                return BadRequest(new { message = "No file provided or file is empty." });
            }

            try
            {
              
                var uploadResults = new List<object>();

                foreach (var file in files.CSFile)
                {
                    MessageResponseModel response = await ProcessFileUpload(file, files);

                    if (response.success)
                    {
                        uploadResults.Add(new
                        {
                            message = response.message,
                            uploadedFile = response.data
                        });
                    }
                    else
                    {
                        return BadRequest(new { message = response.message });
                    }
                }

                return Ok(new
                {
                    message = "Files uploaded successfully.",
                    results = uploadResults
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "File upload failed.", error = ex.Message });
            }
        }

        private async Task<MessageResponseModel> ProcessFileUpload(IFormFile file, CSFileDto cs)
        {
            if (file == null)
            {
                return new MessageResponseModel
                {
                    success = false,
                    message = "No file was provided for upload.",
                    statuscode = 400,
                    data = null
                };
            }

            try
            {
                
                var requisitionDetails = await _requisitionservice.GetRequisitionByIdAsync((int)cs.RequsitionId);
                var prefix = "CS";

                
                var CSCode = await _codeGeneratorService.GenerateCodeAsync<TblComparativeStatements>(
                    prefix,
                    requisitionDetails.BusinessUnitName,
                    requisitionDetails.DepartmentName
                );

                
                string path = "/Procurment/ComparativeStatement";
                string uploadPath = $"{path}/{CSCode}".Replace(" ", "_");

            
                var fileUploaderDto = new tblFileUploaderDto
                {
                    file = new List<IFormFile> { file }, 
                    UploadPath = uploadPath
                };

              
                return await _uploder.MatterArchiveUploader(fileUploaderDto);
            }
            catch (Exception ex)
            {
               

                return new MessageResponseModel
                {
                    success = false,
                    message = "An error occurred while processing the file upload.",
                    statuscode = 500,
                    data = ex.Message
                };
            }
        }

        [HttpPost]
        [Route("CreateComparativeStatementList")]
        public async Task<IActionResult> CreateComparativeStatementList([FromBody] ComparativeStatementRequestDto request)
        {
            if (request == null || request.ComparativeStatement == null || !request.ComparativeStatement.Any())
            {
                return BadRequest("Comparative Statement is null or empty.");
            }

            try
            {
                var prefix = "CS";
                var requisitionDetails = await _requisitionservice.GetRequisitionByIdAsync(request.ReqeuisitionId);
                if (requisitionDetails == null)
                {
                    return NotFound("Requisition not found.");
                }

                
                request.CSCode = await _codeGeneratorService.GenerateCodeAsync<TblComparativeStatementsMasterInfo>(
                    prefix,
                    requisitionDetails.BusinessUnitName,
                    requisitionDetails.DepartmentName
                );

                
                foreach (var statement in request.ComparativeStatement)
                {
                    statement.CsCode = request.CSCode;
                }

               
                await _service.AddAsync(request.ComparativeStatement);

                return Ok(new
                {
                    success = true,
                    message = "Comparative Statement created successfully.",
                    statusCode = 201
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

       

        [HttpPost]
        [Route("UpdateComparativeStatement")]
        public async Task<IActionResult> UpdateComparativeStatement([FromBody] ComparativeStatementDto statement)
        {
            await _service.UpdateAsync(statement);
            return NoContent();
        }


        [HttpPost]
        [Route("DeleteComparativeStatement")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}

