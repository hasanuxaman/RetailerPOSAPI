using AFP.DTOS.DTOs.RnDDtos;
using AFP.Fusion.User.Interface.RND;
using Microsoft.AspNetCore.Mvc;


namespace ALFGRPV1.Net_8.Controllers.NewFolder
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private static IBookRepository _book = default!;

        public BookController(IBookRepository bookRepository)
        {
            _book = bookRepository;
        }

        /// <summary>
        /// Add Book
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddBookInfo")]
        public async Task<IActionResult> AddBookInfo(tblBookInfoBufferDto infoBuffer)
        {
            try
            {
                var rusult = await _book.AddBookInfo(infoBuffer);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All Book Info List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllBookInfo")]
        public async Task<IActionResult> GetAllBookInfo(long? businessUnitId)
        {
            try
            {
                var rusult = await _book.GetAllBookInfo(businessUnitId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookInfoByCode")]
        public async Task<IActionResult> GetBookInfoByCode(string bookCode)
        {
            try
            {
                var rusult = await _book.GetBookInfoByCode(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetFinalBookInfoByCode")]
        public async Task<IActionResult> GetFinalBookInfoByCode(string bookCode)
        {
            try
            {
                var rusult = await _book.GetFinalBookInfoByCode(bookCode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBookInfo")]
        public async Task<IActionResult> UpdateBookInfo(tblBookInfoBufferDto updateBookInfoDto)
        {
            try
            {
                var rusult = await _book.UpdateBookInfo(updateBookInfoDto);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookNameByParameters")]
        public async Task<IActionResult> GetBookNameByParameters(long? businessUnitId, long? bookClassId, long? bookCategoryId, long? bookTypeId, long? editionYearId, long? examYearId, long? subjectId, long? paperId, long? volumeId, long? partId, long? bookGroupId, long? bookOptionId, long? bookModeId, long? rndSectionId, long? projectSeriesId, long? subProjectId, long? printColorId, long? bonusCategoryId, string? isPasting)
        {
            try
            {
                if (isPasting != null && isPasting != "0" && isPasting != "1")
                {
                    throw new ArgumentException("Invalid value for IsPasting. Must be '0', '1', or null.");
                }

                var rusult = await _book.GetBookNameByParameters( businessUnitId, bookClassId, bookCategoryId, bookTypeId,  editionYearId, examYearId,  subjectId, paperId, volumeId,  partId, bookGroupId,  bookOptionId,  bookModeId,  rndSectionId,  projectSeriesId,  subProjectId,  printColorId, bonusCategoryId, isPasting);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Option Like New Book, New Print Book, etc
        /// </summary>
        /// <param name="editionType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookOption")]
        public async Task<IActionResult> CreateBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                var rusult = await _book.CreateBookOption(editionType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Option Like New Book, New Print Book, etc
        /// </summary>
        /// <param name="editionType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookOption")]
        public async Task<IActionResult> UpdateBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                var rusult = await _book.UpdateBookOption(editionType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Option Like New Book, New Print Book, etc
        /// </summary>
        /// <param name="editionType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookOption")]
        public async Task<IActionResult> DeleteBookOption(tblBaseBookEntityDto editionType)
        {
            try
            {
                var rusult = await _book.DeleteBookOption(editionType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Option List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookOptionList")]
        public async Task<IActionResult> GetBookOptionList()
        {
            try
            {
                var rusult = await _book.GetBookOptionList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create book Mode Like Commercial,specimen, etc
        /// </summary>
        /// <param name="bookMode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookMode")]
        public async Task<IActionResult> CreateBookMode(tblBaseBookEntityDto bookMode)
        {
            try
            {
                var rusult = await _book.CreateBookMode(bookMode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// update book Mode.
        /// </summary>
        /// <param name="bookMode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookMode")]
        public async Task<IActionResult> UpdateBookMode(tblBaseBookEntityDto bookMode)
        {
            try
            {
                var rusult = await _book.UpdateBookMode(bookMode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete book Mode.
        /// </summary>
        /// <param name="bookMode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookMode")]
        public async Task<IActionResult> DeleteBookMode(tblBaseBookEntityDto bookMode)
        {
            try
            {
                var rusult = await _book.DeleteBookMode(bookMode);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get book Mode List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookModeList")]
        public async Task<IActionResult> GetBookModeList()
        {
            try
            {
                var rusult = await _book.GetBookModeList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Rnd Section.
        /// </summary>
        /// <param name="rndSection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateRnDSection")]
        public async Task<IActionResult> CreateRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                var rusult = await _book.CreateRnDSection(rndSection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Rnd Section.
        /// </summary>
        /// <param name="rndSection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateRnDSection")]
        public async Task<IActionResult> UpdateRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                var rusult = await _book.UpdateRnDSection(rndSection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Rnd Section.
        /// </summary>
        /// <param name="rndSection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteRnDSection")]
        public async Task<IActionResult> DeleteRnDSection(tblBaseBookEntityDto rndSection)
        {
            try
            {
                var rusult = await _book.DeleteRnDSection(rndSection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Rnd Section List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetRnDSectionList")]
        public async Task<IActionResult> GetRnDSectionList()
        {
            try
            {
                var rusult = await _book.GetRnDSectionList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Category.
        /// </summary>
        /// <param name="bookCategory"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookCategory")]
        public async Task<IActionResult> CreateBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                var rusult = await _book.CreateBookCategory(bookCategory);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Category.
        /// </summary>
        /// <param name="bookCategory"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookCategory")]
        public async Task<IActionResult> UpdateBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                var rusult = await _book.UpdateBookCategory(bookCategory);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Category.
        /// </summary>
        /// <param name="bookCategory"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookCategory")]
        public async Task<IActionResult> DeleteBookCategory(tblBaseBookEntityDto bookCategory)
        {
            try
            {
                var rusult = await _book.DeleteBookCategory(bookCategory);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Category List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookCategoryList")]
        public async Task<IActionResult> GetBookCategoryList()
        {
            try
            {
                var rusult = await _book.GetBookCategoryList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Class.
        /// </summary>
        /// <param name="bookClass"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookClass")]
        public async Task<IActionResult> CreateBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                var rusult = await _book.CreateBookClass(bookClass);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Class.
        /// </summary>
        /// <param name="bookClass"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookClass")]
        public async Task<IActionResult> UpdateBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                var rusult = await _book.UpdateBookClass(bookClass);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Class.
        /// </summary>
        /// <param name="bookClass"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookClass")]
        public async Task<IActionResult> DeleteBookClass(tblBaseBookEntityDto bookClass)
        {
            try
            {
                var rusult = await _book.DeleteBookClass(bookClass);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Class List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookClassList")]
        public async Task<IActionResult> GetBookClassList()
        {
            try
            {
                var rusult = await _book.GetBookClassList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Type.
        /// </summary>
        /// <param name="bookType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookType")]
        public async Task<IActionResult> CreateBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                var rusult = await _book.CreateBookType(bookType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Type.
        /// </summary>
        /// <param name="bookType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookType")]
        public async Task<IActionResult> UpdateBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                var rusult = await _book.UpdateBookType(bookType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Type.
        /// </summary>
        /// <param name="bookType"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookType")]
        public async Task<IActionResult> DeleteBookType(tblBaseBookEntityDto bookType)
        {
            try
            {
                var rusult = await _book.DeleteBookType(bookType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Type List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookTypeList")]
        public async Task<IActionResult> GetBookTypeList()
        {
            try
            {
                var rusult = await _book.GetBookTypeList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Group.
        /// </summary>
        /// <param name="bookGroup"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookGroup")]
        public async Task<IActionResult> CreateBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                var rusult = await _book.CreateBookGroup(bookGroup);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Group.
        /// </summary>
        /// <param name="bookGroup"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookGroup")]
        public async Task<IActionResult> UpdateBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                var rusult = await _book.UpdateBookGroup(bookGroup);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Group.
        /// </summary>
        /// <param name="bookGroup"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookGroup")]
        public async Task<IActionResult> DeleteBookGroup(tblBaseBookEntityDto bookGroup)
        {
            try
            {
                var rusult = await _book.DeleteBookGroup(bookGroup);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Book Group List.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookGroupList")]
        public async Task<IActionResult> GetBookGroupList()
        {
            try
            {
                var rusult = await _book.GetBookGroupList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Book Subject.
        /// </summary>
        /// <param name="bookSubject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBookSubject")]
        public async Task<IActionResult> CreateBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                var rusult = await _book.CreateBookSubject(bookSubject);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Book Subject.
        /// </summary>
        /// <param name="bookSubject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBookSubject")]
        public async Task<IActionResult> UpdateBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                var rusult = await _book.UpdateBookSubject(bookSubject);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Book Subject.
        /// </summary>
        /// <param name="bookSubject"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBookSubject")]
        public async Task<IActionResult> DeleteBookSubject(tblBaseBookEntityDto bookSubject)
        {
            try
            {
                var rusult = await _book.DeleteBookSubject(bookSubject);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBookSubjectList")]
        public async Task<IActionResult> GetBookSubjectList()
        {
            try
            {
                var rusult = await _book.GetBookSubjectList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateBookPaper")]
        public async Task<IActionResult> CreateBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                var rusult = await _book.CreateBookPaper(paper);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBookPaper")]
        public async Task<IActionResult> UpdateBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                var rusult = await _book.UpdateBookPaper(paper);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("DeleteBookPaper")]
        public async Task<IActionResult> DeleteBookPaper(tblBaseBookEntityDto paper)
        {
            try
            {
                var rusult = await _book.DeleteBookPaper(paper);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPaperList")]
        public async Task<IActionResult> GetBookPaperList()
        {
            try
            {
                var rusult = await _book.GetBookPaperList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateBookVolume")]
        public async Task<IActionResult> CreateBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                var rusult = await _book.CreateBookVolume(volume);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBookVolume")]
        public async Task<IActionResult> UpdateBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                var rusult = await _book.UpdateBookVolume(volume);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("DeleteBookVolume")]
        public async Task<IActionResult> DeleteBookVolume(tblBaseBookEntityDto volume)
        {
            try
            {
                var rusult = await _book.DeleteBookVolume(volume);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookVolumeList")]
        public async Task<IActionResult> GetBookVolumeList()
        {
            try
            {
                var rusult = await _book.GetBookVolumeList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpPost]
        [Route("CreateBookPart")]
        public async Task<IActionResult> CreateBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                var rusult = await _book.CreateBookPart(bookPart);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBookPart")]
        public async Task<IActionResult> UpdateBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                var rusult = await _book.UpdateBookPart(bookPart);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("DeleteBookPart")]
        public async Task<IActionResult> DeleteBookPart(tblBaseBookEntityDto bookPart)
        {
            try
            {
                var rusult = await _book.DeleteBookPart(bookPart);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBookPartList")]
        public async Task<IActionResult> GetBookPartList()
        {
            try
            {
                var rusult = await _book.GetBookPartList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        [Route("CreateBonusCategory")]
        public async Task<IActionResult> CreateBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                var rusult = await _book.CreateBonusCategory(bonus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateBonusCategory")]
        public async Task<IActionResult> UpdateBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                var rusult = await _book.UpdateBonusCategory(bonus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("DeleteBonusCategory")]
        public async Task<IActionResult> DeleteBonusCategory(tblBaseBookEntityDto bonus)
        {
            try
            {
                var rusult = await _book.DeleteBonusCategory(bonus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetBonusCategoryList")]
        public async Task<IActionResult> GetBonusCategoryList()
        {
            try
            {
                var rusult = await _book.GetBonusCategoryList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpPost]
        [Route("CreateProjectSeries")]
        public async Task<IActionResult> CreateProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                var rusult = await _book.CreateProjectSeries(projectSeries);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateProjectSeries")]
        public async Task<IActionResult> UpdateProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                var rusult = await _book.UpdateProjectSeries(projectSeries);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("DeleteProjectSeries")]
        public async Task<IActionResult> DeleteProjectSeries(tblBaseBookEntityDto projectSeries)
        {
            try
            {
                var rusult = await _book.DeleteProjectSeries(projectSeries);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetProjectSeriesList")]
        public async Task<IActionResult> GetProjectSeriesList()
        {
            try
            {
                var rusult = await _book.GetProjectSeriesList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
