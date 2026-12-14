using AFP.Fusion.RnD.Interface.IRnDRepository;
using AFP.Fusion.User.Interface.RND;
using AFP.Fusion.User.REPOSITORY.RND;
using AFP.Fusion.RnD.REPOSITORY.IRnDRepository;
using Microsoft.Extensions.DependencyInjection;
using AFP.Fusion.RnD.Repository.RnDRepository;

namespace AFP.Fusion.RnD.Dependency 
{ 
    public class DependencyInversionRnD
    {
        public static void RegisterServices(IServiceCollection services)
        {

            #region RND Module
            services.AddTransient<IBookRepository, BookRepository>();
            services.AddTransient<IRnDRepositoryDDL, RnDRepositoryDDL>();
            services.AddTransient<IBookProjectRepository, BookProjectRepository>();
            services.AddTransient<IBookPlanRepository, BookPlanRepository>();
            services.AddTransient<IBookApprovalRepository, BookApprovalRepository>();
            services.AddTransient<IBookWorkOrderRepository, BookWorkOrderRepository>();
            services.AddTransient<IBookMatterArchiveRepository, BookMatterArchiveRepository>();
            services.AddTransient<IRndAdjustmentRepository, RndAdjustmentRepository>();
            services.AddTransient<IRnDReportsRepository, RnDReportsRepository>();
            services.AddTransient<IRndWriterBillRepository, RndWriterBillRepository>();
            
            #endregion

        }
    }
}
