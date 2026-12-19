using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmKategoriler : Form
    {
        public FrmKategoriler()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmKategoriler_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvKategoriler.DataSource = DbHelper.Listele("sp_Kategori_Select");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtKategoriAdi.Clear();
            dgvKategoriler.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtKategoriAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adını giriniz.");
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Kategori_Insert",
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()));

                MessageBox.Show("Kategori eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz.");
                return;
            }

            if (txtKategoriAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kategori adını giriniz.");
                return;
            }

            try
            {
                int kategoriID = Convert.ToInt32(dgvKategoriler.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Kategori_Update",
                    new SqlParameter("@KategoriID", kategoriID),
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()));

                MessageBox.Show("Kategori güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili kategori silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int kategoriID = Convert.ToInt32(dgvKategoriler.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Kategori_Delete",
                    new SqlParameter("@KategoriID", kategoriID));

                MessageBox.Show("Kategori silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKategoriler.CurrentRow != null)
            {
                txtKategoriAdi.Text = Convert.ToString(dgvKategoriler.CurrentRow.Cells[1].Value);
            }
        }
    }
}
