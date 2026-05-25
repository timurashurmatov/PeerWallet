namespace PeerWallet
{
    partial class Login
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LogInUsernameTxt = new TextBox();
            LogInPasswordTxt = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SignUpLnk = new LinkLabel();
            LogInBtn = new Button();
            LogInPnl = new Panel();
            label6 = new Label();
            SignUpPnl = new Panel();
            LogInLnk = new LinkLabel();
            label5 = new Label();
            SignUpBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            SignUpPasswordTxt = new TextBox();
            SignUpUsernameTxt = new TextBox();
            LogInPnl.SuspendLayout();
            SignUpPnl.SuspendLayout();
            SuspendLayout();
            // 
            // LogInUsernameTxt
            // 
            LogInUsernameTxt.Location = new Point(101, 50);
            LogInUsernameTxt.Name = "LogInUsernameTxt";
            LogInUsernameTxt.Size = new Size(179, 23);
            LogInUsernameTxt.TabIndex = 1;
            // 
            // LogInPasswordTxt
            // 
            LogInPasswordTxt.Location = new Point(101, 99);
            LogInPasswordTxt.Name = "LogInPasswordTxt";
            LogInPasswordTxt.PasswordChar = '*';
            LogInPasswordTxt.Size = new Size(179, 23);
            LogInPasswordTxt.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 53);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 3;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 102);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 4;
            label2.Text = "Password:";
            // 
            // SignUpLnk
            // 
            SignUpLnk.ActiveLinkColor = Color.Cyan;
            SignUpLnk.AutoSize = true;
            SignUpLnk.BackColor = SystemColors.Highlight;
            SignUpLnk.LinkColor = Color.White;
            SignUpLnk.Location = new Point(145, 134);
            SignUpLnk.Name = "SignUpLnk";
            SignUpLnk.Size = new Size(89, 15);
            SignUpLnk.TabIndex = 5;
            SignUpLnk.TabStop = true;
            SignUpLnk.Text = "Create Account";
            SignUpLnk.LinkClicked += SignUpLnk_LinkClicked;
            // 
            // LogInBtn
            // 
            LogInBtn.Location = new Point(145, 163);
            LogInBtn.Name = "LogInBtn";
            LogInBtn.Size = new Size(89, 23);
            LogInBtn.TabIndex = 6;
            LogInBtn.Text = "Log In";
            LogInBtn.UseVisualStyleBackColor = true;
            LogInBtn.Click += LogInBtn_Clicked;
            // 
            // LogInPnl
            // 
            LogInPnl.BackColor = SystemColors.Highlight;
            LogInPnl.Controls.Add(label6);
            LogInPnl.Controls.Add(LogInBtn);
            LogInPnl.Controls.Add(SignUpLnk);
            LogInPnl.Controls.Add(label2);
            LogInPnl.Controls.Add(label1);
            LogInPnl.Controls.Add(LogInPasswordTxt);
            LogInPnl.Controls.Add(LogInUsernameTxt);
            LogInPnl.Dock = DockStyle.Fill;
            LogInPnl.Location = new Point(0, 0);
            LogInPnl.Name = "LogInPnl";
            LogInPnl.Size = new Size(389, 222);
            LogInPnl.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(121, 0);
            label6.Name = "label6";
            label6.Size = new Size(143, 37);
            label6.TabIndex = 8;
            label6.Text = "PeerWallet";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SignUpPnl
            // 
            SignUpPnl.BackColor = SystemColors.Highlight;
            SignUpPnl.Controls.Add(LogInLnk);
            SignUpPnl.Controls.Add(label5);
            SignUpPnl.Controls.Add(SignUpBtn);
            SignUpPnl.Controls.Add(label3);
            SignUpPnl.Controls.Add(label4);
            SignUpPnl.Controls.Add(SignUpPasswordTxt);
            SignUpPnl.Controls.Add(SignUpUsernameTxt);
            SignUpPnl.Dock = DockStyle.Fill;
            SignUpPnl.Location = new Point(0, 0);
            SignUpPnl.Name = "SignUpPnl";
            SignUpPnl.Size = new Size(389, 222);
            SignUpPnl.TabIndex = 8;
            // 
            // LogInLnk
            // 
            LogInLnk.ActiveLinkColor = Color.Cyan;
            LogInLnk.AutoSize = true;
            LogInLnk.BackColor = SystemColors.Highlight;
            LogInLnk.LinkColor = Color.White;
            LogInLnk.Location = new Point(145, 134);
            LogInLnk.Name = "LogInLnk";
            LogInLnk.Size = new Size(84, 15);
            LogInLnk.TabIndex = 5;
            LogInLnk.TabStop = true;
            LogInLnk.Text = "Login Instead  ";
            LogInLnk.TextAlign = ContentAlignment.MiddleCenter;
            LogInLnk.LinkClicked += LogInLnk_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(121, 0);
            label5.Name = "label5";
            label5.Size = new Size(143, 37);
            label5.TabIndex = 7;
            label5.Text = "PeerWallet";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SignUpBtn
            // 
            SignUpBtn.BackColor = Color.White;
            SignUpBtn.Location = new Point(145, 163);
            SignUpBtn.Name = "SignUpBtn";
            SignUpBtn.Size = new Size(89, 23);
            SignUpBtn.TabIndex = 6;
            SignUpBtn.Text = "Sign Up";
            SignUpBtn.UseVisualStyleBackColor = false;
            SignUpBtn.Click += SignUpBtn_Clicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 102);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Password:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 53);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 3;
            label4.Text = "Username:";
            // 
            // SignUpPasswordTxt
            // 
            SignUpPasswordTxt.Location = new Point(101, 99);
            SignUpPasswordTxt.Name = "SignUpPasswordTxt";
            SignUpPasswordTxt.PasswordChar = '*';
            SignUpPasswordTxt.Size = new Size(179, 23);
            SignUpPasswordTxt.TabIndex = 2;
            // 
            // SignUpUsernameTxt
            // 
            SignUpUsernameTxt.Location = new Point(101, 50);
            SignUpUsernameTxt.Name = "SignUpUsernameTxt";
            SignUpUsernameTxt.Size = new Size(179, 23);
            SignUpUsernameTxt.TabIndex = 1;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(389, 222);
            Controls.Add(LogInPnl);
            Controls.Add(SignUpPnl);
            Location = new Point(100, 100);
            Name = "Login";
            Text = "PeerWallet Login";
            LogInPnl.ResumeLayout(false);
            LogInPnl.PerformLayout();
            SignUpPnl.ResumeLayout(false);
            SignUpPnl.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private Label label1;
        private Label label2;
        private LinkLabel SignUpLnk;
        private Button LogInBtn;
        private TextBox LogInUsernameTxt;
        private TextBox LogInPasswordTxt;
        private Panel LogInPnl;
        private Panel SignUpPnl;
        private Button button1;
        private LinkLabel linkLabel2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox SignUpUsernameTxt;
        private TextBox SignUpPasswordTxt;
        private LinkLabel LogInLnk;
        private Label label6;
        private Label label5;
        private Button SignUpBtn;
    }
}
