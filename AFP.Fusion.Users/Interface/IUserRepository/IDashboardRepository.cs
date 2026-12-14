using AFP.DTOS.DTOs.DashboardDtos;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IDashboardRepository
    {
        public Task<tblGetRndDashboardDataDto> GetRndDashboardData(long userId);
    }
}
