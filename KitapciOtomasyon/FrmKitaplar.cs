using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmKitaplar : Form
    {
        public FrmKitaplar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmKitaplar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvKitaplar.DataSource = DbHelper.Listele("sp_Kitap_Select");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar getirilemedi: " + ex.Message);
            }
        }

        private void Temizle()
        {
            txtKitapAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            txtKategoriID.Clear();
            txtYazarID.Clear();
            txtYayineviID.Clear();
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

            if (!int.TryParse(txtKategoriID.Text.Trim(), out kategoriID))
            {
                MessageBox.Show("Kategori ID sayı olmalıdır.");
                return false;
            }

            if (!int.TryParse(txtYazarID.Text.Trim(), out yazarID))
            {
                MessageBox.Show("Yazar ID sayı olmalıdır.");
                return false;
            }

            if (!int.TryParse(txtYayineviID.Text.Trim(), out yayineviID))
            {
                MessageBox.Show("Yayınevi ID sayı olmalıdır.");
                return false;
            }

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

            if (kategoriID <= 0 || yazarID <= 0 || yayineviID <= 0)
            {
                MessageBox.Show("Kategori, yazar ve yayınevi ID 0'dan büyük olmalıdır.");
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
            if (dgvKitaplar.CurrentRow != null)
            {
                txtKitapAdi.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[1].Value);
                txtFiyat.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[2].Value);
                txtStok.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[3].Value);
                txtKategoriID.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[4].Value);
                txtYazarID.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[5].Value);
                txtYayineviID.Text = Convert.ToString(dgvKitaplar.CurrentRow.Cells[6].Value);
            }
        }
    }
}
