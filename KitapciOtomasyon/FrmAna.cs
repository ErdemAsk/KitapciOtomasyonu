using System;
using System.Data;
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

            Color anaVurgu = Color.FromArgb(46, 134, 193);
            Color cikisRenk = Color.FromArgb(192, 57, 43);

            Tema.KartButon(btnKategoriler, "Kategori kayıtları", anaVurgu);
            Tema.KartButon(btnYazarlar, "Yazar kayıtları", anaVurgu);
            Tema.KartButon(btnYayinevleri, "Yayınevi kayıtları", anaVurgu);
            Tema.KartButon(btnKitaplar, "Kitap, fiyat ve stok", anaVurgu);
            Tema.KartButon(btnMusteriler, "Müşteri kayıtları", anaVurgu);
            Tema.KartButon(btnSatislar, "Satış işlemleri", anaVurgu);
            Tema.KartButon(btnRaporlar, "Özel sorgular", anaVurgu);
            Tema.KartButon(btnDetaylar, "View listeleri", anaVurgu);
            Tema.KartButon(btnIstatistik, "Özet bilgiler", anaVurgu);
            Tema.KartButon(btnIslemLoglari, "Son yapılan işlemler", anaVurgu);
            Tema.KartButon(btnCikis, "Uygulamadan çık", cikisRenk);

            // Açılışta ilk kartın odak çerçevesiyle öne çıkmaması için
            Shown += delegate { this.ActiveControl = null; OzetYukle(); };
        }

        private void OzetYukle()
        {
            try
            {
                DataTable tablo = DbHelper.Listele("sp_GenelOzet");
                if (tablo.Rows.Count > 0)
                {
                    DataRow satir = tablo.Rows[0];
                    lblOzet.Text = Convert.ToInt32(satir[0]) + " Kitap   ·   " +
                                   Convert.ToInt32(satir[1]) + " Stok   ·   " +
                                   Convert.ToInt32(satir[2]) + " Satış   ·   " +
                                   Convert.ToDecimal(satir[3]).ToString("N2") + " TL";
                }
            }
            catch
            {
                lblOzet.Text = "Özet bilgiler alınamadı.";
            }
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
