using System;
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
        public static readonly Color CizgiRenk = Color.FromArgb(222, 229, 238);

        private static readonly Font KartBaslikFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        private static readonly Font KartAciklamaFont = new Font("Segoe UI", 8.25F);
        private static Icon uygulamaIkonu;

        private class KartBilgi
        {
            public string Aciklama;
            public Color Vurgu;
        }

        public static void Uygula(Form form)
        {
            form.BackColor = ZeminRenk;

            // Pencere simgesi olarak uygulamanın kendi ikonunu kullan
            try
            {
                if (uygulamaIkonu == null)
                {
                    uygulamaIkonu = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
                if (uygulamaIkonu != null)
                {
                    form.Icon = uygulamaIkonu;
                }
            }
            catch
            {
            }

            bool metinVar = false;
            bool gridVar = false;
            foreach (Control kontrol in form.Controls)
            {
                Stille(kontrol);
                if (kontrol is TextBox || kontrol is ComboBox)
                {
                    metinVar = true;
                }
                if (kontrol is DataGridView)
                {
                    gridVar = true;
                }
            }

            // Tablo ve form alanı birlikte olan ekranlarda alt kısmı beyaz kart içine al
            if (metinVar && gridVar)
            {
                FormKartiEkle(form);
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
                txt.Enter += delegate { txt.BackColor = Color.FromArgb(240, 247, 253); };
                txt.Leave += delegate { txt.BackColor = Color.White; };
                return;
            }

            ComboBox cmb = kontrol as ComboBox;
            if (cmb != null)
            {
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.FlatStyle = FlatStyle.Standard;
                cmb.Font = new Font("Segoe UI", 10F);
                cmb.ForeColor = Color.FromArgb(44, 62, 80);
                cmb.BackColor = Color.White;
                cmb.IntegralHeight = false;
                cmb.DropDownHeight = 200;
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
            else if (kontrol.Name.StartsWith("pnlKart") && kontrol is Panel)
            {
                KartPaneliStille((Panel)kontrol);
            }

            foreach (Control altKontrol in kontrol.Controls)
            {
                Stille(altKontrol);
            }
        }

        // Ana ekranın üst başlığına yumuşak geçişli lacivert zemin çizer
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

            // Başlık zeminine derinlik veren yumuşak daireler
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush firca = new SolidBrush(Color.FromArgb(16, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(firca, panel.Width - 140, -100, 230, 230);
                e.Graphics.FillEllipse(firca, panel.Width - 60, 30, 140, 140);
                e.Graphics.FillEllipse(firca, -80, 20, 170, 170);
            }
        }

        // Ana ekrandaki butonları açıklamalı kart görünümüne çevirir
        public static void KartButon(Button btn, string aciklama, Color vurgu)
        {
            KartBilgi bilgi = new KartBilgi { Aciklama = aciklama, Vurgu = vurgu };
            btn.Tag = bilgi;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ZeminRenk;
            btn.FlatAppearance.MouseDownBackColor = ZeminRenk;
            btn.BackColor = ZeminRenk;
            btn.ForeColor = AnaRenk;
            btn.Region = null;
            btn.Cursor = Cursors.Hand;

            bool uzerinde = false;
            bool basili = false;
            btn.MouseEnter += delegate { uzerinde = true; btn.Invalidate(); };
            btn.MouseLeave += delegate { uzerinde = false; basili = false; btn.Invalidate(); };
            btn.MouseDown += delegate { basili = true; btn.Invalidate(); };
            btn.MouseUp += delegate { basili = false; btn.Invalidate(); };
            btn.GotFocus += delegate { btn.Invalidate(); };
            btn.LostFocus += delegate { btn.Invalidate(); };

            btn.Paint += delegate(object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int yukseklik = btn.Height - 4;
                Rectangle golgeAlan = new Rectangle(0, 3, btn.Width - 1, yukseklik);
                Rectangle alan = new Rectangle(0, 0, btn.Width - 1, yukseklik);

                Color zemin = Color.White;
                if (basili)
                {
                    zemin = Color.FromArgb(228, 239, 249);
                }
                else if (uzerinde)
                {
                    zemin = Color.FromArgb(244, 249, 253);
                }

                using (GraphicsPath golgeYol = YolOlustur(golgeAlan, 10))
                using (SolidBrush golgeFirca = new SolidBrush(Color.FromArgb(228, 233, 240)))
                {
                    g.FillPath(golgeFirca, golgeYol);
                }

                using (GraphicsPath yol = YolOlustur(alan, 10))
                {
                    using (SolidBrush firca = new SolidBrush(zemin))
                    {
                        g.FillPath(firca, yol);
                    }

                    // Sol taraftaki renk şeridi
                    GraphicsState durum = g.Save();
                    g.SetClip(yol);
                    using (SolidBrush firca = new SolidBrush(bilgi.Vurgu))
                    {
                        g.FillRectangle(firca, 0, 0, 6, yukseklik);
                    }
                    g.Restore(durum);

                    Color kenar = (uzerinde || basili || btn.Focused) ? bilgi.Vurgu : CizgiRenk;
                    using (Pen kalem = new Pen(kenar))
                    {
                        g.DrawPath(kalem, yol);
                    }
                }

                TextRenderer.DrawText(g, btn.Text, KartBaslikFont, new Rectangle(19, 6, btn.Width - 46, 22), AnaRenk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, bilgi.Aciklama, KartAciklamaFont, new Rectangle(20, 27, btn.Width - 46, 18), GriRenk,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                // Sağ taraftaki ok işareti
                using (Pen kalem = new Pen((uzerinde || btn.Focused) ? bilgi.Vurgu : Color.FromArgb(185, 195, 207), 1.6f))
                {
                    kalem.StartCap = LineCap.Round;
                    kalem.EndCap = LineCap.Round;
                    int ox = btn.Width - 18;
                    int oy = yukseklik / 2;
                    g.DrawLines(kalem, new Point[] { new Point(ox - 3, oy - 5), new Point(ox + 2, oy), new Point(ox - 3, oy + 5) });
                }
            };
        }

        // İstatistik kartlarının soluna renkli şerit ekler
        private static void KartPaneliStille(Panel pnl)
        {
            // Kartların solundaki şeritler için mavi tonları
            Color[] renkler =
            {
                Color.FromArgb(31, 78, 121),
                Color.FromArgb(40, 116, 166),
                Color.FromArgb(46, 134, 193),
                Color.FromArgb(52, 152, 219)
            };

            int sira = 0;
            int.TryParse(pnl.Name.Replace("pnlKart", ""), out sira);
            if (sira < 1 || sira > renkler.Length)
            {
                sira = 1;
            }
            Color vurgu = renkler[sira - 1];

            Yuvarlat(pnl, 12);
            pnl.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (SolidBrush firca = new SolidBrush(vurgu))
                {
                    e.Graphics.FillRectangle(firca, 0, 0, 5, pnl.Height);
                }
            };
        }

        // Tablo ekranlarında form alanlarının arkasına beyaz kart çizer
        private static void FormKartiEkle(Form form)
        {
            int enUst = int.MaxValue;
            int enAlt = 0;
            int izgaraAlt = 0;

            foreach (Control kontrol in form.Controls)
            {
                if (kontrol is DataGridView)
                {
                    if (kontrol.Bottom > izgaraAlt)
                    {
                        izgaraAlt = kontrol.Bottom;
                    }
                }
                else if (kontrol is TextBox || kontrol is ComboBox || kontrol is DateTimePicker || kontrol is Button)
                {
                    if (kontrol.Top < enUst)
                    {
                        enUst = kontrol.Top;
                    }
                    if (kontrol.Bottom > enAlt)
                    {
                        enAlt = kontrol.Bottom;
                    }
                }
            }

            if (enUst == int.MaxValue)
            {
                return;
            }

            int ust = Math.Max(izgaraAlt + 4, enUst - 12);
            int alt = Math.Min(form.ClientSize.Height - 6, enAlt + 12);
            Rectangle alan = new Rectangle(8, ust, form.ClientSize.Width - 16, alt - ust);

            form.Paint += delegate(object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath yol = YolOlustur(alan, 12))
                {
                    using (SolidBrush firca = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillPath(firca, yol);
                    }
                    using (Pen kalem = new Pen(Color.FromArgb(225, 231, 239)))
                    {
                        e.Graphics.DrawPath(kalem, yol);
                    }
                }
            };
        }

        private static GraphicsPath YolOlustur(Rectangle alan, int yaricap)
        {
            GraphicsPath yol = new GraphicsPath();
            int cap = yaricap * 2;
            if (cap > alan.Width)
            {
                cap = alan.Width;
            }
            if (cap > alan.Height)
            {
                cap = alan.Height;
            }
            yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
            yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
            yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
            yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
            yol.CloseFigure();
            return yol;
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

            // Fareyle satır üzerine gelince satırı hafifçe belirginleştir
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
