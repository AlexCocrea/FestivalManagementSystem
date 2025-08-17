using System.Collections.Generic;
using FestivalApp.Models;
using FestivalApp.Repositories;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Services
{
    public class FestivalService : IFestivalService
    {
        private readonly IFestivalRepository _festivalRepo;

        public FestivalService(IFestivalRepository festivalRepo)
        {
            _festivalRepo = festivalRepo;
        }

        public Festival GetFestivalById(int id) => _festivalRepo.GetById(id);

        public IEnumerable<Festival> GetAllFestivals() => _festivalRepo.GetAll();

        public void AddFestival(Festival festival)
        {
            _festivalRepo.Add(festival);
            _festivalRepo.Save();
        }

        public void UpdateFestival(Festival festival)
        {
            _festivalRepo.Update(festival);
            _festivalRepo.Save();
        }

        public void DeleteFestival(int id)
        {
            _festivalRepo.Delete(id);
            _festivalRepo.Save();
        }

    }
}
