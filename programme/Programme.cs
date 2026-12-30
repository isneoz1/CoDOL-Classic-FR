// CoDOL Classic en français : la fenêtre et le déroulement.
// Créé par NeoZ. Le travail sur les fichiers et sur Internet est dans Coeur.cs.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using System.Windows.Threading;

[assembly: AssemblyTitle("CoDOL Classic en français")]
[assembly: AssemblyDescription("Met CoDOL Classic en français, puis ouvre le jeu")]
[assembly: AssemblyCompany("NeoZ")]
[assembly: AssemblyProduct("CoDOL Classic en français")]
[assembly: AssemblyCopyright("Créé par NeoZ")]
[assembly: AssemblyVersion(CodolFr.Infos.Version + ".0")]
[assembly: AssemblyFileVersion(CodolFr.Infos.Version + ".0")]
[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]

namespace CodolFr
{
    /// <summary>Ce qui est écrit après le nom du programme. Le raccourci du Bureau utilise « --jouer ».</summary>
    public sealed class Options
    {
        public bool Jouer, Silencieux, Installer, Retirer; public string Dossier, Captures;
        public static Options Lire(string[] a)
        {
            Options o = new Options();
            for (int i = 0; i < a.Length; i++)
                switch (a[i].ToLowerInvariant())
                {
                    case "--jouer": o.Jouer = true; break;
                    case "--silencieux": o.Silencieux = true; break;
                    case "--installer": o.Installer = true; break;
                    case "--retirer": o.Retirer = true; break;
                    case "--dossier": if (i + 1 < a.Length) o.Dossier = a[++i].TrimEnd('\\', '"'); break;
                }
            return o;
        }
    }

    public static class Programme
    {
        public static readonly string Moi = Assembly.GetExecutingAssembly().Location;

        [STAThread]
        public static int Main(string[] args)
        {
            Options o = Options.Lire(args);
            if (o.Silencieux) return Silencieux(o);
            bool premier;
            string nom = @"Local\CoDOL-Classic-FR";
            using (Mutex seul = new Mutex(true, nom, out premier))
            {
                if (!premier && o.Captures == null) { Reveiller(); return 0; }
                Application app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                Fenetre f = new Fenetre(o, app);
                app.DispatcherUnhandledException += (s, e) => { e.Handled = true; f.Erreur(e.Exception, null); };
                app.Startup += (s, e) => f.Demarrer();
                return app.Run();
            }
        }

        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        /// <summary>Le programme est déjà ouvert : sa fenêtre revient devant.</summary>
        static void Reveiller()
        {
            using (Process moi = Process.GetCurrentProcess())
                foreach (Process p in Process.GetProcessesByName(moi.ProcessName)) if (p.Id != moi.Id && p.MainWindowHandle != IntPtr.Zero) { SetForegroundWindow(p.MainWindowHandle); return; }
        }

        /// <summary>Sans fenêtre. 0 : réussi, 1 : échec, 2 : jeu ouvert, 3 : droits insuffisants.</summary>
        static int Silencieux(Options o)
        {
            try
            {
                string jeu = Jeu.Retrouver(o.Dossier ?? Path.GetDirectoryName(Moi)); if (jeu == null) return 1;
                if (o.Retirer) { Jeu.Retirer(jeu); return 0; }
                if (!o.Installer) return 1;
                Francais f = new Francais(); f.Renseigner(4000);
                Jeu.Installer(jeu, f.Preparer(x => { }), (x, t) => { }); Copier(jeu); return 0;
            }
            catch (JeuOuvert) { return 2; }
            catch (BesoinAdmin) { return 3; }
            catch (Exception) { return 1; }
        }

        /// <summary>Recommence l'opération avec l'accord de l'administrateur, quand Windows protège le dossier du jeu.</summary>
        public static void AvecAccord(string arguments)
        {
            int code;
            try { using (Process p = Process.Start(new ProcessStartInfo(Moi, arguments) { Verb = "runas", UseShellExecute = true })) { p.WaitForExit(); code = p.ExitCode; } }
            catch (Win32Exception e)
            {
                if (e.NativeErrorCode == 1223) throw new Probleme("Windows protège ce dossier et a besoin de votre accord. Réessayez, puis cliquez sur « Oui ».", e);
                throw;
            }
            if (code == 2) throw new JeuOuvert();
            if (code != 0) throw new Probleme("Windows refuse l'écriture dans le dossier du jeu, même avec votre accord. Vérifiez qu'il n'est pas en lecture seule ou bloqué par l'antivirus.");
        }

