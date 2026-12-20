using System;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FrmKategoriler form = new FrmKategoriler();
            form.ShowDialog();
        }

        private void btnYazarlar_Click(object sender, EventArgs e)
        {
            FrmYazarlar form = new FrmYazarlar();
            form.ShowDialog();
        }

        private void btnYayinevleri_Click(object sender, EventArgs e)
        {
            FrmYayinevleri form = new FrmYayinevleri();
            form.ShowDialog();
        }

        private void btnKitaplar_Click(object sender, EventArgs e)
        {
            FrmKitaplar form = new FrmKitaplar();
            form.ShowDialog();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            FrmMusteriler form = new FrmMusteriler();
            form.ShowDialog();
        }

        private void btnSatislar_Click(object sender, EventArgs e)
        {
            FrmSatislar form = new FrmSatislar();
            form.ShowDialog();
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            FrmRaporlar form = new FrmRaporlar();
            form.ShowDialog();
        }

        private void btnDetaylar_Click(object sender, EventArgs e)
        {
            FrmDetaylar form = new FrmDetaylar();
            form.ShowDialog();
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            FrmIstatistik form = new FrmIstatistik();
            form.ShowDialog();
        }

        private void btnIslemLoglari_Click(object sender, EventArgs e)
        {
            FrmIslemLoglari form = new FrmIslemLoglari();
            form.ShowDialog();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
