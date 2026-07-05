using HospitalBooking.Models;
using HospitalBooking.Repositories;

namespace HospitalBooking.Services
{
    public interface IAuthService
    {
        User? Login(string username, string password);
        bool RegisterUser(RegisterRequest req);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User? Login(string username, string password)
        {
            return _userRepository.GetUserByUsernameAndPassword(username, password);
        }

        public bool RegisterUser(RegisterRequest req)
        {
            if (_userRepository.CheckUserExists(req.Username))
            {
                return false;
            }

            var user = new User
            {
                Username = req.Username,
                Password = req.Password,
                FullName = req.FullName,
                Phone = req.Phone,
                Age = req.Age,
                Role = "User"
            };

            _userRepository.AddUser(user);
            return true;
        }
    }
}
