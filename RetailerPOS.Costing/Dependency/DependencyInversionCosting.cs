using AFP.Fusion.Costing.Interface;
using AFP.Fusion.Costing.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace AFP.Fusion.Costing.Dependency
{
    public class DependencyInversionCosting
    {
        public static void RegisterServices(IServiceCollection services)
        {
            #region Costing Module
            services.AddTransient<IBookGroupRepository,BookGroupRepository>();
            services.AddTransient<IBookCostingRepository, BookCostingRepository>();
            services.AddTransient<ICostingRepositoryDDL, CostingRepositoryDDL>();

            #endregion

        }
    }
}
