namespace KitapciOtomasyon
{
    partial class FrmAna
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
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnYazarlar = new System.Windows.Forms.Button();
            this.btnYayinevleri = new System.Windows.Forms.Button();
            this.btnKitaplar = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnSatislar = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnDetaylar = new System.Windows.Forms.Button();
            this.btnIstatistik = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.lblYapan = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();

            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(560, 108);
            this.pnlUst.TabIndex = 10;

            this.lblBaslik.AutoSize = false;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(0, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(560, 46);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kitapçı Otomasyonu";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAltBaslik.AutoSize = false;
            this.lblAltBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(214, 228, 240);
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 66);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(560, 22);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Veri Tabanı Yönetim Sistemleri - Final Projesi";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(46, 134, 193);
            this.pnlCizgi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCizgi.Location = new System.Drawing.Point(0, 103);
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(560, 5);
            this.pnlCizgi.TabIndex = 2;

            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.lblAltBaslik);
            this.pnlUst.Controls.Add(this.pnlCizgi);

            // 1. satir
            this.btnKategoriler.Location = new System.Drawing.Point(50, 136);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(215, 46);
            this.btnKategoriler.TabIndex = 0;
            this.btnKategoriler.Text = "Kategoriler";
            this.btnKategoriler.UseVisualStyleBackColor = true;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);

            this.btnYazarlar.Location = new System.Drawing.Point(295, 136);
            this.btnYazarlar.Name = "btnYazarlar";
            this.btnYazarlar.Size = new System.Drawing.Size(215, 46);
            this.btnYazarlar.TabIndex = 1;
            this.btnYazarlar.Text = "Yazarlar";
            this.btnYazarlar.UseVisualStyleBackColor = true;
            this.btnYazarlar.Click += new System.EventHandler(this.btnYazarlar_Click);

            // 2. satir
            this.btnYayinevleri.Location = new System.Drawing.Point(50, 192);
            this.btnYayinevleri.Name = "btnYayinevleri";
            this.btnYayinevleri.Size = new System.Drawing.Size(215, 46);
            this.btnYayinevleri.TabIndex = 2;
            this.btnYayinevleri.Text = "Yayınevleri";
            this.btnYayinevleri.UseVisualStyleBackColor = true;
            this.btnYayinevleri.Click += new System.EventHandler(this.btnYayinevleri_Click);

            this.btnKitaplar.Location = new System.Drawing.Point(295, 192);
            this.btnKitaplar.Name = "btnKitaplar";
            this.btnKitaplar.Size = new System.Drawing.Size(215, 46);
            this.btnKitaplar.TabIndex = 3;
            this.btnKitaplar.Text = "Kitaplar";
            this.btnKitaplar.UseVisualStyleBackColor = true;
            this.btnKitaplar.Click += new System.EventHandler(this.btnKitaplar_Click);

            // 3. satir
            this.btnMusteriler.Location = new System.Drawing.Point(50, 248);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(215, 46);
            this.btnMusteriler.TabIndex = 4;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.UseVisualStyleBackColor = true;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);

            this.btnSatislar.Location = new System.Drawing.Point(295, 248);
            this.btnSatislar.Name = "btnSatislar";
            this.btnSatislar.Size = new System.Drawing.Size(215, 46);
            this.btnSatislar.TabIndex = 5;
            this.btnSatislar.Text = "Satışlar";
            this.btnSatislar.UseVisualStyleBackColor = true;
            this.btnSatislar.Click += new System.EventHandler(this.btnSatislar_Click);

            // 4. satir
            this.btnRaporlar.Location = new System.Drawing.Point(50, 304);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(215, 46);
            this.btnRaporlar.TabIndex = 6;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);

            this.btnDetaylar.Location = new System.Drawing.Point(295, 304);
            this.btnDetaylar.Name = "btnDetaylar";
            this.btnDetaylar.Size = new System.Drawing.Size(215, 46);
            this.btnDetaylar.TabIndex = 7;
            this.btnDetaylar.Text = "Detaylar";
            this.btnDetaylar.UseVisualStyleBackColor = true;
            this.btnDetaylar.Click += new System.EventHandler(this.btnDetaylar_Click);

            // 5. satir
            this.btnIstatistik.Location = new System.Drawing.Point(50, 360);
            this.btnIstatistik.Name = "btnIstatistik";
            this.btnIstatistik.Size = new System.Drawing.Size(215, 46);
            this.btnIstatistik.TabIndex = 8;
            this.btnIstatistik.Text = "İstatistik";
            this.btnIstatistik.UseVisualStyleBackColor = true;
            this.btnIstatistik.Click += new System.EventHandler(this.btnIstatistik_Click);

            this.btnCikis.Location = new System.Drawing.Point(295, 360);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(215, 46);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            this.lblYapan.AutoSize = false;
            this.lblYapan.BackColor = System.Drawing.Color.Transparent;
            this.lblYapan.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblYapan.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblYapan.Location = new System.Drawing.Point(0, 424);
            this.lblYapan.Name = "lblYapan";
            this.lblYapan.Size = new System.Drawing.Size(560, 18);
            this.lblYapan.TabIndex = 11;
            this.lblYapan.Text = "Hazırlayan: Erdem Aşık";
            this.lblYapan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 458);
            this.Controls.Add(this.lblYapan);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnIstatistik);
            this.Controls.Add(this.btnDetaylar);
            this.Controls.Add(this.btnRaporlar);
            this.Controls.Add(this.btnSatislar);
            this.Controls.Add(this.btnMusteriler);
            this.Controls.Add(this.btnKitaplar);
            this.Controls.Add(this.btnYayinevleri);
            this.Controls.Add(this.btnYazarlar);
            this.Controls.Add(this.btnKategoriler);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitapçı Otomasyonu";
            this.pnlUst.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlCizgi;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnYazarlar;
        private System.Windows.Forms.Button btnYayinevleri;
        private System.Windows.Forms.Button btnKitaplar;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnSatislar;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnDetaylar;
        private System.Windows.Forms.Button btnIstatistik;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Label lblYapan;
    }
}
