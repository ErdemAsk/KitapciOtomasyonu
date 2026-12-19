using System;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmRaporlar : Form
    {
        public FrmRaporlar()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            EnPahaliGetir();
            EnCokSatanGetir();
            EnCokAlanGetir();
        }

        private void EnPahaliGetir()
        {
            try
            {
                dgvEnPahali.DataSource = DbHelper.Listele("sp_EnPahaliKitabiGetir");
            }
            catch (Exception ex)
            {
                MessageBox.Show("En pahalı kitap getirilemedi: " + ex.Message);
            }
        }

        private void EnCokSatanGetir()
        {
            try
            {
                dgvEnCokSatan.DataSource = DbHelper.Listele("sp_EnCokSatanKitabiGetir");
            }
            catch (Exception ex)
            {
                MessageBox.Show("En çok satan kitap getirilemedi: " + ex.Message);
            }
        }

        private void EnCokAlanGetir()
        {
            try
            {
                dgvEnCokAlan.DataSource = DbHelper.Listele("sp_EnCokKitapAlanMusteriyiGetir");
            }
            catch (Exception ex)
            {
                MessageBox.Show("En çok kitap alan müşteri getirilemedi: " + ex.Message);
            }
        }

        private void btnEnPahali_Click(object sender, EventArgs e)
        {
            EnPahaliGetir();
        }

        private void btnEnCokSatan_Click(object sender, EventArgs e)
        {
            EnCokSatanGetir();
        }

        private void btnEnCokAlan_Click(object sender, EventArgs e)
        {
            EnCokAlanGetir();
        }
    }
}
