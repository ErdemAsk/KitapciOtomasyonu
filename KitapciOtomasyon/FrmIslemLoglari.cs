using System;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    public partial class FrmIslemLoglari : Form
    {
        public FrmIslemLoglari()
        {
            InitializeComponent();
            Tema.Uygula(this);
        }

        private void FrmIslemLoglari_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            try
            {
                dgvLoglar.DataSource = DbHelper.Listele("sp_IslemLoglariListele");
                dgvLoglar.ClearSelection();

                // Aciklama sutununa daha fazla yer ver
                float[] agirliklar = { 85, 125, 110, 95, 270, 130 };
                for (int i = 0; i < agirliklar.Length && i < dgvLoglar.Columns.Count; i++)
                {
                    dgvLoglar.Columns[i].FillWeight = agirliklar[i];
                }

                if (dgvLoglar.Columns.Count >= 6)
                {
                    dgvLoglar.Columns[5].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem logları getirilemedi: " + ex.Message);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            Listele();
        }
    }
}
