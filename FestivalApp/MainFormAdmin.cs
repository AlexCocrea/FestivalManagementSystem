using FestivalApp.Models;
using FestivalApp.Services;
using System;
using System.Windows.Forms;

namespace FestivalApp
{
    public partial class MainFormAdmin : Form, IMainFormWithUser
    {
        private User _admin;
        private readonly IFestivalService _festivalService;

        public MainFormAdmin(IFestivalService festivalService)
        {
            InitializeComponent();
            _festivalService = festivalService;
        }

        public void SetCurrentUser(User user)
        {
            _admin = user;
        }

        private void MainFormAdmin_Load(object sender, EventArgs e)
        {
            if (_admin == null)
            {
                MessageBox.Show("Administratorul nu este setat!");
                return;
            }
            RefreshFestivaluri();
        }

        private void RefreshFestivaluri()
        {
            listBoxFestivaluri.Items.Clear();
            var festivaluri = _festivalService.GetAllFestivals();
            foreach (var f in festivaluri)
            {
                listBoxFestivaluri.Items.Add(new ListItem<Festival>(f, f.Nume));
            }
        }

        private void btnAdauga_Click(object sender, EventArgs e)
        {
            var festival = new Festival
            {
                Nume = txtNume.Text,
                Locatie = txtLocatie.Text,
                DataInceput = dateTimeStart.Value,
                DataSfarsit = dateTimeEnd.Value
            };
            _festivalService.AddFestival(festival);
            RefreshFestivaluri();
        }

        private void btnModifica_Click(object sender, EventArgs e)
        {
            if (listBoxFestivaluri.SelectedItem is ListItem<Festival> item)
            {
                var festival = item.Value;
                festival.Nume = txtNume.Text;
                festival.Locatie = txtLocatie.Text;
                festival.DataInceput = dateTimeStart.Value;
                festival.DataSfarsit = dateTimeEnd.Value;
                _festivalService.UpdateFestival(festival);
                RefreshFestivaluri();
            }
        }

        private void btnSterge_Click(object sender, EventArgs e)
        {
            if (listBoxFestivaluri.SelectedItem is ListItem<Festival> item)
            {
                _festivalService.DeleteFestival(item.Value.Id);
                RefreshFestivaluri();
            }
        }

        private void listBoxFestivaluri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxFestivaluri.SelectedItem is ListItem<Festival> item)
            {
                var f = item.Value;
                txtNume.Text = f.Nume;
                txtLocatie.Text = f.Locatie;
                dateTimeStart.Value = f.DataInceput;
                dateTimeEnd.Value = f.DataSfarsit;
            }
        }
    }
}
