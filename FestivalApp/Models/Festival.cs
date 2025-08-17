namespace FestivalApp.Models
{
    public class Festival
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public string Locatie { get; set; }
        public DateTime DataInceput { get; set; }
        public DateTime DataSfarsit { get; set; }

        public ICollection<Eveniment> Evenimente { get; set; }
        public ICollection<Bilet> Bilete { get; set; }
    }
}
