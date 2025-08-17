using FestivalApp.Data;
using FestivalApp.Models;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Repositories.Implementations
{
    public class RezervareRepository : IRezervareRepository
    {
        private readonly FestivalContext context;

        public RezervareRepository(FestivalContext context) => this.context = context;

        public Rezervare GetById(int id) => context.Rezervari.Find(id);

        public IEnumerable<Rezervare> GetAll() => context.Rezervari.ToList();

        public IEnumerable<Rezervare> GetByUserId(int userId) =>
            context.Rezervari.Where(r => r.UserId == userId).ToList();

        public IEnumerable<Rezervare> GetByEvenimentId(int evenimentId) =>
            context.Rezervari.Where(r => r.EvenimentId == evenimentId).ToList();

        public void Add(Rezervare rezervare) => context.Rezervari.Add(rezervare);

        public void Update(Rezervare rezervare) => context.Rezervari.Update(rezervare);

        public void Delete(int id)
        {
            var r = GetById(id);
            if (r != null) context.Rezervari.Remove(r);
        }

        public void Save() => context.SaveChanges();
    }
}
