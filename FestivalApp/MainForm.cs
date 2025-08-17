using FestivalApp.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace FestivalApp
{
    public partial class MainForm : Form
    {
        private User _currentUser;

        public MainForm()
        {
            InitializeComponent();
        }

        public void SetCurrentUser(User user)
        {
            _currentUser = user;
            lblWelcome.Text = $"Bine ai venit, {_currentUser.Nume} {_currentUser.Prenume}!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            var loginForm = Program.ServiceProvider.GetRequiredService<LoginForm>();
            loginForm.Show();
        }
    }
}
