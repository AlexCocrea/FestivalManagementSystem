using System.Collections.Generic;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    public interface IFestivalService
    {
        Festival GetFestivalById(int id);
        IEnumerable<Festival> GetAllFestivals();
        void AddFestival(Festival festival);
        void UpdateFestival(Festival festival);
        void DeleteFestival(int id);
    }
}
