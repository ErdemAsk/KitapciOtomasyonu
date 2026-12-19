using System.Drawing;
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
                return;
            }

            DateTimePicker dtp = kontrol as DateTimePicker;
            if (dtp != null)
            {
                dtp.Font = new Font("Segoe UI", 10F);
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

            foreach (Control altKontrol in kontrol.Controls)
            {
                Stille(altKontrol);
            }
        }

        private static void GridStille(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(221, 227, 234);
            dgv.EnableHeadersVisualStyles = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 30;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = AnaRenk,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = AnaRenk,
                SelectionForeColor = Color.White,
                Padding = new Padding(4, 0, 4, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                Font = new Font("Segoe UI", 9.5F),
                SelectionBackColor = Color.FromArgb(214, 228, 240),
                SelectionForeColor = Color.FromArgb(31, 41, 55),
                Padding = new Padding(4, 0, 4, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(242, 246, 250),
                SelectionBackColor = Color.FromArgb(214, 228, 240),
                SelectionForeColor = Color.FromArgb(31, 41, 55)
            };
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
        }
    }
}
