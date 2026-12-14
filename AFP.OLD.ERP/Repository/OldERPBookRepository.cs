
using AFP.DATA.DbContexts;
using AFP.DTOS.DTOs.RnDDtos;
using AFP.OLD.ERP.DbContextsOldERP.ModelsOldERP;
using AFP.OLD.ERP.Dtos;
using AFP.OLD.ERP.IRepository;
using ALF_Fusion.DbContextsOldERP;
using ALF_Fusion.DbContextsOldERP.ModelsOldERP;
using Microsoft.EntityFrameworkCore;

namespace AFP.OLD.ERP.Repository
{
    public class OldERPBookRepository : IOldERPBookRepository
    {
        private readonly ALFGRPDB _dbContext;
        private readonly ALFGRPOldERPDB _dbContextoldErp;
        private readonly JsonFileReader _jsonFileReader;

        public OldERPBookRepository(ALFGRPOldERPDB dbContextold, ALFGRPDB dbContext, JsonFileReader jsonFileReader)
        {
            _dbContextoldErp = dbContextold;
            _dbContext = dbContext;
            _jsonFileReader = jsonFileReader;
        }



        public async Task<VwBookInfoBookversion?> GetBooksAsync(long? businessUnitId, string? bookCode, long? bookCategoryId, long? bookTypeId)
        {
            var result = await (from b in _dbContext.TblBookInfo
                                join bu in _dbContext.TblBusinessUnit on b.IntBusinessUnitId equals bu.IntBusinessUnitId into buGroup
                                from bu in buGroup.DefaultIfEmpty()
                                join bm in _dbContext.TblBookMode on b.IntBookModeId equals bm.IntBookModeId into bmGroup
                                from bm in bmGroup.DefaultIfEmpty()
                                join ps in _dbContext.TblProjectSeries on b.IntProjectSeriesId equals ps.IntProjectSeriesId into psGroup
                                from ps in psGroup.DefaultIfEmpty()
                                join bc in _dbContext.TblBookClass on b.IntBookClassId equals bc.IntBookClassId into bcGroup
                                from bc in bcGroup.DefaultIfEmpty()
                                join bcat in _dbContext.TblBookCategory on b.IntBookCategoryId equals bcat.IntBookCategoryId into bcatGroup
                                from bcat in bcatGroup.DefaultIfEmpty()
                                join bt in _dbContext.TblBookType on b.IntBookTypeId equals bt.IntBookTypeId into btGroup
                                from bt in btGroup.DefaultIfEmpty()
                                join e in _dbContext.TblYear on b.IntEditionYearId equals e.IntYearId into eGroup
                                from e in eGroup.DefaultIfEmpty()
                                join ey in _dbContext.TblYear on b.IntExamYearId equals ey.IntYearId into eyGroup
                                from ey in eyGroup.DefaultIfEmpty()
                                join s in _dbContext.TblSubject on b.IntSubjectId equals s.IntSubjectId into sGroup
                                from s in sGroup.DefaultIfEmpty()
                                join p in _dbContext.TblPaper on b.IntPaperId equals p.IntPaperId into pGroup
                                from p in pGroup.DefaultIfEmpty()
                                join part in _dbContext.TblPart on b.IntPartId equals part.IntPartId into partGroup
                                from part in partGroup.DefaultIfEmpty()
                                join v in _dbContext.TblVolume on b.IntVolumeId equals v.IntVolumeId into vGroup
                                from v in vGroup.DefaultIfEmpty()
                                join o in _dbContext.TblBookOption on b.IntBookOptionId equals o.IntBookOptionId into oGroup
                                from o in oGroup.DefaultIfEmpty()
                                join rnd in _dbContext.TblRnDsection on b.IntRnDsectionId equals rnd.IntRnDsectionId into rndGroup
                                from rnd in rndGroup.DefaultIfEmpty()
                                join bs in _dbContext.TblBookGroup on b.IntBookGroupId equals bs.IntBookGroupId into bsGroup
                                from bs in bsGroup.DefaultIfEmpty()
                                join pro in _dbContext.TblProject on b.IntSubProjectId equals pro.IntProjectId into proGroup
                                from pro in proGroup.DefaultIfEmpty()
                                join bonus in _dbContext.TblBonusCategory on b.IntBonusCategoryId equals bonus.IntBonusCategoryId into bonusGroup
                                from bonus in bonusGroup.DefaultIfEmpty()

                                where b.IsActive == true && b.IsStatus == true &&
                                       b.IntBusinessUnitId == businessUnitId &&
                                       b.StrBookCode == bookCode &&
                                       b.IntBookCategoryId == bookCategoryId &&
                                       b.IntBookTypeId == bookTypeId

                                orderby b.IntBookId descending

                                select new VwBookInfoBookversion
                                {
                                    BookId = b.IntBookId.ToString(),
                                    BookName = b.StrBookNameEnglish,
                                    BName = b.StrBookNameBangla,
                                    BookAcCode = b.StrOldBookCode,
                                    BookColor = (int)b.IntPrintColor,
                                    BookGroup = bs.StrBookGroupName,
                                    ClassName = bc.StrBookClassName,
                                    CategoryName = bcat.StrBookCategoryName,
                                    TypeName = bt.StrBookTypeName,
                                    CreatedDate = b.DteCreatedDate ?? DateTime.MinValue



                                }).AsNoTracking().FirstOrDefaultAsync();

            return result;
        }


