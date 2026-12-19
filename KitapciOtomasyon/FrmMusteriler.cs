using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmMusteriler : Form
    {
        public FrmMusteriler()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmMusteriler_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvMusteriler.DataSource = DbHelper.Listele("sp_Musteri_Select");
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
            dgvMusteriler.ClearSelection();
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
                DbHelper.Calistir("sp_Musteri_Insert",
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()));

                MessageBox.Show("Müşteri eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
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
                int musteriID = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Musteri_Update",
                    new SqlParameter("@MusteriID", musteriID),
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()));

                MessageBox.Show("Müşteri güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili müşteri silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int musteriID = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Musteri_Delete",
                    new SqlParameter("@MusteriID", musteriID));

                MessageBox.Show("Müşteri silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMusteriler.CurrentRow != null)
            {
                txtAd.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells[1].Value);
                txtSoyad.Text = Convert.ToString(dgvMusteriler.CurrentRow.Cells[2].Value);
            }
        }
    }
}
