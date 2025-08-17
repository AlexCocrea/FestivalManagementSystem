namespace FestivalApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Prenume { get; set; }
        public string Email { get; set; }
        public string Parola { get; set; }
        public string Tip { get; set; }

        public ICollection<Bilet> Bilete { get; set; }
        public ICollection<Rezervare> Rezervari { get; set; }
        public ICollection<Eveniment> EvenimenteArtist { get; set; }
    }
}
