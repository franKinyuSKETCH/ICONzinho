using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Iconzinho
{
    /// <summary>
    /// Ícones do Mac (.icns): um arquivo com várias imagens, cada uma num bloco com tipo de 4 letras.
    /// Lê PNG, os formatos compactados antigos (RGB + máscara, ARGB) e os de 8 e 1 bit. JPEG 2000 o
    /// Windows não decodifica; esses blocos são pulados.
    /// </summary>
    static class Icns
    {
        public class Frame
        {
            public int Size;
            public int Quality;        // maior = melhor quando há dois blocos do mesmo tamanho
            public Func<Bitmap> Make;
        }

        public static bool Is(byte[] d) { return d.Length >= 8 && Encoding.ASCII.GetString(d, 0, 4) == "icns"; }

        /// <summary>Um bloco por tamanho, o de melhor qualidade. Lança erro se nenhum puder ser lido.</summary>
        public static List<Frame> Read(byte[] d)
        {
            if (!Is(d)) throw new InvalidDataException(App.T("not a valid .icns", "não é um .icns válido"));
            Dictionary<string, byte[]> blocks = new Dictionary<string, byte[]>();
            int end = Math.Min(d.Length, BigEndian(d, 4));
            for (int i = 8; i + 8 <= end; )
            {
                int len = BigEndian(d, i + 4);
                if (len < 8 || i + len > end) break;
                string type = Encoding.ASCII.GetString(d, i, 4);
                if (!blocks.ContainsKey(type)) blocks[type] = Sub(d, i + 8, len - 8);
                i += len;
            }

            List<Frame> frames = new List<Frame>();
            bool jpeg2000 = false;
            foreach (var b in blocks)
            {
                byte[] v = b.Value;
                if (IsJpeg2000(v)) { jpeg2000 = true; continue; }
                if (IsPng(v)) { frames.Add(new Frame { Size = PngSide(v), Quality = 5, Make = () => FromPng(v) }); continue; }
                // Alguns arquivos trazem tamanhos zerados, totalmente transparentes: viraria um ícone em branco.
                Frame f = Legacy(b.Key, v, blocks);
                if (f != null) frames.Add(f);
            }

            List<Frame> best = frames.Where(f => f.Size > 0).GroupBy(f => f.Size).Select(g => g.OrderByDescending(f => f.Quality).First()).ToList();
            if (best.Count == 0)
                throw new InvalidDataException(jpeg2000
                    ? App.T("this .icns only has JPEG 2000 images, which Windows cannot read", "este .icns só tem imagens em JPEG 2000, que o Windows não lê")
                    : App.T("no image found in this .icns", "nenhuma imagem encontrada neste .icns"));
            return best;
        }

        static Frame Legacy(string type, byte[] v, Dictionary<string, byte[]> blocks)
        {
            switch (type)
            {
                // RGB compactado, com máscara de 8 bits num bloco à parte
                case "is32": case "icp4": return Rgb(16, v, 0, Mask8(blocks, "s8mk", 16), 4);
                case "il32": case "icp5": return Rgb(32, v, 0, Mask8(blocks, "l8mk", 32), 4);
                case "ih32": return Rgb(48, v, 0, Mask8(blocks, "h8mk", 48), 4);
                case "it32": return Rgb(128, v, 4, Mask8(blocks, "t8mk", 128), 4);
                case "icp6": return Rgb(64, v, 0, null, 4);
                // ARGB compactado
                case "ic04": return Argb(16, v);
                case "ic05": return Argb(32, v);
                // 256 cores com a paleta padrão do Mac, máscara de 1 bit
                case "ics8": return Indexed(16, v, Mask1(blocks, "ics#", 16), 3);
                case "icl8": return Indexed(32, v, Mask1(blocks, "ICN#", 32), 3);
                case "ich8": return Indexed(48, v, Mask1(blocks, "ich#", 48), 3);
                // preto e branco
                case "ics#": return Mono(16, v, 2);
                case "ICN#": return Mono(32, v, 2);
                case "ich#": return Mono(48, v, 2);
            }
            return null;
        }

        static bool Empty(byte[] mask) { return mask != null && mask.All(x => x == 0); }

        static Frame Rgb(int n, byte[] v, int skip, byte[] mask, int quality)
        {
            if (Empty(mask)) return null;
            return new Frame
            {
                Size = n, Quality = quality,
                Make = () =>
                {
                    // Raramente vem sem compactação: aí são exatamente n*n*3 bytes.
                    byte[][] c = v.Length - skip == n * n * 3
                        ? new[] { Sub(v, skip, n * n), Sub(v, skip + n * n, n * n), Sub(v, skip + 2 * n * n, n * n) }
                        : Unpack(v, skip, 3, n * n);
                    return Build(n, i => mask == null ? (byte)255 : mask[i], c[0], c[1], c[2]);
                }
            };
        }

        static Frame Argb(int n, byte[] v)
        {
            if (v.Length < 4 || Encoding.ASCII.GetString(v, 0, 4) != "ARGB") return null;
            return new Frame
            {
                Size = n, Quality = 4,
                Make = () => { byte[][] c = Unpack(v, 4, 4, n * n); return Build(n, i => c[0][i], c[1], c[2], c[3]); }
            };
        }

        static Frame Indexed(int n, byte[] v, byte[] mask, int quality)
        {
            if (v.Length < n * n || Empty(mask)) return null;
            return new Frame
            {
                Size = n, Quality = quality,
                Make = () =>
                {
                    byte[] r = new byte[n * n], g = new byte[n * n], b = new byte[n * n];
                    for (int i = 0; i < n * n; i++) { int p = MacPalette[v[i]]; r[i] = (byte)(p >> 16); g[i] = (byte)(p >> 8); b[i] = (byte)p; }
                    return Build(n, i => mask == null ? (byte)255 : mask[i], r, g, b);
                }
            };
        }

        static Frame Mono(int n, byte[] v, int quality)
        {
            if (v.Length < n * n / 4 || Empty(Bits(v, n * n / 8, n))) return null;
            return new Frame
            {
                Size = n, Quality = quality,
                Make = () =>
                {
                    byte[] ink = Bits(v, 0, n), mask = Bits(v, n * n / 8, n), k = new byte[n * n];
                    for (int i = 0; i < n * n; i++) k[i] = (byte)(ink[i] == 255 ? 0 : 255); // bit 1 = preto
                    return Build(n, i => mask[i], k, k, k);
                }
            };
        }

        static byte[] Mask8(Dictionary<string, byte[]> blocks, string type, int n)
        {
            byte[] m;
            return blocks.TryGetValue(type, out m) && m.Length >= n * n && !IsJpeg2000(m) ? m : null;
        }

        static byte[] Mask1(Dictionary<string, byte[]> blocks, string type, int n)
        {
            byte[] m;
            return blocks.TryGetValue(type, out m) && m.Length >= n * n / 4 ? Bits(m, n * n / 8, n) : null;
        }

        static byte[] Bits(byte[] v, int offset, int n)
        {
            byte[] o = new byte[n * n];
            for (int i = 0; i < n * n; i++) o[i] = (byte)((v[offset + i / 8] & (0x80 >> (i % 8))) != 0 ? 255 : 0);
            return o;
        }

        /// <summary>
        /// A compactação do Mac, canal por canal: um byte abaixo de 0x80 copia os próximos (b+1); a
        /// partir de 0x80 repete o seguinte (b-0x80+3) vezes.
        /// </summary>
        static byte[][] Unpack(byte[] v, int at, int channels, int count)
        {
            byte[][] o = new byte[channels][];
            for (int c = 0; c < channels; c++)
            {
                o[c] = new byte[count];
                for (int n = 0; n < count && at < v.Length; )
                {
                    int b = v[at++];
                    if (b < 0x80) for (int k = 0; k <= b && n < count && at < v.Length; k++) o[c][n++] = v[at++];
                    else if (at < v.Length) { byte r = v[at++]; for (int k = 0; k < b - 0x80 + 3 && n < count; k++) o[c][n++] = r; }
                }
            }
            return o;
        }

        static Bitmap Build(int n, Func<int, byte> alpha, byte[] r, byte[] g, byte[] b)
        {
            byte[] px = new byte[n * n * 4];
            for (int i = 0; i < n * n; i++) { px[i * 4] = b[i]; px[i * 4 + 1] = g[i]; px[i * 4 + 2] = r[i]; px[i * 4 + 3] = alpha(i); }
            Bitmap bmp = new Bitmap(n, n, PixelFormat.Format32bppArgb);
            BitmapData bd = bmp.LockBits(new Rectangle(0, 0, n, n), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            for (int y = 0; y < n; y++) Marshal.Copy(px, y * n * 4, new IntPtr(bd.Scan0.ToInt64() + (long)y * bd.Stride), n * 4);
            bmp.UnlockBits(bd);
            return bmp;
        }

        static Bitmap FromPng(byte[] v)
        {
            using (MemoryStream ms = new MemoryStream(v))
            using (Bitmap b = new Bitmap(ms)) return new Bitmap(b); // cópia: o Bitmap não pode depender do fluxo
        }

        static bool IsPng(byte[] v) { return v.Length > 24 && v[0] == 0x89 && v[1] == 'P' && v[2] == 'N' && v[3] == 'G'; }

        static int PngSide(byte[] v) { return Math.Max(BigEndian(v, 16), BigEndian(v, 20)); }

        static bool IsJpeg2000(byte[] v)
        {
            return v.Length > 12 && ((v[0] == 0 && v[1] == 0 && v[2] == 0 && v[3] == 12 && v[4] == 'j' && v[5] == 'P')
                                     || (v[0] == 0xFF && v[1] == 0x4F && v[2] == 0xFF && v[3] == 0x51));
        }

        static int BigEndian(byte[] d, int i) { return d[i] << 24 | d[i + 1] << 16 | d[i + 2] << 8 | d[i + 3]; }

        static byte[] Sub(byte[] d, int at, int len) { byte[] o = new byte[len]; Array.Copy(d, at, o, 0, len); return o; }

        /// <summary>Paleta padrão de 256 cores do Mac: o cubo 6×6×6 sem o preto, rampas e o preto no fim.</summary>
        static readonly int[] MacPalette = MakePalette();

        static int[] MakePalette()
        {
            List<int> p = new List<int>();
            for (int r = 0; r < 6; r++) for (int g = 0; g < 6; g++) for (int b = 0; b < 6; b++)
                p.Add((0xFF - 0x33 * r) << 16 | (0xFF - 0x33 * g) << 8 | (0xFF - 0x33 * b));
            p.RemoveAt(p.Count - 1); // preto vai para o fim
            int[] ramp = { 0xEE, 0xDD, 0xBB, 0xAA, 0x88, 0x77, 0x55, 0x44, 0x22, 0x11 };
            foreach (int v in ramp) p.Add(v << 16);
            foreach (int v in ramp) p.Add(v << 8);
            foreach (int v in ramp) p.Add(v);
            foreach (int v in ramp) p.Add(v << 16 | v << 8 | v);
            p.Add(0);
            return p.ToArray();
        }
    }
}
