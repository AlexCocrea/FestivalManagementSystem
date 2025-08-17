using FestivalApp.Data;
using FestivalApp.Models;
using FestivalApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FestivalApp.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly FestivalContext context;

        public UserRepository(FestivalContext context) => this.context = context;

        public User GetById(int id) => context.Users.Find(id);

        public User GetByEmail(string email) =>
            context.Users.FirstOrDefault(u => u.Email == email);

        public IEnumerable<User> GetAll() => context.Users.ToList();

        public void Add(User user) => context.Users.Add(user);

        public void Update(User user) => context.Users.Update(user);

        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null) context.Users.Remove(user);
        }

        public void Save() => context.SaveChanges();

        public User GetByEmailAndPassword(string email, string password)
        {
            return context.Users
                .FirstOrDefault(u => u.Email == email && u.Parola == password);
        }

        public async Task<User?> GetByEmailAndPasswordAsync(string email, string parola)
        {
            return await context.Users
                                 .FirstOrDefaultAsync(u => u.Email == email && u.Parola == parola);
        }

    }
}
