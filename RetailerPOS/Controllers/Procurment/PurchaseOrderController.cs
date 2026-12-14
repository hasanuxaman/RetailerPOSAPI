using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Service.IService;
using AFP.Fusion.Procurment.Service.Services;
using AFP.Repository.IRepository.IUserRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.X509.Qualified;
using System.IO;
using System.Numerics;

namespace ALF_Fusion.Controllers.Procurment
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IPOService _service;
        private readonly IComparativeStatementService _csService;
        private readonly ICodeGeneratorService _codeGeneratorService;
        private readonly IRequisitionService _requisitionservice;
        private static IUploderRepository _uploder = default!;

        public PurchaseOrderController(IPOService service, IComparativeStatementService csService, ICodeGeneratorService codeGeneratorService, IRequisitionService requisitionService, IUploderRepository uploder)
        {
            _service = service;
            _csService = csService;
            _codeGeneratorService = codeGeneratorService;
            _requisitionservice = requisitionService;
            _uploder = uploder;
        }

        [HttpGet]
        [Route("GetMyPOByUserId")]
        public async Task<IActionResult> GetMyPO( int UserId)
        {
            var vendors = await _service.GetMyAsync(UserId);
            return Ok(vendors);
        }

        [HttpGet]
        [Route("GetAllPO")]
        public async Task<IActionResult> GetAll()
        {
            var vendors = await _service.GetAllPOsAsync();
            return Ok(vendors);
        }

        [HttpGet]
        [Route("GetAllVendorByCSCode")]
        public async Task<IActionResult> GetAllVendorByCSCode(string CSCode)
        {
            var vendors = await _service.GetAllVendorAsync(CSCode);
            return Ok(vendors);
        }


        [HttpGet]
        [Route("GetPOById")]
        public async Task<IActionResult> GetPOById(int id)
        {
            var vendor = await _service.GetPOByIdAsync(id);
            if (vendor == null) return NotFound();
            return Ok(vendor);
        }

        [HttpPost]
        [Route("POFileUpload")]
        public async Task<IActionResult> POFileUpload([FromForm] POFileDto files)
        {
            if (files == null || files.POFile == null || files.POFile.Count == 0) 
            {
                return BadRequest(new { message = "No file provided or file is empty." });
            }

            try
            {
                var uploadResults = new List<object>();

                foreach (var file in files.POFile) 
                {
                    var singleFileDto = new POFileDto
                    {
                        POFile = new List<IFormFile> { file },
                        RequsitionId = files.RequsitionId
                    };

                    MessageResponseModel response = await ProcessFileUpload(singleFileDto);

                    if (response.success && response.data is List<object> fileDataList)
                    {
                        foreach (var fileData in fileDataList)
                        {
                            uploadResults.Add(fileData);
                        }
                    }
                    else
                    {
                        return BadRequest(new { message = response.message });
                    }
                }

                return Ok(new
                {
                    message = "Files uploaded successfully.",
                    statuscode = 200,
                    data = uploadResults
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "File upload failed.", error = ex.Message });
            }
        }
        private async Task<MessageResponseModel> ProcessFileUpload(POFileDto po)
        {
            if (po.POFile == null || po.POFile.Count == 0) 
            {
                return new MessageResponseModel
                {
                    success = false,
                    message = "Invalid file. Please provide a valid file for upload.",
                    statuscode = 400
                };
            }

            try
            {
               
                var requisitionDetails = await _requisitionservice.GetRequisitionByIdAsync(po.RequsitionId);
                var prefix = "PO";

                
                var CSCode = await _codeGeneratorService.GenerateCodeAsync<TblPurchaseOrder>(
                    prefix,
                    requisitionDetails.BusinessUnitName,
                    requisitionDetails.DepartmentName
                );

               
                string Path = "/Procurment/PurchaseOrder";
                string uploadPath = $"{Path}/{CSCode}".Replace(" ", "_");



                var uploadResults = new List<object>();

                foreach (var file in po.POFile)
                {

                    var fileUploaderDto = new tblFileUploaderDto

                    {
                        file = new List<IFormFile> { file },
                        UploadFileName = file.FileName,
                        UploadPath = uploadPath
                    };

                    return await _uploder.MatterArchiveUploader(fileUploaderDto);
                }

                return new MessageResponseModel
                {
                    success = true,
                    message = "File(s) uploaded successfully.",
                    statuscode = 200,
                    data = uploadResults
                };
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
        [Route("CreatePO")]
        public async Task<IActionResult> CreatePO(PurchaseOrderDto PO)
        {
            var prefix = "PO";
            var requisitionDetails = await _requisitionservice.GetRequisitionByIdAsync(PO.RequsitionId);
            PO.POCode = await _codeGeneratorService.GenerateCodeAsync<TblPurchaseOrder>(prefix, requisitionDetails.BusinessUnitName, requisitionDetails.DepartmentName);
            await _service.AddPOAsync(PO);
            return Ok(new
            {
                success = true,
                message = "PO created successfully.",
                statusCode = 201
            });
        }

        [HttpPost]
        [Route("UpdatePO")]
        public async Task<IActionResult> UpdatePO(int id, PurchaseOrderDto PO)
        {
            if (id ==null) return BadRequest("Invalid POID");
            await _service.UpdatePOAsync(PO);
            return NoContent();
        }

        [HttpPost]
        [Route("DeletePO")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeletePOAsync(id);
            return NoContent();
        }
    }
}
