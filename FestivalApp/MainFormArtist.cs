using FestivalApp.Models;
using FestivalApp.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FestivalApp
{
    public partial class MainFormArtist : Form, IMainFormWithUser
    {
        private User _artist;
        private readonly IEvenimentService _evenimentService;

        public MainFormArtist(IEvenimentService evenimentService)
        {
            InitializeComponent();
            _evenimentService = evenimentService;
        }

        public void SetCurrentUser(User user)
        {
            _artist = user;
        }

        private void MainFormArtist_Load(object sender, EventArgs e)
        {
            if (_artist == null)
            {
                MessageBox.Show("Artistul nu este setat!");
                return;
            }
            AfiseazaEvenimenteArtist();
        }

        private void AfiseazaEvenimenteArtist()
        {
            listBoxEvenimente.Items.Clear();

            var aleMele = _evenimentService.GetEvenimenteByArtistId(_artist.Id).ToList();

            foreach (var ev in aleMele)
            {
                listBoxEvenimente.Items.Add($"{ev.Nume} - {ev.Festival?.Locatie} - {ev.Data:dd/MM/yyyy}");
            }

            if (!aleMele.Any())
            {
                listBoxEvenimente.Items.Add("Nu ai evenimente atribuite.");
            }
        }
    }
}
