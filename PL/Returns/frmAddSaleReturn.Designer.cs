using System;
using System.Drawing;

namespace PL.Returns
{
    partial class frmAddSaleReturn
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ibHeader = new FontAwesome.Sharp.IconButton();
            this.lblInvoiceID = new ReaLTaiizor.Controls.CrownLabel();
            this.txtInvoiceID = new System.Windows.Forms.TextBox();
            this.bLoadInvoice = new ReaLTaiizor.Controls.HopeButton();
            this.lblReason = new ReaLTaiizor.Controls.CrownLabel();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.bCancel = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // ibHeader
            // 
            this.ibHeader.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.ibHeader.FlatAppearance.BorderSize = 0;
            this.ibHeader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.ibHeader.ForeColor = System.Drawing.Color.White;
            this.ibHeader.IconChar = FontAwesome.Sharp.IconChar.RotateLeft;
            this.ibHeader.IconColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.ibHeader.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibHeader.IconSize = 32;
            this.ibHeader.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.Location = new System.Drawing.Point(20, 16);
            this.ibHeader.Name = "ibHeader";
            this.ibHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.ibHeader.Size = new System.Drawing.Size(740, 64);
            this.ibHeader.TabIndex = 0;
            this.ibHeader.Text = "New Sale Return";
            this.ibHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibHeader.UseVisualStyleBackColor = false;
            // 
            // lblInvoiceID
            // 
            this.lblInvoiceID.AutoSize = true;
            this.lblInvoiceID.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblInvoiceID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceID.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblInvoiceID.Location = new System.Drawing.Point(24, 102);
            this.lblInvoiceID.Name = "lblInvoiceID";
            this.lblInvoiceID.Size = new System.Drawing.Size(112, 23);
            this.lblInvoiceID.TabIndex = 1;
            this.lblInvoiceID.Text = "Sale Invoice :";
            // 
            // txtInvoiceID
            // 
            this.txtInvoiceID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInvoiceID.Location = new System.Drawing.Point(145, 98);
            this.txtInvoiceID.Name = "txtInvoiceID";
            this.txtInvoiceID.Size = new System.Drawing.Size(140, 31);
            this.txtInvoiceID.TabIndex = 2;
            // 
            // bLoadInvoice
            // 
            this.bLoadInvoice.BorderColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bLoadInvoice.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bLoadInvoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bLoadInvoice.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bLoadInvoice.DefaultColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bLoadInvoice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.bLoadInvoice.HoverTextColor = System.Drawing.Color.White;
            this.bLoadInvoice.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bLoadInvoice.Location = new System.Drawing.Point(295, 95);
            this.bLoadInvoice.Name = "bLoadInvoice";
            this.bLoadInvoice.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bLoadInvoice.Size = new System.Drawing.Size(130, 36);
            this.bLoadInvoice.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bLoadInvoice.TabIndex = 3;
            this.bLoadInvoice.Text = "Load Invoice";
            this.bLoadInvoice.TextColor = System.Drawing.Color.White;
            this.bLoadInvoice.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReason.Location = new System.Drawing.Point(440, 102);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(81, 23);
            this.lblReason.TabIndex = 4;
            this.lblReason.Text = "Reason :";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReason.Location = new System.Drawing.Point(525, 98);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(235, 31);
            this.cmbReason.TabIndex = 5;
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.ColumnHeadersHeight = 38;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.Location = new System.Drawing.Point(20, 146);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowTemplate.Height = 34;
            this.dgvItems.Size = new System.Drawing.Size(740, 290);
            this.dgvItems.TabIndex = 6;
            // 
            // bSave
            // 
            this.bSave.BorderColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bSave.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            this.bSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bSave.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bSave.DefaultColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bSave.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bSave.HoverTextColor = System.Drawing.Color.White;
            this.bSave.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bSave.Location = new System.Drawing.Point(500, 452);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bSave.Size = new System.Drawing.Size(125, 40);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bSave.TabIndex = 7;
            this.bSave.Text = "Save";
            this.bSave.TextColor = System.Drawing.Color.White;
            this.bSave.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // bCancel
            // 
            this.bCancel.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.bCancel.ButtonType = ReaLTaiizor.Util.HopeButtonType.Info;
            this.bCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bCancel.DangerColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.bCancel.DefaultColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bCancel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.bCancel.HoverTextColor = System.Drawing.Color.White;
            this.bCancel.InfoColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.bCancel.Location = new System.Drawing.Point(635, 452);
            this.bCancel.Name = "bCancel";
            this.bCancel.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bCancel.Size = new System.Drawing.Size(125, 40);
            this.bCancel.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bCancel.TabIndex = 8;
            this.bCancel.Text = "Cancel";
            this.bCancel.TextColor = System.Drawing.Color.White;
            this.bCancel.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // frmAddSaleReturn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(780, 512);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.bLoadInvoice);
            this.Controls.Add(this.txtInvoiceID);
            this.Controls.Add(this.lblInvoiceID);
            this.Controls.Add(this.ibHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddSaleReturn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Sale Return";
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton ibHeader;
        private ReaLTaiizor.Controls.CrownLabel lblInvoiceID;
        private System.Windows.Forms.TextBox txtInvoiceID;
        private ReaLTaiizor.Controls.HopeButton bLoadInvoice;
        private ReaLTaiizor.Controls.CrownLabel lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.DataGridView dgvItems;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bCancel;
    }
}