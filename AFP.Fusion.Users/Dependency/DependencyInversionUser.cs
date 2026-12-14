using AFP.Fusion.User.Interface.IUserRepository;
using AFP.Fusion.User.REPOSITORY.UserRepository;
using Microsoft.Extensions.DependencyInjection;

namespace ALF_Fusion.DependencyContainer
{
    public class DependencyInversionUser

    {
        public static void RegisterServices(IServiceCollection services)
        {
          
        

            #region User Module
            services.AddTransient<IAuthRepository, AuthRepository>();
            services.AddTransient<IUserMenuRepository, UserMenuRepository>();
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IUserRepositoryDDL, UserRepositoryDDL>();
            //services.AddTransient<IUserGroupService, UserGroupService>();
            services.AddTransient<IUserApprovalRepository, UserApprovalRepository>();
            services.AddTransient<IGlobalSettingsRepository, GlobalSettingsRepository>();
            services.AddTransient<IDashboardRepository, DashboardRepository>();
            #endregion

       

        }
    }
}
