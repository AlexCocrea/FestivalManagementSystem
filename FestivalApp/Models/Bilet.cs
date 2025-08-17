namespace FestivalApp.Models
{
    public class Bilet
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int FestivalId { get; set; }
        public Festival Festival { get; set; }

        public string Categorie { get; set; }
        public decimal Pret { get; set; }
    }
}
