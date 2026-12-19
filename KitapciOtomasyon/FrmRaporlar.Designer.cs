namespace KitapciOtomasyon
{
    partial class FrmRaporlar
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
            this.lblEnPahali = new System.Windows.Forms.Label();
            this.dgvEnPahali = new System.Windows.Forms.DataGridView();
            this.lblEnCokSatan = new System.Windows.Forms.Label();
            this.dgvEnCokSatan = new System.Windows.Forms.DataGridView();
            this.lblEnCokAlan = new System.Windows.Forms.Label();
            this.dgvEnCokAlan = new System.Windows.Forms.DataGridView();
            this.btnEnPahali = new System.Windows.Forms.Button();
            this.btnEnCokSatan = new System.Windows.Forms.Button();
            this.btnEnCokAlan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnPahali)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokAlan)).BeginInit();
            this.SuspendLayout();

            this.lblEnPahali.AutoSize = true;
            this.lblEnPahali.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnPahali.Location = new System.Drawing.Point(12, 10);
            this.lblEnPahali.Name = "lblEnPahali";
            this.lblEnPahali.TabIndex = 0;
            this.lblEnPahali.Text = "En Pahalı Kitap";

            this.dgvEnPahali.AllowUserToAddRows = false;
            this.dgvEnPahali.AllowUserToDeleteRows = false;
            this.dgvEnPahali.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnPahali.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnPahali.Location = new System.Drawing.Point(12, 32);
            this.dgvEnPahali.MultiSelect = false;
            this.dgvEnPahali.Name = "dgvEnPahali";
            this.dgvEnPahali.ReadOnly = true;
            this.dgvEnPahali.RowHeadersVisible = false;
            this.dgvEnPahali.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnPahali.Size = new System.Drawing.Size(816, 84);
            this.dgvEnPahali.TabIndex = 1;

            this.lblEnCokSatan.AutoSize = true;
            this.lblEnCokSatan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnCokSatan.Location = new System.Drawing.Point(12, 126);
            this.lblEnCokSatan.Name = "lblEnCokSatan";
            this.lblEnCokSatan.TabIndex = 2;
            this.lblEnCokSatan.Text = "En Çok Satan Kitap";

            this.dgvEnCokSatan.AllowUserToAddRows = false;
            this.dgvEnCokSatan.AllowUserToDeleteRows = false;
            this.dgvEnCokSatan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCokSatan.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCokSatan.Location = new System.Drawing.Point(12, 148);
            this.dgvEnCokSatan.MultiSelect = false;
            this.dgvEnCokSatan.Name = "dgvEnCokSatan";
            this.dgvEnCokSatan.ReadOnly = true;
            this.dgvEnCokSatan.RowHeadersVisible = false;
            this.dgvEnCokSatan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCokSatan.Size = new System.Drawing.Size(816, 84);
            this.dgvEnCokSatan.TabIndex = 3;

            this.lblEnCokAlan.AutoSize = true;
            this.lblEnCokAlan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnCokAlan.Location = new System.Drawing.Point(12, 242);
            this.lblEnCokAlan.Name = "lblEnCokAlan";
            this.lblEnCokAlan.TabIndex = 4;
            this.lblEnCokAlan.Text = "En Çok Kitap Alan Müşteri";

            this.dgvEnCokAlan.AllowUserToAddRows = false;
            this.dgvEnCokAlan.AllowUserToDeleteRows = false;
            this.dgvEnCokAlan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEnCokAlan.BackgroundColor = System.Drawing.Color.White;
            this.dgvEnCokAlan.Location = new System.Drawing.Point(12, 264);
            this.dgvEnCokAlan.MultiSelect = false;
            this.dgvEnCokAlan.Name = "dgvEnCokAlan";
            this.dgvEnCokAlan.ReadOnly = true;
            this.dgvEnCokAlan.RowHeadersVisible = false;
            this.dgvEnCokAlan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnCokAlan.Size = new System.Drawing.Size(816, 84);
            this.dgvEnCokAlan.TabIndex = 5;

            this.btnEnPahali.Location = new System.Drawing.Point(12, 362);
            this.btnEnPahali.Name = "btnEnPahali";
            this.btnEnPahali.Size = new System.Drawing.Size(180, 32);
            this.btnEnPahali.TabIndex = 6;
            this.btnEnPahali.Text = "En Pahalı Kitabı Getir";
            this.btnEnPahali.UseVisualStyleBackColor = true;
            this.btnEnPahali.Click += new System.EventHandler(this.btnEnPahali_Click);

            this.btnEnCokSatan.Location = new System.Drawing.Point(200, 362);
            this.btnEnCokSatan.Name = "btnEnCokSatan";
            this.btnEnCokSatan.Size = new System.Drawing.Size(180, 32);
            this.btnEnCokSatan.TabIndex = 7;
            this.btnEnCokSatan.Text = "En Çok Satan Kitabı Getir";
            this.btnEnCokSatan.UseVisualStyleBackColor = true;
            this.btnEnCokSatan.Click += new System.EventHandler(this.btnEnCokSatan_Click);

            this.btnEnCokAlan.Location = new System.Drawing.Point(388, 362);
            this.btnEnCokAlan.Name = "btnEnCokAlan";
            this.btnEnCokAlan.Size = new System.Drawing.Size(240, 32);
            this.btnEnCokAlan.TabIndex = 8;
            this.btnEnCokAlan.Text = "En Çok Kitap Alan Müşteriyi Getir";
            this.btnEnCokAlan.UseVisualStyleBackColor = true;
            this.btnEnCokAlan.Click += new System.EventHandler(this.btnEnCokAlan_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 406);
            this.Controls.Add(this.btnEnCokAlan);
            this.Controls.Add(this.btnEnCokSatan);
            this.Controls.Add(this.btnEnPahali);
            this.Controls.Add(this.dgvEnCokAlan);
            this.Controls.Add(this.lblEnCokAlan);
            this.Controls.Add(this.dgvEnCokSatan);
            this.Controls.Add(this.lblEnCokSatan);
            this.Controls.Add(this.dgvEnPahali);
            this.Controls.Add(this.lblEnPahali);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Raporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnPahali)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokSatan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnCokAlan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblEnPahali;
        private System.Windows.Forms.DataGridView dgvEnPahali;
        private System.Windows.Forms.Label lblEnCokSatan;
        private System.Windows.Forms.DataGridView dgvEnCokSatan;
        private System.Windows.Forms.Label lblEnCokAlan;
        private System.Windows.Forms.DataGridView dgvEnCokAlan;
        private System.Windows.Forms.Button btnEnPahali;
        private System.Windows.Forms.Button btnEnCokSatan;
        private System.Windows.Forms.Button btnEnCokAlan;
    }
}
