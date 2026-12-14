
using AFP.Repository.IRepository.IEmailRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Mail
{
    [Route("api/[controller]")]
    [ApiController]
    public class MailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public MailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost]
        [Route("SendMail")]
        public async Task<IActionResult> SendEmail(string email, string subject, string message)
        {
            await _emailService.SendEmailAsync(email, subject, message);
            return Ok();
        }
    }
}
