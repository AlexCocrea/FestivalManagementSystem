using System.Collections.Generic;
using FestivalApp.Models;

namespace FestivalApp.Services
{
    public interface IBiletService
    {
        Bilet GetBiletById(int id);
        IEnumerable<Bilet> GetBileteByUserId(int userId);
        void AddBilet(Bilet bilet);
        void UpdateBilet(Bilet bilet);
        void DeleteBilet(int id);
    }
}
