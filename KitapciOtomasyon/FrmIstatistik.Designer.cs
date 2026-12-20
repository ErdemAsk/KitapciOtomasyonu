namespace KitapciOtomasyon
{
    partial class FrmIstatistik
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
            this.pnlKart1 = new System.Windows.Forms.Panel();
            this.lblKitapBaslik = new System.Windows.Forms.Label();
            this.lblKitapDeger = new System.Windows.Forms.Label();
            this.pnlKart2 = new System.Windows.Forms.Panel();
            this.lblStokBaslik = new System.Windows.Forms.Label();
            this.lblStokDeger = new System.Windows.Forms.Label();
            this.pnlKart3 = new System.Windows.Forms.Panel();
            this.lblSatisBaslik = new System.Windows.Forms.Label();
            this.lblSatisDeger = new System.Windows.Forms.Label();
            this.pnlKart4 = new System.Windows.Forms.Panel();
            this.lblCiroBaslik = new System.Windows.Forms.Label();
            this.lblCiroDeger = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.dgvKategori = new System.Windows.Forms.DataGridView();
            this.lblEnCokSatan = new System.Windows.Forms.Label();
            this.dgvEnCokSatan = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            this.pnlKart1.SuspendLayout();
            this.pnlKart2.SuspendLayout();
            this.pnlKart3.SuspendLayout();
            this.pnlKart4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatan)).BeginInit();
            this.SuspendLayout();

            // 1. kart
            this.pnlKart1.BackColor = System.Drawing.Color.White;
            this.pnlKart1.Location = new System.Drawing.Point(12, 12);
            this.pnlKart1.Name = "pnlKart1";
            this.pnlKart1.Size = new System.Drawing.Size(195, 76);
            this.pnlKart1.TabIndex = 0;

            this.lblKitapBaslik.AutoSize = true;
            this.lblKitapBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblKitapBaslik.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblKitapBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKitapBaslik.Name = "lblKitapBaslik";
            this.lblKitapBaslik.TabIndex = 0;
            this.lblKitapBaslik.Text = "KİTAP SAYISI";

            this.lblKitapDeger.AutoSize = false;
            this.lblKitapDeger.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblKitapDeger.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblKitapDeger.Location = new System.Drawing.Point(10, 28);
            this.lblKitapDeger.Name = "lblKitapDeger";
            this.lblKitapDeger.Size = new System.Drawing.Size(173, 36);
            this.lblKitapDeger.TabIndex = 1;
            this.lblKitapDeger.Text = "0";
            this.lblKitapDeger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlKart1.Controls.Add(this.lblKitapBaslik);
            this.pnlKart1.Controls.Add(this.lblKitapDeger);

            // 2. kart
            this.pnlKart2.BackColor = System.Drawing.Color.White;
            this.pnlKart2.Location = new System.Drawing.Point(210, 12);
            this.pnlKart2.Name = "pnlKart2";
            this.pnlKart2.Size = new System.Drawing.Size(195, 76);
            this.pnlKart2.TabIndex = 1;

            this.lblStokBaslik.AutoSize = true;
            this.lblStokBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStokBaslik.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblStokBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblStokBaslik.Name = "lblStokBaslik";
            this.lblStokBaslik.TabIndex = 0;
            this.lblStokBaslik.Text = "TOPLAM STOK";

            this.lblStokDeger.AutoSize = false;
            this.lblStokDeger.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStokDeger.ForeColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.lblStokDeger.Location = new System.Drawing.Point(10, 28);
            this.lblStokDeger.Name = "lblStokDeger";
            this.lblStokDeger.Size = new System.Drawing.Size(173, 36);
            this.lblStokDeger.TabIndex = 1;
            this.lblStokDeger.Text = "0";
            this.lblStokDeger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlKart2.Controls.Add(this.lblStokBaslik);
            this.pnlKart2.Controls.Add(this.lblStokDeger);

            // 3. kart
            this.pnlKart3.BackColor = System.Drawing.Color.White;
            this.pnlKart3.Location = new System.Drawing.Point(408, 12);
            this.pnlKart3.Name = "pnlKart3";
            this.pnlKart3.Size = new System.Drawing.Size(195, 76);
            this.pnlKart3.TabIndex = 2;

            this.lblSatisBaslik.AutoSize = true;
            this.lblSatisBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSatisBaslik.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblSatisBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblSatisBaslik.Name = "lblSatisBaslik";
            this.lblSatisBaslik.TabIndex = 0;
            this.lblSatisBaslik.Text = "SATIŞ ADEDİ";

            this.lblSatisDeger.AutoSize = false;
            this.lblSatisDeger.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSatisDeger.ForeColor = System.Drawing.Color.FromArgb(185, 96, 15);
            this.lblSatisDeger.Location = new System.Drawing.Point(10, 28);
            this.lblSatisDeger.Name = "lblSatisDeger";
            this.lblSatisDeger.Size = new System.Drawing.Size(173, 36);
            this.lblSatisDeger.TabIndex = 1;
            this.lblSatisDeger.Text = "0";
            this.lblSatisDeger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlKart3.Controls.Add(this.lblSatisBaslik);
            this.pnlKart3.Controls.Add(this.lblSatisDeger);

            // 4. kart
            this.pnlKart4.BackColor = System.Drawing.Color.White;
            this.pnlKart4.Location = new System.Drawing.Point(606, 12);
            this.pnlKart4.Name = "pnlKart4";
            this.pnlKart4.Size = new System.Drawing.Size(222, 76);
            this.pnlKart4.TabIndex = 3;

            this.lblCiroBaslik.AutoSize = true;
            this.lblCiroBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCiroBaslik.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblCiroBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblCiroBaslik.Name = "lblCiroBaslik";
            this.lblCiroBaslik.TabIndex = 0;
            this.lblCiroBaslik.Text = "TOPLAM CİRO";

            this.lblCiroDeger.AutoSize = false;
            this.lblCiroDeger.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCiroDeger.ForeColor = System.Drawing.Color.FromArgb(30, 132, 73);
            this.lblCiroDeger.Location = new System.Drawing.Point(10, 28);
            this.lblCiroDeger.Name = "lblCiroDeger";
            this.lblCiroDeger.Size = new System.Drawing.Size(200, 36);
            this.lblCiroDeger.TabIndex = 1;
            this.lblCiroDeger.Text = "0 TL";
            this.lblCiroDeger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlKart4.Controls.Add(this.lblCiroBaslik);
            this.pnlKart4.Controls.Add(this.lblCiroDeger);

            // Kategori özeti
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKategori.Location = new System.Drawing.Point(12, 104);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.TabIndex = 4;
            this.lblKategori.Text = "Kategori Satış Özeti";

            this.dgvKategori.AllowUserToAddRows = false;
            this.dgvKategori.AllowUserToDeleteRows = false;
            this.dgvKategori.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKategori.BackgroundColor = System.Drawing.Color.White;
            this.dgvKategori.Location = new System.Drawing.Point(12, 126);
            this.dgvKategori.MultiSelect = false;
            this.dgvKategori.Name = "dgvKategori";
            this.dgvKategori.ReadOnly = true;
            this.dgvKategori.RowHeadersVisible = false;
            this.dgvKategori.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKategori.Size = new System.Drawing.Size(816, 170);
            this.dgvKategori.TabIndex = 5;

            // En çok satan kitaplar
            this.lblEnCokSatan.AutoSize = true;
            this.lblEnCokSatan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnCokSatan.Location = new System.Drawing.Point(12, 306);
            this.lblEnCokSatan.Name = "lblEnCokSatan";
            this.lblEnCokSatan.TabIndex = 6;
            this.lblEnCokSatan.Text = "En Çok Satan Kitaplar";

            this.dgvEnCokSatan.AllowUserToAddRows = false;
            this.dgvEnCokSatan.AllowUserToDeleteRows = false;
            this.dgvEnCokSatan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCokSatan.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCokSatan.Location = new System.Drawing.Point(12, 328);
            this.dgvEnCokSatan.MultiSelect = false;
            this.dgvEnCokSatan.Name = "dgvEnCokSatan";
            this.dgvEnCokSatan.ReadOnly = true;
            this.dgvEnCokSatan.RowHeadersVisible = false;
            this.dgvEnCokSatan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCokSatan.Size = new System.Drawing.Size(816, 134);
            this.dgvEnCokSatan.TabIndex = 7;

            this.btnYenile.Location = new System.Drawing.Point(648, 474);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(180, 32);
            this.btnYenile.TabIndex = 8;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 518);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.dgvEnCokSatan);
            this.Controls.Add(this.lblEnCokSatan);
            this.Controls.Add(this.dgvKategori);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.pnlKart4);
            this.Controls.Add(this.pnlKart3);
            this.Controls.Add(this.pnlKart2);
            this.Controls.Add(this.pnlKart1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmIstatistik";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İstatistik";
            this.Load += new System.EventHandler(this.FrmIstatistik_Load);
            this.pnlKart1.ResumeLayout(false);
            this.pnlKart1.PerformLayout();
            this.pnlKart2.ResumeLayout(false);
            this.pnlKart2.PerformLayout();
            this.pnlKart3.ResumeLayout(false);
            this.pnlKart3.PerformLayout();
            this.pnlKart4.ResumeLayout(false);
            this.pnlKart4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlKart1;
        private System.Windows.Forms.Label lblKitapBaslik;
        private System.Windows.Forms.Label lblKitapDeger;
        private System.Windows.Forms.Panel pnlKart2;
        private System.Windows.Forms.Label lblStokBaslik;
        private System.Windows.Forms.Label lblStokDeger;
        private System.Windows.Forms.Panel pnlKart3;
        private System.Windows.Forms.Label lblSatisBaslik;
        private System.Windows.Forms.Label lblSatisDeger;
        private System.Windows.Forms.Panel pnlKart4;
        private System.Windows.Forms.Label lblCiroBaslik;
        private System.Windows.Forms.Label lblCiroDeger;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.DataGridView dgvKategori;
        private System.Windows.Forms.Label lblEnCokSatan;
        private System.Windows.Forms.DataGridView dgvEnCokSatan;
        private System.Windows.Forms.Button btnYenile;
    }
}
