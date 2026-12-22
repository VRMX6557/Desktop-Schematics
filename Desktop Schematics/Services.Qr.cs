using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Minimal QR Code generator (byte mode, ECC level M, versions 1-10).
    // Based on public-domain QR algorithms (simplified).
    internal static class SimpleQr
    {
        public static BitmapSource Create(string text, int pixelSize)
        {
            if (text == null) text = "";
            byte[] data = Encoding.UTF8.GetBytes(text);
            bool[,] modules = QrEncoder.Encode(data);
            int size = modules.GetLength(0);
            int border = 4;
            int full = (size + border * 2) * pixelSize;
            var dpi = 96;
            var wb = new WriteableBitmap(full, full, dpi, dpi, PixelFormats.Bgra32, null);
            int stride = full * 4;
            byte[] pixels = new byte[stride * full];
            for (int i = 0; i < pixels.Length; i += 4) { pixels[i] = 255; pixels[i + 1] = 255; pixels[i + 2] = 255; pixels[i + 3] = 255; }
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    if (!modules[y, x]) continue;
                    for (int py = 0; py < pixelSize; py++)
                    {
                        int yy = (y + border) * pixelSize + py;
                        for (int px = 0; px < pixelSize; px++)
                        {
                            int xx = (x + border) * pixelSize + px;
                            int idx = yy * stride + xx * 4;
                            pixels[idx] = 0; pixels[idx + 1] = 0; pixels[idx + 2] = 0; pixels[idx + 3] = 255;
                        }
                    }
                }
            }
            wb.WritePixels(new Int32Rect(0, 0, full, full), pixels, stride, 0);
            wb.Freeze();
            return wb;
        }
    }

    internal static class QrEncoder
    {
        public static bool[,] Encode(byte[] data)
        {
            int version = SelectVersion(data.Length);
            if (version < 1) version = 10;
            int size = version * 4 + 17;
            bool[,] modules = new bool[size, size];
            bool[,] reserved = new bool[size, size];

            PlaceFinder(modules, reserved, 0, 0);
            PlaceFinder(modules, reserved, size - 7, 0);
            PlaceFinder(modules, reserved, 0, size - 7);
            PlaceTiming(modules, reserved, size);
            PlaceAlignment(modules, reserved, version);
            ReserveFormat(reserved, size);
            if (version >= 7) ReserveVersion(reserved, size);

            List<byte> codewords = BuildDataCodewords(data, version);
            PlaceData(modules, reserved, codewords);
            int mask = 0;
            ApplyMask(modules, reserved, mask);
            PlaceFormat(modules, size, mask);
            if (version >= 7) PlaceVersion(modules, size, version);
            return modules;
        }

        private static int SelectVersion(int len)
        {
            int[] caps = new int[] { 0, 14, 26, 42, 62, 84, 106, 122, 152, 180, 213 };
            for (int v = 1; v <= 10; v++) { if (len <= caps[v]) return v; }
            return -1;
        }

        private static void PlaceFinder(bool[,] m, bool[,] r, int x, int y)
        {
            for (int dy = -1; dy <= 7; dy++)
            {
                for (int dx = -1; dx <= 7; dx++)
                {
                    int xx = x + dx; int yy = y + dy;
                    if (xx < 0 || yy < 0 || xx >= m.GetLength(0) || yy >= m.GetLength(0)) continue;
                    bool on = (dx >= 0 && dx <= 6 && (dy == 0 || dy == 6)) || (dy >= 0 && dy <= 6 && (dx == 0 || dx == 6)) || (dx >= 2 && dx <= 4 && dy >= 2 && dy <= 4);
                    m[yy, xx] = on; r[yy, xx] = true;
                }
            }
        }

        private static void PlaceTiming(bool[,] m, bool[,] r, int size)
        {
            for (int i = 8; i < size - 8; i++)
            {
                bool on = (i % 2 == 0);
                m[6, i] = on; r[6, i] = true;
                m[i, 6] = on; r[i, 6] = true;
            }
        }

        private static int[] AlignmentPositions(int version)
        {
            if (version == 1) return new int[0];
            if (version == 2) return new int[] { 6, 18 };
            if (version == 3) return new int[] { 6, 22 };
            if (version == 4) return new int[] { 6, 26 };
            if (version == 5) return new int[] { 6, 30 };
            if (version == 6) return new int[] { 6, 34 };
            if (version == 7) return new int[] { 6, 22, 38 };
            if (version == 8) return new int[] { 6, 24, 42 };
            if (version == 9) return new int[] { 6, 26, 46 };
            return new int[] { 6, 28, 50 }; // v10
        }

        private static void PlaceAlignment(bool[,] m, bool[,] r, int version)
        {
            int[] pos = AlignmentPositions(version);
            for (int i = 0; i < pos.Length; i++)
            {
                for (int j = 0; j < pos.Length; j++)
                {
                    int cx = pos[i]; int cy = pos[j];
                    if (r[cy, cx]) continue;
                    for (int dy = -2; dy <= 2; dy++)
                    {
                        for (int dx = -2; dx <= 2; dx++)
                        {
                            bool on = Math.Abs(dx) == 2 || Math.Abs(dy) == 2 || (dx == 0 && dy == 0);
                            m[cy + dy, cx + dx] = on; r[cy + dy, cx + dx] = true;
                        }
                    }
                }
            }
        }

        private static void ReserveFormat(bool[,] r, int size)
        {
            for (int i = 0; i < 9; i++) { if (i != 6) { r[8, i] = true; r[i, 8] = true; } }
            for (int i = 0; i < 8; i++) { r[8, size - 1 - i] = true; r[size - 1 - i, 8] = true; }
            r[8, 8] = true;
        }

        private static void ReserveVersion(bool[,] r, int size)
        {
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 3; j++)
                { r[i, size - 11 + j] = true; r[size - 11 + j, i] = true; }
        }

        private static List<byte> BuildDataCodewords(byte[] data, int version)
        {
            int[] totalData = new int[] { 0, 16, 28, 44, 64, 86, 108, 124, 154, 182, 216 };
            int[] eccPerBlock = new int[] { 0, 10, 16, 26, 18, 24, 16, 18, 22, 22, 26 };
            int[] blocks = new int[] { 0, 1, 1, 1, 2, 2, 4, 4, 4, 5, 5 };

            BitBuffer bb = new BitBuffer();
            bb.Append(4, 4); // byte mode
            int lenBits = version <= 9 ? 8 : 16;
            bb.Append(data.Length, lenBits);
            for (int i = 0; i < data.Length; i++) bb.Append(data[i] & 0xFF, 8);
            int capBits = totalData[version] * 8;
            int terminator = Math.Min(4, capBits - bb.Count);
            if (terminator > 0) bb.Append(0, terminator);
            while (bb.Count % 8 != 0) bb.Append(0, 1);
            int pad = 0;
            while (bb.Count < capBits) { bb.Append((pad % 2 == 0) ? 0xEC : 0x11, 8); pad++; }

            byte[] all = bb.ToBytes();
            int bc = blocks[version];
            int shortLen = totalData[version] / bc;
            int rem = totalData[version] % bc;
            byte[][] dataBlocks = new byte[bc][];
            int off = 0;
            for (int i = 0; i < bc; i++)
            {
                int n = shortLen + (i < rem ? 1 : 0);
                dataBlocks[i] = new byte[n];
                Array.Copy(all, off, dataBlocks[i], 0, n);
                off += n;
            }
            byte[][] eccBlocks = new byte[bc][];
            for (int i = 0; i < bc; i++) eccBlocks[i] = ReedSolomon.Compute(dataBlocks[i], eccPerBlock[version]);

            List<byte> res = new List<byte>();
            int maxData = 0; for (int i = 0; i < bc; i++) if (dataBlocks[i].Length > maxData) maxData = dataBlocks[i].Length;
            for (int i = 0; i < maxData; i++) for (int b = 0; b < bc; b++) if (i < dataBlocks[b].Length) res.Add(dataBlocks[b][i]);
            for (int i = 0; i < eccPerBlock[version]; i++) for (int b = 0; b < bc; b++) res.Add(eccBlocks[b][i]);
            return res;
        }

        private static void PlaceData(bool[,] m, bool[,] r, List<byte> data)
        {
            int size = m.GetLength(0);
            int bitIndex = 0;
            int dir = -1;
            for (int x = size - 1; x > 0; x -= 2)
            {
                if (x == 6) x--;
                for (int i = 0; i < size; i++)
                {
                    int y = dir == -1 ? size - 1 - i : i;
                    for (int dx = 0; dx <= 1; dx++)
                    {
                        int xx = x - dx;
                        if (r[y, xx]) continue;
                        bool bit = false;
                        int byteIndex = bitIndex / 8;
                        if (byteIndex < data.Count)
                        {
                            bit = ((data[byteIndex] >> (7 - (bitIndex % 8))) & 1) == 1;
                        }
                        m[y, xx] = bit;
                        bitIndex++;
                    }
                }
                dir = -dir;
            }
        }

        private static void ApplyMask(bool[,] m, bool[,] r, int mask)
        {
            int size = m.GetLength(0);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    if (r[y, x]) continue;
                    bool invert = ((y + x) % 2 == 0); // mask 0
                    if (invert) m[y, x] = !m[y, x];
                }
        }

        private static void PlaceFormat(bool[,] m, int size, int mask)
        {
            int format = GetFormatBits(mask);
            for (int i = 0; i <= 5; i++) m[8, i] = ((format >> (14 - i)) & 1) == 1;
            m[8, 7] = ((format >> (14 - 6)) & 1) == 1;
            m[8, 8] = ((format >> (14 - 7)) & 1) == 1;
            m[7, 8] = ((format >> (14 - 8)) & 1) == 1;
            for (int i = 9; i <= 14; i++) m[14 - i, 8] = ((format >> (14 - i)) & 1) == 1;

            for (int i = 0; i < 8; i++) m[size - 1 - i, 8] = ((format >> i) & 1) == 1;
            for (int i = 8; i < 15; i++) m[8, size - 15 + i] = ((format >> i) & 1) == 1;
            m[8, size - 8] = true; // dark module
        }

        private static int GetFormatBits(int mask)
        {
            int data = (0 << 3) | (mask & 7); // ECC M = 00
            int bits = data << 10;
            int gen = 0x537;
            int b = bits;
            for (int i = 14; i >= 10; i--)
            {
                if (((b >> i) & 1) == 1) b ^= gen << (i - 10);
            }
            return ((data << 10) | b) ^ 0x5412;
        }

        private static void PlaceVersion(bool[,] m, int size, int version)
        {
            int bits = GetVersionBits(version);
            for (int i = 0; i < 18; i++)
            {
                bool bit = ((bits >> i) & 1) == 1;
                int y = i / 3;
                int x = i % 3 + size - 11;
                m[y, x] = bit; m[x, y] = bit;
            }
        }

        private static int GetVersionBits(int version)
        {
            int bits = version << 12;
            int gen = 0x1F25;
            int b = bits;
            for (int i = 17; i >= 12; i--)
            {
                if (((b >> i) & 1) == 1) b ^= gen << (i - 12);
            }
            return (version << 12) | b;
        }
    }

    internal class BitBuffer
    {
        private readonly List<byte> _bytes = new List<byte>();
        public int Count;
        public void Append(int value, int len)
        {
            for (int i = len - 1; i >= 0; i--)
            {
                int bit = (value >> i) & 1;
                int byteIndex = Count / 8;
                if (byteIndex >= _bytes.Count) _bytes.Add(0);
                if (bit == 1) _bytes[byteIndex] = (byte)(_bytes[byteIndex] | (1 << (7 - (Count % 8))));
                Count++;
            }
        }
        public byte[] ToBytes() { return _bytes.ToArray(); }
    }

    internal static class ReedSolomon
    {
        public static byte[] Compute(byte[] data, int eccLen)
        {
            int[] gen = Generator(eccLen);
            int[] ecc = new int[eccLen];
            for (int i = 0; i < data.Length; i++)
            {
                int factor = (data[i] ^ ecc[0]) & 0xFF;
                Array.Copy(ecc, 1, ecc, 0, eccLen - 1);
                ecc[eccLen - 1] = 0;
                for (int j = 0; j < eccLen; j++) ecc[j] ^= GfMul(gen[j], factor);
            }
            byte[] res = new byte[eccLen];
            for (int i = 0; i < eccLen; i++) res[i] = (byte)ecc[i];
            return res;
        }

        private static int[] Generator(int degree)
        {
            int[] poly = new int[degree];
            poly[degree - 1] = 1;
            int root = 1;
            for (int i = 0; i < degree; i++)
            {
                for (int j = 0; j < degree; j++)
                {
                    poly[j] = GfMul(poly[j], root);
                    if (j + 1 < degree) poly[j] ^= poly[j + 1];
                }
                root = GfMul(root, 2);
            }
            return poly;
        }

        private static int GfMul(int a, int b)
        {
            int r = 0;
            for (int i = 0; i < 8; i++)
            {
                if (((b >> i) & 1) == 1) r ^= a << i;
            }
            for (int i = 15; i >= 8; i--)
            {
                if (((r >> i) & 1) == 1) r ^= 0x11D << (i - 8);
            }
            return r & 0xFF;
        }
    }
}
