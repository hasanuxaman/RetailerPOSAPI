using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.Procurment;
using AFP.DTOS.DTOs.UserDtos;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using AFP.Fusion.Procurment.Repository.Repository;
using AFP.Fusion.Procurment.Service.IService;
using AFP.Repository.IRepository.IUserRepository;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ALF_Fusion.Controllers.Procurment
{


    [ApiController]
    [Route("api/[controller]")]
    public class VendorSupplierController : ControllerBase
    {
        private readonly IVendorApprovallRepository _vendorApprovallRepository;
        private readonly IVendorSupplierService _vendorSupplierService;
        private readonly IContactPersonService _contactPersonService;
        private static IUploderRepository _uploder = default!;
        private readonly IService<TblVendSupplItemGroupDto, TblVendSupplItemGroupDto> _itemVendGroupService;
        private readonly IService<TblVendorSupItemMasterDto, TblVendorSupItemMasterDto> _itemVenMasterService;
        private readonly IService<TblVendSuppProductDto, TblVendSuppProductDto> _itemVenProdacService;
        private readonly IService<TblVendSupplItemCetagoryDto, TblVendSupplItemCetagoryDto> _itemVenCatoService;
        private readonly ICodeGeneratorService _codeGeneratorService;
        public VendorSupplierController(
        ICodeGeneratorService codeGeneratorService,
        IVendorSupplierService vendorSupplierService,
        IContactPersonService contactPersonService,
        IUploderRepository uploderRepository,
        IVendorApprovallRepository vendorApprovallRepository,
        IService<TblVendSupplItemGroupDto, TblVendSupplItemGroupDto> itemVendGroupService,
        IService<TblVendorSupItemMasterDto, TblVendorSupItemMasterDto> itemVenMasterService,
        IService<TblVendSuppProductDto, TblVendSuppProductDto> itemVenProdacService,
        IService<TblVendSupplItemCetagoryDto, TblVendSupplItemCetagoryDto> itemVenCatoService,

        IWebHostEnvironment environment)
        {
            _vendorSupplierService = vendorSupplierService ?? throw new ArgumentNullException(nameof(vendorSupplierService));
            _contactPersonService = contactPersonService;
            _itemVendGroupService = itemVendGroupService;
            _itemVenMasterService = itemVenMasterService;
            _itemVenProdacService = itemVenProdacService;
            _itemVenCatoService = itemVenCatoService;
            _vendorApprovallRepository = vendorApprovallRepository;
            _codeGeneratorService = codeGeneratorService;
            _uploder = uploderRepository;

        }


        [HttpPost]
        [Route("AddVendorSupplier")]
        public async Task<IActionResult> AddVendorSupplier([FromBody] VendorSupplierDto vendorSupplierDto)
        {
            if (!ModelState.IsValid)
            {
                var response = ApiResponse.GenerateResponse(
                    success: false,
                    message: "Invalid model state.",
                    statuscode: 400,
                    data: ModelState
                );

                return new ContentResult
                {
                    Content = response,
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            try
            {
               
                    var created = await _vendorSupplierService.AddAsync(vendorSupplierDto);
                

                await AddRelatedEntitiesAsync(vendorSupplierDto);

                if (vendorSupplierDto.ContactPersons?.Any() == true)
                {
                    foreach (var contactPerson in vendorSupplierDto.ContactPersons)
                    {
                        contactPerson.VendorSupplierCode = created.VendorCode;
                    }
                    await _contactPersonService.AddContactPersonsAsync(vendorSupplierDto.ContactPersons, created.VendorCode);
                }

                var successResponse = ApiResponse.GenerateResponse(
                    success: true,
                    message: "Vendor added successfully.",
                    statuscode: 201,
                    data: created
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
                var errorResponse = ApiResponse.GenerateResponse(
                    success: false,
                    message: "An unexpected error occurred while adding the vendor supplier.",
                    statuscode: 500,
                    data: new { Error = ex.Message }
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
        [Route("GetVendorSupplier")]
        public async Task<ActionResult<IEnumerable<VendorSupplierDto>>> GetAllVendorSuppliers()
        {
            var result = await _vendorSupplierService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet]
        [Route("GetVendorSupplierByVendorCode")]
        public async Task<ActionResult<VendorSupplierDto>> GetVendorSupplierByVendorCode(string? VendorCode)
        {
            var result = await _vendorSupplierService.GetByIdAsync(VendorCode);
            if (result == null)
                return NotFound(new { Message = "Vendor supplier not found" });

            return Ok(result);
        }



        [HttpPost]
        [Route("UpdateVendorSupplier")]
        public async Task<IActionResult> UpdateVendorSupplier(string vendorCode, [FromBody] VendorSupplierDto supplierDto)
        {
            if (!ModelState.IsValid)
            {
                var response = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: "Invalid model state.",
                    statuscode: 400,
                    data: ModelState
                );

                return new ContentResult
                {
                    Content = response,
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            try
            {
                var result = await _vendorSupplierService.UpdateAsync(vendorCode, supplierDto);
                if (result == null)
                {
                    var notFoundResponse = ApiResponse.GenerateResponse<object>(
                        success: false,
                        message: "Vendor supplier not found.",
                        statuscode: 404,
                        data: null
                    );

                    return new ContentResult
                    {
                        Content = notFoundResponse,
                        ContentType = "application/json",
                        StatusCode = 404
                    };
                }

                var successResponse = ApiResponse.GenerateResponse<VendorSupplierDto>(
                    success: true,
                    message: "Vendor supplier updated successfully.",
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
                    message: ex.Message.Contains("already exists")
                        ? ex.Message
                        : "An unexpected error occurred while updating the vendor supplier.",
                    statuscode: ex.Message.Contains("already exists") ? 409 : 500,
                    data: null
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = ex.Message.Contains("already exists") ? 409 : 500
                };
            }
        }


     


        [HttpPost]
        [Route("ApprovalProcessVendor")]
        public async Task<IActionResult> ApprovalProcessVendor(tblApprovalProcessDto Info)
        {
            try
            {
                var rusult = await _vendorApprovallRepository.ApprovalProcessVendorInfo(Info);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

       

        private ActionResult HandleErrorResponse(string message, Exception ex)
        {
            return StatusCode(500, new
            {
                Message = message,
                Details = ex.Message,
                StackTrace = ex.StackTrace 
            });
        }
        [HttpPost]
        [Route("UploadVendorSupplierFile")]
        public async Task<ActionResult<VendorSupplierFileUploaderDto>> FileUpload([FromForm] VendorSupplierFileUploaderDto fileDto)
        {
            if (!ModelState.IsValid)
            {
                var response = ApiResponse.GenerateResponse<object>(
                    success: false,
                    message: "Invalid model state.",
                    statuscode: 400,
                    data: null
                );

                return new ContentResult
                {
                    Content = response,
                    ContentType = "application/json",
                    StatusCode = 400
                };
            }

            try
            {
                
                var vendorCode =await GenerateVendorCode(fileDto);
                
                if (await _vendorSupplierService.IsVendorCodeExistsAsync(vendorCode))
                {
                    var response = ApiResponse.GenerateResponse<object>(
                        success: false,
                        message: "Vendor code already exists.",
                        statuscode: 400,
                        data: null
                    );

                    return new ContentResult
                    {
                        Content = response,
                        ContentType = "application/json",
                        StatusCode = 400
                    };
                }

                

                await HandleFileUploads(fileDto, vendorCode);

               
                var successResponse = ApiResponse.GenerateResponse<object>(
                    success: true,
                    message: "Files uploaded successfully",
                    statuscode: 200,
                    data: vendorCode 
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
                    message: "An unexpected error occurred during file upload.",
                    statuscode: 500,
                    data: new { Error = ex.Message }
                );

                return new ContentResult
                {
                    Content = errorResponse,
                    ContentType = "application/json",
                    StatusCode = 500
                };
            }
        }



        private (bool IsValid, string Message) ValidateFiles(VendorSupplierFileUploaderDto fileDto)
        {
            if (fileDto.IsVendor)
            {
                if (fileDto.UploadContractFile == null || !fileDto.UploadContractFile.Any())
                    return (false, "No Contract File provided. Please send at least one file.");
                
            }
            

            return (true, string.Empty);
        }

        public class FileUploadData
        {
            public string UploadedFilePath { get; set; }
        }
        private async Task HandleFileUploads(VendorSupplierFileUploaderDto fileDto, string vendorCode)
        {
            MessageResponseModel Response;
            string uploadPath = "";

           
            if (fileDto.UploadContractFile?.Any() == true)
            {
                Response = await ProcessFileUpload(fileDto.UploadContractFile, fileDto, vendorCode);
                if (!Response.success)
                    throw new Exception("Failed to upload contract file.");

                uploadPath = ExtractUploadedFilePath(Response.data);
                if (string.IsNullOrEmpty(uploadPath))
                    throw new Exception("UploadedFilePath not found in contract file response data.");

                await _vendorSupplierService.AddRangePathContracAsync(vendorCode, uploadPath, fileDto);
            }

           
            if (fileDto.UploadTradelicenceFile?.Any() == true)
            {
                Response = await ProcessFileUpload(fileDto.UploadTradelicenceFile, fileDto, vendorCode);
                if (!Response.success)
                    throw new Exception("Failed to upload trade license file.");

                uploadPath = ExtractUploadedFilePath(Response.data);
                if (string.IsNullOrEmpty(uploadPath))
                    throw new Exception("UploadedFilePath not found in trade license file response data.");

                await _vendorSupplierService.AddRangePathTradeAsync(vendorCode, uploadPath, fileDto);
            }
        }

        private string ExtractUploadedFilePath(dynamic data)
        {
            try
            {
                if (data is List<object> dataList && dataList.Any())
                {
                    var fileDataJson = JsonConvert.SerializeObject(dataList.FirstOrDefault());
                    var fileData = JsonConvert.DeserializeObject<FileUploadData>(fileDataJson);

                    if (fileData?.UploadedFilePath != null)
                        return fileData.UploadedFilePath;
                }
                else if (data is JObject jsonData)
                {
                    var uploadedFilePath = jsonData["UploadedFilePath"]?.ToString();
                    if (!string.IsNullOrEmpty(uploadedFilePath))
                        return uploadedFilePath;
                }
                else if (data is string path)
                {
                    return path;
                }

               
                Console.WriteLine($"Unexpected data structure: {JsonConvert.SerializeObject(data)}");
                throw new Exception("Unexpected data structure in response.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting UploadedFilePath: {ex.Message}");
                throw;
            }

            return null;
        }

        [HttpGet("GetVendorUploadedFiles")]
        public async Task<IActionResult> GetVendorUploadedFiles(string VendorCode)
        {
            try
            {
              
                if (string.IsNullOrWhiteSpace(VendorCode))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "VendorCode is required.",
                        statuscode = 400,
                        data = (object)null
                    });
                }

              
                var uploadedFiles = await _vendorSupplierService.GetUploadedFilesAsync(VendorCode);

                var responseData = new
                {

                    fileDetails = uploadedFiles.Select(file => new
                    {
                        id = file.intFileId,
                        originalFileName = file.strFileName,
                        uploadedFilePath = file.strFilePath,
                        fileStoreDate = file.CreateDate,


                    }),


                };


                if (uploadedFiles == null || !uploadedFiles.Any())
                {
                    return Ok(responseData);
                    
                }

                return Ok(responseData);
            }
            catch (Exception ex)
            {
               
                return StatusCode(500, new
                {
                    success = false,
                    message = "An unexpected error occurred while fetching files.",
                    statuscode = 500,
                    data = new { Error = ex.Message }
                });
            }
        }


        private async Task AddRelatedEntitiesAsync(VendorSupplierDto vendorSupplierDto)
        {
            try
            {
                await _vendorSupplierService.AddRangeAsync(vendorSupplierDto.VendorCode, vendorSupplierDto.Group);
                await _vendorSupplierService.AddRangeAsync(vendorSupplierDto.VendorCode, vendorSupplierDto.ItemMaster);
                await _vendorSupplierService.AddRangeAsync(vendorSupplierDto.VendorCode, vendorSupplierDto.Product);
                await _vendorSupplierService.AddRangeAsync(vendorSupplierDto.VendorCode, vendorSupplierDto.Category);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding related entities.", ex);
            }
        }

        private async Task<MessageResponseModel> ProcessFileUpload(IEnumerable<IFormFile> files, VendorSupplierFileUploaderDto fileDto, string vendorCode)
        {
            
            string path = fileDto.IsVendor ? "/Procurment/Vendor" : "/Procurment/Supplier";

          
            string uploadPath = $"{path}/{vendorCode}";

            
            
            var Contracfile = fileDto.UploadContractFile?.FirstOrDefault();
            if (Contracfile != null && files != null && files.Any())
            {
                
                var fileUploaderDto = new tblFileUploaderDto
                {
                    file = files.ToList(), 
                    UploadPath = uploadPath
                };

                
                MessageResponseModel responseModel = await _uploder.MatterArchiveUploader(fileUploaderDto);
              
               

                return responseModel;
            }

            
            return new MessageResponseModel
            {
                success = false,
                message = "No files were provided for upload.",
                statuscode = 400, 
                data = null
            };
        }



        private async Task<string> GenerateVendorCode(VendorSupplierFileUploaderDto vendorSupplierDto)
        {
            var RequisitionCode = await _codeGeneratorService.GenerateCodeAsync<TblVendorSupplier>(vendorSupplierDto.Prefix, vendorSupplierDto.BusinessUnitName, vendorSupplierDto.DepartmentName);

           

            return RequisitionCode;
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> DeleteVendorSupplier(int id)
        {
            var deleted = await _vendorSupplierService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { Message = "Vendor supplier not found" });

            return NoContent();
        }


        [HttpGet("DownloadFile")]
        public async Task<IActionResult> DownloadFile(string filePath)
        {
            
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "File path is required.",
                    statuscode = 400,
                    data = (object)null
                });
            }

           
            var response = await _vendorSupplierService.GetFileDetailsByCodeAsync(filePath);

         
            if (!response.success)
            {
                return Ok(new
                {
                    success = false,
                    message = response.message,
                    statuscode = response.statuscode,
                    data = (object)null
                });
            }

            
            if (response.data == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "File details not found.",
                    statuscode = 404,
                    data = (object)null
                });
            }

            var fileData = response.data as dynamic;

            
            if (fileData?.FileContent == null || fileData?.FileName == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "File content or file name is missing.",
                    statuscode = 404,
                    data = (object)null
                });
            }

            byte[] fileBytes = fileData.FileContent;
            string fileName = fileData.FileName;

           
            if (fileBytes == null || fileBytes.Length == 0)
            {
                return NotFound(new
                {
                    success = false,
                    message = "File content is empty or not found.",
                    statuscode = 404,
                    data = (object)null
                });
            }

           
            return File(fileBytes, "application/octet-stream", fileName);
        }


    }

}
