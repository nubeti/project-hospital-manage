using System.Collections.Generic;
using HospitalBooking.Models;

namespace HospitalBooking.Repositories
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAllUsers();
        IEnumerable<User> GetDoctors();
        User? GetUserByUsernameAndPassword(string username, string password);
        bool CheckUserExists(string username);
        void AddUser(User user);
        int GetTotalUsersCount();
    }
}
