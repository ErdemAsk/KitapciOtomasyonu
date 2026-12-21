using System;
using System.Data;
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
            ComboBoxlariDoldur();
            Listele();
        }

        private void ComboBoxlariDoldur()
        {
            try
            {
                cmbMusteri.DisplayMember = "Ad";
                cmbMusteri.ValueMember = "ID";
                cmbMusteri.DataSource = SecimTablosu(DbHelper.Listele("sp_Musteri_Select"), true);

                cmbKitap.DisplayMember = "Ad";
                cmbKitap.ValueMember = "ID";
                cmbKitap.DataSource = SecimTablosu(DbHelper.Listele("sp_Kitap_Select"), false);

                cmbMusteri.SelectedIndex = -1;
                cmbKitap.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seçim listeleri getirilemedi: " + ex.Message);
            }
        }

        // Listeleme procedure'ünden gelen ID ve ad bilgisini ComboBox için hazırlar
        private static DataTable SecimTablosu(DataTable kaynak, bool soyadEkle)
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("ID", typeof(int));
            tablo.Columns.Add("Ad", typeof(string));

            foreach (DataRow satir in kaynak.Rows)
            {
                string ad = Convert.ToString(satir[1]);
                if (soyadEkle && kaynak.Columns.Count > 2)
                {
                    ad += " " + Convert.ToString(satir[2]);
                }
                tablo.Rows.Add(Convert.ToInt32(satir[0]), ad);
            }

            return tablo;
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
            cmbMusteri.SelectedIndex = -1;
            cmbKitap.SelectedIndex = -1;
            txtAdet.Clear();
            dtpTarih.Value = DateTime.Today;
            dgvSatislar.ClearSelection();
        }

        private bool DegerleriKontrolEt(out int musteriID, out int kitapID, out int adet)
        {
            musteriID = 0;
            kitapID = 0;
            adet = 0;

            if (cmbMusteri.SelectedIndex < 0 || cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Müşteri seçiniz.");
                return false;
            }
            musteriID = Convert.ToInt32(cmbMusteri.SelectedValue);

            if (cmbKitap.SelectedIndex < 0 || cmbKitap.SelectedValue == null)
            {
                MessageBox.Show("Kitap seçiniz.");
                return false;
            }
            kitapID = Convert.ToInt32(cmbKitap.SelectedValue);

            if (!int.TryParse(txtAdet.Text.Trim(), out adet))
            {
                MessageBox.Show("Adet sayı olmalıdır.");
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
            if (dgvSatislar.CurrentRow != null && dgvSatislar.CurrentRow.Cells[0].Value != null)
            {
                cmbMusteri.SelectedValue = Convert.ToInt32(dgvSatislar.CurrentRow.Cells[1].Value);
                cmbKitap.SelectedValue = Convert.ToInt32(dgvSatislar.CurrentRow.Cells[2].Value);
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
