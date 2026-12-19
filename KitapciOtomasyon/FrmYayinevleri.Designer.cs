namespace KitapciOtomasyon
{
    partial class FrmYayinevleri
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
            this.dgvYayinevleri = new System.Windows.Forms.DataGridView();
            this.lblYayineviAdi = new System.Windows.Forms.Label();
            this.txtYayineviAdi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYayinevleri)).BeginInit();
            this.SuspendLayout();

            this.dgvYayinevleri.AllowUserToAddRows = false;
            this.dgvYayinevleri.AllowUserToDeleteRows = false;
            this.dgvYayinevleri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYayinevleri.BackgroundColor = System.Drawing.Color.White;
            this.dgvYayinevleri.Location = new System.Drawing.Point(12, 12);
            this.dgvYayinevleri.MultiSelect = false;
            this.dgvYayinevleri.Name = "dgvYayinevleri";
            this.dgvYayinevleri.ReadOnly = true;
            this.dgvYayinevleri.RowHeadersVisible = false;
            this.dgvYayinevleri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYayinevleri.Size = new System.Drawing.Size(796, 300);
            this.dgvYayinevleri.TabIndex = 0;
            this.dgvYayinevleri.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYayinevleri_CellClick);

            this.lblYayineviAdi.AutoSize = true;
            this.lblYayineviAdi.Location = new System.Drawing.Point(12, 333);
            this.lblYayineviAdi.Name = "lblYayineviAdi";
            this.lblYayineviAdi.TabIndex = 1;
            this.lblYayineviAdi.Text = "Yayınevi Adı:";

            this.txtYayineviAdi.Location = new System.Drawing.Point(120, 329);
            this.txtYayineviAdi.Name = "txtYayineviAdi";
            this.txtYayineviAdi.Size = new System.Drawing.Size(230, 23);
            this.txtYayineviAdi.TabIndex = 2;

            this.btnEkle.Location = new System.Drawing.Point(380, 324);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(85, 30);
            this.btnEkle.TabIndex = 3;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(475, 324);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(85, 30);
            this.btnGuncelle.TabIndex = 4;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(570, 324);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(85, 30);
            this.btnSil.TabIndex = 5;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.Location = new System.Drawing.Point(665, 324);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(85, 30);
            this.btnTemizle.TabIndex = 6;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = true;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 375);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtYayineviAdi);
            this.Controls.Add(this.lblYayineviAdi);
            this.Controls.Add(this.dgvYayinevleri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmYayinevleri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yayınevleri";
            this.Load += new System.EventHandler(this.FrmYayinevleri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvYayinevleri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvYayinevleri;
        private System.Windows.Forms.Label lblYayineviAdi;
        private System.Windows.Forms.TextBox txtYayineviAdi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
    }
}
