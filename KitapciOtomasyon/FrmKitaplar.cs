using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmKitaplar : Form
    {
        private DataTable kitapTablosu;

        public FrmKitaplar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmKitaplar_Load(object sender, EventArgs e)
        {
            ComboBoxlariDoldur();
            Listele();
        }

        private void ComboBoxlariDoldur()
        {
            try
            {
                cmbKategori.DisplayMember = "Ad";
                cmbKategori.ValueMember = "ID";
                cmbKategori.DataSource = SecimTablosu(DbHelper.Listele("sp_Kategori_Select"), false);

                cmbYazar.DisplayMember = "Ad";
                cmbYazar.ValueMember = "ID";
                cmbYazar.DataSource = SecimTablosu(DbHelper.Listele("sp_Yazar_Select"), true);

                cmbYayinevi.DisplayMember = "Ad";
                cmbYayinevi.ValueMember = "ID";
                cmbYayinevi.DataSource = SecimTablosu(DbHelper.Listele("sp_Yayinevi_Select"), false);

                cmbKategori.SelectedIndex = -1;
                cmbYazar.SelectedIndex = -1;
                cmbYayinevi.SelectedIndex = -1;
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
                kitapTablosu = DbHelper.Listele("sp_Kitap_Select");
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
            if (kitapTablosu == null)
            {
                return;
            }

            string aranan = txtAra.Text.Trim();
            if (aranan == "")
            {
                dgvKitaplar.DataSource = kitapTablosu;
                return;
            }

            DataTable sonuc = kitapTablosu.Clone();
            foreach (DataRow satir in kitapTablosu.Rows)
            {
                string kitapAdi = Convert.ToString(satir[1]);
                if (kitapAdi.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    sonuc.ImportRow(satir);
                }
            }
            dgvKitaplar.DataSource = sonuc;
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void Temizle()
        {
            txtKitapAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            cmbKategori.SelectedIndex = -1;
            cmbYazar.SelectedIndex = -1;
            cmbYayinevi.SelectedIndex = -1;
            dgvKitaplar.ClearSelection();
        }

        private bool DegerleriKontrolEt(out decimal fiyat, out int stok, out int kategoriID, out int yazarID, out int yayineviID)
        {
            fiyat = 0;
            stok = 0;
            kategoriID = 0;
            yazarID = 0;
            yayineviID = 0;

            if (txtKitapAdi.Text.Trim() == "")
            {
                MessageBox.Show("Kitap adını giriniz.");
                return false;
            }

            if (!decimal.TryParse(txtFiyat.Text.Trim(), out fiyat))
            {
                MessageBox.Show("Fiyat sayı olmalıdır.");
                return false;
            }

            if (!int.TryParse(txtStok.Text.Trim(), out stok))
            {
                MessageBox.Show("Stok adedi sayı olmalıdır.");
                return false;
            }

            if (cmbKategori.SelectedIndex < 0 || cmbKategori.SelectedValue == null)
            {
                MessageBox.Show("Kategori seçiniz.");
                return false;
            }
            kategoriID = Convert.ToInt32(cmbKategori.SelectedValue);

            if (cmbYazar.SelectedIndex < 0 || cmbYazar.SelectedValue == null)
            {
                MessageBox.Show("Yazar seçiniz.");
                return false;
            }
            yazarID = Convert.ToInt32(cmbYazar.SelectedValue);

            if (cmbYayinevi.SelectedIndex < 0 || cmbYayinevi.SelectedValue == null)
            {
                MessageBox.Show("Yayınevi seçiniz.");
                return false;
            }
            yayineviID = Convert.ToInt32(cmbYayinevi.SelectedValue);

            if (fiyat < 0)
            {
                MessageBox.Show("Fiyat 0 veya daha büyük olmalıdır.");
                return false;
            }

            if (stok < 0)
            {
                MessageBox.Show("Stok adedi 0 veya daha büyük olmalıdır.");
                return false;
            }

            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            decimal fiyat;
            int stok, kategoriID, yazarID, yayineviID;

            if (!DegerleriKontrolEt(out fiyat, out stok, out kategoriID, out yazarID, out yayineviID))
            {
                return;
            }

            try
            {
                DbHelper.Calistir("sp_Kitap_Insert",
                    new SqlParameter("@KitapAdi", txtKitapAdi.Text.Trim()),
                    new SqlParameter("@Fiyat", fiyat),
                    new SqlParameter("@StokAdedi", stok),
                    new SqlParameter("@KategoriID", kategoriID),
                    new SqlParameter("@YazarID", yazarID),
                    new SqlParameter("@YayineviID", yayineviID));

                MessageBox.Show("Kitap eklendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKitaplar.CurrentRow == null)
            {
                MessageBox.Show("Güncellenecek kaydı seçiniz.");
                return;
            }

            decimal fiyat;
            int stok, kategoriID, yazarID, yayineviID;

            if (!DegerleriKontrolEt(out fiyat, out stok, out kategoriID, out yazarID, out yayineviID))
            {
                return;
            }

            try
            {
                int kitapID = Convert.ToInt32(dgvKitaplar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Kitap_Update",
                    new SqlParameter("@KitapID", kitapID),
                    new SqlParameter("@KitapAdi", txtKitapAdi.Text.Trim()),
                    new SqlParameter("@Fiyat", fiyat),
                    new SqlParameter("@StokAdedi", stok),
                    new SqlParameter("@KategoriID", kategoriID),
                    new SqlParameter("@YazarID", yazarID),
                    new SqlParameter("@YayineviID", yayineviID));

                MessageBox.Show("Kitap güncellendi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKitaplar.CurrentRow == null)
            {
                MessageBox.Show("Silinecek kaydı seçiniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili kitap silinsin mi?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int kitapID = Convert.ToInt32(dgvKitaplar.CurrentRow.Cells[0].Value);

                DbHelper.Calistir("sp_Kitap_Delete",
                    new SqlParameter("@KitapID", kitapID));

                MessageBox.Show("Kitap silindi.");
                Listele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitap silinemedi: " + ex.Message);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dgvKitaplar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKitaplar.CurrentRow != null && dgvKitaplar.CurrentRow.Cells[0].Value != null)
            {
                txtKitapAdi.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[1].Value);
                txtFiyat.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[2].Value);
                txtStok.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[3].Value);
                cmbKategori.SelectedValue = Convert.ToInt32(dgvKitaplar.CurrentRow.Cells[4].Value);
                cmbYazar.SelectedValue = Convert.ToInt32(dgvKitaplar.CurrentRow.Cells[5].Value);
                cmbYayinevi.SelectedValue = Convert.ToInt32(dgvKitaplar.CurrentRow.Cells[6].Value);
            }
        }
    }
}
