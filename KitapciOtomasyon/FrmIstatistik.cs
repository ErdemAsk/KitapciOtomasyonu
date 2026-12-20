using System;
using System.Data;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmIstatistik : Form
    {
        public FrmIstatistik()
        {
            InitializeComponent();
            Tema.Uygula(this);

            Tema.Yuvarlat(pnlKart1, 12);
            Tema.Yuvarlat(pnlKart2, 12);
            Tema.Yuvarlat(pnlKart3, 12);
            Tema.Yuvarlat(pnlKart4, 12);
        }

        private void FrmIstatistik_Load(object sender, EventArgs e)
        {
            Yukle();
        }

        private void Yukle()
        {
            try
            {
                DataTable ozet = DbHelper.Listele("sp_GenelOzet");
                if (ozet.Rows.Count > 0)
                {
                    DataRow satir = ozet.Rows[0];
                    lblKitapDeger.Text = Convert.ToString(satir[0]);
                    lblStokDeger.Text = Convert.ToString(satir[1]);
                    lblSatisDeger.Text = Convert.ToString(satir[2]);
                    lblCiroDeger.Text = Convert.ToDecimal(satir[3]).ToString("N2") + " TL";
                }

                dgvKategori.DataSource = DbHelper.Listele("sp_KategoriSatisOzeti");
                dgvEnCokSatan.DataSource = DbHelper.Listele("sp_EnCokSatanKitaplar");

                float[] kategoriAgirliklari = { 260, 130, 150 };
                float[] kitapAgirliklari = { 400, 150 };
                AgirlikUygula(dgvKategori, kategoriAgirliklari);
                AgirlikUygula(dgvEnCokSatan, kitapAgirliklari);

                if (dgvKategori.Columns.Count >= 3)
                {
                    dgvKategori.Columns[2].DefaultCellStyle.Format = "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistikler getirilemedi: " + ex.Message);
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
            Yukle();
        }
    }
}
