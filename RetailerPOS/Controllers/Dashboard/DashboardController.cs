using AFP.DATA.DbContexts.Models;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Dashboard
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : Controller
    {
        private static IDashboardRepository _dashboard = default!;
        public DashboardController(IDashboardRepository dashboard)
        {
            _dashboard = dashboard;
        }

        [HttpGet]
        [Route("GetRndDashboardData")]
        public async Task<IActionResult> GetRndDashboardData(long userId)
        {
            try
            {
                var rusult = await _dashboard.GetRndDashboardData(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
