using System;
using System.Drawing;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmAna : Form
    {
        public FrmAna()
        {
            InitializeComponent();
            Tema.Uygula(this);

            Color tanimRenk = Color.FromArgb(46, 134, 193);
            Color kayitRenk = Color.FromArgb(22, 160, 133);
            Color raporRenk = Color.FromArgb(142, 68, 173);
            Color logRenk = Color.FromArgb(230, 126, 34);
            Color cikisRenk = Color.FromArgb(192, 57, 43);

            Tema.KartButon(btnKategoriler, "Kategori kayıtları", tanimRenk);
            Tema.KartButon(btnYazarlar, "Yazar kayıtları", tanimRenk);
            Tema.KartButon(btnYayinevleri, "Yayınevi kayıtları", tanimRenk);
            Tema.KartButon(btnKitaplar, "Kitap, fiyat ve stok", kayitRenk);
            Tema.KartButon(btnMusteriler, "Müşteri kayıtları", kayitRenk);
            Tema.KartButon(btnSatislar, "Satış işlemleri", kayitRenk);
            Tema.KartButon(btnRaporlar, "Özel sorgular", raporRenk);
            Tema.KartButon(btnDetaylar, "View listeleri", raporRenk);
            Tema.KartButon(btnIstatistik, "Özet bilgiler", raporRenk);
            Tema.KartButon(btnIslemLoglari, "Son yapılan işlemler", logRenk);
            Tema.KartButon(btnCikis, "Uygulamadan çık", cikisRenk);

            // Açılışta ilk kartın odak çerçevesiyle öne çıkmaması için
            Shown += delegate { this.ActiveControl = null; };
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
