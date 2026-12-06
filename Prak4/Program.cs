using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Prak4
{
    internal static class Program
    {
        private const int BatasKartesius = 150;
        private const int UkuranPlot = BatasKartesius * 2;
        private const int MarginKiri = 32;
        private const int MarginAtas = 16;
        private const int LebarBitmap = 348;
        private const int TinggiBitmap = 348;
        private const int PusatLayarX = MarginKiri + BatasKartesius;
        private const int PusatLayarY = MarginAtas + BatasKartesius;

        [STAThread]
        internal static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(BuatForm());
        }

        internal static Form BuatForm()
        {
            var form = new Form
            {
                Text = "Transformasi 2D Homogen",
                ClientSize = new Size(1062, 424),
                Font = new Font("Segoe UI", 9F),
                AutoScaleMode = AutoScaleMode.None,
                BackColor = Color.FromArgb(245, 247, 250),
                ForeColor = Color.FromArgb(30, 41, 59),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false
            };

            LabelBaru(form, "Gambarkan Objek", 16, 14, 200, 20, true, 9F);
            var objek = new ComboBox
            {
                Name = "Objek",
                Location = new Point(16, 36),
                Width = 172,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            objek.Items.AddRange(new object[] { "Segitiga", "Persegi", "Segi Lima", "Segi Enam" });
            objek.SelectedIndex = 0;

            var mouse = new CheckBox
            {
                Name = "MouseClick",
                Text = "Mouse Click",
                Location = new Point(202, 38),
                Size = new Size(116, 22)
            };
            form.Controls.AddRange(new Control[] { objek, mouse });

            LabelBaru(form, "Operasi Transformasi", 16, 74, 220, 20, true, 9F);
            var tabs = new TabControl
            {
                Name = "TabTransformasi",
                Location = new Point(16, 96),
                Size = new Size(304, 290)
            };
            foreach (string namaTab in new[] { "Translasi", "Rotasi", "Refleksi", "Dilatasi" })
            {
                var page = new TabPage(namaTab) { BackColor = Color.White };
                tabs.TabPages.Add(page);
            }
            tabs.SelectedIndex = 1;
            form.Controls.Add(tabs);

            TabPage tabTrans = tabs.TabPages[0];
            LabelBaru(tabTrans, "Tx", 14, 24, 120, 18, true, 8.5F);
            Label lblTx = LabelBaru(tabTrans, "35", 214, 24, 66, 18, true, 8.5F, Color.FromArgb(29, 78, 216));
            lblTx.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderTx = BuatSlider(tabTrans, "SliderTx", 10, 44, 276, 28, -BatasKartesius, BatasKartesius, 35);

            LabelBaru(tabTrans, "Ty", 14, 96, 120, 18, true, 8.5F);
            Label lblTy = LabelBaru(tabTrans, "25", 214, 96, 66, 18, true, 8.5F, Color.FromArgb(29, 78, 216));
            lblTy.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderTy = BuatSlider(tabTrans, "SliderTy", 10, 116, 276, 28, -BatasKartesius, BatasKartesius, 25);

            TabPage tabRot = tabs.TabPages[1];
            LabelBaru(tabRot, "Theta", 14, 26, 56, 20, true, 8.5F);
            var inputTheta = new TextBox
            {
                Name = "InputTheta",
                Location = new Point(76, 23),
                Size = new Size(106, 24),
                Text = "45"
            };
            tabRot.Controls.Add(inputTheta);

            var cw = new RadioButton { Name = "CW", Text = "CW", Location = new Point(16, 66), Size = new Size(64, 22) };
            var ccw = new RadioButton { Name = "CCW", Text = "CCW", Location = new Point(92, 66), Size = new Size(72, 22), Checked = true };
            tabRot.Controls.AddRange(new Control[] { cw, ccw });

            LabelBaru(tabRot, "Pusat", 14, 110, 46, 20, true, 8.5F);
            LabelBaru(tabRot, "X", 64, 110, 16, 20, false, 8.5F);
            NumericUpDown rx = BuatAngkaBounded(tabRot, "PusatRotasiX", 82, 107, 74, -BatasKartesius, BatasKartesius, 0);
            LabelBaru(tabRot, "Y", 168, 110, 16, 20, false, 8.5F);
            NumericUpDown ry = BuatAngkaBounded(tabRot, "PusatRotasiY", 186, 107, 74, -BatasKartesius, BatasKartesius, 0);

            TabPage tabRef = tabs.TabPages[2];
            LabelBaru(tabRef, "Sumbu", 14, 18, 56, 20, true, 8.5F);
            var sumbuRefleksi = new ComboBox
            {
                Name = "SumbuRefleksi",
                Location = new Point(72, 15),
                Width = 208,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            sumbuRefleksi.Items.AddRange(new object[]
            {
                "y = c",
                "x = c",
                "y = x",
                "y = -x",
                "y = mx + c"
            });
            sumbuRefleksi.SelectedIndex = 0;
            tabRef.Controls.Add(sumbuRefleksi);

            LabelBaru(tabRef, "c", 14, 58, 120, 18, true, 8.5F);
            Label lblC = LabelBaru(tabRef, "0", 214, 58, 66, 18, true, 8.5F, Color.FromArgb(185, 28, 28));
            lblC.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderC = BuatSlider(tabRef, "SliderC", 10, 76, 276, 28, -BatasKartesius, BatasKartesius, 0);

            LabelBaru(tabRef, "m", 14, 120, 120, 18, true, 8.5F);
            Label lblM = LabelBaru(tabRef, "1.0", 214, 120, 66, 18, true, 8.5F, Color.FromArgb(185, 28, 28));
            lblM.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderM = BuatSlider(tabRef, "SliderM", 10, 138, 276, 28, -30, 30, 10);

            Label lblPersamaan = LabelBaru(tabRef, "y = 0", 14, 184, 266, 24, true, 8.5F, Color.FromArgb(185, 28, 28));

            TabPage tabDil = tabs.TabPages[3];
            LabelBaru(tabDil, "Sx", 14, 12, 120, 18, true, 8.2F);
            Label lblSx = LabelBaru(tabDil, "1.3", 214, 12, 66, 18, true, 8.2F, Color.FromArgb(15, 118, 110));
            lblSx.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderSx = BuatSlider(tabDil, "SliderSx", 10, 28, 276, 24, 1, 25, 13);

            LabelBaru(tabDil, "Sy", 14, 58, 120, 18, true, 8.2F);
            Label lblSy = LabelBaru(tabDil, "1.3", 214, 58, 66, 18, true, 8.2F, Color.FromArgb(15, 118, 110));
            lblSy.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderSy = BuatSlider(tabDil, "SliderSy", 10, 74, 276, 24, 1, 25, 13);

            var cekSeragam = new CheckBox
            {
                Name = "CekSeragam",
                Text = "Sx = Sy",
                Location = new Point(14, 104),
                Size = new Size(120, 20),
                Checked = true,
                Font = new Font("Segoe UI", 8.2F)
            };
            tabDil.Controls.Add(cekSeragam);

            LabelBaru(tabDil, "Pusat X", 14, 134, 120, 18, true, 8.2F);
            Label lblDx = LabelBaru(tabDil, "0", 214, 134, 66, 18, true, 8.2F, Color.FromArgb(71, 85, 105));
            lblDx.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderDx = BuatSlider(tabDil, "SliderPusatSkalaX", 10, 150, 276, 24, -BatasKartesius, BatasKartesius, 0);

            LabelBaru(tabDil, "Pusat Y", 14, 182, 120, 18, true, 8.2F);
            Label lblDy = LabelBaru(tabDil, "0", 214, 182, 66, 18, true, 8.2F, Color.FromArgb(71, 85, 105));
            lblDy.TextAlign = ContentAlignment.MiddleRight;
            TrackBar sliderDy = BuatSlider(tabDil, "SliderPusatSkalaY", 10, 198, 276, 24, -BatasKartesius, BatasKartesius, 0);

            LabelBaru(form, "Objek Asal Sebelum Transformasi", 336, 14, 350, 20, true, 9.5F);
            LabelBaru(form, "Objek Hasil Setelah Transformasi", 696, 14, 350, 20, true, 9.5F);
            PictureBox asalPanel = BuatKanvas(form, "KanvasAsal", 336);
            PictureBox hasilPanel = BuatKanvas(form, "KanvasHasil", 696);
            asalPanel.Cursor = Cursors.Cross;

            var status = new StatusStrip();
            var koordStatus = new ToolStripStatusLabel("(0, 0)");
            status.Items.Add(koordStatus);
            form.Controls.Add(status);

            var asal = new List<Titik>();
            double sudutAktif = 45.0;
            bool sedangSinkron = false;

            Func<TransformState> bacaState = delegate
            {
                double parsed;
                if (Transformasi.ParseSudut(inputTheta.Text, out parsed))
                    sudutAktif = parsed;

                return new TransformState
                {
                    Jenis = (JenisTransformasi)tabs.SelectedIndex,
                    Tx = sliderTx.Value,
                    Ty = sliderTy.Value,
                    SudutDerajat = sudutAktif,
                    SearahJarumJam = cw.Checked,
                    PusatRotasi = new Titik((double)rx.Value, (double)ry.Value),
                    SumbuRefleksi = (JenisSumbuRefleksi)sumbuRefleksi.SelectedIndex,
                    RefleksiM = sliderM.Value / 10.0,
                    RefleksiC = sliderC.Value,
                    Sx = sliderSx.Value / 10.0,
                    Sy = sliderSy.Value / 10.0,
                    PusatDilatasi = new Titik(sliderDx.Value, sliderDy.Value)
                };
            };

            Action perbaruiRefleksi = delegate
            {
                var jenis = (JenisSumbuRefleksi)sumbuRefleksi.SelectedIndex;
                sliderC.Enabled = jenis == JenisSumbuRefleksi.Horizontal
                    || jenis == JenisSumbuRefleksi.Vertikal
                    || jenis == JenisSumbuRefleksi.GarisSembarang;
                sliderM.Enabled = jenis == JenisSumbuRefleksi.GarisSembarang;
                double mVal = sliderM.Value / 10.0;
                int cVal = sliderC.Value;
                lblC.Text = cVal.ToString(CultureInfo.InvariantCulture);
                lblM.Text = mVal.ToString("0.0", CultureInfo.InvariantCulture);

                switch (jenis)
                {
                    case JenisSumbuRefleksi.Horizontal:
                        lblPersamaan.Text = string.Format(CultureInfo.InvariantCulture, "y = {0}", cVal);
                        break;
                    case JenisSumbuRefleksi.Vertikal:
                        lblPersamaan.Text = string.Format(CultureInfo.InvariantCulture, "x = {0}", cVal);
                        break;
                    case JenisSumbuRefleksi.DiagonalPositif:
                        lblPersamaan.Text = "y = x";
                        break;
                    case JenisSumbuRefleksi.DiagonalNegatif:
                        lblPersamaan.Text = "y = -x";
                        break;
                    default:
                        string tanda = cVal >= 0 ? "+" : "-";
                        lblPersamaan.Text = string.Format(CultureInfo.InvariantCulture, "y = {0:0.0}x {1} {2}",
                            mVal, tanda, Math.Abs(cVal));
                        break;
                }
            };

            Action renderSemua = delegate
            {
                lblTx.Text = sliderTx.Value.ToString(CultureInfo.InvariantCulture);
                lblTy.Text = sliderTy.Value.ToString(CultureInfo.InvariantCulture);
                lblSx.Text = (sliderSx.Value / 10.0).ToString("0.0", CultureInfo.InvariantCulture);
                lblSy.Text = (sliderSy.Value / 10.0).ToString("0.0", CultureInfo.InvariantCulture);
                lblDx.Text = sliderDx.Value.ToString(CultureInfo.InvariantCulture);
                lblDy.Text = sliderDy.Value.ToString(CultureInfo.InvariantCulture);
                perbaruiRefleksi();

                TransformState state = bacaState();
                double[,] matriks = Transformasi.HitungMatriks(state);

                var hasil = new List<Titik>(asal.Count);
                for (int i = 0; i < asal.Count; i++)
                    hasil.Add(Transformasi.Terapkan(asal[i], matriks));

                GantiGambar(asalPanel, RenderKanvas(asal, null, state, false));
                GantiGambar(hasilPanel, RenderKanvas(hasil, asal, state, true));
            };

            Action muatPreset = delegate
            {
                asal = Transformasi.BuatPoligon(objek.SelectedItem.ToString(), 68);
                renderSemua();
            };

            objek.SelectedIndexChanged += delegate { if (!mouse.Checked) muatPreset(); };
            mouse.CheckedChanged += delegate
            {
                objek.Enabled = !mouse.Checked;
                if (mouse.Checked)
                {
                    asal.Clear();
                    renderSemua();
                }
                else
                {
                    muatPreset();
                }
            };

            asalPanel.MouseDown += delegate (object s, MouseEventArgs e)
            {
                if (!mouse.Checked) return;
                if (e.Button == MouseButtons.Left)
                    asal.Add(DariLayar(e.Location));
                else if (e.Button == MouseButtons.Right && asal.Count > 0)
                    asal.RemoveAt(asal.Count - 1);
                renderSemua();
            };

            MouseEventHandler lacakKursor = delegate (object s, MouseEventArgs e)
            {
                Titik t = DariLayar(e.Location);
                koordStatus.Text = string.Format(CultureInfo.InvariantCulture, "({0:0}, {1:0})", t.X, t.Y);
            };
            asalPanel.MouseMove += lacakKursor;
            hasilPanel.MouseMove += lacakKursor;

            tabs.SelectedIndexChanged += delegate { renderSemua(); };
            sliderTx.ValueChanged += delegate { renderSemua(); };
            sliderTy.ValueChanged += delegate { renderSemua(); };
            inputTheta.TextChanged += delegate { renderSemua(); };
            cw.CheckedChanged += delegate { renderSemua(); };
            rx.ValueChanged += delegate { renderSemua(); };
            ry.ValueChanged += delegate { renderSemua(); };
            rx.TextChanged += delegate { renderSemua(); };
            ry.TextChanged += delegate { renderSemua(); };
            sumbuRefleksi.SelectedIndexChanged += delegate { renderSemua(); };
            sliderC.ValueChanged += delegate { renderSemua(); };
            sliderM.ValueChanged += delegate { renderSemua(); };

            sliderSx.ValueChanged += delegate
            {
                if (sedangSinkron) return;
                if (cekSeragam.Checked)
                {
                    sedangSinkron = true;
                    sliderSy.Value = sliderSx.Value;
                    sedangSinkron = false;
                }
                renderSemua();
            };
            sliderSy.ValueChanged += delegate
            {
                if (sedangSinkron) return;
                if (cekSeragam.Checked)
                {
                    sedangSinkron = true;
                    sliderSx.Value = sliderSy.Value;
                    sedangSinkron = false;
                }
                renderSemua();
            };
            cekSeragam.CheckedChanged += delegate
            {
                if (cekSeragam.Checked)
                {
                    sedangSinkron = true;
                    sliderSy.Value = sliderSx.Value;
                    sedangSinkron = false;
                }
                renderSemua();
            };
            sliderDx.ValueChanged += delegate { renderSemua(); };
            sliderDy.ValueChanged += delegate { renderSemua(); };

            muatPreset();
            return form;
        }

        private static Label LabelBaru(Control parent, string text, int x, int y, int w, int h,
            bool tebal = false, float size = 9F, Color? warna = null)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                AutoSize = false,
                Font = new Font("Segoe UI", size, tebal ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = warna ?? Color.FromArgb(30, 41, 59),
                UseMnemonic = false
            };
            parent.Controls.Add(label);
            return label;
        }

        private static TrackBar BuatSlider(Control parent, string nama, int x, int y, int w, int h, int min, int max, int nilai)
        {
            var slider = new TrackBar
            {
                Name = nama,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, nilai)),
                SmallChange = 1,
                LargeChange = 10,
                TickStyle = TickStyle.None,
                AutoSize = false,
                BackColor = Color.White
            };
            parent.Controls.Add(slider);
            return slider;
        }

        private static NumericUpDown BuatAngkaBounded(Control parent, string nama, int x, int y, int w, int min, int max, decimal nilai)
        {
            var n = new NumericUpDown
            {
                Name = nama,
                Location = new Point(x, y),
                Width = w,
                Minimum = min,
                Maximum = max,
                DecimalPlaces = 0,
                Increment = 5,
                Value = nilai
            };
            parent.Controls.Add(n);
            return n;
        }

        private static PictureBox BuatKanvas(Form form, string nama, int x)
        {
            var p = new PictureBox
            {
                Name = nama,
                Location = new Point(x, 36),
                Size = new Size(LebarBitmap + 2, TinggiBitmap + 2),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            form.Controls.Add(p);
            p.Disposed += delegate { if (p.Image != null) p.Image.Dispose(); };
            return p;
        }

        private static Titik DariLayar(Point p)
        {
            double x = Transformasi.ClampNilai(p.X - PusatLayarX, -BatasKartesius, BatasKartesius);
            double y = Transformasi.ClampNilai(PusatLayarY - p.Y, -BatasKartesius, BatasKartesius);
            return new Titik(Math.Round(x), Math.Round(y));
        }

        private static PointF KeLayar(Titik t)
        {
            return new PointF((float)(PusatLayarX + t.X), (float)(PusatLayarY - t.Y));
        }

        private static void GantiGambar(PictureBox panel, Bitmap baru)
        {
            Image lama = panel.Image;
            panel.Image = baru;
            if (lama != null) lama.Dispose();
        }

        private static Bitmap RenderKanvas(List<Titik> titik, List<Titik> bayanganAsal, TransformState state, bool adalahHasil)
        {
            var bmp = new Bitmap(LebarBitmap, TinggiBitmap);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(248, 250, 252));
                var areaPlot = new Rectangle(MarginKiri, MarginAtas, UkuranPlot, UkuranPlot);
                g.FillRectangle(Brushes.White, areaPlot);

                using (var penaGrid = new Pen(Color.FromArgb(232, 238, 245), 1F))
                using (var penaSumbu = new Pen(Color.FromArgb(148, 163, 184), 1.3F))
                using (var penaBingkai = new Pen(Color.FromArgb(148, 163, 184), 1F))
                using (var font = new Font("Segoe UI", 6.8F))
                using (var kuasTeks = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (var tengah = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
                using (var kanan = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                {
                    penaGrid.DashStyle = DashStyle.Dot;
                    for (int nilai = -BatasKartesius; nilai <= BatasKartesius; nilai += 50)
                    {
                        float px = PusatLayarX + nilai;
                        float py = PusatLayarY - nilai;
                        if (nilai == 0)
                        {
                            g.DrawLine(penaSumbu, px, MarginAtas, px, MarginAtas + UkuranPlot);
                            g.DrawLine(penaSumbu, MarginKiri, py, MarginKiri + UkuranPlot, py);
                        }
                        else if (Math.Abs(nilai) < BatasKartesius)
                        {
                            g.DrawLine(penaGrid, px, MarginAtas, px, MarginAtas + UkuranPlot);
                            g.DrawLine(penaGrid, MarginKiri, py, MarginKiri + UkuranPlot, py);
                        }

                        g.DrawLine(penaBingkai, px, MarginAtas + UkuranPlot, px, MarginAtas + UkuranPlot + 4);
                        if (nilai % 100 == 0 || nilai == 0 || Math.Abs(nilai) == 150)
                            g.DrawString(nilai.ToString(CultureInfo.InvariantCulture), font, kuasTeks, new PointF(px, MarginAtas + UkuranPlot + 5), tengah);

                        g.DrawLine(penaBingkai, MarginKiri - 4, py, MarginKiri, py);
                        if (nilai % 100 == 0 || nilai == 0 || Math.Abs(nilai) == 150)
                            g.DrawString(nilai.ToString(CultureInfo.InvariantCulture), font, kuasTeks, new PointF(MarginKiri - 5, py), kanan);
                    }
                    g.DrawString("X", font, kuasTeks, MarginKiri + UkuranPlot - 10, PusatLayarY - 12);
                    g.DrawString("Y", font, kuasTeks, PusatLayarX + 4, MarginAtas + 2);
                    g.DrawRectangle(penaBingkai, areaPlot);
                }

                g.SetClip(areaPlot);

                if (state.Jenis == JenisTransformasi.Refleksi)
                    GambarGarisCermin(g, state);

                if (adalahHasil && bayanganAsal != null && bayanganAsal.Count >= 2)
                    GambarBentuk(g, bayanganAsal, Color.FromArgb(180, 195, 210), Color.Transparent, true);

                if (state.Jenis == JenisTransformasi.Rotasi || state.Jenis == JenisTransformasi.Dilatasi)
                {
                    Titik pivot = state.Jenis == JenisTransformasi.Rotasi ? state.PusatRotasi : state.PusatDilatasi;
                    PointF pt = KeLayar(pivot);
                    using (var penaPivot = new Pen(Color.FromArgb(217, 119, 6), 1.5F))
                    using (var kuasPivot = new SolidBrush(Color.FromArgb(217, 119, 6)))
                    {
                        g.DrawLine(penaPivot, pt.X - 5, pt.Y, pt.X + 5, pt.Y);
                        g.DrawLine(penaPivot, pt.X, pt.Y - 5, pt.X, pt.Y + 5);
                        g.FillEllipse(kuasPivot, pt.X - 2.5F, pt.Y - 2.5F, 5F, 5F);
                    }
                }

                Color warnaGaris = adalahHasil ? Color.FromArgb(15, 118, 110) : Color.FromArgb(29, 78, 216);
                Color warnaIsi = adalahHasil ? Color.FromArgb(32, 15, 118, 110) : Color.FromArgb(26, 29, 78, 216);
                GambarBentuk(g, titik, warnaGaris, warnaIsi, false);

                g.ResetClip();
            }
            return bmp;
        }

        private static void GambarGarisCermin(Graphics g, TransformState state)
        {
            Titik a, b;
            switch (state.SumbuRefleksi)
            {
                case JenisSumbuRefleksi.Horizontal:
                    a = new Titik(-BatasKartesius, state.RefleksiC);
                    b = new Titik(BatasKartesius, state.RefleksiC);
                    break;
                case JenisSumbuRefleksi.Vertikal:
                    a = new Titik(state.RefleksiC, -BatasKartesius);
                    b = new Titik(state.RefleksiC, BatasKartesius);
                    break;
                case JenisSumbuRefleksi.DiagonalPositif:
                    a = new Titik(-BatasKartesius, -BatasKartesius);
                    b = new Titik(BatasKartesius, BatasKartesius);
                    break;
                case JenisSumbuRefleksi.DiagonalNegatif:
                    a = new Titik(-BatasKartesius, BatasKartesius);
                    b = new Titik(BatasKartesius, -BatasKartesius);
                    break;
                default:
                    a = new Titik(-BatasKartesius, state.RefleksiM * (-BatasKartesius) + state.RefleksiC);
                    b = new Titik(BatasKartesius, state.RefleksiM * BatasKartesius + state.RefleksiC);
                    break;
            }
            using (var pena = new Pen(Color.FromArgb(200, 185, 28, 28), 1.5F))
            {
                pena.DashStyle = DashStyle.Dash;
                g.DrawLine(pena, KeLayar(a), KeLayar(b));
            }
        }

        private static void GambarBentuk(Graphics g, List<Titik> titik, Color warnaGaris, Color warnaIsi, bool putus)
        {
            if (titik.Count == 0) return;
            var pts = new PointF[titik.Count];
            for (int i = 0; i < titik.Count; i++)
                pts[i] = KeLayar(titik[i]);

            using (var pena = new Pen(warnaGaris, putus ? 1.3F : 2.1F))
            using (var kuasTitik = new SolidBrush(warnaGaris))
            {
                if (putus) pena.DashStyle = DashStyle.Dash;
                if (pts.Length >= 3)
                {
                    if (warnaIsi != Color.Transparent)
                        using (var isi = new SolidBrush(warnaIsi))
                            g.FillPolygon(isi, pts);
                    g.DrawPolygon(pena, pts);
                }
                else if (pts.Length == 2)
                {
                    g.DrawLines(pena, pts);
                }

                if (!putus)
                {
                    for (int i = 0; i < pts.Length; i++)
                        g.FillEllipse(kuasTitik, pts[i].X - 3F, pts[i].Y - 3F, 6F, 6F);
                }
            }
        }
    }
}
