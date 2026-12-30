using System;
using System.Drawing;

namespace PL.Adjustments
{
    partial class frmAddStockAdjustment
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
            this.ibHeader = new FontAwesome.Sharp.IconButton();
            this.lblBranch = new ReaLTaiizor.Controls.CrownLabel();
            this.cmbBranch = new System.Windows.Forms.ComboBox();
            this.lblProduct = new ReaLTaiizor.Controls.CrownLabel();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblType = new ReaLTaiizor.Controls.CrownLabel();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new ReaLTaiizor.Controls.CrownLabel();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblReason = new ReaLTaiizor.Controls.CrownLabel();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.bSave = new ReaLTaiizor.Controls.HopeButton();
            this.bCancel = new ReaLTaiizor.Controls.HopeButton();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // ibHeader
            // 
            this.ibHeader.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.ibHeader.FlatAppearance.BorderSize = 0;
            this.ibHeader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ibHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.ibHeader.ForeColor = System.Drawing.Color.White;
            this.ibHeader.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.ibHeader.IconColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.ibHeader.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ibHeader.IconSize = 32;
            this.ibHeader.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.Location = new System.Drawing.Point(20, 16);
            this.ibHeader.Name = "ibHeader";
            this.ibHeader.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.ibHeader.Size = new System.Drawing.Size(520, 64);
            this.ibHeader.TabIndex = 0;
            this.ibHeader.Text = "New Stock Adjustment";
            this.ibHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ibHeader.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ibHeader.UseVisualStyleBackColor = false;
            // 
            // lblBranch
            // 
            this.lblBranch.AutoSize = true;
            this.lblBranch.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblBranch.Location = new System.Drawing.Point(24, 104);
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.Size = new System.Drawing.Size(75, 23);
            this.lblBranch.TabIndex = 1;
            this.lblBranch.Text = "Branch :";
            // 
            // cmbBranch
            // 
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBranch.Location = new System.Drawing.Point(155, 100);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(385, 31);
            this.cmbBranch.TabIndex = 2;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblProduct.Location = new System.Drawing.Point(24, 154);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(83, 23);
            this.lblProduct.TabIndex = 3;
            this.lblProduct.Text = "Product :";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbProduct.Location = new System.Drawing.Point(155, 150);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(385, 31);
            this.cmbProduct.TabIndex = 4;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblType.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblType.Location = new System.Drawing.Point(24, 204);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(58, 23);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "Type :";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbType.Location = new System.Drawing.Point(155, 200);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(220, 31);
            this.cmbType.TabIndex = 6;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblQuantity.Location = new System.Drawing.Point(24, 254);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(92, 23);
            this.lblQuantity.TabIndex = 7;
            this.lblQuantity.Text = "Quantity :";
            // 
            // numQuantity
            // 
            this.numQuantity.DecimalPlaces = 3;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numQuantity.Increment = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Location = new System.Drawing.Point(155, 250);
            this.numQuantity.Maximum = new decimal(new int[] { -1593835521, 23283064, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(220, 31);
            this.numQuantity.TabIndex = 8;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblReason.Location = new System.Drawing.Point(24, 304);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(81, 23);
            this.lblReason.TabIndex = 9;
            this.lblReason.Text = "Reason :";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReason.Location = new System.Drawing.Point(155, 300);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(385, 31);
            this.cmbReason.TabIndex = 10;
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
            this.bSave.Location = new System.Drawing.Point(280, 354);
            this.bSave.Name = "bSave";
            this.bSave.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bSave.Size = new System.Drawing.Size(125, 40);
            this.bSave.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bSave.TabIndex = 11;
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
            this.bCancel.Location = new System.Drawing.Point(415, 354);
            this.bCancel.Name = "bCancel";
            this.bCancel.PrimaryColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.bCancel.Size = new System.Drawing.Size(125, 40);
            this.bCancel.SuccessColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.bCancel.TabIndex = 12;
            this.bCancel.Text = "Cancel";
            this.bCancel.TextColor = System.Drawing.Color.White;
            this.bCancel.WarningColor = System.Drawing.Color.FromArgb(217, 119, 6);
            // 
            // frmAddStockAdjustment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            this.ClientSize = new System.Drawing.Size(560, 412);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bSave);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.lblProduct);
            this.Controls.Add(this.cmbBranch);
            this.Controls.Add(this.lblBranch);
            this.Controls.Add(this.ibHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddStockAdjustment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Stock Adjustment";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private FontAwesome.Sharp.IconButton ibHeader;
        private ReaLTaiizor.Controls.CrownLabel lblBranch;
        private System.Windows.Forms.ComboBox cmbBranch;
        private ReaLTaiizor.Controls.CrownLabel lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private ReaLTaiizor.Controls.CrownLabel lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private ReaLTaiizor.Controls.CrownLabel lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private ReaLTaiizor.Controls.CrownLabel lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private ReaLTaiizor.Controls.HopeButton bSave;
        private ReaLTaiizor.Controls.HopeButton bCancel;
    }
}