        public async Task<int> GetClassIdByID_Name(string className)
        {

            var bookClass = await _dbContextoldErp.LiClasses
                                            .Where(bc => bc.ClassName == className)
                                            .FirstOrDefaultAsync();

            if (bookClass != null)
            {

                return bookClass.ClassId;
            }


            throw new InvalidOperationException($"Class with name '{className}' not found.");
        }

        public async Task<int> GetBookTypeByName(string bookType)
        {
            var _bookType = await _dbContextoldErp.LiBookType
                                                 .Where(bc => bc.BType == bookType)
                                                 .FirstOrDefaultAsync();

            if (bookType != null)
            {
                return _bookType.BookTypeId;
            }

            return 0;
        }



        public async Task ProcessAndSaveBookInfoAsync(tblBookInfoBufferDto bookInfo)
        {
            try
            {

                VwBookInfoBookversion? book = await GetBooksAsync(
                    bookInfo.BusinessUnitId,
                    bookInfo.BookCode,
                    bookInfo.BonusCategoryId,
                    bookInfo.BookTypeId
                );

                if (book != null)
                {

               



                    List<tblBookTypeDto> bookTypes = await GetBookType(bookInfo.BookTypeId, book.TypeName);

                    tblBookTypeDto bookType = null;
                    if (bookTypes != null && bookTypes.Any())
                    {
                        bookType = bookTypes.First(); 
                    }
                    else
                    {
                        throw new InvalidOperationException("No book types found.");
                    }

                    List<tblBookClassDto> bookClasses = await GetBookClass(bookInfo.BookClassId, book.ClassName);

                    tblBookClassDto bookClass = null; 
                    if (bookClasses != null && bookClasses.Any())
                    {
                        bookClass = bookClasses.First(); 
                    }
                    else
                    {
                        throw new InvalidOperationException("No book classes found.");
                    }


                    LiClasses? classEntity = await _dbContextoldErp.LiClasses
                        .Where(c => c.ClassName == book.ClassName)
                        .FirstOrDefaultAsync();


                    if (classEntity == null)
                    {
                        throw new InvalidOperationException($"Class '{book.ClassName}' not found.");
                    }


                    LiBookVersionInfo bookVersionInfo = new LiBookVersionInfo
                    {
                        BookAcCode = bookInfo.OldBookCode,
                        CreatedDate = DateTime.Now,
                        Printdate = DateTime.Now,
                        Edition = book.Edition = "2024"
                    };


                    await _dbContextoldErp.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT li_BookInformation ON");


                    LiBookInformation bookInformation = new LiBookInformation
                    {
                        BookId = bookInfo.OldBookCode,
                        BookName = book.BookName,
                        ClassId = (int)bookClass.ClassID,
                        BookType = (int)bookType.BookTypeID,
                        SerialNo = 1,
                        CreatedBy = 1,
                        CreatedDate = DateTime.Now,
                        ModifiedBy = 1,
                        ModifiedDate = book.CreatedDate,
                        StatusD = "Active",
                        BookGroup = "R",
                        BSession = 1,
                        BName = book.BookName,
                        BookColor = null,
                        Class = classEntity,
                        LiBookVersionInfo = new List<LiBookVersionInfo> { bookVersionInfo }
                    };


                    await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);


                    await _dbContextoldErp.SaveChangesAsync();


                    await _dbContextoldErp.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT li_BookInformation OFF");
                }
                else
                {
                    throw new InvalidOperationException("No book found with the provided information.");
                }
            }
            catch (Exception ex)
            {

                Console.Error.WriteLine($"Error: {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);

                if (ex.InnerException != null)
                {
                    Console.Error.WriteLine("System Error: " + ex.InnerException.Message);
                }


                throw;
            }
        }


