namespace PeerWallet.Forms
{
    partial class ConfirmPassword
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
            ConfirmPasswordTxt = new TextBox();
            ConfirmBtn = new Button();
            SuspendLayout();
            // 
            // ConfirmPasswordTxt
            // 
            ConfirmPasswordTxt.AcceptsReturn = true;
            ConfirmPasswordTxt.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfirmPasswordTxt.Location = new Point(111, 41);
            ConfirmPasswordTxt.Name = "ConfirmPasswordTxt";
            ConfirmPasswordTxt.PasswordChar = '*';
            ConfirmPasswordTxt.Size = new Size(197, 43);
            ConfirmPasswordTxt.TabIndex = 0;
            // 
            // ConfirmBtn
            // 
            ConfirmBtn.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfirmBtn.Location = new Point(132, 107);
            ConfirmBtn.Name = "ConfirmBtn";
            ConfirmBtn.Size = new Size(149, 35);
            ConfirmBtn.TabIndex = 1;
            ConfirmBtn.Text = "Confirm Password";
            ConfirmBtn.UseVisualStyleBackColor = true;
            ConfirmBtn.Click += ConfirmBtn_Click;
            // 
            // ConfirmPassword
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(416, 211);
            Controls.Add(ConfirmBtn);
            Controls.Add(ConfirmPasswordTxt);
            Name = "ConfirmPassword";
            Text = "ConfirmPassword";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button ConfirmBtn;
        private TextBox ConfirmPasswordTxt;
    }
}