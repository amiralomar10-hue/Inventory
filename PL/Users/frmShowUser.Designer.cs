using PL.Users;

namespace PL
{
    partial class frmShowUser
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
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.iBUserInfo = new FontAwesome.Sharp.IconButton();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // iBUserInfo (Header Banner matching frmMain & frmUserInfo)
            // 
            this.iBUserInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.iBUserInfo.FlatAppearance.BorderSize = 0;
            this.iBUserInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iBUserInfo.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.iBUserInfo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.iBUserInfo.ForeColor = System.Drawing.Color.White;
            this.iBUserInfo.IconChar = FontAwesome.Sharp.IconChar.UserCircleO;
            this.iBUserInfo.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
            this.iBUserInfo.IconSize = 40;
            this.iBUserInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBUserInfo.Location = new System.Drawing.Point(20, 16);
            this.iBUserInfo.Name = "iBUserInfo";
            this.iBUserInfo.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.iBUserInfo.Rotation = 0D;
            this.iBUserInfo.Size = new System.Drawing.Size(614, 72);
            this.iBUserInfo.TabIndex = 31;
            this.iBUserInfo.Text = "User Profile Details";
            this.iBUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBUserInfo.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iBUserInfo.UseVisualStyleBackColor = false;
            // 
            // pnlCard (Clean white container around uscUserInfo_cs1)
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.uscUserInfo_cs1);
            this.pnlCard.Location = new System.Drawing.Point(20, 102);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCard.Size = new System.Drawing.Size(614, 382);
            this.pnlCard.TabIndex = 1;
            // 
            // uscUserInfo_cs1
            // 
            this.uscUserInfo_cs1.BackColor = System.Drawing.Color.White;
            this.uscUserInfo_cs1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uscUserInfo_cs1.Location = new System.Drawing.Point(12, 12);
            this.uscUserInfo_cs1.Name = "uscUserInfo_cs1";
            this.uscUserInfo_cs1.Size = new System.Drawing.Size(590, 358);
            this.uscUserInfo_cs1.TabIndex = 0;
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
            this.bClose.Location = new System.Drawing.Point(514, 498);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 30;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // frmShowUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(654, 554);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.iBUserInfo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmShowUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Show User Details";
            this.Load += new System.EventHandler(this.frmShowUser_Load);
            this.pnlCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private uscUserInfo_cs uscUserInfo_cs1;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private FontAwesome.Sharp.IconButton iBUserInfo;
        private System.Windows.Forms.Panel pnlCard;
    }
}