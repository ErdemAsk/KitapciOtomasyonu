namespace KitapciOtomasyon
{
    partial class FrmKitaplar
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
            this.dgvKitaplar = new System.Windows.Forms.DataGridView();
            this.lblKitapAdi = new System.Windows.Forms.Label();
            this.txtKitapAdi = new System.Windows.Forms.TextBox();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.txtFiyat = new System.Windows.Forms.TextBox();
            this.lblStok = new System.Windows.Forms.Label();
            this.txtStok = new System.Windows.Forms.TextBox();
            this.lblKategoriID = new System.Windows.Forms.Label();
            this.txtKategoriID = new System.Windows.Forms.TextBox();
            this.lblYazarID = new System.Windows.Forms.Label();
            this.txtYazarID = new System.Windows.Forms.TextBox();
            this.lblYayineviID = new System.Windows.Forms.Label();
            this.txtYayineviID = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).BeginInit();
            this.SuspendLayout();

            this.dgvKitaplar.AllowUserToAddRows = false;
            this.dgvKitaplar.AllowUserToDeleteRows = false;
            this.dgvKitaplar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKitaplar.BackgroundColor = System.Drawing.Color.White;
            this.dgvKitaplar.Location = new System.Drawing.Point(12, 12);
            this.dgvKitaplar.MultiSelect = false;
            this.dgvKitaplar.Name = "dgvKitaplar";
            this.dgvKitaplar.ReadOnly = true;
            this.dgvKitaplar.RowHeadersVisible = false;
            this.dgvKitaplar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKitaplar.Size = new System.Drawing.Size(836, 300);
            this.dgvKitaplar.TabIndex = 0;
            this.dgvKitaplar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKitaplar_CellClick);

            this.lblKitapAdi.AutoSize = true;
            this.lblKitapAdi.Location = new System.Drawing.Point(12, 333);
            this.lblKitapAdi.Name = "lblKitapAdi";
            this.lblKitapAdi.TabIndex = 1;
            this.lblKitapAdi.Text = "Kitap Adı:";

            this.txtKitapAdi.Location = new System.Drawing.Point(95, 329);
            this.txtKitapAdi.Name = "txtKitapAdi";
            this.txtKitapAdi.Size = new System.Drawing.Size(190, 23);
            this.txtKitapAdi.TabIndex = 2;

            this.lblFiyat.AutoSize = true;
            this.lblFiyat.Location = new System.Drawing.Point(300, 333);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.TabIndex = 3;
            this.lblFiyat.Text = "Fiyat:";

            this.txtFiyat.Location = new System.Drawing.Point(350, 329);
            this.txtFiyat.Name = "txtFiyat";
            this.txtFiyat.Size = new System.Drawing.Size(70, 23);
            this.txtFiyat.TabIndex = 4;

            this.lblStok.AutoSize = true;
            this.lblStok.Location = new System.Drawing.Point(435, 333);
            this.lblStok.Name = "lblStok";
            this.lblStok.TabIndex = 5;
            this.lblStok.Text = "Stok:";

            this.txtStok.Location = new System.Drawing.Point(490, 329);
            this.txtStok.Name = "txtStok";
            this.txtStok.Size = new System.Drawing.Size(60, 23);
            this.txtStok.TabIndex = 6;

            this.lblKategoriID.AutoSize = true;
            this.lblKategoriID.Location = new System.Drawing.Point(12, 378);
            this.lblKategoriID.Name = "lblKategoriID";
            this.lblKategoriID.TabIndex = 7;
            this.lblKategoriID.Text = "Kategori ID:";

            this.txtKategoriID.Location = new System.Drawing.Point(95, 374);
            this.txtKategoriID.Name = "txtKategoriID";
            this.txtKategoriID.Size = new System.Drawing.Size(60, 23);
            this.txtKategoriID.TabIndex = 8;

            this.lblYazarID.AutoSize = true;
            this.lblYazarID.Location = new System.Drawing.Point(170, 378);
            this.lblYazarID.Name = "lblYazarID";
            this.lblYazarID.TabIndex = 9;
            this.lblYazarID.Text = "Yazar ID:";

            this.txtYazarID.Location = new System.Drawing.Point(240, 374);
            this.txtYazarID.Name = "txtYazarID";
            this.txtYazarID.Size = new System.Drawing.Size(60, 23);
            this.txtYazarID.TabIndex = 10;

            this.lblYayineviID.AutoSize = true;
            this.lblYayineviID.Location = new System.Drawing.Point(315, 378);
            this.lblYayineviID.Name = "lblYayineviID";
            this.lblYayineviID.TabIndex = 11;
            this.lblYayineviID.Text = "Yayınevi ID:";

            this.txtYayineviID.Location = new System.Drawing.Point(400, 374);
            this.txtYayineviID.Name = "txtYayineviID";
            this.txtYayineviID.Size = new System.Drawing.Size(60, 23);
            this.txtYayineviID.TabIndex = 12;

            this.btnEkle.Location = new System.Drawing.Point(500, 372);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(78, 30);
            this.btnEkle.TabIndex = 13;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(583, 372);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(78, 30);
            this.btnGuncelle.TabIndex = 14;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(666, 372);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(78, 30);
            this.btnSil.TabIndex = 15;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(749, 372);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(78, 30);
            this.btnTemizle.TabIndex = 16;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(860, 420);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtYayineviID);
            this.Controls.Add(this.lblYayineviID);
            this.Controls.Add(this.txtYazarID);
            this.Controls.Add(this.lblYazarID);
            this.Controls.Add(this.txtKategoriID);
            this.Controls.Add(this.lblKategoriID);
            this.Controls.Add(this.txtStok);
            this.Controls.Add(this.lblStok);
            this.Controls.Add(this.txtFiyat);
            this.Controls.Add(this.lblFiyat);
            this.Controls.Add(this.txtKitapAdi);
            this.Controls.Add(this.lblKitapAdi);
            this.Controls.Add(this.dgvKitaplar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmKitaplar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kitaplar";
            this.Load += new System.EventHandler(this.FrmKitaplar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKitaplar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvKitaplar;
        private System.Windows.Forms.Label lblKitapAdi;
        private System.Windows.Forms.TextBox txtKitapAdi;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.TextBox txtFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.TextBox txtStok;
        private System.Windows.Forms.Label lblKategoriID;
        private System.Windows.Forms.TextBox txtKategoriID;
        private System.Windows.Forms.Label lblYazarID;
        private System.Windows.Forms.TextBox txtYazarID;
        private System.Windows.Forms.Label lblYayineviID;
        private System.Windows.Forms.TextBox txtYayineviID;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
    }
}
