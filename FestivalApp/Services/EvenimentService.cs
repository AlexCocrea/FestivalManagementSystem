using System.Collections.Generic;
using FestivalApp.Models;
using FestivalApp.Repositories;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Services
{
    public class EvenimentService : IEvenimentService
    {
        private readonly IEvenimentRepository _evenimentRepo;

        public EvenimentService(IEvenimentRepository evenimentRepo)
        {
            _evenimentRepo = evenimentRepo;
        }

        public Eveniment GetEvenimentById(int id) => _evenimentRepo.GetById(id);

        public IEnumerable<Eveniment> GetEvenimenteByFestivalId(int festivalId) =>
            _evenimentRepo.GetByFestivalId(festivalId);

        public void AddEveniment(Eveniment eveniment) => _evenimentRepo.Add(eveniment);

        public void UpdateEveniment(Eveniment eveniment) => _evenimentRepo.Update(eveniment);

        public void DeleteEveniment(int id) => _evenimentRepo.Delete(id);

        public IEnumerable<Eveniment> GetEvenimenteByArtistId(int artistId) =>
    _evenimentRepo.GetByArtistId(artistId);

    }
}
