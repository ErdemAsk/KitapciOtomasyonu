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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKategoriler = new System.Windows.Forms.Button();
            this.btnYazarlar = new System.Windows.Forms.Button();
            this.btnYayinevleri = new System.Windows.Forms.Button();
            this.btnKitaplar = new System.Windows.Forms.Button();
            this.btnMusteriler = new System.Windows.Forms.Button();
            this.btnSatislar = new System.Windows.Forms.Button();
            this.btnRaporlar = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(90, 22);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Text = "Kitapçı Otomasyonu";

            this.btnKategoriler.Location = new System.Drawing.Point(70, 75);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Size = new System.Drawing.Size(260, 40);
            this.btnKategoriler.TabIndex = 0;
            this.btnKategoriler.Text = "Kategoriler";
            this.btnKategoriler.UseVisualStyleBackColor = true;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);

            this.btnYazarlar.Location = new System.Drawing.Point(70, 125);
            this.btnYazarlar.Name = "btnYazarlar";
            this.btnYazarlar.Size = new System.Drawing.Size(260, 40);
            this.btnYazarlar.TabIndex = 1;
            this.btnYazarlar.Text = "Yazarlar";
            this.btnYazarlar.UseVisualStyleBackColor = true;
            this.btnYazarlar.Click += new System.EventHandler(this.btnYazarlar_Click);

            this.btnYayinevleri.Location = new System.Drawing.Point(70, 175);
            this.btnYayinevleri.Name = "btnYayinevleri";
            this.btnYayinevleri.Size = new System.Drawing.Size(260, 40);
            this.btnYayinevleri.TabIndex = 2;
            this.btnYayinevleri.Text = "Yayınevleri";
            this.btnYayinevleri.UseVisualStyleBackColor = true;
            this.btnYayinevleri.Click += new System.EventHandler(this.btnYayinevleri_Click);

            this.btnKitaplar.Location = new System.Drawing.Point(70, 225);
            this.btnKitaplar.Name = "btnKitaplar";
            this.btnKitaplar.Size = new System.Drawing.Size(260, 40);
            this.btnKitaplar.TabIndex = 3;
            this.btnKitaplar.Text = "Kitaplar";
            this.btnKitaplar.UseVisualStyleBackColor = true;
            this.btnKitaplar.Click += new System.EventHandler(this.btnKitaplar_Click);

            this.btnMusteriler.Location = new System.Drawing.Point(70, 275);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Size = new System.Drawing.Size(260, 40);
            this.btnMusteriler.TabIndex = 4;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.UseVisualStyleBackColor = true;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);

            this.btnSatislar.Location = new System.Drawing.Point(70, 325);
            this.btnSatislar.Name = "btnSatislar";
            this.btnSatislar.Size = new System.Drawing.Size(260, 40);
            this.btnSatislar.TabIndex = 5;
            this.btnSatislar.Text = "Satışlar";
            this.btnSatislar.UseVisualStyleBackColor = true;
            this.btnSatislar.Click += new System.EventHandler(this.btnSatislar_Click);

            this.btnRaporlar.Location = new System.Drawing.Point(70, 375);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Size = new System.Drawing.Size(260, 40);
            this.btnRaporlar.TabIndex = 6;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.UseVisualStyleBackColor = true;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);

            this.btnCikis.Location = new System.Drawing.Point(70, 425);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(260, 40);
            this.btnCikis.TabIndex = 7;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 495);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnKategoriler);
            this.Controls.Add(this.btnYazarlar);
            this.Controls.Add(this.btnYayinevleri);
            this.Controls.Add(this.btnKitaplar);
            this.Controls.Add(this.btnMusteriler);
            this.Controls.Add(this.btnSatislar);
            this.Controls.Add(this.btnRaporlar);
            this.Controls.Add(this.btnCikis);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitapçı Otomasyonu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKategoriler;
        private System.Windows.Forms.Button btnYazarlar;
        private System.Windows.Forms.Button btnYayinevleri;
        private System.Windows.Forms.Button btnKitaplar;
        private System.Windows.Forms.Button btnMusteriler;
        private System.Windows.Forms.Button btnSatislar;
        private System.Windows.Forms.Button btnRaporlar;
        private System.Windows.Forms.Button btnCikis;
    }
}
