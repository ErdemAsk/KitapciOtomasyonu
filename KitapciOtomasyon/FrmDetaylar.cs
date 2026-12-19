using System;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmDetaylar : Form
    {
        public FrmDetaylar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmDetaylar_Load(object sender, EventArgs e)
        {
            ListeleriGetir();
        }

        private void ListeleriGetir()
        {
            try
            {
                dgvKitaplarDetay.DataSource = DbHelper.Listele("sp_KitapDetayListele");
                dgvSatislarDetay.DataSource = DbHelper.Listele("sp_SatisDetayListele");

                // Uzun metin sutunlarina daha fazla yer ver
                float[] kitapAgirliklari = { 55, 230, 120, 170, 210, 90, 70 };
                float[] satisAgirliklari = { 60, 185, 265, 80, 120, 110 };
                AgirlikUygula(dgvKitaplarDetay, kitapAgirliklari);
                AgirlikUygula(dgvSatislarDetay, satisAgirliklari);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Detaylar getirilemedi: " + ex.Message);
            }
        }

        private void AgirlikUygula(DataGridView dgv, float[] agirliklar)
        {
            for (int i = 0; i < agirliklar.Length && i < dgv.Columns.Count; i++)
            {
                dgv.Columns[i].FillWeight = agirliklar[i];
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            ListeleriGetir();
        }
    }
}
