using System.Collections.Generic;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    public interface IEvenimentService
    {
        Eveniment GetEvenimentById(int id);
        IEnumerable<Eveniment> GetEvenimenteByFestivalId(int festivalId);
        void AddEveniment(Eveniment eveniment);
        void UpdateEveniment(Eveniment eveniment);
        void DeleteEveniment(int id);

        IEnumerable<Eveniment> GetEvenimenteByArtistId(int artistId);

    }
}