        public async Task<List<tblBookTypeDto>?> GetBookType(long BookType, string BookID)
        {

            var data = await _jsonFileReader.ReadJsonFileAsync<tblBookTypeDto>("BookType.json");


            if (data == null || !data.Any())
            {
                throw new InvalidOperationException("No book types found.");
            }


            var filteredData = data.Where(b => b.BookTypeID == BookType && b.strBookTypeName == BookID).ToList();


            if (!filteredData.Any())
            {
                throw new InvalidOperationException($"No matching book types found for BookType: {BookType} and BookID: {BookID}");
            }

            return filteredData;
        }


        public async Task<List<tblBookClassDto>?> GetBookClass(long? ClassID, string? ClassName)
        {

            var data = await _jsonFileReader.ReadJsonFileAsync<tblBookClassDto>("BookClass.json");


            if (data == null || !data.Any())
            {
                throw new InvalidOperationException("No book types found.");
            }


            var filteredData = data.Where(b => b.intBookClassId == ClassID && b.strBookClassName == ClassName).ToList();


            if (!filteredData.Any())
            {
                throw new InvalidOperationException($"No matching book types found for BookType: {ClassName} and BookID: {ClassID}");
            }

            return filteredData;
        }


        private DateTime EnsureValidDateTime(DateTime dateTime)
        {

            if (dateTime < new DateTime(1753, 1, 1))
            {
                return new DateTime(1753, 1, 1);
            }
            return dateTime;
        }





































        //// Helper method to ensure the DateTime is within SQL Server valid range
        //private DateTime EnsureValidDateTime(DateTime dateTime)
        //{
        //    // SQL Server's valid datetime range
        //    DateTime sqlMinValue = new DateTime(1753, 1, 1);

        //    // If the DateTime value is less than SQL Server's min value, return the min valid value
        //    if (dateTime < sqlMinValue)
        //    {
        //        return sqlMinValue;
        //    }

        //    // If the DateTime is valid, return the original value
        //    return dateTime;
        //}

        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    using (var transaction = await _dbContextoldErp.Database.BeginTransactionAsync()) // ট্রানজেকশন শুরু
        //    {
        //        try
        //        {
        //            VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //            if (book != null)
        //            {
        //                if (book.ClassName == "Child")
        //                {
        //                    book.ClassName = "Children";

        //                }
        //                var classEntity = await _dbContextoldErp.LiClasses
        //                    .FirstOrDefaultAsync(c => c.ClassName == book.ClassName);

        //                    classEntity = new LiClasses
        //                    {
        //                        ClassName = book.ClassName,
        //                        CreatedDate= EnsureValidDateTime(book.CreatedDate),

        //                        ModifiedDate= EnsureValidDateTime(book.CreatedDate)

        //                    };
        //                    await _dbContextoldErp.LiClasses.AddAsync(classEntity);
        //                    //await _dbContextoldErp.SaveChangesAsync();



        //                var bookVersionInfo = new LiBookVersionInfo
        //                {
        //                    BookAcCode = book.BookAcCode,
        //                    BookId = book.BookId,
        //                };

        //                LiBookInformation bookInformation = new LiBookInformation
        //                {
        //                    BookId = bookInfo.StrBookCode,
        //                    BookName = book.BookName,
        //                    ClassId = await GetClassIdByID_Name(book.ClassName),
        //                    BookType = await GetBookTypeByName(book.BType),
        //                    SerialNo = 1,
        //                    CreatedBy = 1,
        //                    CreatedDate = EnsureValidDateTime(DateTime.Now),
        //                    ModifiedBy = 1,
        //                    ModifiedDate = book.CreatedDate,
        //                    StatusD = "Active",
        //                    BookGroup = "R",
        //                    BSession = 1,
        //                    BName = book.BookName,
        //                    BookColor = null,

