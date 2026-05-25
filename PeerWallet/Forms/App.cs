using PeerWallet.Data;
using PeerWallet.Models;
using PeerWallet.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging.Effects;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace PeerWallet.Forms
{
    public partial class App : Form
    {
        Database db;
        TransferService transferService;
        User loggedUser;
        UserRepository userRepository;
        TransactionService transactionsService;
        List<Transaction> transactions;
        FriendRepository friendRepository;
        FriendService friendService;

        private List<Panel> panels;
        private List<Button> buttons;

        public App(User user)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            string connectionString = "Datasource=Database.db";

            db = new Database(connectionString);
            db.Initialize();

            loggedUser = user;

            transferService = new TransferService(db);
            userRepository = new UserRepository(db);
            transactionsService = new TransactionService(db);
            transactions = new List<Transaction>();
            transactions = transactionsService.LoadTransactions(loggedUser.Username);
            friendRepository = new FriendRepository(db);
            friendService = new FriendService(db);

            buttons = new List<Button>
            {
                HomeBtn,
                DepositBtn,
                TransferBtn,
                TransactionsBtn,
            };

            panels = new List<Panel>
            {
                HomePnl,
                DepositPnl,
                TransferPnl,
                TransactionsPnl,
                FriendsPnl
            };

            CloseOtherPnls(HomePnl);
            GreetingLbl.Text = $"Welcome, {loggedUser.Username}";
            BalanceLbl.Text = loggedUser.Balance.ToString("0.00");

            SelectedBtn(HomeBtn);
        }

        private void SelectedBtn(Button selected)
        {
            foreach (var b in buttons)
                b.BackColor = Color.White;

            selected.BackColor = Color.FromArgb(128, 255, 255);
        }

        private void CloseOtherPnls(Panel currentPanel)
        {
            foreach (var p in panels)
            {
                p.Visible = false;
            }

            currentPanel.Visible = true;
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            CloseOtherPnls(HomePnl);
            SelectedBtn(HomeBtn);

            userRepository.UpdateBalance(loggedUser.Username, loggedUser.Balance);
            BalanceLbl.Text = loggedUser.Balance.ToString("0.00");
        }

        private void TransferBtn_Click(object sender, EventArgs e)
        {
            CloseOtherPnls(TransferPnl);
            SelectedBtn(TransferBtn);
        }

        private void TransactionsBtn_Click(object sender, EventArgs e)
        {
            var dialogForm = new ConfirmPassword(loggedUser);

            if (dialogForm.ShowDialog() == DialogResult.OK)
            {
                transactions = transactionsService.LoadTransactions(loggedUser.Username);
                TransactionsDataGrid.DataSource = null;
                TransactionsDataGrid.DataSource = transactions;
                CloseOtherPnls(TransactionsPnl);
                SelectedBtn(TransactionsBtn);
            }
            else
            {
                MessageBox.Show("Invalid password validation.");
            }
        }

        private void FriendsPicBtn_Click(object sender, EventArgs e)
        {
            FriendsListBox.DataSource = friendService.LoadFriends(loggedUser.Username);
            FriendsListBox.DisplayMember = "FriendUser";
            FriendsPnl.Visible = true;
        }

        private void TransferConfirmBtn_Click(object sender, EventArgs e)
        {
            string username = TransferUsernameTxt.Text;
            decimal amount = TransferAmountNum.Value;

            var dialogForm = new ConfirmPassword(loggedUser);

            if (dialogForm.ShowDialog() == DialogResult.OK)
            {
                switch (transferService.Transfer(loggedUser.Username, username, amount))
                {
                    case 2: MessageBox.Show("Invalid transfer amount."); break;
                    case 1: MessageBox.Show("Invalid username."); break;
                    default:
                        transactionsService.AddTransaction(loggedUser.Username, username, amount, "Transfer");
                        MessageBox.Show("Successful transfer.");
                        loggedUser = userRepository.FindUser(loggedUser.Username);
                        BalanceLbl.Text = loggedUser.Balance.ToString("0.00");
                        break;
                }
            }
            else
            {
                MessageBox.Show("Invalid password validation.");
            }

            TransferUsernameTxt.Text = null;
            TransferAmountNum.Value = 0;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            CloseOtherPnls(DepositPnl);
            SelectedBtn(DepositBtn);
        }

        private void DepositConfirmBtn_Click(object sender, EventArgs e)
        {
            var dialogForm = new ConfirmPassword(loggedUser);

            if (dialogForm.ShowDialog() == DialogResult.OK)
            {
                loggedUser.ChangeBalance(DepositAmountNum.Value);
                userRepository.UpdateBalance(loggedUser.Username, loggedUser.Balance);
                BalanceLbl.Text = loggedUser.Balance.ToString("0.00");

                transactionsService.AddTransaction("System", loggedUser.Username, DepositAmountNum.Value, "Deposit");
            }
            else
            {
                MessageBox.Show("Invalid password validation.");
            }

            DepositAmountNum.Value = 0;
        }

        private void AddFriendBtn_Click(object sender, EventArgs e)
        {
            int result = friendService.AddFriend(loggedUser.Username, AddFriendTxt.Text);
            switch (result)
            {
                case 1: MessageBox.Show("Null user."); break;
                case 2: MessageBox.Show("Cannot add yourself as a friend."); break;
                case 3: MessageBox.Show("Already your friend."); break;
                case 4: MessageBox.Show("User doesn't exist."); break;
                default: MessageBox.Show("Successfully added new friend."); break;
            }

            FriendsListBox.DataSource = friendService.LoadFriends(loggedUser.Username);
        }

        private void GoBackBtn_Click(object sender, EventArgs e)
        {
            FriendsPnl.Visible = false;
        }
    }
}
