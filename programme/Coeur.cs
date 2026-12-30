// CoDOL Classic en français : le travail, sans la fenêtre.
// Créé par NeoZ. Ce fichier contient tout ce que le programme fait sur le PC et sur Internet.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace CodolFr
{
    /// <summary>Un message destiné au joueur.</summary>
    public class Probleme : Exception
    {
        public Probleme(string message) : base(message) { }
        public Probleme(string message, Exception cause) : base(message, cause) { }
    }
    /// <summary>Le jeu ou le lanceur est ouvert : il faut le fermer avant de continuer.</summary>
    public sealed class JeuOuvert : Probleme { public JeuOuvert() : base("Le jeu ou le lanceur est ouvert. Fermez-le, puis réessayez.") { } }
    /// <summary>Windows refuse l'écriture dans le dossier du jeu.</summary>
    public sealed class BesoinAdmin : Probleme { public BesoinAdmin(Exception cause) : base("Windows demande une autorisation pour écrire dans le dossier du jeu.", cause) { } }

    public static class Infos
    {
        public const string Version = "1.1.0";
        public const string Exe = "CoDOL-Classic-FR.exe";
        public const string Zip = "CoDOL-Classic-FR.zip";
        public const string Lanceur = "CODOLLauncher.exe";
        public const string Raccourci = "Call of Duty Online FR.lnk";
        public const string Depot = "https://github.com/isneoz1/CoDOL-Classic-FR";
        public const string PageOfficielle = "https://codol.kewkew.org/download";
        public const string Derniere = Depot + "/releases/latest";
        public const string Officiel = "https://codol.kewkew.org/api/v1/downloads/info";
        /// <summary>Les programmes du jeu, sans « .exe ».</summary>
        public static readonly string[] Programmes = { "CODOLLauncher", "LauncherHost", "codoMP_client_shipRetail" };
    }

    /// <summary>Les fichiers français, lus dans le zip du programme ou dans celui de la dernière version.</summary>
    public sealed class Paquet
    {
        // Seuls ces fichiers sont acceptés : des textes, des images et des pages d'interface, jamais un programme.
        static readonly Regex Permis = new Regex(@"^(TCLS/(config|ui)/\w{1,60}\.(ini|swf)|client_shipRetail/patch/\w{1,60}\.ff|main/downloaded_video/FR_\w{1,60}\.tga)$", RegexOptions.CultureInvariant);
        public static bool Accepte(string nom) { return Permis.IsMatch(nom); }
        public readonly string Version;
        public readonly SortedDictionary<string, byte[]> Fichiers = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);

        Paquet(string version) { Version = version; }

        public static Paquet Lire(Stream zip, string version)
        {
            Paquet p = new Paquet(version);
            using (ZipArchive z = new ZipArchive(zip, ZipArchiveMode.Read))
                foreach (ZipArchiveEntry e in z.Entries)
                {
                    if (!Permis.IsMatch(e.FullName) || e.Length > 256L << 20) continue;
                    using (Stream s = e.Open())
                    using (MemoryStream m = new MemoryStream((int)e.Length)) { s.CopyTo(m); p.Fichiers[e.FullName] = m.ToArray(); }
                }
            if (!p.Fichiers.ContainsKey(Jeu.Page) || !p.Fichiers.Keys.Any(k => k.EndsWith(".ff"))) throw new Probleme("Les fichiers français sont incomplets. Téléchargez à nouveau le programme.");
            return p;
        }

        public static Paquet Integre()
        {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("francais.zip"))
            {
                if (s == null) throw new Probleme("Les fichiers français sont absents du programme. Téléchargez-le à nouveau.");
                return Lire(s, Infos.Version);
            }
        }
    }

    public enum Etat { Absent, Ancien, AJour }

    /// <summary>Le dossier du jeu : reconnaître, installer, vérifier, retirer.</summary>
    public static class Jeu
    {
        public const string Page = "TCLS/ui/CODClient_fr.swf";
        const string PageIni = @"ui\CODClient_fr.swf";
        static readonly string[] Inis = { "TCLS/config/lang_en.ini", "TCLS/config/prompt_en.ini" };
        const string Garde = ".avant-francais";

        public static string Chemin(string jeu, string relatif) { return Path.Combine(jeu, relatif.Replace('/', '\\')); }

        public static bool EstJeu(string d)
        {
            try { return !string.IsNullOrEmpty(d) && File.Exists(Path.Combine(d, Infos.Lanceur)) && Directory.Exists(Path.Combine(d, "TCLS")); }
            catch (Exception) { return false; }
        }

        /// <summary>Accepte le dossier du jeu, son parent ou un de ses sous-dossiers.</summary>
        public static string Retrouver(string d)
        {
            if (string.IsNullOrEmpty(d)) return null;
            try
            {
                for (DirectoryInfo i = new DirectoryInfo(d); i != null; i = i.Parent) if (EstJeu(i.FullName)) return i.FullName;
                foreach (string s in Directory.GetDirectories(d))
                {
                    if (EstJeu(s)) return s;
                    try { foreach (string t in Directory.GetDirectories(s)) if (EstJeu(t)) return t; } catch (UnauthorizedAccessException) { } catch (IOException) { }
                }
            }
            catch (Exception) { }
            return null;
        }

        public static string Empreinte(byte[] b) { using (SHA256 h = SHA256.Create()) return Hexa(h.ComputeHash(b)); }
        public static string Empreinte(string fichier)
        {
            using (SHA256 h = SHA256.Create())
            using (FileStream s = new FileStream(fichier, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 1 << 20)) return Hexa(h.ComputeHash(s));
        }
        static string Hexa(byte[] b) { return string.Concat(b.Select(x => x.ToString("x2")).ToArray()); }

        static bool Pareil(string fichier, byte[] voulu)
        {
            FileInfo i = new FileInfo(fichier);
            return i.Exists && i.Length == voulu.Length && Empreinte(fichier) == Empreinte(voulu);
        }

        /// <summary>Les fichiers français présents dans le jeu, même ceux d'une ancienne version.</summary>
        static List<string> Presents(string jeu)
        {
            List<string> r = new List<string>();
            Action<string, string> cherche = (dossier, motif) =>
            {
                string d = Chemin(jeu, dossier);
                if (Directory.Exists(d)) foreach (string f in Directory.GetFiles(d, motif)) r.Add(dossier + "/" + Path.GetFileName(f));
            };
            cherche("client_shipRetail/patch", "codol_000_fr_*.ff"); cherche("client_shipRetail/patch", "codol_english_fr.ff"); cherche("main/downloaded_video", "FR_Tutorial_*.tga"); cherche("TCLS/ui", "CODClient_fr.swf");
            foreach (string i in Inis) if (EstFrancais(Chemin(jeu, i))) r.Add(i);
            return r;
        }

        static bool EstFrancais(string ini)
        {
            try { return File.Exists(ini) && Regex.IsMatch(File.ReadAllText(ini, Encoding.UTF8), "[éèêàçù]"); }
            catch (IOException) { return false; }
        }

        /// <summary>Le numéro écrit en tête du fichier de textes du lanceur, ou null.</summary>
        public static string VersionEnPlace(string jeu)
        {
            try { Match m = Regex.Match(File.ReadAllText(Chemin(jeu, Inis[0]), Encoding.UTF8), @"^# Version (\d+\.\d+\.\d+)", RegexOptions.Multiline); return m.Success ? m.Groups[1].Value : null; }
            catch (Exception) { return null; }
        }

        /// <summary>Tous les fichiers sont là, sans comparer leur contenu.</summary>
        public static bool Complet(string jeu, Paquet p)
        {
            foreach (string f in p.Fichiers.Keys) { FileInfo i = new FileInfo(Chemin(jeu, f)); if (!i.Exists || i.Length == 0) return false; }
            return IniRegle(jeu);
        }

        public static Etat Etat(string jeu, Paquet p)
        {
            List<string> la = Presents(jeu);
            if (la.Count == 0) return CodolFr.Etat.Absent;
            foreach (KeyValuePair<string, byte[]> f in p.Fichiers) if (!Pareil(Chemin(jeu, f.Key), f.Value)) return CodolFr.Etat.Ancien;
            if (la.Any(x => !p.Fichiers.ContainsKey(x)) || !IniRegle(jeu)) return CodolFr.Etat.Ancien;
            return CodolFr.Etat.AJour;
        }

        /// <summary>Compare les fichiers en place avec les empreintes publiées sur GitHub.</summary>
        public static bool Conforme(string jeu, IDictionary<string, string> empreintes)
        {
            List<KeyValuePair<string, string>> l = empreintes.Where(x => Paquet.Accepte(x.Key)).ToList();
            foreach (KeyValuePair<string, string> f in l)
            {
                string c = Chemin(jeu, f.Key);
                if (!File.Exists(c) || Empreinte(c) != f.Value) return false;
            }
            return l.Count > 0 && Presents(jeu).All(empreintes.ContainsKey) && IniRegle(jeu);
        }

        // ------------------------------------------------------------ installer
        public static void Installer(string jeu, Paquet p, Action<double, string> suivi)
        {
            if (!EstJeu(jeu)) throw new Probleme("Ce dossier ne contient pas le jeu (" + Infos.Lanceur + ").");
            if (Programmes.Ouverts(jeu).Count > 0) throw new JeuOuvert();
            double total = p.Fichiers.Sum(f => (double)f.Value.Length), fait = 0;
            List<KeyValuePair<string, string>> prets = new List<KeyValuePair<string, string>>();
            try
            {
                foreach (KeyValuePair<string, byte[]> f in p.Fichiers)
                {
                    suivi(fait / total * .9, "Copie des fichiers français");
                    string but = Chemin(jeu, f.Key);
                    if (!Pareil(but, f.Value))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(but));
                        string neuf = but + ".nouveau"; prets.Add(new KeyValuePair<string, string>(neuf, but));
                        File.WriteAllBytes(neuf, f.Value);
                        if (!Pareil(neuf, f.Value)) throw new Probleme("Un fichier a été mal copié. Vérifiez la place libre sur le disque, puis réessayez.");
                    }
                    fait += f.Value.Length;
                }
                suivi(.92, "Mise en place");
                foreach (string i in Inis)                                   // un fichier officiel du même nom est gardé de côté
                {
                    string c = Chemin(jeu, i);
                    if (p.Fichiers.ContainsKey(i) && File.Exists(c) && !EstFrancais(c)) File.Copy(c, c + Garde, true);
                }
                foreach (KeyValuePair<string, string> m in prets) Remplacer(m.Key, m.Value);
                foreach (string vieux in Presents(jeu)) if (!p.Fichiers.ContainsKey(vieux)) File.Delete(Chemin(jeu, vieux));
                ReglerIni(jeu, true);                                        // en dernier : le lanceur ne vise jamais un fichier absent
                suivi(.97, "Vérification");
                if (Etat(jeu, p) != CodolFr.Etat.AJour) throw new Probleme("L'installation est incomplète. Votre antivirus a peut-être retiré un fichier : réessayez.");
                suivi(1, "Terminé");
            }
            catch (UnauthorizedAccessException e) { throw new BesoinAdmin(e); }
            catch (IOException e) { throw new Probleme("Windows n'a pas pu écrire dans le dossier du jeu.\n" + e.Message, e); }
            finally { foreach (KeyValuePair<string, string> m in prets) try { if (File.Exists(m.Key)) File.Delete(m.Key); } catch (Exception) { } }
        }

        public static void Retirer(string jeu)
        {
            if (Programmes.Ouverts(jeu).Count > 0) throw new JeuOuvert();
            try
            {
                ReglerIni(jeu, false);
                foreach (string f in Presents(jeu)) File.Delete(Chemin(jeu, f));
                foreach (string i in Inis)
                {
                    string c = Chemin(jeu, i);
                    if (File.Exists(c + Garde)) Remplacer(c + Garde, c);
                }
            }
            catch (UnauthorizedAccessException e) { throw new BesoinAdmin(e); }
            catch (IOException e) { throw new Probleme("Windows n'a pas pu retirer un fichier.\n" + e.Message, e); }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool MoveFileEx(string de, string vers, int options);
        static void Remplacer(string de, string vers)
        {
            if (File.Exists(vers) && (File.GetAttributes(vers) & FileAttributes.ReadOnly) != 0) File.SetAttributes(vers, FileAttributes.Normal);
            for (int essai = 0; ; essai++)
            {
                if (MoveFileEx(de, vers, 1 | 8)) return;                    // remplace d'un seul coup
                int code = Marshal.GetLastWin32Error();
                if (essai < 15 && (code == 32 || code == 33 || code == 5)) { Thread.Sleep(200); continue; }   // antivirus en train de lire
                if (code == 5) throw new UnauthorizedAccessException("Accès refusé : " + vers);
                throw new IOException(new System.ComponentModel.Win32Exception(code).Message + " (" + Path.GetFileName(vers) + ")");
            }
        }

        // ------------------------------------------------------------ launcher.ini : deux lignes ajoutées, le reste est conservé
        static readonly Encoding Brut = Encoding.GetEncoding(28591);         // chaque octet est rendu tel quel
        static string Ini(string jeu) { return Path.Combine(jeu, "TCLS", "launcher.ini"); }

        public static bool IniRegle(string jeu)
        {
            string f = Ini(jeu); if (!File.Exists(f)) return false;
            string t = File.ReadAllText(f, Brut);
            return t == TexteIni(t, true);
        }

        public static void ReglerIni(string jeu, bool francais)
        {
            string f = Ini(jeu), avant = File.Exists(f) ? File.ReadAllText(f, Brut) : "[server]\r\nurl=https://codol.kewkew.org\r\n", apres = TexteIni(avant, francais);
            if (File.Exists(f) && apres == avant) return;
            string neuf = f + ".nouveau"; File.WriteAllText(neuf, apres, Brut); Remplacer(neuf, f);
        }

        public static string TexteIni(string t, bool francais)
        {
            string nl = t.Contains("\r\n") || !t.Contains("\n") ? "\r\n" : "\n";
            List<string> l = t.Replace("\r\n", "\n").Split('\n').ToList();
            int debut = l.FindIndex(x => x.Trim().Equals("[launcher]", StringComparison.OrdinalIgnoreCase));
            if (!francais)
            {
                if (debut < 0) return t;
                int f = Fin(l, debut);
                for (int i = f - 1; i > debut; i--) if (Regex.IsMatch(l[i], @"^\s*swf_(en|zh)\s*=.*CODClient_fr\.swf\s*$", RegexOptions.IgnoreCase)) l.RemoveAt(i);
                f = Fin(l, debut);
                if (l.Skip(debut + 1).Take(f - debut - 1).All(x => x.Trim() == ""))      // section vide : retirée
                {
                    l.RemoveRange(debut, f - debut);
                    while (l.Count > 1 && l[l.Count - 1].Trim() == "" && l[l.Count - 2].Trim() == "") l.RemoveAt(l.Count - 1);
                }
                return string.Join(nl, l.ToArray());
            }
            if (debut < 0)
            {
                while (l.Count > 0 && l[l.Count - 1].Trim() == "") l.RemoveAt(l.Count - 1);
                if (l.Count > 0) l.Add("");
                l.Add("[launcher]"); debut = l.Count - 1; l.Add("");
            }
            foreach (string cle in new[] { "swf_en", "swf_zh" })
            {
                int f = Fin(l, debut), i = -1;
                for (int k = debut + 1; k < f; k++) if (Regex.IsMatch(l[k], @"^\s*" + cle + @"\s*=", RegexOptions.IgnoreCase)) { i = k; break; }
                string ligne = cle + "=" + PageIni;
                if (i >= 0) { if (l[i].Trim() != ligne) l[i] = ligne; }
                else { while (f > debut + 1 && l[f - 1].Trim() == "") f--; l.Insert(f, ligne); }
            }
            return string.Join(nl, l.ToArray());
        }
        static int Fin(List<string> l, int debut)
        {
            for (int i = debut + 1; i < l.Count; i++) if (l[i].TrimStart().StartsWith("[")) return i;
            return l.Count;
        }
    }

    /// <summary>Le jeu et le lanceur en cours d'exécution.</summary>
    public static class Programmes
    {
        [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr OpenProcess(int droits, bool herite, int id);
        [DllImport("kernel32.dll", SetLastError = true)] static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool QueryFullProcessImageName(IntPtr h, int mode, StringBuilder nom, ref int taille);

        public static string CheminDe(int id)
        {
            IntPtr h = OpenProcess(0x1000, false, id); if (h == IntPtr.Zero) return null;
            try { StringBuilder s = new StringBuilder(2048); int n = s.Capacity; return QueryFullProcessImageName(h, 0, s, ref n) ? s.ToString() : null; }
            finally { CloseHandle(h); }
        }

        /// <summary>Tous les programmes du jeu ouverts ; seulement ceux de ce dossier si on en donne un.</summary>
        public static List<Process> Ouverts(string jeu)
        {
            List<Process> r = new List<Process>();
            foreach (string n in Infos.Programmes)
                foreach (Process p in Process.GetProcessesByName(n))
                {
                    string c = CheminDe(p.Id);
                    if (jeu == null || c == null || c.StartsWith(jeu.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase)) r.Add(p); else p.Dispose();
                }
            return r;
        }

        /// <summary>Demande la fermeture, puis l'impose au bout de quelques secondes.</summary>
        public static void Fermer(string jeu)
        {
            foreach (Process p in Ouverts(jeu)) try { p.CloseMainWindow(); } catch (Exception) { }
            for (int i = 0; i < 25 && Ouverts(jeu).Count > 0; i++) Thread.Sleep(200);
            foreach (Process p in Ouverts(jeu)) try { if (CheminDe(p.Id) != null) { p.Kill(); p.WaitForExit(5000); } } catch (Exception) { }   // jamais un programme dont on ignore le dossier
            if (Ouverts(jeu).Count > 0) throw new JeuOuvert();
        }

        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int mode);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        /// <summary>Ramène devant la fenêtre du jeu ou du lanceur déjà ouvert.</summary>
        public static void PremierPlan(string jeu)
        {
            foreach (Process p in Ouverts(jeu).OrderByDescending(x => x.ProcessName.StartsWith("codoMP", StringComparison.OrdinalIgnoreCase)))
                if (p.MainWindowHandle != IntPtr.Zero) { if (IsIconic(p.MainWindowHandle)) ShowWindow(p.MainWindowHandle, 9); SetForegroundWindow(p.MainWindowHandle); return; }
        }

        public static bool EstAdmin() { using (WindowsIdentity i = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(i).IsInRole(WindowsBuiltInRole.Administrator); }

        /// <summary>Ouvre le lanceur officiel, sans lui transmettre de droits d'administrateur.</summary>
        public static void Jouer(string jeu)
        {
            string exe = Path.Combine(jeu, Infos.Lanceur);
            if (EstAdmin()) Process.Start("explorer.exe", "\"" + exe + "\"");
            else Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = jeu, UseShellExecute = true });
        }
    }

    /// <summary>Raccourcis Windows (.lnk).</summary>
    public static class Raccourcis
    {
        [ComImport, Guid("00021401-0000-0000-C000-000000000046")] class ShellLink { }
        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
        interface IShellLinkW
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder f, int n, IntPtr d, int options);
            void GetIDList(out IntPtr l); void SetIDList(IntPtr l);
            void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string s);
            void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string s);
            void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n); void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string s);
            void GetHotkey(out short k); void SetHotkey(short k); void GetShowCmd(out int c); void SetShowCmd(int c);
            void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder s, int n, out int i); void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string s, int i);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string s, int r); void Resolve(IntPtr h, int options); void SetPath([MarshalAs(UnmanagedType.LPWStr)] string s);
        }
        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("0000010b-0000-0000-C000-000000000046")]
        interface IPersistFile
        {
            void GetClassID(out Guid g); [PreserveSig] int IsDirty(); void Load([MarshalAs(UnmanagedType.LPWStr)] string f, int mode);
            void Save([MarshalAs(UnmanagedType.LPWStr)] string f, [MarshalAs(UnmanagedType.Bool)] bool garde); void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string f); void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string f);
        }

        public static void Creer(string lnk, string cible, string arguments, string dossier, string icone, string description)
        {
            object o = new ShellLink();
            try
            {
                IShellLinkW s = (IShellLinkW)o; s.SetPath(cible); s.SetArguments(arguments); s.SetWorkingDirectory(dossier); s.SetIconLocation(icone, 0); s.SetDescription(description);
                ((IPersistFile)o).Save(lnk, true);
            }
            finally { Marshal.FinalReleaseComObject(o); }
        }

        public static string Cible(string lnk)
        {
            object o = null;
            try
            {
                o = new ShellLink(); ((IPersistFile)o).Load(lnk, 0);
                StringBuilder s = new StringBuilder(1024); ((IShellLinkW)o).GetPath(s, s.Capacity, IntPtr.Zero, 4); return s.ToString();
            }
            catch (Exception) { return null; }
            finally { if (o != null) Marshal.FinalReleaseComObject(o); }
        }

        public static string SurLeBureau { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Infos.Raccourci); } }
    }

    /// <summary>Retrouve le jeu sur le PC.</summary>
    public static class Recherche
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
        struct Trouve
        {
            public uint attributs; public long cree, lu, ecrit; public uint tailleH, tailleL, etiquette, reserve;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string nom;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 14)] public string court;
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "FindFirstFileExW")] static extern IntPtr Premier(string motif, int niveau, out Trouve t, int genre, IntPtr filtre, int options);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "FindNextFileW")] static extern bool Suivant(IntPtr h, out Trouve t);
        [DllImport("kernel32.dll")] static extern bool FindClose(IntPtr h);
        [DllImport("shell32.dll")] static extern int SHGetKnownFolderPath([MarshalAs(UnmanagedType.LPStruct)] Guid id, int options, IntPtr jeton, out IntPtr chemin);

        public static string Telechargements()
        {
            IntPtr p;
            if (SHGetKnownFolderPath(new Guid("374DE290-123F-4565-9164-39C4925E467B"), 0, IntPtr.Zero, out p) == 0) try { return Marshal.PtrToStringUni(p); } finally { Marshal.FreeCoTaskMem(p); }
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        }

        static string Special(Environment.SpecialFolder f) { return Environment.GetFolderPath(f); }

        /// <summary>D'abord les endroits probables : immédiat.</summary>
        public static List<string> Rapide(string ici)
        {
            List<string> r = new List<string>();
            Action<string> note = d => { if (d != null && !r.Contains(d, StringComparer.OrdinalIgnoreCase)) r.Add(d); };
            note(Jeu.Retrouver(ici));
            foreach (Process p in Programmes.Ouverts(null)) { string c = Programmes.CheminDe(p.Id); if (c != null) note(Jeu.Retrouver(Path.GetDirectoryName(c))); p.Dispose(); }
            string epingles = Path.Combine(Special(Environment.SpecialFolder.ApplicationData), @"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar");
            foreach (string d in new[] { Special(Environment.SpecialFolder.DesktopDirectory), Special(Environment.SpecialFolder.CommonDesktopDirectory), Special(Environment.SpecialFolder.StartMenu), Special(Environment.SpecialFolder.CommonStartMenu), epingles })
                try
                {
                    if (!Directory.Exists(d)) continue;
                    foreach (string l in Directory.GetFiles(d, "*.lnk", d.EndsWith("Menu", StringComparison.OrdinalIgnoreCase) || d == Special(Environment.SpecialFolder.StartMenu) || d == Special(Environment.SpecialFolder.CommonStartMenu) ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly))
                    {
                        string c = Raccourcis.Cible(l);
                        if (!string.IsNullOrEmpty(c) && (c.EndsWith(Infos.Lanceur, StringComparison.OrdinalIgnoreCase) || c.EndsWith(Infos.Exe, StringComparison.OrdinalIgnoreCase))) note(Jeu.EstJeu(Path.GetDirectoryName(c)) ? Path.GetDirectoryName(c) : null);
                    }
                }
                catch (Exception) { }
            return r;
        }

        static readonly HashSet<string> Ignores = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Windows", "Windows.old", "ProgramData", "System Volume Information", "Recovery", "node_modules", ".git", "WinSxS", "WindowsApps", "Packages", "INetCache", "site-packages", "__pycache__", "PerfLogs", "MSOCache", "Temp" };

        /// <summary>Puis tous les disques, du moins profond au plus profond.</summary>
        public static List<string> Complete(CancellationToken stop, Action<string> suivi)
        {
            List<string> r = new List<string>(); object verrou = new object(); List<Thread> fils = new List<Thread>(); DateTime fin = DateTime.UtcNow.AddSeconds(75); DateTime trouve = DateTime.MaxValue;
            foreach (DriveInfo d in DriveInfo.GetDrives())
            {
                try { if ((d.DriveType != DriveType.Fixed && d.DriveType != DriveType.Removable) || !d.IsReady) continue; } catch (Exception) { continue; }
                string racine = d.RootDirectory.FullName;
                Thread f = new Thread(() =>
                {
                    Queue<KeyValuePair<string, int>> file = new Queue<KeyValuePair<string, int>>(); file.Enqueue(new KeyValuePair<string, int>(racine, 0)); int n = 0;
                    while (file.Count > 0 && !stop.IsCancellationRequested && DateTime.UtcNow < fin)
                    {
                        lock (verrou) if (trouve != DateTime.MaxValue && DateTime.UtcNow > trouve.AddSeconds(2)) return;
                        KeyValuePair<string, int> c = file.Dequeue(); if (++n % 200 == 0) suivi(c.Key);
                        Trouve t; IntPtr h = Premier(Path.Combine(c.Key, "*"), 1, out t, 0, IntPtr.Zero, 2); if (h == new IntPtr(-1)) continue;
                        try
                        {
                            do
                            {
                                if ((t.attributs & 16) == 0)
                                {
                                    if (t.nom.Equals(Infos.Lanceur, StringComparison.OrdinalIgnoreCase) && Jeu.EstJeu(c.Key)) lock (verrou) { r.Add(c.Key.TrimEnd('\\')); if (trouve == DateTime.MaxValue) trouve = DateTime.UtcNow; }
                                    continue;
                                }
                                if (t.nom == "." || t.nom == ".." || t.nom.StartsWith("$") || c.Value >= 9 || Ignores.Contains(t.nom)) continue;
                                if ((t.attributs & 1024) != 0 && (t.etiquette == 0xA0000003 || t.etiquette == 0xA000000C)) continue;       // jonctions et liens : déjà vus ailleurs
                                file.Enqueue(new KeyValuePair<string, int>(Path.Combine(c.Key, t.nom), c.Value + 1));
                            } while (Suivant(h, out t));
                        }
                        finally { FindClose(h); }
                    }
                });
                f.IsBackground = true; f.Priority = ThreadPriority.BelowNormal; f.Start(); fils.Add(f);
            }
            foreach (Thread f in fils) f.Join();
            return r;
        }

        /// <summary>Le dossier proposé à un nouveau joueur : court et sans accent.</summary>
        public static string Conseil(long besoin)
        {
            string systeme = Path.GetPathRoot(Environment.SystemDirectory);
            List<DriveInfo> l = new List<DriveInfo>();
            foreach (DriveInfo d in DriveInfo.GetDrives()) try { if (d.DriveType == DriveType.Fixed && d.IsReady) l.Add(d); } catch (Exception) { }
            DriveInfo c = l.FirstOrDefault(d => d.Name.Equals(systeme, StringComparison.OrdinalIgnoreCase) && d.AvailableFreeSpace > besoin * 2) ?? l.OrderByDescending(d => d.AvailableFreeSpace).FirstOrDefault();
            string b = Path.Combine(c == null ? systeme : c.Name, "Jeux", "CoDOL"), r = b;
            for (int i = 2; Directory.Exists(r) && Directory.EnumerateFileSystemEntries(r).Any(); i++) r = b + "-" + i;
            return r;
        }
        public static long Libre(string dossier) { try { return new DriveInfo(Path.GetPathRoot(Path.GetFullPath(dossier))).AvailableFreeSpace; } catch (Exception) { return -1; } }
    }

    /// <summary>Ce que le site officiel annonce sur son lanceur.</summary>
    public sealed class LanceurOfficiel { public string Nom, Empreinte, Version; public long Taille, TailleJeu; }

    /// <summary>Internet : la dernière version du français sur GitHub, et l'empreinte du lanceur officiel. Rien d'autre, et rien n'est envoyé.</summary>
    public static class Internet
    {
        static HttpWebRequest Demande(string url, int delai)
        {
            ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;             // TLS 1.2
            HttpWebRequest r = (HttpWebRequest)WebRequest.Create(url); r.UserAgent = "Installeur/1.0"; r.Timeout = delai; r.ReadWriteTimeout = Math.Max(delai, 15000); r.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate; return r;
        }
        static string Texte(string url, int delai)
        {
            using (WebResponse r = Demande(url, delai).GetResponse())
            using (StreamReader s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) { char[] c = new char[1 << 18]; return new string(c, 0, s.ReadBlock(c, 0, c.Length)); }
        }

        /// <summary>Le numéro de la dernière version publiée, ou null sans Internet.</summary>
        public static string DerniereVersion(int delai)
        {
            try
            {
                HttpWebRequest q = Demande(Infos.Derniere, delai); q.AllowAutoRedirect = false; q.Method = "HEAD";
                using (HttpWebResponse r = (HttpWebResponse)q.GetResponse())
                {
                    Match m = Regex.Match(r.Headers["Location"] ?? "", @"/tag/v(\d+\.\d+\.\d+)$");
                    return m.Success ? m.Groups[1].Value : null;
                }
            }
            catch (Exception) { return null; }
        }
        public static bool PlusRecente(string a, string b) { Version x, y; return System.Version.TryParse(a ?? "", out x) && System.Version.TryParse(b, out y) && x > y; }
        static string Fichier(string version, string nom) { return Regex.Replace(Infos.Derniere, "/latest$", "") + "/download/v" + version + "/" + nom; }

        public static Dictionary<string, string> Empreintes(string version, int delai)
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match m in Regex.Matches(Texte(Fichier(version, "SHA256SUMS.txt"), delai), @"(?m)^([0-9a-f]{64})  (\S+)\r?$")) d[m.Groups[2].Value] = m.Groups[1].Value;
            return d;
        }

        /// <summary>Télécharge le zip français et le refuse si son empreinte n'est pas celle publiée.</summary>
        public static Paquet Telecharger(string version, IDictionary<string, string> empreintes, Action<double> suivi)
        {
            string voulu; if (!empreintes.TryGetValue(Infos.Zip, out voulu)) throw new Probleme("La nouvelle version n'est pas encore complète sur GitHub.");
            using (MemoryStream m = new MemoryStream())
            {
                using (WebResponse r = Demande(Fichier(version, Infos.Zip), 15000).GetResponse())
                using (Stream s = r.GetResponseStream())
                {
                    byte[] b = new byte[1 << 16]; int n; long total = r.ContentLength;
                    while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > 400L << 20) throw new Probleme("Téléchargement anormal : arrêté."); if (total > 0) suivi((double)m.Length / total); }
                }
                byte[] z = m.ToArray();
                if (Jeu.Empreinte(z) != voulu) throw new Probleme("Le téléchargement est abîmé. Réessayez dans un instant.");
                return Paquet.Lire(new MemoryStream(z), version);
            }
        }

        public static LanceurOfficiel Officiel(int delai)
        {
            string t = Texte(Infos.Officiel, delai); Func<string, string> v = c => { Match m = Regex.Match(t, "\"" + c + "\"\\s*:\\s*(?:\"([^\"]*)\"|(\\d+))"); return m.Success ? m.Groups[1].Value + m.Groups[2].Value : ""; };
            LanceurOfficiel o = new LanceurOfficiel { Nom = v("filename"), Empreinte = v("sha256").ToLowerInvariant(), Version = v("version") };
            long.TryParse(v("size"), out o.Taille); long.TryParse(v("game_size"), out o.TailleJeu);
            if (!Regex.IsMatch(o.Empreinte, "^[0-9a-f]{64}$") || o.Taille <= 0) throw new Probleme("Le site officiel n'indique pas de lanceur à télécharger pour le moment.");
            return o;
        }
    }

    /// <summary>Installe le lanceur officiel téléchargé par le joueur.</summary>
    public static class NouveauJoueur
    {
        /// <summary>Le zip officiel terminé, ou null s'il n'est pas encore arrivé. Le nom peut porter « (1) ».</summary>
        public static string ZipArrive(IEnumerable<string> dossiers, LanceurOfficiel o)
        {
            foreach (string d in dossiers)
            {
                string[] l; try { l = Directory.GetFiles(d, "*.zip"); } catch (Exception) { continue; }
                foreach (string f in l.OrderByDescending(x => File.GetLastWriteTimeUtc(x)))
                    try
                    {
                        if (new FileInfo(f).Length != o.Taille) continue;
                        using (new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read)) { }
                        if (Jeu.Empreinte(f) == o.Empreinte) return f;
                    }
                    catch (Exception) { }
            }
            return null;
        }

        /// <summary>La taille du téléchargement en cours dans le navigateur, ou -1.</summary>
        public static long EnCours(IEnumerable<string> dossiers, LanceurOfficiel o)
        {
            long r = -1;
            foreach (string d in dossiers)
                try
                {
                    foreach (string f in Directory.GetFiles(d))
                    {
                        string x = Path.GetExtension(f).ToLowerInvariant();
                        if (x != ".crdownload" && x != ".part" && x != ".partial" && x != ".opdownload") continue;
                        FileInfo i = new FileInfo(f); if (i.Length <= o.Taille && DateTime.UtcNow - i.LastWriteTimeUtc < TimeSpan.FromMinutes(2)) r = Math.Max(r, i.Length);
                    }
                }
                catch (Exception) { }
            return r;
        }

        public static void Extraire(string zip, LanceurOfficiel o, string dossier, Action<double, string> suivi)
        {
            suivi(0, "Vérification du lanceur officiel");
            if (Jeu.Empreinte(zip) != o.Empreinte) throw new Probleme("Ce fichier n'est pas la dernière version du lanceur officiel. Téléchargez-le à nouveau sur le site.");
            long libre = Recherche.Libre(dossier), besoin = o.TailleJeu + (1L << 30);
            if (libre >= 0 && libre < besoin) throw new Probleme("Il faut " + Go(besoin) + " libres sur ce disque, et il en reste " + Go(libre) + ". Libérez de la place ou choisissez un autre dossier.");
            try
            {
                using (ZipArchive z = ZipFile.OpenRead(zip))
                {
                    ZipArchiveEntry l = z.Entries.Where(e => e.Name.Equals(Infos.Lanceur, StringComparison.OrdinalIgnoreCase)).OrderBy(e => e.FullName.Length).FirstOrDefault();
                    if (l == null) throw new Probleme("Le lanceur officiel n'est pas dans ce fichier.");
                    string prefixe = l.FullName.Substring(0, l.FullName.Length - l.Name.Length), racine = Path.GetFullPath(dossier).TrimEnd('\\') + "\\";
                    List<ZipArchiveEntry> tout = z.Entries.Where(e => e.FullName.StartsWith(prefixe, StringComparison.Ordinal)).ToList(); double total = Math.Max(1, tout.Sum(e => (double)e.Length)), fait = 0; byte[] b = new byte[1 << 17];
                    Directory.CreateDirectory(racine);
                    foreach (ZipArchiveEntry e in tout)
                    {
                        string but = Path.GetFullPath(racine + e.FullName.Substring(prefixe.Length).Replace('/', '\\'));
                        if (!but.StartsWith(racine, StringComparison.OrdinalIgnoreCase)) throw new Probleme("Le fichier téléchargé est anormal : installation arrêtée.");
                        if (e.FullName.EndsWith("/")) { Directory.CreateDirectory(but); continue; }
                        Directory.CreateDirectory(Path.GetDirectoryName(but));
                        using (Stream s = e.Open())
                        using (FileStream f = new FileStream(but, FileMode.Create, FileAccess.Write)) { int n; while ((n = s.Read(b, 0, b.Length)) > 0) { f.Write(b, 0, n); fait += n; suivi(fait / total, "Installation du lanceur officiel"); } }
                        File.SetLastWriteTime(but, e.LastWriteTime.LocalDateTime);
                    }
                }
                if (!Jeu.EstJeu(dossier)) throw new Probleme("Le lanceur a été bloqué pendant son installation, sans doute par l'antivirus. Autorisez-le, puis réessayez.");
            }
            catch (UnauthorizedAccessException e) { throw new BesoinAdmin(e); }
            catch (InvalidDataException e) { throw new Probleme("Le fichier téléchargé est abîmé. Téléchargez-le à nouveau.", e); }
            catch (IOException e) { throw new Probleme("Windows n'a pas pu créer les fichiers du jeu.\n" + e.Message, e); }
        }
        public static string Go(long octets) { return (octets / 1073741824.0).ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("fr-FR")) + "\u00A0Go"; }
    }
}
