using System.Collections.Generic;
using FestivalApp.Models;
using FestivalApp.Repositories;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Services
{
    public class RezervareService : IRezervareService
    {
        private readonly IRezervareRepository _rezervareRepo;

        public RezervareService(IRezervareRepository rezervareRepo)
        {
            _rezervareRepo = rezervareRepo;
        }

        public Rezervare GetRezervareById(int id) => _rezervareRepo.GetById(id);

        public IEnumerable<Rezervare> GetRezervariByUserId(int userId) =>
            _rezervareRepo.GetByUserId(userId);

        public void AddRezervare(Rezervare rezervare) => _rezervareRepo.Add(rezervare);

        public void UpdateRezervare(Rezervare rezervare) => _rezervareRepo.Update(rezervare);

        public void DeleteRezervare(int id) => _rezervareRepo.Delete(id);
    }
}
