using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmYazarlar : Form
    {
        public FrmYazarlar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmYazarlar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvYazarlar.DataSource = DbHelper.Listele("sp_Yazar_Select");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            dgvYazarlar.ClearSelection();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "")
            {
                MessageBox.Show("Ad ve soyad giriniz.");
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Yazar_Insert",
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()));

                MessageBox.Show("Yazar eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazar eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvYazarlar.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz.");
                return;
            }

            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "")
            {
                MessageBox.Show("Ad ve soyad giriniz.");
                return;
            }

            try
            {
                int yazarID = Convert.ToInt32(dgvYazarlar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Yazar_Update",
                    new SqlParameter("@YazarID", yazarID),
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()));

                MessageBox.Show("Yazar güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazar güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvYazarlar.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili yazar silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int yazarID = Convert.ToInt32(dgvYazarlar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Yazar_Delete",
                    new SqlParameter("@YazarID", yazarID));

                MessageBox.Show("Yazar silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yazar silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvYazarlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvYazarlar.CurrentRow != null)
            {
                txtAd.Text = Convert.ToString(dgvYazarlar.CurrentRow.Cells[1].Value);
                txtSoyad.Text = Convert.ToString(dgvYazarlar.CurrentRow.Cells[2].Value);
            }
        }
    }
}
