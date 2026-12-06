using System;
using System.Collections.Generic;
using System.Globalization;

namespace Prak4
{
    internal struct Titik
    {
        public double X;
        public double Y;

        public Titik(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    internal enum JenisTransformasi
    {
        Translasi,
        Rotasi,
        Refleksi,
        Dilatasi
    }

    internal enum JenisSumbuRefleksi
    {
        Horizontal,
        Vertikal,
        DiagonalPositif,
        DiagonalNegatif,
        GarisSembarang
    }

    internal struct TransformState
    {
        public JenisTransformasi Jenis;
        public double Tx;
        public double Ty;
        public double SudutDerajat;
        public bool SearahJarumJam;
        public Titik PusatRotasi;
        public JenisSumbuRefleksi SumbuRefleksi;
        public double RefleksiM;
        public double RefleksiC;
        public double Sx;
        public double Sy;
        public Titik PusatDilatasi;
    }

    internal static class Matriks
    {
        internal static double[,] Kali(double[,] a, double[,] b)
        {
            int m = a.GetLength(0);
            int k = a.GetLength(1);
            int p = b.GetLength(1);
            if (b.GetLength(0) != k)
                throw new ArgumentException("Dimensi matriks tidak cocok.");

            double[,] c = new double[m, p];
            for (int i = 0; i < m; i++)
                for (int j = 0; j < p; j++)
                {
                    double jum = 0;
                    for (int t = 0; t < k; t++)
                        jum += a[i, t] * b[t, j];
                    c[i, j] = jum;
                }
            return c;
        }
    }

    internal static class Transformasi
    {
        internal static double ClampNilai(double nilai, double min, double max)
        {
            return Math.Max(min, Math.Min(max, nilai));
        }

        internal static bool ParseSudut(string teks, out double derajat)
        {
            derajat = 0;
            if (string.IsNullOrWhiteSpace(teks))
                return false;
            string normal = teks.Trim().Replace(',', '.');
            if (!double.TryParse(normal, NumberStyles.Float, CultureInfo.InvariantCulture, out derajat))
                return false;
            return !double.IsNaN(derajat) && !double.IsInfinity(derajat);
        }

        internal static List<Titik> BuatPoligon(string nama, double radius)
        {
            switch (nama)
            {
                case "Segitiga":
                    return new List<Titik>
                    {
                        new Titik(0, radius),
                        new Titik(-radius * 0.88, -radius * 0.65),
                        new Titik(radius * 0.92, -radius * 0.48)
                    };
                case "Persegi":
                    double s = radius * 0.72;
                    return new List<Titik>
                    {
                        new Titik(-s, s),
                        new Titik(s, s),
                        new Titik(s, -s),
                        new Titik(-s, -s)
                    };
                case "Segi Lima":
                    return PoligonBeraturan(5, radius);
                case "Segi Enam":
                    return PoligonBeraturan(6, radius);
                default:
                    return PoligonBeraturan(3, radius);
            }
        }

        private static List<Titik> PoligonBeraturan(int sisi, double radius)
        {
            var titik = new List<Titik>(sisi);
            double sudutAwal = Math.PI / 2.0;
            for (int i = 0; i < sisi; i++)
            {
                double a = sudutAwal + 2.0 * Math.PI * i / sisi;
                titik.Add(new Titik(Math.Round(radius * Math.Cos(a), 2), Math.Round(radius * Math.Sin(a), 2)));
            }
            return titik;
        }

        internal static Titik Translasi(Titik p, double tx, double ty)
        {
            return new Titik(p.X + tx, p.Y + ty);
        }

        internal static Titik Rotasi(Titik p, double derajat)
        {
            double r = derajat * Math.PI / 180.0;
            double cos = Math.Cos(r), sin = Math.Sin(r);
            return new Titik(p.X * cos - p.Y * sin, p.X * sin + p.Y * cos);
        }

        internal static Titik Refleksi(Titik p, string sumbu)
        {
            switch (sumbu)
            {
                case "x": return new Titik(p.X, -p.Y);
                case "y": return new Titik(-p.X, p.Y);
                case "yx": return new Titik(p.Y, p.X);
                case "ymx": return new Titik(-p.Y, -p.X);
                default: throw new ArgumentException("Sumbu tidak dikenal.");
            }
        }

        internal static Titik Dilatasi(Titik p, double sx, double sy)
        {
            return new Titik(p.X * sx, p.Y * sy);
        }

        internal static Titik RotasiPusat(Titik p, Titik pusat, double derajat)
        {
            double r = derajat * Math.PI / 180.0;
            double cos = Math.Cos(r), sin = Math.Sin(r);
            double dx = p.X - pusat.X;
            double dy = p.Y - pusat.Y;
            return new Titik(
                pusat.X + dx * cos - dy * sin,
                pusat.Y + dx * sin + dy * cos);
        }

        internal static Titik RefleksiGaris(Titik p, double m, double c)
        {
            if (double.IsInfinity(m))
                return new Titik(2 * c - p.X, p.Y);
            double d = 1 + m * m;
            double x = ((1 - m * m) * p.X + 2 * m * p.Y - 2 * m * c) / d;
            double y = (2 * m * p.X - (1 - m * m) * p.Y + 2 * c) / d;
            return new Titik(x, y);
        }

        internal static double[,] MatriksTranslasi(double tx, double ty)
        {
            return new double[,] { { 1, 0, tx }, { 0, 1, ty }, { 0, 0, 1 } };
        }

        internal static double[,] MatriksRotasi(double derajat)
        {
            double r = derajat * Math.PI / 180.0;
            double cos = Math.Cos(r), sin = Math.Sin(r);
            return new double[,] { { cos, -sin, 0 }, { sin, cos, 0 }, { 0, 0, 1 } };
        }

        internal static double[,] MatriksDilatasi(double sx, double sy)
        {
            return new double[,] { { sx, 0, 0 }, { 0, sy, 0 }, { 0, 0, 1 } };
        }

        internal static double[,] MatriksDilatasiPusat(double px, double py, double sx, double sy)
        {
            return Matriks.Kali(
                MatriksTranslasi(px, py),
                Matriks.Kali(MatriksDilatasi(sx, sy), MatriksTranslasi(-px, -py)));
        }

        internal static double[,] MatriksRefleksi(string sumbu)
        {
            switch (sumbu)
            {
                case "x": return new double[,] { { 1, 0, 0 }, { 0, -1, 0 }, { 0, 0, 1 } };
                case "y": return new double[,] { { -1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
                case "yx": return new double[,] { { 0, 1, 0 }, { 1, 0, 0 }, { 0, 0, 1 } };
                case "ymx": return new double[,] { { 0, -1, 0 }, { -1, 0, 0 }, { 0, 0, 1 } };
                default: throw new ArgumentException("Sumbu tidak dikenal.");
            }
        }

        internal static double[,] MatriksRotasiPusat(double m, double n, double derajat)
        {
            double r = derajat * Math.PI / 180.0;
            double cos = Math.Cos(r), sin = Math.Sin(r);
            return new double[,]
            {
                { cos, -sin, m - m * cos + n * sin },
                { sin, cos, n - m * sin - n * cos },
                { 0, 0, 1 }
            };
        }

        internal static double[,] MatriksRefleksiGaris(double m, double c)
        {
            if (double.IsInfinity(m))
                return new double[,] { { -1, 0, 2 * c }, { 0, 1, 0 }, { 0, 0, 1 } };
            double d = 1 + m * m;
            return new double[,]
            {
                { (1 - m * m) / d, 2 * m / d, -2 * m * c / d },
                { 2 * m / d, -(1 - m * m) / d, 2 * c / d },
                { 0, 0, 1 }
            };
        }

        internal static double[,] HitungMatriks(TransformState state)
        {
            switch (state.Jenis)
            {
                case JenisTransformasi.Translasi:
                    return MatriksTranslasi(state.Tx, state.Ty);

                case JenisTransformasi.Rotasi:
                    double sudut = state.SearahJarumJam ? -state.SudutDerajat : state.SudutDerajat;
                    return MatriksRotasiPusat(state.PusatRotasi.X, state.PusatRotasi.Y, sudut);

                case JenisTransformasi.Refleksi:
                    switch (state.SumbuRefleksi)
                    {
                        case JenisSumbuRefleksi.Horizontal:
                            return MatriksRefleksiGaris(0, state.RefleksiC);
                        case JenisSumbuRefleksi.Vertikal:
                            return MatriksRefleksiGaris(double.PositiveInfinity, state.RefleksiC);
                        case JenisSumbuRefleksi.DiagonalPositif:
                            return MatriksRefleksi("yx");
                        case JenisSumbuRefleksi.DiagonalNegatif:
                            return MatriksRefleksi("ymx");
                        default:
                            return MatriksRefleksiGaris(state.RefleksiM, state.RefleksiC);
                    }

                case JenisTransformasi.Dilatasi:
                    return MatriksDilatasiPusat(state.PusatDilatasi.X, state.PusatDilatasi.Y, state.Sx, state.Sy);

                default:
                    return MatriksTranslasi(0, 0);
            }
        }

        internal static Titik Terapkan(Titik p, double[,] matriks)
        {
            double x = p.X * matriks[0, 0] + p.Y * matriks[0, 1] + matriks[0, 2];
            double y = p.X * matriks[1, 0] + p.Y * matriks[1, 1] + matriks[1, 2];
            return new Titik(x, y);
        }
    }
}
