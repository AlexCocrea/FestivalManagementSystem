using System.Collections.Generic;
using FestivalApp.Models;
using FestivalApp.Repositories;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Services
{
    public class BiletService : IBiletService
    {
        private readonly IBiletRepository _biletRepo;

        public BiletService(IBiletRepository biletRepo)
        {
            _biletRepo = biletRepo;
        }

        public Bilet GetBiletById(int id) => _biletRepo.GetById(id);

        public IEnumerable<Bilet> GetBileteByUserId(int userId) => _biletRepo.GetByUserId(userId);

        public void AddBilet(Bilet bilet) => _biletRepo.Add(bilet);

        public void UpdateBilet(Bilet bilet) => _biletRepo.Update(bilet);

        public void DeleteBilet(int id) => _biletRepo.Delete(id);
    }
}
