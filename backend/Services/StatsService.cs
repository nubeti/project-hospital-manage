using HospitalBooking.Repositories;

namespace HospitalBooking.Services
{
    public interface IStatsService
    {
        object GetDashboardStats();
    }

    public class StatsService : IStatsService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAppointmentRepository _appointmentRepository;

        public StatsService(IUserRepository userRepository, IAppointmentRepository appointmentRepository)
        {
            _userRepository = userRepository;
            _appointmentRepository = appointmentRepository;
        }

        public object GetDashboardStats()
        {
            return new
            {
                totalUsers = _userRepository.GetTotalUsersCount(),
                totalAppointments = _appointmentRepository.GetTotalAppointmentsCount()
            };
        }
    }
}
