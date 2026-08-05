using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Management;
using System.Diagnostics;
using System.Reflection;
using System.Linq;

namespace Builder
{
    class Program
    {
       
        static readonly string _pass = "shadow123456";
        const int _iter = 50000;

      
        static string _cfg = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "sys_root.dat");

        
        static string[] _bad = { "dnspy", "wireshark", "fiddler", "processhacker", "httpdebugger", "ollydbg" };

        static void Main(string[] args)
        {
            if (Scan()) { Nuke(); return; }

            Console.Title = "Pro Builder v1.0 [Final]";
            Console.Clear();

            if (!Auth()) return;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n [SYSTEM ONLINE] Ready for tasks.");
            Console.ResetColor();

            
            if (args.Length > 0)
            {
                if (File.Exists(args[0])) DoWork(args[0]);
            }

            
            while (true)
            {
                if (Scan()) Environment.Exit(0); 

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("\n [>] File Path: ");
                Console.ResetColor();

                string t = Console.ReadLine().Replace("\"", "");
                if (string.IsNullOrWhiteSpace(t)) continue;

                if (!File.Exists(t))
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(" File not found.");
                    continue;
                }

                DoWork(t);
            }
        }

        static void DoWork(string t)
        {
            Console.Write(" Set Password: ");
            string p = Input();
            Console.WriteLine();

            try
            {
                Console.WriteLine(" Processing...");
                ProcessFile(t, p);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" [OK] Encrypted & Secured.");
                Console.ResetColor();
            }
            catch (Exception ex) { Console.WriteLine(" [X] Error: " + ex.Message); }
        }

        static bool Scan()
        {
            try
            {
                if (Debugger.IsAttached) return true;
                var list = Process.GetProcesses();
                foreach (var p in list)
                {
                    if (_bad.Contains(p.ProcessName.ToLower())) return true;
                }
                return false;
            }
            catch { return false; }
        }

        static bool Auth()
        {
            string h = Hash(_pass);
            if (File.Exists(_cfg))
            {
                try { if (File.ReadAllText(_cfg) == h) return true; else File.Delete(_cfg); } catch { }
            }

            Console.Write("\n Access Key: ");
            string i = Input();

            if (Hash(i) == h)
            {
                try { File.WriteAllText(_cfg, h); File.SetAttributes(_cfg, FileAttributes.Hidden); } catch { }
                return true;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n [!] ACCESS DENIED.");
            Thread.Sleep(800);
            Nuke();
            return false;
        }

        static void ProcessFile(string f, string p)
        {
            string d = Path.GetDirectoryName(f);
            string o = Path.Combine(d, Path.GetFileNameWithoutExtension(f) + ".Shadow");

            byte[] s = Gen(32);
            byte[] v = Gen(16);
            byte[] k;
            using (var x = new Rfc2898DeriveBytes(p, s, _iter)) { k = x.GetBytes(32); }

            using (var fs = new FileStream(o, FileMode.Create, FileAccess.ReadWrite))
            {
                
                byte[] h = Encoding.UTF8.GetBytes("SHADOW_V7");
                fs.Write(h, 0, h.Length);
                fs.Write(s, 0, 32);
                fs.Write(v, 0, 16);

                
                byte[] n = Encoding.UTF8.GetBytes(Path.GetFileName(f));
                byte[] en = Enc(n, k, v);
                fs.Write(BitConverter.GetBytes(en.Length), 0, 4);
                fs.Write(en, 0, en.Length);

                
                long pos = fs.Position;
                fs.Write(new byte[8], 0, 8);

                long start = fs.Position;

                
                using (var aes = Aes.Create())
                {
                    aes.Key = k; aes.IV = v; aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;

                    using (var cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write, true))
                    using (var gz = new GZipStream(cs, CompressionLevel.Optimal))
                    using (var src = new FileStream(f, FileMode.Open, FileAccess.Read))
                    {
                        src.CopyTo(gz);
                    }
                }
                long end = fs.Position;

               
                fs.Position = pos;
                fs.Write(BitConverter.GetBytes(end - start), 0, 8);

               
                fs.Position = end;
                byte[] id = Encoding.UTF8.GetBytes(ID());
                fs.Write(id, 0, id.Length);
                fs.Write(BitConverter.GetBytes(id.Length), 0, 4);
            }
        }

        static void Nuke()
        {
            try
            {
                string me = Assembly.GetExecutingAssembly().Location;
                string dir = Path.GetDirectoryName(me);
                string sub = Path.Combine(dir, "Stub.exe");
                string c = "/C ping 127.0.0.1 -n 2 > Nul & Del \"" + me + "\"";
                if (File.Exists(sub)) c += " & Del \"" + sub + "\"";
                Process.Start(new ProcessStartInfo { FileName = "cmd.exe", Arguments = c, WindowStyle = ProcessWindowStyle.Hidden, CreateNoWindow = true, UseShellExecute = false });
                Environment.Exit(0);
            }
            catch { Environment.Exit(0); }
        }

        static byte[] Gen(int l) { byte[] b = new byte[l]; using (var r = new RNGCryptoServiceProvider()) r.GetBytes(b); return b; }
        static byte[] Enc(byte[] d, byte[] k, byte[] v) { using (var a = Aes.Create()) { a.Key = k; a.IV = v; a.Mode = CipherMode.CBC; a.Padding = PaddingMode.PKCS7; using (var m = new MemoryStream()) using (var c = new CryptoStream(m, a.CreateEncryptor(), CryptoStreamMode.Write)) { c.Write(d, 0, d.Length); c.FlushFinalBlock(); return m.ToArray(); } } }
        static string Hash(string t) { using (SHA256 s = SHA256.Create()) { byte[] b = s.ComputeHash(Encoding.UTF8.GetBytes(t)); return BitConverter.ToString(b).Replace("-", "").ToLower(); } }
        static string ID() { try { string r = ""; try { using (var m = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor")) foreach (var o in m.Get()) r += o["ProcessorId"]?.ToString(); } catch { } try { using (var m = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard")) foreach (var o in m.Get()) r += o["SerialNumber"]?.ToString(); } catch { } return string.IsNullOrEmpty(r) ? "UNK" : Hash(r); } catch { return "UNK"; } }
        static string Input() { string s = ""; ConsoleKeyInfo k; do { k = Console.ReadKey(true); if (k.Key != ConsoleKey.Backspace && k.Key != ConsoleKey.Enter) { s += k.KeyChar; Console.Write("*"); } else if (k.Key == ConsoleKey.Backspace && s.Length > 0) { s = s.Substring(0, s.Length - 1); Console.Write("\b \b"); } } while (k.Key != ConsoleKey.Enter); return s; }
    }
}