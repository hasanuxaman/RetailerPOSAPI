using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AFP.Fusion.Procurment.Repository.Interface.IRepository
{
    public interface ICodeGeneratorService
    {

        /// <summary>
        /// Generates a unique code for a specific entity type.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="prefix">The prefix for the code.</param>
        /// <param name="businessUnit">The business unit associated with the code.</param>
        /// <param name="department">The department associated with the code.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the generated code.</returns>
        Task<string> GenerateCodeAsync<TEntity>(string prefix, string businessUnit, string department) where TEntity : class;

        /// <summary>
        /// Generates a unique code for an entity using its name dynamically.
        /// </summary>
        /// <param name="prefix">The prefix for the code.</param>
        /// <param name="businessUnit">The business unit associated with the code.</param>
        /// <param name="department">The department associated with the code.</param>
        /// <param name="entityName">The name of the entity type.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the generated code.</returns>
        Task<string> GenerateCodeForEntityAsync(string prefix, string businessUnit, string department, string entityName);


    }
}
