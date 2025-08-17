using FestivalApp.Models;

namespace FestivalApp.Repositories.Interfaces
{
    public interface IBiletRepository
    {
        Bilet GetById(int id);
        IEnumerable<Bilet> GetAll();
        IEnumerable<Bilet> GetByUserId(int userId);
        void Add(Bilet bilet);
        void Update(Bilet bilet);
        void Delete(int id);
        void Save();
    }
}
