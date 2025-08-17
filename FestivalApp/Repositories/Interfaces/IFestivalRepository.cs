using FestivalApp.Models;

namespace FestivalApp.Repositories.Interfaces
{
    public interface IFestivalRepository
    {
        Festival GetById(int id);
        IEnumerable<Festival> GetAll();
        void Add(Festival festival);
        void Update(Festival festival);
        void Delete(int id);
        void Save();
    }
}
