using FestivalApp.Models;

namespace FestivalApp.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User GetById(int id);
        User GetByEmail(string email);
        IEnumerable<User> GetAll();
        void Add(User user);
        void Update(User user);
        void Delete(int id);
        void Save();
        User GetByEmailAndPassword(string email, string password);
        Task<User?> GetByEmailAndPasswordAsync(string email, string parola);

    }
}
