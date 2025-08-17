using FestivalApp.Data;
using FestivalApp.Models;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Repositories.Implementations
{
    public class FestivalRepository : IFestivalRepository
    {
        private readonly FestivalContext context;

        public FestivalRepository(FestivalContext context) => this.context = context;

        public Festival GetById(int id) => context.Festivaluri.Find(id);

        public IEnumerable<Festival> GetAll() => context.Festivaluri.ToList();

        public void Add(Festival festival) => context.Festivaluri.Add(festival);

        public void Update(Festival festival) => context.Festivaluri.Update(festival);

        public void Delete(int id)
        {
            var fest = GetById(id);
            if (fest != null) context.Festivaluri.Remove(fest);
        }

        public void Save() => context.SaveChanges();
    }
}
