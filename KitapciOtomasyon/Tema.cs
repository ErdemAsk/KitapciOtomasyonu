using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KitapciOtomasyon
{
    // Tum formlarda ortak kullanilan renk ve gorunum ayarlari
    public static class Tema
    {
        public static readonly Color AnaRenk = Color.FromArgb(31, 78, 121);
        public static readonly Color AnaRenkAcik = Color.FromArgb(46, 109, 164);
        public static readonly Color SilRenk = Color.FromArgb(192, 57, 43);
        public static readonly Color GriRenk = Color.FromArgb(108, 122, 137);
        public static readonly Color ZeminRenk = Color.FromArgb(244, 246, 249);

        public static void Uygula(Form form)
        {
            form.BackColor = ZeminRenk;
            foreach (Control kontrol in form.Controls)
            {
                Stille(kontrol);
            }
        }

        private static void Stille(Control kontrol)
        {
            DataGridView dgv = kontrol as DataGridView;
            if (dgv != null)
            {
                GridStille(dgv);
                return;
            }

            Button btn = kontrol as Button;
            if (btn != null)
            {
                ButonStille(btn);
                return;
            }

            TextBox txt = kontrol as TextBox;
            if (txt != null)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.Font = new Font("Segoe UI", 10F);
                txt.ForeColor = Color.FromArgb(44, 62, 80);
                txt.BackColor = Color.White;
                return;
            }

            DateTimePicker dtp = kontrol as DateTimePicker;
            if (dtp != null)
            {
                dtp.Font = new Font("Segoe UI", 10F);
                dtp.CalendarForeColor = Color.FromArgb(44, 62, 80);
                return;
            }

            Label lbl = kontrol as Label;
            if (lbl != null && lbl.ForeColor == SystemColors.ControlText)
            {
                if (lbl.Font.Bold)
                {
                    lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    lbl.ForeColor = AnaRenk;
                }
                else
                {
                    lbl.Font = new Font("Segoe UI", 9.5F);
                    lbl.ForeColor = Color.FromArgb(52, 73, 94);
                }
                return;
            }

            if (kontrol.Name == "pnlUst")
            {
                kontrol.Paint += UstPanelBoyama;
            }

            foreach (Control altKontrol in kontrol.Controls)
            {
                Stille(altKontrol);
            }
        }

        // Ana ekranin ust basligina yumusak gecisli lacivert zemin cizer
        private static void UstPanelBoyama(object sender, PaintEventArgs e)
        {
            Control panel = (Control)sender;
            if (panel.Width <= 0 || panel.Height <= 0)
            {
                return;
            }

            Rectangle alan = new Rectangle(0, 0, panel.Width, panel.Height);
            using (LinearGradientBrush firca = new LinearGradientBrush(alan,
                Color.FromArgb(21, 56, 92), Color.FromArgb(41, 110, 166), 2f))
            {
                e.Graphics.FillRectangle(firca, alan);
            }
        }

        private static void GridStille(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(232, 237, 243);
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.RowTemplate.Height = 32;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AnaRenk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = AnaRenk,
                SelectionForeColor = Color.White,
                Padding = new Padding(8, 0, 4, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                Font = new Font("Segoe UI", 9.5F),
                SelectionBackColor = Color.FromArgb(220, 233, 245),
                SelectionForeColor = Color.FromArgb(31, 58, 95),
                Padding = new Padding(8, 0, 4, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(247, 249, 252),
                SelectionBackColor = Color.FromArgb(220, 233, 245),
                SelectionForeColor = Color.FromArgb(31, 58, 95)
            };

            // Fareyle satir uzerine gelince satiri hafifce belirginlestir
            dgv.CellMouseEnter += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(234, 242, 250);
                }
            };
            dgv.CellMouseLeave += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
                }
            };

            Yuvarlat(dgv, 12);
        }

        private static void ButonStille(Button btn)
        {
            Color renk, uzeri, basili;

            if (btn.Name.StartsWith("btnSil"))
            {
                renk = SilRenk;
                uzeri = Color.FromArgb(217, 83, 79);
                basili = Color.FromArgb(169, 50, 38);
            }
            else if (btn.Name.StartsWith("btnTemizle") || btn.Name.StartsWith("btnCikis"))
            {
                renk = GriRenk;
                uzeri = Color.FromArgb(136, 149, 163);
                basili = Color.FromArgb(86, 99, 111);
            }
            else
            {
                renk = AnaRenk;
                uzeri = AnaRenkAcik;
                basili = Color.FromArgb(23, 59, 92);
            }

            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = uzeri;
            btn.FlatAppearance.MouseDownBackColor = basili;
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", btn.Height >= 42 ? 10.5F : 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            Yuvarlat(btn, btn.Height >= 42 ? 10 : 8);
        }

        // Kontrolun koselerini yuvarlatir
        public static void Yuvarlat(Control kontrol, int cap)
        {
            if (kontrol.Width <= 0 || kontrol.Height <= 0)
            {
                return;
            }

            int yaricap = cap;
            int enFazla = System.Math.Min(kontrol.Width, kontrol.Height) / 2;
            if (yaricap > enFazla)
            {
                yaricap = enFazla;
            }

            using (GraphicsPath yol = new GraphicsPath())
            {
                int boyut = yaricap * 2;
                yol.AddArc(0, 0, boyut, boyut, 180, 90);
                yol.AddArc(kontrol.Width - boyut - 1, 0, boyut, boyut, 270, 90);
                yol.AddArc(kontrol.Width - boyut - 1, kontrol.Height - boyut - 1, boyut, boyut, 0, 90);
                yol.AddArc(0, kontrol.Height - boyut - 1, boyut, boyut, 90, 90);
                yol.CloseFigure();
                kontrol.Region = new Region(yol);
            }
        }
    }
}
