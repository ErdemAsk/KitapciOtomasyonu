using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmSatislar : Form
    {
        public FrmSatislar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmSatislar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvSatislar.DataSource = DbHelper.Listele("sp_Satis_Select");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtMusteriID.Clear();
            txtKitapID.Clear();
            txtAdet.Clear();
            dtpTarih.Value = DateTime.Today;
            dgvSatislar.ClearSelection();
        }

        private bool DegerleriKontrolEt(out int musteriID, out int kitapID, out int adet)
        {
            musteriID = 0;
            kitapID = 0;
            adet = 0;

            if (!int.TryParse(txtMusteriID.Text.Trim(), out musteriID))
            {
                MessageBox.Show("Müşteri ID sayı olmalıdır.");
                return false;
            }

            if (!int.TryParse(txtKitapID.Text.Trim(), out kitapID))
            {
                MessageBox.Show("Kitap ID sayı olmalıdır.");
                return false;
            }

            if (!int.TryParse(txtAdet.Text.Trim(), out adet))
            {
                MessageBox.Show("Adet sayı olmalıdır.");
                return false;
            }

            if (musteriID <= 0 || kitapID <= 0)
            {
                MessageBox.Show("Müşteri ve kitap ID 0'dan büyük olmalıdır.");
                return false;
            }

            if (adet <= 0)
            {
                MessageBox.Show("Adet 0'dan büyük olmalıdır.");
                return false;
            }

            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            int musteriID, kitapID, adet;

            if (!DegerleriKontrolEt(out musteriID, out kitapID, out adet))
            {
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Satis_Insert",
                    new SqlParameter("@MusteriID", musteriID),
                    new SqlParameter("@KitapID", kitapID),
                    new SqlParameter("@Adet", adet),
                    new SqlParameter("@Tarih", dtpTarih.Value.Date));

                MessageBox.Show("Satış eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSatislar.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz.");
                return;
            }

            int musteriID, kitapID, adet;

            if (!DegerleriKontrolEt(out musteriID, out kitapID, out adet))
            {
                return;
            }

            try
            {
                int satisID = Convert.ToInt32(dgvSatislar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Satis_Update",
                    new SqlParameter("@SatisID", satisID),
                    new SqlParameter("@MusteriID", musteriID),
                    new SqlParameter("@KitapID", kitapID),
                    new SqlParameter("@Adet", adet),
                    new SqlParameter("@Tarih", dtpTarih.Value.Date));

                MessageBox.Show("Satış güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSatislar.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili satış silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int satisID = Convert.ToInt32(dgvSatislar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Satis_Delete",
                    new SqlParameter("@SatisID", satisID));

                MessageBox.Show("Satış silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSatislar.CurrentRow != null)
            {
                txtMusteriID.Text = Convert.ToString(dgvSatislar.CurrentRow.Cells[1].Value);
                txtKitapID.Text = Convert.ToString(dgvSatislar.CurrentRow.Cells[2].Value);
                txtAdet.Text = Convert.ToString(dgvSatislar.CurrentRow.Cells[3].Value);

                if (dgvSatislar.CurrentRow.Cells[4].Value != null &&
                    dgvSatislar.CurrentRow.Cells[4].Value != DBNull.Value)
                {
                    dtpTarih.Value = Convert.ToDateTime(dgvSatislar.CurrentRow.Cells[4].Value);
                }
            }
        }
    }
}
