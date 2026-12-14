using AFP.DTOS.DTOs.UserDtos;
using AFP.Repository.IRepository.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploderController : ControllerBase
    {
        private static IUploderRepository _uploder = default!;
        public UploderController(IUploderRepository uploderuserRepository)
        {
            _uploder = uploderuserRepository;
        }

        [HttpPost]
        [Route("FileUploader")]
        public async Task<IActionResult> FileUploader(tblFileUploaderDto fileInfo)
        {
            try
            {
                var rusult = await _uploder.FileUploader(fileInfo);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("MatterArchiveUploader")]
        public async Task<IActionResult> MatterArchiveUploader([FromForm] tblFileUploaderDto fileInfo)
        {
            try
            {
                var rusult = await _uploder.MatterArchiveUploader(fileInfo);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
