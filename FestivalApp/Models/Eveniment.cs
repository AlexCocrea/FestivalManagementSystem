namespace FestivalApp.Models
{
    public class Eveniment
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Descriere { get; set; }
        public DateTime Data { get; set; }
        public TimeSpan Ora { get; set; }

        public int FestivalId { get; set; }
        public Festival Festival { get; set; }

        public int ArtistId { get; set; }
        public User Artist { get; set; }

        public ICollection<Rezervare> Rezervari { get; set; }
    }
}
