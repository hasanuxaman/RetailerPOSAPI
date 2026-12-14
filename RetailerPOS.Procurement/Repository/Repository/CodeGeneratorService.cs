

using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.Fusion.Procurment.Repository.Interface.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Repository
{
    public class CodeGeneratorService : ICodeGeneratorService
    {
        private readonly ALFGRPDB _context;

        public CodeGeneratorService(ALFGRPDB context)
        {
            _context = context;
        }

        public async Task<string> GenerateCodeAsync<TEntity>(string prefix, string businessUnit, string department) where TEntity : class
        {
            if (string.IsNullOrWhiteSpace(prefix) || /*string.IsNullOrWhiteSpace(businessUnit) ||*/ string.IsNullOrWhiteSpace(department))
                throw new ArgumentException("Prefix, /*business unit,*/ and department must be provided.");

            var lastId = await GetLastEntityIdAsync<TEntity>();
            return FormatCode(prefix, businessUnit, department, lastId);
        }

        private async Task<int> GetLastEntityIdAsync<TEntity>() where TEntity : class
        {
            var primaryKey = GetPrimaryKeyName<TEntity>();

            var lastEntity = await _context.Set<TEntity>()
                .OrderByDescending(e => EF.Property<object>(e, primaryKey))
                .FirstOrDefaultAsync();

            return lastEntity == null ? 0 : GetEntityId(lastEntity, primaryKey);
        }

        private string FormatCode(string prefix, string businessUnit, string department, int lastId)
        {
            var year = DateTime.Now.Year.ToString().Substring(2);
            var month = DateTime.Now.Month.ToString("D2");
            var autoIncremental = (lastId + 1).ToString("D3");
            var businessUnitPrefix = businessUnit.Length >= 2 ? businessUnit.Substring(0, 1) : businessUnit;
            var departmentPrefix = department.Length >= 2 ? department.Substring(0, 1) : department;

            return $"{prefix}{businessUnitPrefix}{departmentPrefix}{year}{month}{autoIncremental}".ToUpper();
        }

        private string GetPrimaryKeyName<TEntity>() where TEntity : class
        {
            var entityType = _context.Model.FindEntityType(typeof(TEntity));
            var primaryKey = entityType?.FindPrimaryKey();

            return primaryKey?.Properties.FirstOrDefault()?.Name
                ?? throw new InvalidOperationException("No primary key defined for the entity.");
        }

        private int GetEntityId(object entity, string keyName)
        {
            var property = entity.GetType().GetProperty(keyName);

            if (property == null)
                throw new InvalidOperationException($"Property '{keyName}' not found on entity '{entity.GetType().Name}'.");

            return Convert.ToInt32(property.GetValue(entity));
        }

        public async Task<string> GenerateCodeForEntityAsync(string prefix, string businessUnit, string department, string entityName)
        {
            var entityType = ResolveEntityType(entityName);

            if (entityType == null)
                throw new ArgumentException($"Entity type '{entityName}' not found.");

            var method = typeof(CodeGeneratorService).GetMethod(nameof(GenerateCodeAsync))?.MakeGenericMethod(entityType);

            if (method == null)
                throw new InvalidOperationException($"Unable to resolve method for entity type '{entityName}'.");

            return await (Task<string>)method.Invoke(this, new object[] { prefix, businessUnit, department });
        }

        private Type ResolveEntityType(string entityName)
        {
            return entityName switch
            {
                nameof(TblRequisition) => typeof(TblRequisition),
                nameof(TblProduct) => typeof(TblProduct),
                nameof(TblVendorSupplier) => typeof(TblVendorSupplier),
                nameof(TblStoreOrGodown) => typeof(TblStoreOrGodown),
                nameof(TblRequestForQuotation) => typeof(TblRequestForQuotation),
                _ => null
            };
        }
    }
}







































//using AFP.DATA.DbContexts;
//using AFP.DATA.DbContexts.Models;
//using AFP.DTOS.DTOs.CommonDtos;
//using AFP.Fusion.Procurment.Repository.Interface.IRepository;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Linq;
//using System.Threading.Tasks;

//namespace AFP.Fusion.Procurment.Repository.Repository
//{
//    public class CodeGeneratorService : ICodeGeneratorService
//    {
//        private readonly ALFGRPDB _context;

//        public CodeGeneratorService(ALFGRPDB context)
//        {
//            _context = context;
//        }

//        private Type GetEntityType(string entityName)
//        {
//            return entityName switch
//            {
//                nameof(TblRequisition) => typeof(TblRequisition),
//                nameof(TblProduct) => typeof(TblProduct),
//                nameof(TblVendorSupplier) => typeof(TblVendorSupplier),
//                nameof(TblStoreOrGodown) => typeof(TblStoreOrGodown),
//                nameof(TblRequestForQuotation) => typeof(TblRequestForQuotation),

//                _ => throw new ArgumentException($"Entity type '{entityName}' not found.")
//            };
//        }