        /// <summary>Range le programme à côté du jeu : le raccourci du Bureau l'ouvre à chaque partie.</summary>
        public static void Copier(string jeu)
        {
            string la = Path.Combine(jeu, Infos.Exe);
            if (string.Equals(Path.GetFullPath(Moi), Path.GetFullPath(la), StringComparison.OrdinalIgnoreCase)) return;
            byte[] b = File.ReadAllBytes(Moi);
            if (File.Exists(la) && new FileInfo(la).Length == b.Length && Jeu.Empreinte(la) == Jeu.Empreinte(b)) return;
            try { File.WriteAllBytes(la, b); }
            catch (UnauthorizedAccessException e) { throw new BesoinAdmin(e); }
        }
    }

    /// <summary>Quelle version française installer : celle du programme, ou une plus récente publiée sur GitHub.</summary>
    public sealed class Francais
    {
        readonly Lazy<Paquet> integre = new Lazy<Paquet>(Paquet.Integre);
        string plusRecente; Dictionary<string, string> empreintes; Paquet telecharge;

        public string Version { get { return plusRecente ?? Infos.Version; } }

        public void Renseigner(int delai)
        {
            try
            {
                string v = Internet.DerniereVersion(delai);
                if (!Internet.PlusRecente(v, Infos.Version)) return;
                Dictionary<string, string> e = Internet.Empreintes(v, delai);
                if (e.ContainsKey(Infos.Zip) && e.ContainsKey(Jeu.Page)) { empreintes = e; plusRecente = v; }
            }
            catch (Exception) { }                                            // sans Internet, la version du programme suffit
        }

        public Etat Etat(string jeu)
        {
            if (plusRecente != null) return Jeu.Conforme(jeu, empreintes) ? CodolFr.Etat.AJour : Jeu.Etat(jeu, integre.Value) == CodolFr.Etat.Absent ? CodolFr.Etat.Absent : CodolFr.Etat.Ancien;
            if (Internet.PlusRecente(Jeu.VersionEnPlace(jeu), Infos.Version) && Jeu.Complet(jeu, integre.Value)) return CodolFr.Etat.AJour;   // déjà plus récent : on n'y touche pas
            return Jeu.Etat(jeu, integre.Value);
        }

        public Paquet Preparer(Action<double> suivi)
        {
            if (plusRecente == null) return integre.Value;
            try { return telecharge ?? (telecharge = Internet.Telecharger(plusRecente, empreintes, suivi)); }
            catch (Exception) { plusRecente = null; return integre.Value; }  // téléchargement impossible : la version du programme prend le relais
        }
    }

    /// <summary>La fenêtre : une étape à la fois, toujours avec un seul gros bouton.</summary>
    public sealed class Fenetre
    {
        readonly Window w; readonly Options o; readonly Application app; readonly Francais francais = new Francais(); readonly CancellationTokenSource stop = new CancellationTokenSource();
        Task enLigne; string jeu, etape = "", detail = ""; bool occupe, nouveau; Action encore; string zipChoisi;

        T Le<T>(string nom) where T : class { return (T)w.FindName(nom); }
        TextBlock Texte(string nom) { return Le<TextBlock>(nom); }
        void Clic(string nom, Action quoi) { Le<Button>(nom).Click += (s, e) => quoi(); }

