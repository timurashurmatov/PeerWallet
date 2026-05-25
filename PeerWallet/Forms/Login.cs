using PeerWallet.Data;
using PeerWallet.Forms;
using PeerWallet.Models;
using PeerWallet.Services;
using System.Configuration;
using System.Security.Cryptography.X509Certificates;

namespace PeerWallet
{
    public partial class Login : Form
    {
        Database db;
        AuthService service;
        User currentUser;

        public Login()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            string connectionString = "Datasource=Database.db";

            db = new Database(connectionString);
            db.Initialize();

            service = new AuthService(db);

            LogInPnl.Visible = true;
            SignUpPnl.Visible = false;
        }

        private void Clear()
        {
            SignUpUsernameTxt.Text = null;
            SignUpPasswordTxt.Text = null;

            LogInUsernameTxt.Text = null;
            LogInPasswordTxt.Text = null;
        }

        private void SignUpBtn_Clicked(object sender, EventArgs e)
        {
            string username = SignUpUsernameTxt.Text;
            string password = SignUpPasswordTxt.Text;
            int error;

            currentUser = service.Register(username, password, out error);
            if (currentUser == null)
            {
                switch(error)
                {
                    case 1: MessageBox.Show("Username too short or too long."); break;
                    case 2: MessageBox.Show("Password needs to be at least 8 chars."); break;
                    case 3: MessageBox.Show("Username already exists."); break;
                }
                return;
            }

            Clear();

            MessageBox.Show("Account successfully created.");

            var app = new App(currentUser);

            app.Show();

            this.Hide();
        }

        private void LogInBtn_Clicked(object sender, EventArgs e)
        {
            string username = LogInUsernameTxt.Text;
            string password = LogInPasswordTxt.Text;

            service = new AuthService(db);

            var loggedUser = service.LogIn(username, password);

            if (loggedUser == null)
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            Clear();

            MessageBox.Show("Logging in...");

            var app = new App(loggedUser);

            app.Show();

            this.Hide();

        }

        private void SignUpLnk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogInPnl.Visible = false;
            SignUpPnl.Visible = true;

            Clear();
        }

        private void LogInLnk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LogInPnl.Visible = true;
            SignUpPnl.Visible = false;

            Clear();
        }
    }
}
