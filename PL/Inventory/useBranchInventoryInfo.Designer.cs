using System.Windows.Forms;

namespace PL.Inventory
{
    partial class uscBranchInventoryInfo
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
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lbInventoryID = new System.Windows.Forms.Label();
            this.tlbInventoryID = new System.Windows.Forms.Label();
            this.lbBranch = new System.Windows.Forms.Label();
            this.tlbBranch = new System.Windows.Forms.Label();
            this.lbProduct = new System.Windows.Forms.Label();
            this.tlbProduct = new System.Windows.Forms.Label();
            this.lbSKU = new System.Windows.Forms.Label();
            this.tlbSKU = new System.Windows.Forms.Label();
            this.lbQuantity = new System.Windows.Forms.Label();
            this.tlbQuantity = new System.Windows.Forms.Label();
            this.lbReorderLevel = new System.Windows.Forms.Label();
            this.tlbReorderLevel = new System.Windows.Forms.Label();
            this.lbLastUpdated = new System.Windows.Forms.Label();
            this.tlbLastUpdated = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lbInventoryID);
            this.pnlCard.Controls.Add(this.tlbInventoryID);
            this.pnlCard.Controls.Add(this.lbBranch);
            this.pnlCard.Controls.Add(this.tlbBranch);
            this.pnlCard.Controls.Add(this.lbProduct);
            this.pnlCard.Controls.Add(this.tlbProduct);
            this.pnlCard.Controls.Add(this.lbSKU);
            this.pnlCard.Controls.Add(this.tlbSKU);
            this.pnlCard.Controls.Add(this.lbQuantity);
            this.pnlCard.Controls.Add(this.tlbQuantity);
            this.pnlCard.Controls.Add(this.lbReorderLevel);
            this.pnlCard.Controls.Add(this.tlbReorderLevel);
            this.pnlCard.Controls.Add(this.lbLastUpdated);
            this.pnlCard.Controls.Add(this.tlbLastUpdated);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(640, 320);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Branch Stock Summary";
            // 
            // lbInventoryID
            // 
            this.lbInventoryID.AutoSize = true;
            this.lbInventoryID.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbInventoryID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbInventoryID.Location = new System.Drawing.Point(20, 58);
            this.lbInventoryID.Name = "lbInventoryID";
            this.lbInventoryID.Size = new System.Drawing.Size(81, 21);
            this.lbInventoryID.TabIndex = 1;
            this.lbInventoryID.Text = "Stock ID :";
            // 
            // tlbInventoryID
            // 
            this.tlbInventoryID.AutoSize = true;
            this.tlbInventoryID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbInventoryID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbInventoryID.Location = new System.Drawing.Point(130, 58);
            this.tlbInventoryID.Name = "tlbInventoryID";
            this.tlbInventoryID.Size = new System.Drawing.Size(43, 23);
            this.tlbInventoryID.TabIndex = 2;
            this.tlbInventoryID.Text = "N/A";
            // 
            // lbBranch
            // 
            this.lbBranch.AutoSize = true;
            this.lbBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbBranch.Location = new System.Drawing.Point(340, 58);
            this.lbBranch.Name = "lbBranch";
            this.lbBranch.Size = new System.Drawing.Size(71, 21);
            this.lbBranch.TabIndex = 3;
            this.lbBranch.Text = "Branch :";
            // 
            // tlbBranch
            // 
            this.tlbBranch.AutoSize = true;
            this.tlbBranch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbBranch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbBranch.Location = new System.Drawing.Point(455, 58);
            this.tlbBranch.Name = "tlbBranch";
            this.tlbBranch.Size = new System.Drawing.Size(43, 23);
            this.tlbBranch.TabIndex = 4;
            this.tlbBranch.Text = "N/A";
            // 
            // lbProduct
            // 
            this.lbProduct.AutoSize = true;
            this.lbProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbProduct.Location = new System.Drawing.Point(20, 106);
            this.lbProduct.Name = "lbProduct";
            this.lbProduct.Size = new System.Drawing.Size(78, 21);
            this.lbProduct.TabIndex = 5;
            this.lbProduct.Text = "Product :";
            // 
            // tlbProduct
            // 
            this.tlbProduct.AutoSize = true;
            this.tlbProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbProduct.Location = new System.Drawing.Point(130, 106);
            this.tlbProduct.Name = "tlbProduct";
            this.tlbProduct.Size = new System.Drawing.Size(43, 23);
            this.tlbProduct.TabIndex = 6;
            this.tlbProduct.Text = "N/A";
            // 
            // lbSKU
            // 
            this.lbSKU.AutoSize = true;
            this.lbSKU.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbSKU.Location = new System.Drawing.Point(340, 106);
            this.lbSKU.Name = "lbSKU";
            this.lbSKU.Size = new System.Drawing.Size(49, 21);
            this.lbSKU.TabIndex = 7;
            this.lbSKU.Text = "SKU :";
            // 
            // tlbSKU
            // 
            this.tlbSKU.AutoSize = true;
            this.tlbSKU.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbSKU.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbSKU.Location = new System.Drawing.Point(455, 106);
            this.tlbSKU.Name = "tlbSKU";
            this.tlbSKU.Size = new System.Drawing.Size(43, 23);
            this.tlbSKU.TabIndex = 8;
            this.tlbSKU.Text = "N/A";
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbQuantity.Location = new System.Drawing.Point(20, 154);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(85, 21);
            this.lbQuantity.TabIndex = 9;
            this.lbQuantity.Text = "Quantity :";
            // 
            // tlbQuantity
            // 
            this.tlbQuantity.AutoSize = true;
            this.tlbQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbQuantity.Location = new System.Drawing.Point(130, 154);
            this.tlbQuantity.Name = "tlbQuantity";
            this.tlbQuantity.Size = new System.Drawing.Size(20, 23);
            this.tlbQuantity.TabIndex = 10;
            this.tlbQuantity.Text = "0";
            // 
            // lbReorderLevel
            // 
            this.lbReorderLevel.AutoSize = true;
            this.lbReorderLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbReorderLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbReorderLevel.Location = new System.Drawing.Point(340, 154);
            this.lbReorderLevel.Name = "lbReorderLevel";
            this.lbReorderLevel.Size = new System.Drawing.Size(112, 21);
            this.lbReorderLevel.TabIndex = 11;
            this.lbReorderLevel.Text = "Reorder Min :";
            // 
            // tlbReorderLevel
            // 
            this.tlbReorderLevel.AutoSize = true;
            this.tlbReorderLevel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbReorderLevel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbReorderLevel.Location = new System.Drawing.Point(455, 154);
            this.tlbReorderLevel.Name = "tlbReorderLevel";
            this.tlbReorderLevel.Size = new System.Drawing.Size(20, 23);
            this.tlbReorderLevel.TabIndex = 12;
            this.tlbReorderLevel.Text = "0";
            // 
            // lbLastUpdated
            // 
            this.lbLastUpdated.AutoSize = true;
            this.lbLastUpdated.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbLastUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lbLastUpdated.Location = new System.Drawing.Point(20, 202);
            this.lbLastUpdated.Name = "lbLastUpdated";
            this.lbLastUpdated.Size = new System.Drawing.Size(118, 21);
            this.lbLastUpdated.TabIndex = 13;
            this.lbLastUpdated.Text = "Last Updated :";
            // 
            // tlbLastUpdated
            // 
            this.tlbLastUpdated.AutoSize = true;
            this.tlbLastUpdated.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tlbLastUpdated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.tlbLastUpdated.Location = new System.Drawing.Point(144, 202);
            this.tlbLastUpdated.Name = "tlbLastUpdated";
            this.tlbLastUpdated.Size = new System.Drawing.Size(43, 23);
            this.tlbLastUpdated.TabIndex = 14;
            this.tlbLastUpdated.Text = "N/A";
            // 
            // uscBranchInventoryInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "uscBranchInventoryInfo";
            this.Size = new System.Drawing.Size(640, 320);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lbInventoryID;
        private System.Windows.Forms.Label tlbInventoryID;
        private System.Windows.Forms.Label lbBranch;
        private System.Windows.Forms.Label tlbBranch;
        private System.Windows.Forms.Label lbProduct;
        private System.Windows.Forms.Label tlbProduct;
        private System.Windows.Forms.Label lbSKU;
        private System.Windows.Forms.Label tlbSKU;
        private System.Windows.Forms.Label lbQuantity;
        private System.Windows.Forms.Label tlbQuantity;
        private System.Windows.Forms.Label lbReorderLevel;
        private System.Windows.Forms.Label tlbReorderLevel;
        private System.Windows.Forms.Label lbLastUpdated;
        private System.Windows.Forms.Label tlbLastUpdated;
    }
}