        //                    Class = classEntity,
        //                    LiBookVersionInfo = new List<LiBookVersionInfo> { bookVersionInfo }

        //                };
        //                    //Console.WriteLine($"Saving book: {bookInformation.BookName}, CreatedDate: {bookInformation.CreatedDate}");

        //                    await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //                    await _dbContextoldErp.LiClasses.AddAsync(classEntity);
        //                    await _dbContextoldErp.SaveChangesAsync();
        //                    await transaction.CommitAsync();

        //                //   ModifiedBy = 1,
        //                //   ModifiedDate = book.CreatedDate,
        //                //    CreatedBy = 1,
        //                //    CreatedDate = (book.CreatedDate < new DateTime(1753, 1, 1) || book.CreatedDate > new DateTime(9999, 12, 31))
        //                //? new DateTime(1753, 1, 1)
        //                //: book.CreatedDate,

        //                //    StatusD = "Active",
        //                //    BookGroup = "R",
        //                //    BSession = 1,
        //                //    BName = book.BookName,
        //                //    BookColor = null,

        //                //    //Class = classEntity,
        //                //    LiBookVersionInfo = new List<LiBookVersionInfo> { bookVersionInfo }
        //            };

        //                //await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //                //await _dbContextoldErp.SaveChangesAsync();


        //                //await transaction.CommitAsync();

        //        }
        //        catch (Exception ex)
        //        {

        //            await transaction.RollbackAsync();

        //            Console.Error.WriteLine($"Error: {ex.Message}");
        //            Console.Error.WriteLine(ex.StackTrace);
        //            if (ex.InnerException != null)
        //            {
        //                Console.Error.WriteLine("System Error: " + ex.InnerException.Message);
        //            }
        //        }
        //    }
        //}




























        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    using (var transaction = await _dbContextoldErp.Database.BeginTransactionAsync())
        //    {
        //        try
        //        {


        //        VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //        if (book != null)
        //        {
        //            if (book.ClassName== "Child")
        //            {
        //                book.ClassName = "Children";
        //            }
        //            var classEntity = await _dbContextoldErp.LiClasses
        //                .FirstOrDefaultAsync(c => c.ClassName == book.ClassName);

        //                                                    //if (classEntity == null)
        //                                                    //{
        //                                                    //    classEntity = new LiClasses
        //                                                    //    {
        //                                                    //        ClassName = book.ClassName

        //                                                    //    };
        //                                                    //    await _dbContextoldErp.LiClasses.AddAsync(classEntity);
        //                                                    //    await _dbContextoldErp.SaveChangesAsync();



        //            var bookVersionInfo = new LiBookVersionInfo
        //            {
        //                BookAcCode = book.BookAcCode,
        //                BookId = book.BookId,
        //            };


        //            LiBookInformation bookInformation = new LiBookInformation
        //            {
        //                BookId = bookInfo.StrBookCode,
        //                BookName = book.BookName,
        //                ClassId = await GetClassIdByID_Name(book.ClassName), 
        //                BookType = await GetBookTypeByName(book.BType),
        //                SerialNo = 1,
        //                CreatedBy = 1,

        //                CreatedDate = (DateTime.Now < new DateTime(1753, 1, 1) || DateTime.Now > new DateTime(9999, 12, 31))
        //                    ? new DateTime(1753, 1, 1) 
        //                    : DateTime.Now,

        //                StatusD = "Active",
        //                BookGroup = "DefaultGroup",
        //                BSession = 1,
        //                BName = book.BookName,
        //                BookColor = null,

        //                Class = classEntity, 
        //                LiBookVersionInfo = new List<LiBookVersionInfo> { bookVersionInfo } 
        //            };

        //            await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //            await _dbContextoldErp.SaveChangesAsync();

        //            await transaction.CommitAsync();

