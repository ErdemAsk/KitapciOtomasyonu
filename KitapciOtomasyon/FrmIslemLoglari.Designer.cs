namespace KitapciOtomasyon
{
    partial class FrmIslemLoglari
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
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
            this.SuspendLayout();

            this.dgvLoglar.AllowUserToAddRows = false;
            this.dgvLoglar.AllowUserToDeleteRows = false;
            this.dgvLoglar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoglar.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoglar.Location = new System.Drawing.Point(12, 12);
            this.dgvLoglar.MultiSelect = false;
            this.dgvLoglar.Name = "dgvLoglar";
            this.dgvLoglar.ReadOnly = true;
            this.dgvLoglar.RowHeadersVisible = false;
            this.dgvLoglar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoglar.Size = new System.Drawing.Size(816, 446);
            this.dgvLoglar.TabIndex = 0;

            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Location = new System.Drawing.Point(12, 479);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Tablolardaki ekleme, güncelleme ve silme işlemleri otomatik olarak kaydedilir.";

            this.btnYenile.Location = new System.Drawing.Point(648, 470);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(180, 32);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 514);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.dgvLoglar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmIslemLoglari";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İşlem Logları";
            this.Load += new System.EventHandler(this.FrmIslemLoglari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvLoglar;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnYenile;
    }
}
