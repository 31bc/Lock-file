using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Management;
using System.Diagnostics;

namespace Unlocker
{
    class Program
    {
        const int _iter = 50000;

        static void Main(string[] args)
        {
            if (Debugger.IsAttached) Environment.Exit(0);

            Console.Title = "Pro Restore";
            Console.Clear();

            string f = (args.Length > 0) ? args[0] : "";
            if (f == "" || !File.Exists(f) || !f.EndsWith(".Shadow"))
            {
                Console.WriteLine(" Drag file here.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($" Target: {Path.GetFileName(f)}");

            if (!Valid(f))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" Hardware Mismatch (Locked).");
                Console.ReadKey();
                return;
            }

            Console.Write(" Pass: ");
            string p = Input();
            Console.WriteLine();

            Console.WriteLine(" Restoring...");

            string r = Run(f, p);

            if (r == "1")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n [SUCCESS] Done.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n [FAIL] {r}");
            }
            Console.ReadKey();
        }

        static string Run(string f, string p)
        {
            try
            {
                using (var fsIn = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    byte[] h = new byte[9]; fsIn.Read(h, 0, 9);
                    byte[] s = new byte[32]; fsIn.Read(s, 0, 32);
                    byte[] v = new byte[16]; fsIn.Read(v, 0, 16);

                    byte[] k;
                    using (var x = new Rfc2898DeriveBytes(p, s, _iter)) { k = x.GetBytes(32); }

                    byte[] bn = new byte[4]; fsIn.Read(bn, 0, 4);
                    int nl = BitConverter.ToInt32(bn, 0);
                    byte[] en = new byte[nl]; fsIn.Read(en, 0, nl);

                    string rn;
                    try { rn = Dec(en, k, v); } catch { return "Wrong Password"; }

                    byte[] bd = new byte[8]; fsIn.Read(bd, 0, 8);
                    long dataLen = BitConverter.ToInt64(bd, 0);

                    string outF = Path.Combine(Path.GetDirectoryName(f), rn);

                    using (var fsOut = new FileStream(outF, FileMode.Create, FileAccess.Write))
                    using (var aes = Aes.Create())
                    {
                        aes.Key = k; aes.IV = v; aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;

                        using (var subStream = new SubStream(fsIn, dataLen))
                        using (var cs = new CryptoStream(subStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                        using (var gz = new GZipStream(cs, CompressionMode.Decompress))
                        {
                            gz.CopyTo(fsOut);
                        }
                    }
                    return "1";
                }
            }
            catch (Exception ex) { return ex.Message; }
        }

        class SubStream : Stream
        {
            Stream _b; long _l;
            public SubStream(Stream b, long l) { _b = b; _l = l; }
            public override int Read(byte[] b, int o, int c)
            {
                if (_l <= 0) return 0;
                int r = _b.Read(b, o, (int)Math.Min(c, _l));
                _l -= r; return r;
            }
            public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false; public override void Flush() { }
            public override long Length => throw new NotImplementedException(); public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public override long Seek(long o, SeekOrigin r) => throw new NotImplementedException(); public override void SetLength(long v) => throw new NotImplementedException(); public override void Write(byte[] b, int o, int c) => throw new NotImplementedException();
        }

        static string Dec(byte[] d, byte[] k, byte[] v) { using (var a = Aes.Create()) { a.Key = k; a.IV = v; a.Mode = CipherMode.CBC; a.Padding = PaddingMode.PKCS7; using (var m = new MemoryStream(d)) using (var c = new CryptoStream(m, a.CreateDecryptor(), CryptoStreamMode.Read)) using (var r = new StreamReader(c)) return r.ReadToEnd(); } }
        static bool Valid(string f) { try { using (var fs = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read)) { if (fs.Length < 50) return false; fs.Seek(-4, SeekOrigin.End); byte[] b = new byte[4]; fs.Read(b, 0, 4); int l = BitConverter.ToInt32(b, 0); if (l <= 0 || l > 200) return false; fs.Seek(-(l + 4), SeekOrigin.End); byte[] h = new byte[l]; fs.Read(h, 0, l); return Encoding.UTF8.GetString(h) == ID(); } } catch { return false; } }
        static string Hash(string t) { using (SHA256 s = SHA256.Create()) { byte[] b = s.ComputeHash(Encoding.UTF8.GetBytes(t)); return BitConverter.ToString(b).Replace("-", "").ToLower(); } }
        static string ID() { try { string r = ""; try { using (var m = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor")) foreach (var o in m.Get()) r += o["ProcessorId"]?.ToString(); } catch { } try { using (var m = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard")) foreach (var o in m.Get()) r += o["SerialNumber"]?.ToString(); } catch { } return string.IsNullOrEmpty(r) ? "UNK" : Hash(r); } catch { return "UNK"; } }
        static string Input() { string s = ""; ConsoleKeyInfo k; do { k = Console.ReadKey(true); if (k.Key != ConsoleKey.Backspace && k.Key != ConsoleKey.Enter) { s += k.KeyChar; Console.Write("*"); } else if (k.Key == ConsoleKey.Backspace && s.Length > 0) { s = s.Substring(0, s.Length - 1); Console.Write("\b \b"); } } while (k.Key != ConsoleKey.Enter); return s; }
    }
}