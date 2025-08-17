namespace FestivalApp.Models
{
    public class Rezervare
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int EvenimentId { get; set; }
        public Eveniment Eveniment { get; set; }

        public string Status { get; set; }
    }
}
