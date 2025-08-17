using System.Collections.Generic;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    public interface IUserService
    {
        User GetUserById(int id);
        User GetUserByEmailAndPassword(string email, string password);
        IEnumerable<User> GetAllUsers();
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(int id);
        Task<User?> LoginAsync(string email, string parola);

    }
}
