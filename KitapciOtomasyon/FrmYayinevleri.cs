using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmYayinevleri : Form
    {
        public FrmYayinevleri()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmYayinevleri_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvYayinevleri.DataSource = DbHelper.Listele("sp_Yayinevi_Select");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtYayineviAdi.Clear();
            dgvYayinevleri.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtYayineviAdi.Text.Trim() == "")
            {
                MessageBox.Show("Yayınevi adını giriniz.");
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Yayinevi_Insert",
                    new SqlParameter("@YayineviAdi", txtYayineviAdi.Text.Trim()));

                MessageBox.Show("Yayınevi eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yayınevi eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvYayinevleri.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz.");
                return;
            }

            if (txtYayineviAdi.Text.Trim() == "")
            {
                MessageBox.Show("Yayınevi adını giriniz.");
                return;
            }

            try
            {
                int yayineviID = Convert.ToInt32(dgvYayinevleri.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Yayinevi_Update",
                    new SqlParameter("@YayineviID", yayineviID),
                    new SqlParameter("@YayineviAdi", txtYayineviAdi.Text.Trim()));

                MessageBox.Show("Yayınevi güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yayınevi güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvYayinevleri.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili yayınevi silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int yayineviID = Convert.ToInt32(dgvYayinevleri.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Yayinevi_Delete",
                    new SqlParameter("@YayineviID", yayineviID));

                MessageBox.Show("Yayınevi silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yayınevi silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvYayinevleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvYayinevleri.CurrentRow != null)
            {
                txtYayineviAdi.Text = Convert.ToString(dgvYayinevleri.CurrentRow.Cells[1].Value);
            }
        }
    }
}
