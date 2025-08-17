using FestivalApp.Models;
using FestivalApp.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FestivalApp
{
    public partial class MainFormUser : Form, IMainFormWithUser
    {
        private readonly IFestivalService _festivalService;
        private readonly IEvenimentService _evenimentService;
        private readonly IRezervareService _rezervareService;
        private User _currentUser;

        public MainFormUser(IFestivalService festivalService, IEvenimentService evenimentService, IRezervareService rezervareService)
        {
            InitializeComponent();
            _festivalService = festivalService;
            _evenimentService = evenimentService;
            _rezervareService = rezervareService;
        }

        public void SetCurrentUser(User user)
        {
            _currentUser = user;
        }

        private void MainFormUser_Load(object sender, EventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Utilizatorul curent nu este setat!");
                return;
            }

            var festivaluri = _festivalService.GetAllFestivals().ToList();
            var rezervari = _rezervareService.GetRezervariByUserId(_currentUser.Id).ToList();
            var evenimenteCuRezervari = rezervari.Select(r => _evenimentService.GetEvenimentById(r.EvenimentId)).ToList();
            var festivaluriCuRezervari = evenimenteCuRezervari.Select(e => e.FestivalId).Distinct().ToHashSet();

            listBoxFestivaluri.Items.Clear();

            foreach (var festival in festivaluri)
            {
                var itemText = festivaluriCuRezervari.Contains(festival.Id)
                    ? $"[Rezervat] {festival.Nume}" : festival.Nume;

                listBoxFestivaluri.Items.Add(new ListItem<Festival>(festival, itemText));
            }
        }

        private void listBoxFestivaluri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxFestivaluri.SelectedItem is ListItem<Festival> item)
            {
                var festivalId = item.Value.Id;
                var evenimente = _evenimentService.GetEvenimenteByFestivalId(festivalId).ToList();

                listBoxEvenimente.Items.Clear();
                foreach (var ev in evenimente)
                {
                    listBoxEvenimente.Items.Add(new ListItem<Eveniment>(ev, $"{ev.Nume} - {ev.Data.ToShortDateString()} {ev.Ora}"));
                }
            }
        }

        private void btnRezerva_Click(object sender, EventArgs e)
        {
            if (listBoxEvenimente.SelectedItem is ListItem<Eveniment> evItem)
            {
                var rezervare = new Rezervare
                {
                    UserId = _currentUser.Id,
                    EvenimentId = evItem.Value.Id,
                    Status = "In asteptare"
                };

                _rezervareService.AddRezervare(rezervare);
                MessageBox.Show("Rezervare trimisa!");
                MainFormUser_Load(null, null);
            }
            else
            {
                MessageBox.Show("Selecteaza un eveniment!");
            }
        }
    }

    public class ListItem<T>
    {
        public T Value { get; }
        public string Text { get; }

        public ListItem(T value, string text)
        {
            Value = value;
            Text = text;
        }

        public override string ToString() => Text;
    }
}
