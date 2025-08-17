using FestivalApp.Models;

namespace FestivalApp.Repositories.Interfaces
{
    public interface IRezervareRepository
    {
        Rezervare GetById(int id);
        IEnumerable<Rezervare> GetAll();
        IEnumerable<Rezervare> GetByUserId(int userId);
        IEnumerable<Rezervare> GetByEvenimentId(int evenimentId);
        void Add(Rezervare rezervare);
        void Update(Rezervare rezervare);
        void Delete(int id);
        void Save();
    }
}