        //        }
        //    catch (Exception ex)
        //    {
        //        Console.Error.WriteLine($"Error: {ex.Message}");
        //        Console.Error.WriteLine(ex.StackTrace);
        //        if (ex.InnerException != null)
        //        {
        //            Console.Error.WriteLine("System Error: " + ex.InnerException.Message);
        //        }
        //    }
        //}
































        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    try
        //    {
        //        VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //        if (book != null)
        //        {
        //            // Fetch or create the Class entity
        //            var classEntity = await _dbContextoldErp.LiClasses
        //                .FirstOrDefaultAsync(c => c.ClassName == book.ClassName);

        //            if (classEntity == null)
        //            {
        //                classEntity = new LiClasses
        //                {
        //                    ClassName = book.ClassName
        //                    // Set other properties as needed
        //                };
        //                await _dbContextoldErp.LiClasses.AddAsync(classEntity);
        //                await _dbContextoldErp.SaveChangesAsync();
        //            }

        //            // Populate the LiBookVersionInfo collection
        //            var bookVersionInfo = new LiBookVersionInfo
        //            {
        //                BookAcCode = book.BookAcCode,
        //                // Set other properties as needed
        //            };

        //            // Initialize and populate LiBookInformation
        //            LiBookInformation bookInformation = new LiBookInformation
        //            {
        //                BookId = bookInfo.StrBookCode,
        //                BookName = book.BookName,
        //                ClassId = classEntity.ClassId, // Link to the fetched or created class
        //                BookType = await GetBookTypeByName(book.BType),
        //                SerialNo = 1,
        //                CreatedBy = 1,
        //                //CreatedDate = DateTime.Now,
        //                CreatedDate = DateTime.Now >= new DateTime(1753, 1, 1) && DateTime.Now <= new DateTime(9999, 12, 31)
        //                ? DateTime.Now
        //                : new DateTime(1753, 1, 1), // Fallback to the first valid date if the date is out of range

        //                StatusD = "Active",
        //                BookGroup = "DefaultGroup",
        //                BSession = 1,
        //                BName = book.BookName,
        //                BookColor = null,
        //                Class = classEntity, // Assigning the fetched or new Class entity
        //                LiBookVersionInfo = new List<LiBookVersionInfo> { bookVersionInfo } // Adding version info list
        //            };

        //            await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //            await _dbContextoldErp.SaveChangesAsync();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Error.WriteLine($"Error: {ex.Message}");
        //        Console.Error.WriteLine(ex.StackTrace);
        //        if (ex.InnerException != null)
        //        {
        //            Console.Error.WriteLine("System Error: " + ex.InnerException.Message);
        //        }
        //    }
        //}






























        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    try
        //    {
        //        VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //        if (book != null)
        //        {
        //            LiBookInformation bookInformation = new LiBookInformation
        //            {
        //                BookId = bookInfo.StrBookCode,
        //                BookName = book.BookName,
        //                ClassId = await GetClassIdByID_Name(book.ClassName),
        //                BookType = await GetBookTypeByName(book.BType),
        //                SerialNo = 1,
        //                CreatedBy = 1,
        //                CreatedDate = DateTime.Now, 
        //                StatusD = "Active",
        //                BookGroup = "DefaultGroup",
        //                BSession = 1, 
        //                BName = book.BookName,
        //                BookColor = null, 
        //                Class= new LiClasses(),



        //            };


        //            await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //            await _dbContextoldErp.SaveChangesAsync();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Error.WriteLine($"Error: {ex.Message}");
        //        Console.Error.WriteLine(ex.StackTrace); 
        //        if (ex.InnerException != null)
        //        {
        //            Console.Error.WriteLine("System Error: " + ex.InnerException.Message);
        //        }
        //    }
        //}



























        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    try
        //    {
        //        VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //        if (book != null)
        //        {
        //            LiBookInformation bookInformation = new LiBookInformation
        //            {
        //                BookId = bookInfo.StrBookCode, // Replace with actual logic for BookId
        //                BookName = book.BookName,
        //                ClassId = await GetClassIdByID_Name(book.ClassName),
        //                BookType = await GetBookTypeByName(book.BType), 
        //                SerialNo = 1,
        //                CreatedBy = 1,
        //                CreatedDate = DateTime.Now,
        //                StatusD = "Active",
        //                BookGroup = "DefaultGroup",
        //                BSession = 1,
        //                BName = book.BookName,
        //                BookColor = null,
        //                Class = new LiClasses() // You may want to fetch or assign the Class if necessary
        //            };

