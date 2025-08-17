using FestivalApp.Models;

namespace FestivalApp.Repositories.Interfaces
{
    public interface IEvenimentRepository
    {
        Eveniment GetById(int id);
        IEnumerable<Eveniment> GetAll();
        IEnumerable<Eveniment> GetByFestivalId(int festivalId);
        IEnumerable<Eveniment> GetByArtistId(int artistId);
        void Add(Eveniment eveniment);
        void Update(Eveniment eveniment);
        void Delete(int id);
        void Save();
    }
}
