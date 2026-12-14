using AFP.DTOS.DTOs.RnDDtos.BookMatterArchiveDto;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatterArchiveController : ControllerBase
    {
        private static IBookMatterArchiveRepository _matterArchive = default!;
        public MatterArchiveController(IBookMatterArchiveRepository matterArchiveRepository)
        {
            _matterArchive = matterArchiveRepository;
        }

        [HttpPost]
        [Route("SaveBookMatterArchive")]
        public async Task<IActionResult> SaveBookMatterArchive(tblBookMatterArchiveDto bookMatterArchive)
        {
            try
            {
                var rusult = await _matterArchive.SaveBookMatterArchive(bookMatterArchive);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        [HttpGet]
        [Route("GetArchiveBookFileDetails")]
        public async Task<IActionResult> GetArchiveBookFileDetails(string? bookCode, long? businessUnitId)
        {
            try
            {
                var rusult = await _matterArchive.GetArchiveBookFileDetails(bookCode, businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetMatterByBookCode")]
        public async Task<IActionResult> GetMatterByBookCode(string bookCode)
        {
            try
            {
                var rusult = await _matterArchive.GetMatterByBookCode(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("DeleteBookArchiveMatter")]
        public async Task<IActionResult> DeleteBookArchiveMatter(tblDeleteBookArchiveMatterDto deleteMatter)
        {
            try
            {
                var rusult = await _matterArchive.DeleteBookArchiveMatter(deleteMatter);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
