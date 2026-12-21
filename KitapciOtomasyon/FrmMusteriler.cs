using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmMusteriler : Form
    {
        private DataTable musteriTablosu;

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
                musteriTablosu = DbHelper.Listele("sp_Musteri_Select");
                txtAra.Clear();
                Filtrele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Filtrele()
        {
            if (musteriTablosu == null)
            {
                return;
            }

            string aranan = txtAra.Text.Trim();
            if (aranan == "")
            {
                dgvMusteriler.DataSource = musteriTablosu;
                return;
            }

            DataTable sonuc = musteriTablosu.Clone();
            foreach (DataRow satir in musteriTablosu.Rows)
            {
                string adSoyad = Convert.ToString(satir[1]) + " " + Convert.ToString(satir[2]);
                if (adSoyad.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    sonuc.ImportRow(satir);
                }
            }
            dgvMusteriler.DataSource = sonuc;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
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
