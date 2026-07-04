using System.Collections.Generic;
using System.Linq;
using HospitalBooking.Models;

namespace HospitalBooking.Repositories
{
    public class UserRepository : IUserRepository
    {
        public IEnumerable<User> GetAllUsers()
        {
            return DataManager.Data.Users;
        }

        public IEnumerable<User> GetDoctors()
        {
            return DataManager.Data.Users.Where(u => u.Role == "Doctor");
        }

        public User? GetUserByUsernameAndPassword(string username, string password)
        {
            return DataManager.Data.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public int GetTotalUsersCount()
        {
            return DataManager.Data.Users.Count;
        }

        public bool CheckUserExists(string username)
        {
            return DataManager.Data.Users.Any(u => u.Username == username);
        }

        public void AddUser(User user)
        {
            DataManager.Data.Users.Add(user);
            DataManager.SaveData();
        }
    }
}
