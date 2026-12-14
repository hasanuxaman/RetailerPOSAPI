using AFP.Reports.Interface;
using AFP.Reports.Service;
using AFP.Repository.IRepository.EmailServiceRepository;
using AFP.Repository.IRepository.IEmailRepository;
using AFP.Repository.IRepository.INotificationRepository;
using AFP.Repository.IRepository.IUserLogRepository;
using AFP.Repository.IRepository.IUserRepository;
using AFP.Repository.IRepository.LogServiceRepository;
using AFP.Repository.IRepository.NotificationServiceRepository;
using AFP.Repository.IRepository.UserRepository;

namespace ALF_Fusion.Dependency
{
    public class DependencyInversion

    {
        public static void RegisterServices(IServiceCollection services)
        {
            #region Project Services
            services.AddTransient<IEmailService, EmailService>();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<IUserLogService, UserLogService>();
            services.AddTransient<IUploderRepository, UploderRepository>();
            #endregion
            services.AddScoped<IReportService, ReportService>();
            services.AddHttpClient();
            services.AddControllers();



        }
    }
}
