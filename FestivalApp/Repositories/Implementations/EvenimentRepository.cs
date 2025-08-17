using FestivalApp.Data;
using FestivalApp.Models;
using FestivalApp.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FestivalApp.Repositories.Implementations
{
    public class EvenimentRepository : IEvenimentRepository
    {
        private readonly FestivalContext context;

        public EvenimentRepository(FestivalContext context) => this.context = context;

        public Eveniment GetById(int id) => context.Evenimente.Find(id);

        public IEnumerable<Eveniment> GetAll() => context.Evenimente.ToList();

        public IEnumerable<Eveniment> GetByFestivalId(int festivalId) =>
            context.Evenimente.Where(e => e.FestivalId == festivalId).ToList();

        public IEnumerable<Eveniment> GetByArtistId(int artistId) =>
            context.Evenimente.Where(e => e.ArtistId == artistId).ToList();

        public void Add(Eveniment eveniment) => context.Evenimente.Add(eveniment);

        public void Update(Eveniment eveniment) => context.Evenimente.Update(eveniment);

        public void Delete(int id)
        {
            var ev = GetById(id);
            if (ev != null) context.Evenimente.Remove(ev);
        }

        public void Save() => context.SaveChanges();
    }
}