//        public async Task<string> GenerateCodeAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblVendorSupplier>(prefix, businessUnit, department);
//            return code;
//        }

//        public async Task<string> GenerateCodeVendorSupplierAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblVendorSupplier>(prefix, businessUnit, department); 
//            return code;
//        }

//        public async Task<string> GenerateCodeProductAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblProduct>(prefix, businessUnit, department);
//            return code;
//        }
//        public async Task<string> GenerateCodeTblVendorSupplierAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblVendorSupplier>(prefix, businessUnit, department);
//            return code;
//        }
//        public async Task<string> GenerateCodeTblStoreOrGodownAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblStoreOrGodown>(prefix, businessUnit, department);
//            return code;
//        }
//        public async Task<string> GenerateCodeTblRequestForQuotationAsync(string prefix, string businessUnit, string department)
//        {
//            string code = await GenerateCodeAsync<TblRequestForQuotation>(prefix, businessUnit, department);
//            return code;
//        }


//        public async Task<string> GenerateCodeAsync(string prefix, string businessUnit, string department, string entityName)
//        {
//            var entityType = GetEntityType(entityName);
//            var dbSetMethod = typeof(DbContext).GetMethod("Set")?.MakeGenericMethod(entityType);

//            if (dbSetMethod == null)
//                throw new InvalidOperationException($"DbSet could not be created for entity type '{entityName}'.");

//            var dbSet = dbSetMethod.Invoke(_context, null);


//            var lastEntity = await ((IQueryable<object>)dbSet)
//                .OrderByDescending(e => EF.Property<object>(e, "Id")) 
//                .FirstOrDefaultAsync();

//            var lastId = lastEntity == null ? 0 : Convert.ToInt32(EF.Property<object>(lastEntity, "Id"));
//            return GenerateCodeFormat(prefix, businessUnit, department, lastId);
//        }





//        private string GenerateCodeFormat(string prefix, string businessUnit, string department, int lastId)
//        {

//            if (string.IsNullOrWhiteSpace(prefix) || string.IsNullOrWhiteSpace(businessUnit) || string.IsNullOrWhiteSpace(department))
//                throw new ArgumentException("Prefix, business unit, and department must be provided.");

//            var year = DateTime.Now.Year.ToString().Substring(2); 
//            var month = DateTime.Now.Month.ToString("D2"); 
//            var autoIncremental = (lastId + 1).ToString("D3"); 

//            return $"{prefix}{businessUnit}{department}{year}{month}{autoIncremental}";
//        }

//        private string GenerateCodeCore(string prefix, string businessUnit, string department, int lastId)
//        {

//            if (string.IsNullOrWhiteSpace(prefix) || string.IsNullOrWhiteSpace(businessUnit) || string.IsNullOrWhiteSpace(department))
//                throw new ArgumentException("Prefix, business unit, and department must be provided.");

//            string prefixAbbr = GetFirstLetter(prefix);
//            string businessUnitAbbr = GetFirstLetter(businessUnit);
//            string departmentAbbr = GetFirstLetter(department);
//            var year = DateTime.Now.Year.ToString().Substring(2); 
//            var month = DateTime.Now.Month.ToString("D2"); 
//            var autoIncremental = (lastId + 1).ToString("D3"); 

//            return $"{prefix}{businessUnit}{department}{year}{month}{autoIncremental}";
//        }

//        private string GetFirstLetter(string input)
//        {
//            if (string.IsNullOrEmpty(input))
//            {
//                return "Error Occur For Prefix is Empty";
//            }
//            int length = Math.Min(input.Length, 3); // Get up to 3 characters or fewer if the input is shorter.
//            return input.Substring(0, length).ToUpper();
//        }


//        public async Task<string> GenerateCodeAsync<TEntity>(string prefix, string businessUnit, string department) where TEntity : class
//        {
//            var primaryKey = GetPrimaryKeyName<TEntity>();

//            var lastEntity = await _context.Set<TEntity>()
//                .OrderByDescending(e => EF.Property<object>(e, primaryKey)) 
//                .FirstOrDefaultAsync();


//            var lastId = lastEntity == null ? 0 : GetEntityId(lastEntity, primaryKey);

//            return GenerateCodeCore(prefix, businessUnit, department, lastId);
//        }

//        private int GetEntityId(object entity, string keyName)
//        {
//            var property = entity.GetType().GetProperty(keyName);
//            if (property == null)
//                throw new InvalidOperationException($"Property '{keyName}' not found on entity '{entity.GetType().Name}'.");

//            return Convert.ToInt32(property.GetValue(entity));
//        }

//        private string GetPrimaryKeyName<TEntity>() where TEntity : class
//        {
//            var entityType = _context.Model.FindEntityType(typeof(TEntity));
//            var primaryKey = entityType?.FindPrimaryKey();
//            return primaryKey?.Properties.FirstOrDefault()?.Name ?? throw new InvalidOperationException("No primary key defined.");
//        }




//    }
//}
