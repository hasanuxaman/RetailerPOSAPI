using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.RnD.Interface.IRnDRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.RnD
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookProjectController : ControllerBase
    {
        private static IBookProjectRepository _bookProject = default!;

        public BookProjectController(IBookProjectRepository projectWorkRepository)
        {
            _bookProject = projectWorkRepository;
        }

        /// <summary>
        /// Create Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateProject")]
        public async Task<IActionResult> CreateProject(tblCreateProjetDto project)
        {
            try
            {
                var rusult = await _bookProject.CreateProject(project);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateProject")]
        public async Task<IActionResult> UpdateProject(tblCreateProjetDto project)
        {
            try
            {
                var rusult = await _bookProject.UpdateProject(project);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Yearly Project
        /// </summary>
        /// <param name="project"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteProject")]
        public async Task<IActionResult> DeleteProject(SoftDeleteModel project)
        {
            try
            {
                var rusult = await _bookProject.DeleteProject(project);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All Yearly Project
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetProjectList")]
        public async Task<IActionResult> GetProjectList(long? projectId,long? businessUnitId, long? financialYearId)
        {
            try
            {
                var rusult = await _bookProject.GetProjectList(projectId, businessUnitId, financialYearId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }


    }
}