        //            await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //            await _dbContextoldErp.SaveChangesAsync();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Error.WriteLine(ex.Message);
        //    }
        //}



































        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    try
        //    {
        //        VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //        if (book != null)
        //        {
        //            // Assume GetClassIdByID_Name returns a nullable long (long?)
        //            long? ClassID = await GetClassIdByID_Name( book.ClassName);

        //            if (ClassID.HasValue)
        //            {
        //                LiBookInformation bookInformation = new LiBookInformation
        //                {
        //                    BookId = bookInfo.StrBookCode, // Replace with actual logic for BookId
        //                    BookName = book.BookName,
        //                    ClassId = (int)ClassID.Value,  // Use .Value because it's nullable
        //                    CreatedBy = 1,
        //                    CreatedDate = DateTime.Now,
        //                    ModifiedBy = null,
        //                    ModifiedDate = null,
        //                    BookType = GetBookTypeByName(book.BType),
        //                    SerialNo = 1,
        //                    BookGroup = "DefaultGroup",
        //                    BSession = 1,
        //                    BName = book.BookName,
        //                    StatusD = "Active",
        //                    BookColor = null,
        //                    Class = new LiClasses() // You may want to fetch or assign the Class if necessary
        //                };

        //                await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //                await _dbContextoldErp.SaveChangesAsync();
        //            }
        //            else
        //            {
        //                // Handle the case where ClassID is null
        //            }
        //        }
        //        else
        //        {
        //            // Handle the case where book is null
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.Error.WriteLine(ex.Message);
        //    }
        //}
















        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //    if (book != null)
        //    {

        //        var ClassID = await GetClassIdByID_Name(bookInfo.IntBookClassId?? 0, book.ClassName);

        //        // Prepare LiBookInformation to be saved
        //        LiBookInformation bookInformation = new LiBookInformation
        //        {
        //            BName = book.BookName,
        //            ClassId= (int)ClassID,

        //        };

        //        // Prepare LiBookVersionInfo to be saved
        //        //LiBookVersionInfo liBookVersion = new LiBookVersionInfo
        //        //{
        //        //    BookAcCode = book.BookAcCode
        //        //};

        //        // Save data to the old ERP database
        //        //await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //        //await _dbContextoldErp.LiBookVersionInfo.AddAsync(liBookVersion);
        //        await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //        await _dbContextoldErp.SaveChangesAsync();
        //    }
        //    else
        //    {
        //        // If no book found, throw an exception
        //        throw new InvalidOperationException($"Book not found for Business Unit ID: {bookInfo.IntBusinessUnitId}, Book Code: {bookInfo.StrBookCode}, Category ID: {bookInfo.IntBookCategoryId}, Type ID: {bookInfo.IntBookTypeId}");
        //    }
        //}



        //public async Task ProcessAndSaveBookInfoAsync(TblBookInfo bookInfo)
        //{
        //    VwBookInfoBookversion? book = await GetBooksAsync(bookInfo.IntBusinessUnitId, bookInfo.StrBookCode, bookInfo.IntBookCategoryId, bookInfo.IntBookTypeId);

        //    if (book != null)
        //    {
        //        var ClassID = GetClassIdByID_Name(bookInfo.IntBookClassId, book.ClassName);

        //        LiBookInformation bookInformation = new LiBookInformation
        //        {
        //            BName = book.BookName
        //        };

        //        LiBookVersionInfo liBookVersion = new LiBookVersionInfo
        //        {
        //            BookAcCode = book.BookAcCode
        //        };

        //        await _dbContextoldErp.LiBookInformation.AddAsync(bookInformation);
        //        await _dbContextoldErp.LiBookVersionInfo.AddAsync(liBookVersion);
        //        await _dbContextoldErp.SaveChangesAsync();
        //    }
        //    else
        //    {


        //         throw new InvalidOperationException($"Book not found for Business Unit ID: {bookInfo.IntBusinessUnitId}, Book Code: {bookInfo.StrBookCode}, Category ID: {bookInfo.IntBookCategoryId}, Type ID: {bookInfo.IntBookTypeId}");
        //    }
        //}






    }
}