        public Fenetre(Options options, Application application)
        {
            o = options; app = application;
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("Fenetre.xaml")) w = (Window)XamlReader.Load(s);
            w.TaskbarItemInfo = new TaskbarItemInfo();
            Texte("Version").Text = "Version " + Infos.Version;
            w.Closing += (s, e) => { if (occupe) e.Cancel = true; };
            w.Closed += (s, e) => { stop.Cancel(); app.Shutdown(); };
            w.PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape && Le<UIElement>("P_retirer").IsVisible) Trouve(); };
            Clic("H_fermer", w.Close); Clic("G_fermer", w.Close); Clic("H_reduire", () => w.WindowState = WindowState.Minimized);
            Clic("L_github", () => Ouvrir(Infos.Depot)); Clic("L_aide", () => Ouvrir(Infos.Depot + "#aide")); Clic("L_copier", CopierDetail);
            Clic("L_choisir0", ChoisirJeu); Clic("L_choisir1", ChoisirJeu); Clic("L_changer", ChoisirJeu); Clic("L_ou", ChoisirPlace);
            Clic("G_installer", () => Suivre(Installer)); Clic("G_nouveau", () => Suivre(Nouveau)); Clic("G_site", () => Ouvrir(Infos.PageOfficielle)); Clic("L_fichier", ChoisirZip);
            Clic("L_retirer", () => Montrer("retirer")); Clic("G_retirer", () => Suivre(Retirer)); Clic("L_retour0", Trouve); Clic("L_retour1", Trouve);
            Clic("G_forcer", () => Suivre(async () => { Travail("Fermeture du jeu…", ""); await Task.Run(() => Programmes.Fermer(jeu)); encore(); }));
            Clic("G_reessayer", () => { if (encore != null) encore(); else w.Close(); }); Clic("L_jouer", () => { Programmes.Jouer(jeu); w.Close(); });
        }

        // ------------------------------------------------------------ l'affichage
        void Montrer(string nom)
        {
            etape = nom; UIElement p = null;
            foreach (string x in new[] { "recherche", "trouve", "absent", "attente", "travail", "fini", "ouvert", "retirer", "erreur" }) { UIElement e = Le<UIElement>("P_" + x); e.Visibility = x == nom ? Visibility.Visible : Visibility.Collapsed; if (x == nom) p = e; }
            foreach (KeyValuePair<string, string> b in new Dictionary<string, string> { { "recherche", "B_recherche" }, { "attente", "B_attente" } })
            {
                ProgressBar g = Le<ProgressBar>(b.Value); bool la = b.Key == nom && SystemParameters.ClientAreaAnimation && o.Captures == null;
                g.BeginAnimation(ProgressBar.ValueProperty, la ? new DoubleAnimation(4, 100, TimeSpan.FromSeconds(1.1)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } } : null);
            }
            w.TaskbarItemInfo.ProgressState = nom == "recherche" || nom == "attente" ? TaskbarItemProgressState.Indeterminate : nom == "travail" ? TaskbarItemProgressState.Normal : nom == "erreur" ? TaskbarItemProgressState.Error : TaskbarItemProgressState.None;
            if (nom == "erreur") w.TaskbarItemInfo.ProgressValue = 1;
            if (SystemParameters.ClientAreaAnimation && o.Captures == null) p.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180)));
            string gros = nom == "trouve" ? "G_installer" : nom == "absent" ? "G_nouveau" : nom == "fini" ? "G_fermer" : nom == "ouvert" ? "G_forcer" : nom == "erreur" ? "G_reessayer" : null;
            if (gros != null) w.Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() => Le<Button>(gros).Focus()));
            Voir();
        }
        void Voir() { if (!w.IsVisible && o.Captures == null) { w.Show(); w.Activate(); } }
        void Travail(string titre, string texte) { Texte("T_travail").Text = titre; Avance(0, texte); Montrer("travail"); }
        void Avance(double x, string texte)
        {
            if (!w.Dispatcher.CheckAccess()) { w.Dispatcher.BeginInvoke(new Action(() => Avance(x, texte))); return; }
            Le<ProgressBar>("B_travail").Value = x; w.TaskbarItemInfo.ProgressValue = x; if (texte != null) Texte("S_travail").Text = texte;
        }

        /// <summary>Lance une étape ; tout problème arrive sur la page « Ça n'a pas marché ».</summary>
        async void Suivre(Func<Task> quoi)
        {
            try { await quoi(); }
            catch (JeuOuvert) { encore = () => Suivre(quoi); Montrer("ouvert"); }
            catch (Exception e) { Erreur(e, () => Suivre(quoi)); }
        }

        public void Erreur(Exception e, Action reprise)
        {
            occupe = false; encore = reprise; Exception x = e; while (!(x is Probleme) && x.InnerException != null) x = x.InnerException;
            Texte("T_erreur").Text = x is Probleme ? x.Message : x is System.Net.WebException ? "Le site ne répond pas. Vérifiez votre connexion Internet, puis réessayez." : "Une erreur inattendue s'est produite.\n" + x.Message;
            detail = "CoDOL Classic en français " + Infos.Version + "\n" + Environment.OSVersion + "\nÉtape : " + etape + "\n" + e;
            Le<Button>("G_reessayer").Content = reprise == null ? "FERMER" : "RÉESSAYER";
            Le<Button>("L_jouer").Visibility = jeu != null && Jeu.EstJeu(jeu) ? Visibility.Visible : Visibility.Collapsed;
            Montrer("erreur");
        }

        /// <summary>Le détail copié ne contient ni le nom ni le dossier personnel du joueur.</summary>
        void CopierDetail()
        {
            string t = detail.Replace(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "%USERPROFILE%");
            t = Regex.Replace(t, @"(?i)([a-z]:\\Users\\)[^\\\s]+", "$1…"); if (Environment.UserName.Length > 2) t = t.Replace(Environment.UserName, "…");
            try { Clipboard.SetDataObject(t, true); Le<Button>("L_copier").Content = "Détail copié"; } catch (Exception) { }
        }

        static void Ouvrir(string adresse)
        {
            try { Process.Start(new ProcessStartInfo(adresse) { UseShellExecute = true }); } catch (Exception) { MessageBox.Show(adresse, "CoDOL Classic en français"); }
        }

        // ------------------------------------------------------------ le déroulement
        public void Demarrer()
        {
            enLigne = Task.Run(() => francais.Renseigner(4000));
            string ici = Path.GetDirectoryName(Programme.Moi);
            if (o.Jouer) { jeu = Jeu.Retrouver(o.Dossier ?? ici); if (jeu != null) { Suivre(Lancer); return; } }
            if (o.Dossier != null && (jeu = Jeu.Retrouver(o.Dossier)) != null) { Trouve(); return; }
            Suivre(() => Chercher(ici));
        }

        /// <summary>Le raccourci du Bureau : contrôle, répare ou met à jour si besoin, puis ouvre le jeu.</summary>
        async Task Lancer()
        {
            if (Programmes.Ouverts(jeu).Count > 0) { Programmes.PremierPlan(jeu); app.Shutdown(); return; }
            DispatcherTimer patience = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) }; patience.Tick += (s, e) => { patience.Stop(); Travail("Ouverture du jeu…", ""); }; patience.Start();
            try
            {
                await enLigne;
                if (await Task.Run(() => francais.Etat(jeu)) != Etat.AJour) { patience.Stop(); Travail("Mise à jour du français…", ""); await Poser(); }
            }
            finally { patience.Stop(); }
            Programmes.Jouer(jeu); app.Shutdown();
        }

        async Task Chercher(string ici)
        {
            Montrer("recherche");
            List<string> l = await Task.Run(() => Recherche.Rapide(ici));
            if (l.Count == 0) l = await Task.Run(() => Recherche.Complete(stop.Token, d => w.Dispatcher.BeginInvoke(new Action(() => Texte("T_recherche").Text = d))));
            if (etape != "recherche") return;                                // le joueur a choisi son dossier entre-temps
            if (l.Count > 0) { jeu = l[0]; Trouve(); } else Absent();
        }

        async void Trouve()
        {
            if (jeu == null) { Absent(); return; }
            Texte("T_dossier").Text = jeu; Texte("T_dossier").ToolTip = jeu; Texte("T_trouve").Text = "Votre jeu est trouvé"; Texte("S_trouve").Text = "Vérification de la traduction…"; Le<Button>("L_retirer").Visibility = Visibility.Hidden;
            Le<Button>("G_installer").Content = "UN INSTANT…"; Le<Button>("G_installer").IsEnabled = false; Montrer("trouve");
            string la = jeu; Etat e = Etat.Absent;
            try { await enLigne; e = await Task.Run(() => francais.Etat(la)); } catch (Exception x) { Erreur(x, Trouve); return; }
            if (la != jeu || etape != "trouve") return;
            AfficherEtat(e);
        }
        void AfficherEtat(Etat e)
        {
            Texte("T_trouve").Text = e == Etat.AJour ? "Votre jeu est en français" : "Votre jeu est trouvé";
            Texte("S_trouve").Text = e == Etat.AJour ? "Tout est à jour. Bonne partie !" : e == Etat.Ancien ? "Une nouvelle version du français est prête." : "Un clic, et il passe en français.";
            Le<Button>("G_installer").Content = e == Etat.AJour ? "JOUER" : e == Etat.Ancien ? "METTRE À JOUR ET JOUER" : "INSTALLER ET JOUER";
            Le<Button>("L_retirer").Visibility = e == Etat.Absent ? Visibility.Hidden : Visibility.Visible;
            Button b = Le<Button>("G_installer"); b.IsEnabled = true; b.Focus();
        }

        void Absent()
        {
            string ou = Recherche.Conseil(12L << 30); Texte("T_ou").Text = ou; Place(ou); Montrer("absent");
        }
        void Place(string ou)
        {
            long libre = Recherche.Libre(ou);
            Texte("T_place").Text = "Le jeu sera installé dans" + (libre < 0 ? "" : " (il prend 9\u00A0Go, il reste " + NouveauJoueur.Go(libre) + ")");
        }

        /// <summary>Installe le français, range le programme à côté du jeu et crée le raccourci.</summary>
        async Task Poser()
        {
            string la = jeu; await enLigne;
            Paquet p = await Task.Run(() => francais.Preparer(x => Avance(x, "Téléchargement de la version " + francais.Version)));
            occupe = true;
            try
            {
                await Task.Run(() =>
                {
                    try { Jeu.Installer(la, p, Avance); Programme.Copier(la); }
                    catch (BesoinAdmin) { if (Programmes.EstAdmin()) throw; Avance(.5, "Windows demande votre accord"); Programme.AvecAccord("--silencieux --installer --dossier \"" + la + "\""); }
                });
            }
            finally { occupe = false; }
        }

        async Task Installer()
        {
            Travail("Installation du français…", ""); await Poser();
            if (Le<CheckBox>("C_raccourci").IsChecked == true || nouveau) Raccourci();
            Programmes.Jouer(jeu);
            Texte("T_fini").Text = "C'est prêt !";
            Texte("S_fini").Text = nouveau ? "Le lanceur s'ouvre. Connectez-vous avec votre compte : le jeu (9\u00A0Go) se télécharge tout seul, puis vous jouez en français.\n\nLa prochaine fois, double-cliquez sur « Call of Duty Online FR » sur votre Bureau."
                : File.Exists(Raccourcis.SurLeBureau) ? "Le jeu s'ouvre en français.\n\nLa prochaine fois, double-cliquez sur « Call of Duty Online FR » sur votre Bureau." : "Le jeu s'ouvre en français.";
            Montrer("fini");
        }
        void Raccourci()
        {
            try { string exe = Path.Combine(jeu, Infos.Exe); Raccourcis.Creer(Raccourcis.SurLeBureau, exe, "--jouer", jeu, Path.Combine(jeu, Infos.Lanceur), "Call of Duty Online en français"); }
            catch (Exception) { }                                            // le Bureau est protégé : le jeu fonctionne quand même
        }

        async Task Retirer()
        {
            Travail("Retrait du français…", ""); occupe = true; string la = jeu;
            try
            {
                await Task.Run(() =>
                {
                    try { Jeu.Retirer(la); }
                    catch (BesoinAdmin) { if (Programmes.EstAdmin()) throw; Programme.AvecAccord("--silencieux --retirer --dossier \"" + la + "\""); }
                    try { if (string.Equals(Raccourcis.Cible(Raccourcis.SurLeBureau), Path.Combine(la, Infos.Exe), StringComparison.OrdinalIgnoreCase)) File.Delete(Raccourcis.SurLeBureau); } catch (Exception) { }
                });
            }
            finally { occupe = false; }
            Texte("T_fini").Text = "Le français est retiré"; Texte("S_fini").Text = "Le jeu est revenu à sa version d'origine. Vous pouvez supprimer « " + Infos.Exe + " »."; Montrer("fini");
        }

        // ------------------------------------------------------------ un joueur qui n'a pas encore le jeu
        async Task Nouveau()
        {
            string ou = Texte("T_ou").Text; Travail("Préparation…", "Lecture du site officiel"); LanceurOfficiel off = await Task.Run(() => Internet.Officiel(12000));
            long libre = Recherche.Libre(ou), besoin = off.TailleJeu + (1L << 30);
            if (libre >= 0 && libre < besoin) { Erreur(new Probleme("Le jeu demande " + NouveauJoueur.Go(besoin) + " libres, et il en reste " + NouveauJoueur.Go(libre) + " sur ce disque.\nLibérez de la place ou choisissez un autre disque."), () => { Place(ou); Montrer("absent"); }); return; }
            string[] dossiers = { Recherche.Telechargements(), Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) };
            zipChoisi = null; string zip = await Task.Run(() => NouveauJoueur.ZipArrive(dossiers, off));
            if (zip == null)
            {
                Montrer("attente"); Ouvrir(Infos.PageOfficielle); DateTime relu = DateTime.UtcNow;
                while (zip == null)
                {
                    await Task.Delay(1000); if (stop.IsCancellationRequested) return;
                    zip = zipChoisi ?? await Task.Run(() => NouveauJoueur.ZipArrive(dossiers, off)); if (zip != null) break;
                    long recu = await Task.Run(() => NouveauJoueur.EnCours(dossiers, off));
                    Texte("T_attente").Text = recu > 0 ? "Téléchargement en cours : " + Math.Min(99, recu * 100 / off.Taille) + " %" : "En attente du fichier dans vos Téléchargements…";
                    if (DateTime.UtcNow - relu > TimeSpan.FromMinutes(3)) { relu = DateTime.UtcNow; try { off = await Task.Run(() => Internet.Officiel(12000)); } catch (Exception) { } }   // une nouvelle version a pu sortir
                }
                w.Activate();
            }
            Travail("Installation du jeu…", ""); occupe = true;
            try { await Task.Run(() => NouveauJoueur.Extraire(zip, off, ou, Avance)); }
            catch (BesoinAdmin e) { throw new Probleme("Windows protège ce dossier. Choisissez-en un autre, par exemple C:\\Jeux\\CoDOL.", e); }
            finally { occupe = false; }
            jeu = ou; nouveau = true; await Installer();
        }

        void ChoisirJeu()
        {
            string d = Dossier("Choisissez le dossier du jeu (celui qui contient « " + Infos.Lanceur + " »)"); if (d == null) return;
            string j = Jeu.Retrouver(d);
            if (j == null) { Erreur(new Probleme("Ce dossier ne contient pas le jeu.\nIl faut celui où se trouve « " + Infos.Lanceur + " »."), ChoisirJeu); return; }
            jeu = j; Trouve();
        }
        void ChoisirPlace()
        {
            string d = Dossier("Où installer le jeu ?"); if (d == null) return;
            string j = Jeu.Retrouver(d); if (j != null) { jeu = j; Trouve(); return; }
            try { if (Directory.EnumerateFileSystemEntries(d).Any()) d = Path.Combine(d, "CoDOL"); } catch (Exception) { }
            Texte("T_ou").Text = d; Place(d);
        }
        void ChoisirZip()
        {
            Microsoft.Win32.OpenFileDialog f = new Microsoft.Win32.OpenFileDialog { Title = "Choisissez le lanceur officiel téléchargé", Filter = "Lanceur officiel (*.zip)|*.zip" };
            if (f.ShowDialog(w) == true) zipChoisi = f.FileName;
        }

        // le choix de dossier moderne de Windows
        [ComImport, Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")] class FileOpenDialog { }
        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
        interface IShellItem { void a(); void b(); void GetDisplayName(uint forme, [MarshalAs(UnmanagedType.LPWStr)] out string nom); }
        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("42F85136-DB7E-439C-85F1-E4075D135FC8")]
        interface IFileDialog
        {
            [PreserveSig] int Show(IntPtr parent); void a(); void b(); void c(); void d(); void e(); void SetOptions(uint x); void GetOptions(out uint x); void f(); void g(); void h(); void i(); void j(); void k();
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string t); void l(); void m(); void GetResult(out IShellItem r);
        }
        string Dossier(string titre)
        {
            IFileDialog d = (IFileDialog)new FileOpenDialog();
            try
            {
                uint x; d.GetOptions(out x); d.SetOptions(x | 0x20 | 0x40); d.SetTitle(titre);
                if (d.Show(new WindowInteropHelper(w).Handle) != 0) return null;
                IShellItem r; d.GetResult(out r); string nom; r.GetDisplayName(0x80058000, out nom); return nom;
            }
            finally { Marshal.FinalReleaseComObject(d); }
        }

    }
}
