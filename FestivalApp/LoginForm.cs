using FestivalApp.Models;
using FestivalApp.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace FestivalApp
{
    public partial class LoginForm : Form
    {
        private readonly IUserService _userService;

        public LoginForm(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var parola = txtParola.Text;

            var user = await _userService.LoginAsync(email, parola);

            if (user != null)
            {
                this.Hide();

                Form mainForm;

                switch (user.Tip.ToLower())
                {
                    case "user":
                        mainForm = Program.ServiceProvider.GetRequiredService<MainFormUser>();
                        break;
                    case "admin":
                        mainForm = Program.ServiceProvider.GetRequiredService<MainFormAdmin>();
                        break;
                    case "artist":
                        mainForm = Program.ServiceProvider.GetRequiredService<MainFormArtist>();
                        break;
                    default:
                        MessageBox.Show("Tipul de utilizator nu este recunoscut.");
                        this.Show();
                        return;
                }

                if (mainForm is IMainFormWithUser mainWithUser)
                {
                    mainWithUser.SetCurrentUser(user);
                }
                else
                {
                    MessageBox.Show("Formul nu implementeaza IMainFormWithUser!");
                }


                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Email sau parola incorecta!");
            }
        }

    }
}
