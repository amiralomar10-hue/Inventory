using PL.Users;

namespace PL
{
    partial class frmChangePassword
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
            this.uscUserInfo_cs1 = new PL.Users.uscUserInfo_cs();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.tPassword = new ReaLTaiizor.Controls.HopeTextBox();
            this.lbPassword = new System.Windows.Forms.Label();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlPasswordBox = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.pnlCard.SuspendLayout();
            this.pnlPasswordBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // uscUserInfo_cs1
            // 
            this.uscUserInfo_cs1.BackColor = System.Drawing.Color.White;
            this.uscUserInfo_cs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uscUserInfo_cs1.Location = new System.Drawing.Point(12, 12);
            this.uscUserInfo_cs1.Name = "uscUserInfo_cs1";
            this.uscUserInfo_cs1.Size = new System.Drawing.Size(612, 447);
            this.uscUserInfo_cs1.TabIndex = 0;
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.iconButton1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.UnlockAlt;
            this.iconButton1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.iconButton1.IconSize = 38;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.Location = new System.Drawing.Point(20, 16);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.iconButton1.Rotation = 0D;
            this.iconButton1.Size = new System.Drawing.Size(636, 70);
            this.iconButton1.TabIndex = 1;
            this.iconButton1.Text = "Change Password";
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // bSave
            // 
            this.bSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bSave.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bSave.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bSave.HoverTextColor = System.Drawing.Color.White;
            this.bSave.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bSave.Location = new System.Drawing.Point(528, 669);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bSave.Size = new System.Drawing.Size(125, 42);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bSave.TabIndex = 32;
            this.bSave.Text = "Save";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bSave.Click += new System.EventHandler(this.bSave_Click);
            // 
            // bClose
            // 
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Location = new System.Drawing.Point(389, 669);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(125, 42);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 31;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // tPassword
            // 
            this.tPassword.BackColor = System.Drawing.Color.White;
            this.tPassword.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tPassword.BorderColorA = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tPassword.BorderColorB = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.tPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tPassword.Hint = "Enter new password";
            this.tPassword.Location = new System.Drawing.Point(185, 13);
            this.tPassword.MaxLength = 32767;
            this.tPassword.Multiline = false;
            this.tPassword.Name = "tPassword";
            this.tPassword.PasswordChar = '\0';
            this.tPassword.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.tPassword.SelectedText = "";
            this.tPassword.SelectionLength = 0;
            this.tPassword.SelectionStart = 0;
            this.tPassword.Size = new System.Drawing.Size(430, 41);
            this.tPassword.TabIndex = 33;
            this.tPassword.TabStop = false;
            this.tPassword.UseSystemPasswordChar = true;
            // 
            // lbPassword
            // 
            this.lbPassword.AutoSize = true;
            this.lbPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lbPassword.Location = new System.Drawing.Point(56, 23);
            this.lbPassword.Name = "lbPassword";
            this.lbPassword.Size = new System.Drawing.Size(136, 23);
            this.lbPassword.TabIndex = 34;
            this.lbPassword.Text = "New Password :";
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.White;
            this.iconPictureBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Key;
            this.iconPictureBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.iconPictureBox1.IconSize = 28;
            this.iconPictureBox1.Location = new System.Drawing.Point(18, 19);
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.Size = new System.Drawing.Size(28, 28);
            this.iconPictureBox1.TabIndex = 35;
            this.iconPictureBox1.TabStop = false;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.uscUserInfo_cs1);
            this.pnlCard.Location = new System.Drawing.Point(20, 98);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCard.Size = new System.Drawing.Size(636, 471);
            this.pnlCard.TabIndex = 0;
            // 
            // pnlPasswordBox
            // 
            this.pnlPasswordBox.BackColor = System.Drawing.Color.White;
            this.pnlPasswordBox.Controls.Add(this.iconPictureBox1);
            this.pnlPasswordBox.Controls.Add(this.lbPassword);
            this.pnlPasswordBox.Controls.Add(this.tPassword);
            this.pnlPasswordBox.Location = new System.Drawing.Point(17, 589);
            this.pnlPasswordBox.Name = "pnlPasswordBox";
            this.pnlPasswordBox.Size = new System.Drawing.Size(636, 66);
            this.pnlPasswordBox.TabIndex = 2;
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(665, 723);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlPasswordBox);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.iconButton1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.pnlCard.ResumeLayout(false);
            this.pnlPasswordBox.ResumeLayout(false);
            this.pnlPasswordBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private uscUserInfo_cs uscUserInfo_cs1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private ReaLTaiizor.Controls.HopeTextBox tPassword;
        private System.Windows.Forms.Label lbPassword;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlPasswordBox;
    }
}