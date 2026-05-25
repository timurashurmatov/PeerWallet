namespace PeerWallet.Forms
{
    partial class App
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(App));
            label1 = new Label();
            label2 = new Label();
            BalanceLbl = new Label();
            GreetingLbl = new Label();
            pictureBox1 = new PictureBox();
            HomePnl = new Panel();
            HomeBtn = new Button();
            TransferBtn = new Button();
            TransactionsBtn = new Button();
            FriendsPicBtn = new PictureBox();
            TransferPnl = new Panel();
            TransferAmountNum = new NumericUpDown();
            TransferUsernameTxt = new TextBox();
            label5 = new Label();
            label3 = new Label();
            TransferConfirmBtn = new Button();
            label4 = new Label();
            DepositBtn = new Button();
            DepositPnl = new Panel();
            DepositAmountNum = new NumericUpDown();
            label6 = new Label();
            DepositConfirmBtn = new Button();
            TransactionsPnl = new Panel();
            label7 = new Label();
            TransactionsDataGrid = new DataGridView();
            FriendsPnl = new Panel();
            GoBackBtn = new PictureBox();
            label10 = new Label();
            AddFriendTxt = new TextBox();
            label8 = new Label();
            AddFriendBtn = new Button();
            FriendsListBox = new ListBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            HomePnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)FriendsPicBtn).BeginInit();
            TransferPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TransferAmountNum).BeginInit();
            DepositPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DepositAmountNum).BeginInit();
            TransactionsPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TransactionsDataGrid).BeginInit();
            FriendsPnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GoBackBtn).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Display", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(205, 30);
            label1.Name = "label1";
            label1.Size = new Size(364, 85);
            label1.TabIndex = 0;
            label1.Text = "PeerWallet";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24F);
            label2.Location = new Point(312, 45);
            label2.Name = "label2";
            label2.Size = new Size(135, 45);
            label2.TabIndex = 1;
            label2.Text = "Balance:";
            // 
            // BalanceLbl
            // 
            BalanceLbl.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BalanceLbl.Location = new Point(266, 102);
            BalanceLbl.Name = "BalanceLbl";
            BalanceLbl.Size = new Size(219, 65);
            BalanceLbl.TabIndex = 2;
            BalanceLbl.Text = "0";
            BalanceLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GreetingLbl
            // 
            GreetingLbl.Font = new Font("Segoe UI", 24F);
            GreetingLbl.Location = new Point(236, 0);
            GreetingLbl.Name = "GreetingLbl";
            GreetingLbl.Size = new Size(283, 45);
            GreetingLbl.TabIndex = 3;
            GreetingLbl.Text = "Welcome, User";
            GreetingLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.DodgerBlue;
            pictureBox1.Location = new Point(253, 92);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(245, 84);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // HomePnl
            // 
            HomePnl.BackColor = SystemColors.Control;
            HomePnl.Controls.Add(BalanceLbl);
            HomePnl.Controls.Add(pictureBox1);
            HomePnl.Controls.Add(GreetingLbl);
            HomePnl.Controls.Add(label2);
            HomePnl.Location = new Point(0, 332);
            HomePnl.Name = "HomePnl";
            HomePnl.Size = new Size(784, 226);
            HomePnl.TabIndex = 5;
            HomePnl.Visible = false;
            // 
            // HomeBtn
            // 
            HomeBtn.BackColor = Color.White;
            HomeBtn.ForeColor = SystemColors.ControlText;
            HomeBtn.Location = new Point(312, 164);
            HomeBtn.Name = "HomeBtn";
            HomeBtn.Size = new Size(135, 40);
            HomeBtn.TabIndex = 6;
            HomeBtn.Text = "Home";
            HomeBtn.UseVisualStyleBackColor = false;
            HomeBtn.Click += HomeBtn_Click;
            // 
            // TransferBtn
            // 
            TransferBtn.Location = new Point(384, 210);
            TransferBtn.Name = "TransferBtn";
            TransferBtn.Size = new Size(135, 40);
            TransferBtn.TabIndex = 7;
            TransferBtn.Text = "Tranfer";
            TransferBtn.UseVisualStyleBackColor = true;
            TransferBtn.Click += TransferBtn_Click;
            // 
            // TransactionsBtn
            // 
            TransactionsBtn.Location = new Point(312, 256);
            TransactionsBtn.Name = "TransactionsBtn";
            TransactionsBtn.Size = new Size(135, 40);
            TransactionsBtn.TabIndex = 8;
            TransactionsBtn.Text = "Transactions";
            TransactionsBtn.UseVisualStyleBackColor = true;
            TransactionsBtn.Click += TransactionsBtn_Click;
            // 
            // FriendsPicBtn
            // 
            FriendsPicBtn.BackColor = Color.White;
            FriendsPicBtn.Image = (Image)resources.GetObject("FriendsPicBtn.Image");
            FriendsPicBtn.Location = new Point(718, 12);
            FriendsPicBtn.Name = "FriendsPicBtn";
            FriendsPicBtn.Size = new Size(54, 50);
            FriendsPicBtn.SizeMode = PictureBoxSizeMode.Zoom;
            FriendsPicBtn.TabIndex = 9;
            FriendsPicBtn.TabStop = false;
            FriendsPicBtn.Click += FriendsPicBtn_Click;
            // 
            // TransferPnl
            // 
            TransferPnl.BackColor = SystemColors.Control;
            TransferPnl.Controls.Add(TransferAmountNum);
            TransferPnl.Controls.Add(TransferUsernameTxt);
            TransferPnl.Controls.Add(label5);
            TransferPnl.Controls.Add(label3);
            TransferPnl.Controls.Add(TransferConfirmBtn);
            TransferPnl.Controls.Add(label4);
            TransferPnl.Location = new Point(0, 332);
            TransferPnl.Name = "TransferPnl";
            TransferPnl.Size = new Size(787, 226);
            TransferPnl.TabIndex = 6;
            TransferPnl.Visible = false;
            // 
            // TransferAmountNum
            // 
            TransferAmountNum.DecimalPlaces = 2;
            TransferAmountNum.Location = new Point(346, 100);
            TransferAmountNum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            TransferAmountNum.Name = "TransferAmountNum";
            TransferAmountNum.Size = new Size(120, 23);
            TransferAmountNum.TabIndex = 8;
            // 
            // TransferUsernameTxt
            // 
            TransferUsernameTxt.Location = new Point(346, 71);
            TransferUsernameTxt.Name = "TransferUsernameTxt";
            TransferUsernameTxt.Size = new Size(120, 23);
            TransferUsernameTxt.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(277, 102);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 6;
            label5.Text = "Amount:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(277, 74);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 5;
            label3.Text = "Username:";
            // 
            // TransferConfirmBtn
            // 
            TransferConfirmBtn.Location = new Point(312, 142);
            TransferConfirmBtn.Name = "TransferConfirmBtn";
            TransferConfirmBtn.Size = new Size(106, 38);
            TransferConfirmBtn.TabIndex = 4;
            TransferConfirmBtn.Text = "Transfer";
            TransferConfirmBtn.UseVisualStyleBackColor = true;
            TransferConfirmBtn.Click += TransferConfirmBtn_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 24F);
            label4.Location = new Point(236, 0);
            label4.Name = "label4";
            label4.Size = new Size(283, 45);
            label4.TabIndex = 3;
            label4.Text = "Transfer Menu";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DepositBtn
            // 
            DepositBtn.BackColor = Color.White;
            DepositBtn.ForeColor = SystemColors.ControlText;
            DepositBtn.Location = new Point(236, 210);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(135, 40);
            DepositBtn.TabIndex = 10;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = false;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // DepositPnl
            // 
            DepositPnl.BackColor = Color.White;
            DepositPnl.Controls.Add(DepositAmountNum);
            DepositPnl.Controls.Add(label6);
            DepositPnl.Controls.Add(DepositConfirmBtn);
            DepositPnl.Location = new Point(0, 332);
            DepositPnl.Name = "DepositPnl";
            DepositPnl.Size = new Size(787, 235);
            DepositPnl.TabIndex = 11;
            // 
            // DepositAmountNum
            // 
            DepositAmountNum.DecimalPlaces = 2;
            DepositAmountNum.Location = new Point(312, 76);
            DepositAmountNum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            DepositAmountNum.Name = "DepositAmountNum";
            DepositAmountNum.Size = new Size(135, 23);
            DepositAmountNum.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(323, 6);
            label6.Name = "label6";
            label6.Size = new Size(115, 40);
            label6.TabIndex = 1;
            label6.Text = "Deposit";
            // 
            // DepositConfirmBtn
            // 
            DepositConfirmBtn.Location = new Point(312, 110);
            DepositConfirmBtn.Name = "DepositConfirmBtn";
            DepositConfirmBtn.Size = new Size(135, 26);
            DepositConfirmBtn.TabIndex = 0;
            DepositConfirmBtn.Text = "Confirm";
            DepositConfirmBtn.UseVisualStyleBackColor = true;
            DepositConfirmBtn.Click += DepositConfirmBtn_Click;
            // 
            // TransactionsPnl
            // 
            TransactionsPnl.BackColor = Color.White;
            TransactionsPnl.Controls.Add(label7);
            TransactionsPnl.Controls.Add(TransactionsDataGrid);
            TransactionsPnl.Location = new Point(-6, 332);
            TransactionsPnl.Name = "TransactionsPnl";
            TransactionsPnl.Size = new Size(790, 241);
            TransactionsPnl.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(310, 8);
            label7.Name = "label7";
            label7.Size = new Size(162, 37);
            label7.TabIndex = 1;
            label7.Text = "Transactions";
            // 
            // TransactionsDataGrid
            // 
            TransactionsDataGrid.BackgroundColor = SystemColors.HotTrack;
            TransactionsDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TransactionsDataGrid.Location = new Point(74, 45);
            TransactionsDataGrid.Name = "TransactionsDataGrid";
            TransactionsDataGrid.Size = new Size(650, 178);
            TransactionsDataGrid.TabIndex = 0;
            // 
            // FriendsPnl
            // 
            FriendsPnl.Controls.Add(GoBackBtn);
            FriendsPnl.Controls.Add(label10);
            FriendsPnl.Controls.Add(AddFriendTxt);
            FriendsPnl.Controls.Add(label8);
            FriendsPnl.Controls.Add(AddFriendBtn);
            FriendsPnl.Controls.Add(FriendsListBox);
            FriendsPnl.Dock = DockStyle.Fill;
            FriendsPnl.Location = new Point(0, 0);
            FriendsPnl.Name = "FriendsPnl";
            FriendsPnl.Size = new Size(784, 561);
            FriendsPnl.TabIndex = 13;
            // 
            // GoBackBtn
            // 
            GoBackBtn.BackColor = SystemColors.Highlight;
            GoBackBtn.Image = (Image)resources.GetObject("GoBackBtn.Image");
            GoBackBtn.Location = new Point(16, 12);
            GoBackBtn.Name = "GoBackBtn";
            GoBackBtn.Size = new Size(65, 60);
            GoBackBtn.SizeMode = PictureBoxSizeMode.Zoom;
            GoBackBtn.TabIndex = 9;
            GoBackBtn.TabStop = false;
            GoBackBtn.Click += GoBackBtn_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(4, 182);
            label10.Name = "label10";
            label10.Size = new Size(314, 37);
            label10.TabIndex = 7;
            label10.Text = "___________________________";
            // 
            // AddFriendTxt
            // 
            AddFriendTxt.Location = new Point(127, 113);
            AddFriendTxt.Name = "AddFriendTxt";
            AddFriendTxt.Size = new Size(137, 23);
            AddFriendTxt.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(16, 108);
            label8.Name = "label8";
            label8.Size = new Size(105, 25);
            label8.TabIndex = 2;
            label8.Text = "Add friend:";
            // 
            // AddFriendBtn
            // 
            AddFriendBtn.Location = new Point(150, 152);
            AddFriendBtn.Name = "AddFriendBtn";
            AddFriendBtn.Size = new Size(84, 27);
            AddFriendBtn.TabIndex = 1;
            AddFriendBtn.Text = "Add";
            AddFriendBtn.UseVisualStyleBackColor = true;
            AddFriendBtn.Click += AddFriendBtn_Click;
            // 
            // FriendsListBox
            // 
            FriendsListBox.BackColor = SystemColors.HotTrack;
            FriendsListBox.FormattingEnabled = true;
            FriendsListBox.Location = new Point(323, 20);
            FriendsListBox.Name = "FriendsListBox";
            FriendsListBox.Size = new Size(402, 529);
            FriendsListBox.TabIndex = 0;
            // 
            // App
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(784, 561);
            Controls.Add(FriendsPnl);
            Controls.Add(DepositBtn);
            Controls.Add(FriendsPicBtn);
            Controls.Add(TransactionsBtn);
            Controls.Add(TransferBtn);
            Controls.Add(HomeBtn);
            Controls.Add(label1);
            Controls.Add(TransferPnl);
            Controls.Add(DepositPnl);
            Controls.Add(HomePnl);
            Controls.Add(TransactionsPnl);
            Name = "App";
            Text = "PeerWallet";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            HomePnl.ResumeLayout(false);
            HomePnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)FriendsPicBtn).EndInit();
            TransferPnl.ResumeLayout(false);
            TransferPnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TransferAmountNum).EndInit();
            DepositPnl.ResumeLayout(false);
            DepositPnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DepositAmountNum).EndInit();
            TransactionsPnl.ResumeLayout(false);
            TransactionsPnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TransactionsDataGrid).EndInit();
            FriendsPnl.ResumeLayout(false);
            FriendsPnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GoBackBtn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label BalanceLbl;
        private Label GreetingLbl;
        private PictureBox pictureBox1;
        private Panel HomePnl;
        private Button HomeBtn;
        private Button TransferBtn;
        private Button TransactionsBtn;
        private PictureBox FriendsPicBtn;
        private Panel TransferPnl;
        private Label label4;
        private Button TransferConfirmBtn;
        private NumericUpDown TransferAmountNum;
        private Label label5;
        private Label label3;
        private Button DepositBtn;
        private Panel DepositPnl;
        private Button DepositConfirmBtn;
        private NumericUpDown DepositAmountNum;
        private Label label6;
        private Panel TransactionsPnl;
        private Label label7;
        private DataGridView TransactionsDataGrid;
        private TextBox TransferUsernameTxt;
        private Panel FriendsPnl;
        private ListBox FriendsListBox;
        private TextBox AddFriendTxt;
        private Label label8;
        private Button AddFriendBtn;
        private Label label10;
        private PictureBox GoBackBtn;
    }
}