using FestivalApp.Data;
using FestivalApp.Models;
using FestivalApp.Repositories.Interfaces;

namespace FestivalApp.Repositories.Implementations
{
    public class BiletRepository : IBiletRepository
    {
        private readonly FestivalContext context;

        public BiletRepository(FestivalContext context) => this.context = context;

        public Bilet GetById(int id) => context.Bilete.Find(id);

        public IEnumerable<Bilet> GetAll() => context.Bilete.ToList();

        public IEnumerable<Bilet> GetByUserId(int userId) =>
            context.Bilete.Where(b => b.UserId == userId).ToList();

        public void Add(Bilet bilet) => context.Bilete.Add(bilet);

        public void Update(Bilet bilet) => context.Bilete.Update(bilet);

        public void Delete(int id)
        {
            var bilet = GetById(id);
            if (bilet != null) context.Bilete.Remove(bilet);
        }

        public void Save() => context.SaveChanges();
    }
}
