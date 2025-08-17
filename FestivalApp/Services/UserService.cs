using System.Collections.Generic;
using FestivalApp.Models;
using FestivalApp.Repositories;
using FestivalApp.Repositories.Implementations;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public User GetUserById(int id) => _userRepo.GetById(id);

        public User GetUserByEmailAndPassword(string email, string password) =>
            _userRepo.GetByEmailAndPassword(email, password);

        public IEnumerable<User> GetAllUsers() => _userRepo.GetAll();

        public void AddUser(User user) => _userRepo.Add(user);

        public void UpdateUser(User user) => _userRepo.Update(user);

        public void DeleteUser(int id) => _userRepo.Delete(id);

        public async Task<User?> LoginAsync(string email, string parola)
        {
            return await _userRepo.GetByEmailAndPasswordAsync(email, parola);
        }

    }
}
