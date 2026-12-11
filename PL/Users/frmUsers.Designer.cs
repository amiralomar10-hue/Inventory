namespace PL.Users
{
    partial class frmUsers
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.cmsUsers = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemShowUser = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemEditUser = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemDeleteUser = new System.Windows.Forms.ToolStripMenuItem();
            this.iBUsers = new FontAwesome.Sharp.IconButton();
            this.lbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.tlbCount = new ReaLTaiizor.Controls.CrownLabel();
            this.bClose = new ReaLTaiizor.Controls.HopeButton();
            this.bAdd = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.cmsUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvUsers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.ColumnHeadersHeight = 42;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.ContextMenuStrip = this.cmsUsers;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUsers.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvUsers.Location = new System.Drawing.Point(24, 104);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 36;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(1214, 540);
            this.dgvUsers.TabIndex = 0;
            // 
            // cmsUsers
            // 
            this.cmsUsers.BackColor = System.Drawing.Color.White;
            this.cmsUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmsUsers.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsUsers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemShowUser,
            this.toolStripMenuItemEditUser,
            this.toolStripMenuItemChangePassword,
            this.toolStripMenuItemDeleteUser});
            this.cmsUsers.Name = "cmsUsers";
            this.cmsUsers.Size = new System.Drawing.Size(207, 108);
            // 
            // toolStripMenuItemShowUser
            // 
            this.toolStripMenuItemShowUser.Name = "toolStripMenuItemShowUser";
            this.toolStripMenuItemShowUser.Size = new System.Drawing.Size(206, 26);
            this.toolStripMenuItemShowUser.Text = "Show User Details";
            this.toolStripMenuItemShowUser.Click += new System.EventHandler(this.toolStripMenuItemShowUser_Click);
            // 
            // toolStripMenuItemEditUser
            // 
            this.toolStripMenuItemEditUser.Name = "toolStripMenuItemEditUser";
            this.toolStripMenuItemEditUser.Size = new System.Drawing.Size(206, 26);
            this.toolStripMenuItemEditUser.Text = "Edit User";
            this.toolStripMenuItemEditUser.Click += new System.EventHandler(this.toolStripMenuItemEditUser_Click);
            // 
            // toolStripMenuItemChangePassword
            // 
            this.toolStripMenuItemChangePassword.Name = "toolStripMenuItemChangePassword";
            this.toolStripMenuItemChangePassword.Size = new System.Drawing.Size(206, 26);
            this.toolStripMenuItemChangePassword.Text = "Change Password";
            this.toolStripMenuItemChangePassword.Click += new System.EventHandler(this.toolStripMenuItemChangePassword_Click);
            // 
            // toolStripMenuItemDeleteUser
            // 
            this.toolStripMenuItemDeleteUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.toolStripMenuItemDeleteUser.Name = "toolStripMenuItemDeleteUser";
            this.toolStripMenuItemDeleteUser.Size = new System.Drawing.Size(206, 26);
            this.toolStripMenuItemDeleteUser.Text = "Delete User";
            this.toolStripMenuItemDeleteUser.Click += new System.EventHandler(this.toolStripMenuItemDeleteUser_Click);
            // 
            // iBUsers
            // 
            this.iBUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.iBUsers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.iBUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iBUsers.Flip = FontAwesome.Sharp.FlipOrientation.Normal;
            this.iBUsers.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.iBUsers.ForeColor = System.Drawing.Color.White;
            this.iBUsers.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.iBUsers.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.iBUsers.IconSize = 36;
            this.iBUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBUsers.Location = new System.Drawing.Point(24, 20);
            this.iBUsers.Name = "iBUsers";
            this.iBUsers.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.iBUsers.Rotation = 0D;
            this.iBUsers.Size = new System.Drawing.Size(1048, 64);
            this.iBUsers.TabIndex = 2;
            this.iBUsers.Text = "Users Management";
            this.iBUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iBUsers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.iBUsers.UseVisualStyleBackColor = false;
            // 
            // lbCount
            // 
            this.lbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbCount.AutoSize = true;
            this.lbCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.lbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbCount.Location = new System.Drawing.Point(24, 672);
            this.lbCount.Name = "lbCount";
            this.lbCount.Size = new System.Drawing.Size(106, 23);
            this.lbCount.TabIndex = 3;
            this.lbCount.Text = "Total Users :";
            // 
            // tlbCount
            // 
            this.tlbCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tlbCount.AutoSize = true;
            this.tlbCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.tlbCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.tlbCount.Location = new System.Drawing.Point(145, 672);
            this.tlbCount.Name = "tlbCount";
            this.tlbCount.Size = new System.Drawing.Size(20, 23);
            this.tlbCount.TabIndex = 4;
            this.tlbCount.Text = "0";
            // 
            // bClose
            // 
            this.bClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.bClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.bClose.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bClose.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bClose.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bClose.HoverTextColor = System.Drawing.Color.White;
            this.bClose.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bClose.Location = new System.Drawing.Point(1118, 664);
            this.bClose.Name = "bClose";
            this.bClose.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bClose.Size = new System.Drawing.Size(120, 40);
            this.bClose.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bClose.TabIndex = 5;
            this.bClose.Text = "Close";
            this.bClose.TextColor = System.Drawing.Color.White;
            this.bClose.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bClose.Click += new System.EventHandler(this.bClose_Click);
            // 
            // bAdd
            // 
            this.bAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bAdd.DangerColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.bAdd.DefaultColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bAdd.HoverTextColor = System.Drawing.Color.White;
            this.bAdd.InfoColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.bAdd.Location = new System.Drawing.Point(1108, 30);
            this.bAdd.Name = "bAdd";
            this.bAdd.PrimaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.bAdd.Size = new System.Drawing.Size(130, 44);
            this.bAdd.SuccessColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.bAdd.TabIndex = 6;
            this.bAdd.Text = "+ Add User";
            this.bAdd.TextColor = System.Drawing.Color.White;
            this.bAdd.WarningColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.bAdd.Click += new System.EventHandler(this.bAdd_Click);
            // 
            // frmUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1262, 725);
            this.Controls.Add(this.bAdd);
            this.Controls.Add(this.bClose);
            this.Controls.Add(this.tlbCount);
            this.Controls.Add(this.lbCount);
            this.Controls.Add(this.iBUsers);
            this.Controls.Add(this.dgvUsers);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmUsers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Users Management";
            this.Load += new System.EventHandler(this.frmUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.cmsUsers.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvUsers;
        private FontAwesome.Sharp.IconButton iBUsers;
        private ReaLTaiizor.Controls.CrownLabel lbCount;
        private ReaLTaiizor.Controls.CrownLabel tlbCount;
        private ReaLTaiizor.Controls.HopeButton bClose;
        private ReaLTaiizor.Controls.HopeButton bAdd;
        private System.Windows.Forms.ContextMenuStrip cmsUsers;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemShowUser;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemEditUser;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemDeleteUser;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemChangePassword;
    }
}