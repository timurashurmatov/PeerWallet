using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using PeerWallet.Data;
using PeerWallet.Models;
using PeerWallet.Services;

namespace PeerWallet.Forms
{
    public partial class ConfirmPassword : Form
    {
        private AuthService authService;
        private Database db;
        User loggedUser;
        public ConfirmPassword(User user)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            string connectionString = "Datasource=Database.db";
            db = new Database(connectionString);
            authService = new AuthService(db);
            loggedUser = user;
        }

        private void ConfirmBtn_Click(object sender, EventArgs e)
        {
            if (authService.LogIn(loggedUser.Username, ConfirmPasswordTxt.Text) != null)
            {
                this.DialogResult = DialogResult.OK;
            }
            this.Close();
        }
    }
}
