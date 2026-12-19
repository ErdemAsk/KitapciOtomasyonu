namespace KitapciOtomasyon
{
    partial class FrmDetaylar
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

        private void InitializeComponent()
        {
            this.lblKitaplar = new System.Windows.Forms.Label();
            this.dgvKitaplarDetay = new System.Windows.Forms.DataGridView();
            this.lblSatislar = new System.Windows.Forms.Label();
            this.dgvSatislarDetay = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplarDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislarDetay)).BeginInit();
            this.SuspendLayout();

            this.lblKitaplar.AutoSize = true;
            this.lblKitaplar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKitaplar.Location = new System.Drawing.Point(12, 10);
            this.lblKitaplar.Name = "lblKitaplar";
            this.lblKitaplar.TabIndex = 0;
            this.lblKitaplar.Text = "Kitaplar (Detaylı)";

            this.dgvKitaplarDetay.AllowUserToAddRows = false;
            this.dgvKitaplarDetay.AllowUserToDeleteRows = false;
            this.dgvKitaplarDetay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitaplarDetay.BackgroundColor = System.Drawing.Color.White;
            this.dgvKitaplarDetay.Location = new System.Drawing.Point(12, 32);
            this.dgvKitaplarDetay.MultiSelect = false;
            this.dgvKitaplarDetay.Name = "dgvKitaplarDetay";
            this.dgvKitaplarDetay.ReadOnly = true;
            this.dgvKitaplarDetay.RowHeadersVisible = false;
            this.dgvKitaplarDetay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitaplarDetay.Size = new System.Drawing.Size(816, 234);
            this.dgvKitaplarDetay.TabIndex = 1;

            this.lblSatislar.AutoSize = true;
            this.lblSatislar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSatislar.Location = new System.Drawing.Point(12, 276);
            this.lblSatislar.Name = "lblSatislar";
            this.lblSatislar.TabIndex = 2;
            this.lblSatislar.Text = "Satışlar (Detaylı)";

            this.dgvSatislarDetay.AllowUserToAddRows = false;
            this.dgvSatislarDetay.AllowUserToDeleteRows = false;
            this.dgvSatislarDetay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSatislarDetay.BackgroundColor = System.Drawing.Color.White;
            this.dgvSatislarDetay.Location = new System.Drawing.Point(12, 298);
            this.dgvSatislarDetay.MultiSelect = false;
            this.dgvSatislarDetay.Name = "dgvSatislarDetay";
            this.dgvSatislarDetay.ReadOnly = true;
            this.dgvSatislarDetay.RowHeadersVisible = false;
            this.dgvSatislarDetay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSatislarDetay.Size = new System.Drawing.Size(816, 266);
            this.dgvSatislarDetay.TabIndex = 3;

            this.btnYenile.Location = new System.Drawing.Point(648, 576);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(180, 32);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 620);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.dgvSatislarDetay);
            this.Controls.Add(this.lblSatislar);
            this.Controls.Add(this.dgvKitaplarDetay);
            this.Controls.Add(this.lblKitaplar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDetaylar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Detaylar";
            this.Load += new System.EventHandler(this.FrmDetaylar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplarDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislarDetay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblKitaplar;
        private System.Windows.Forms.DataGridView dgvKitaplarDetay;
        private System.Windows.Forms.Label lblSatislar;
        private System.Windows.Forms.DataGridView dgvSatislarDetay;
        private System.Windows.Forms.Button btnYenile;
    }
}
