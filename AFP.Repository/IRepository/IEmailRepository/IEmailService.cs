namespace AFP.Repository.IRepository.IEmailRepository
{
    public interface IEmailService
    {
        public Task SendEmailAsync(string email, string subject, string message);
    }
}
