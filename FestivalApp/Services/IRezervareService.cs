using System.Collections.Generic;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    public interface IRezervareService
    {
        Rezervare GetRezervareById(int id);
        IEnumerable<Rezervare> GetRezervariByUserId(int userId);
        void AddRezervare(Rezervare rezervare);
        void UpdateRezervare(Rezervare rezervare);
        void DeleteRezervare(int id);
    }
}
