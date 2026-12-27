using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using CleanUSB.Core;

namespace CleanUSB;

public sealed class MainWindow : Window
{
    private static readonly Brush BackgroundBrush = new SolidColorBrush(Color.FromRgb(18, 22, 30));
    private static readonly Brush PanelBrush = new SolidColorBrush(Color.FromRgb(29, 35, 46));
    private static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(44, 91, 174));
    private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(173, 187, 205));
    private readonly Dictionary<string, CheckBox> apps = new();
    private readonly List<CheckBox> options = new();
    private readonly List<CheckBox> migration = new();
    private readonly TextBox iso = new() { IsReadOnly = true, MinWidth = 350 };
    private readonly TextBox log = new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 120, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    private readonly TextBlock media = new() { Foreground = Muted, TextWrapping = TextWrapping.Wrap };
    private readonly StackPanel inputs = new();
    private readonly Button prepare;
    private readonly Button cancel;
    private CancellationTokenSource? active;

    public MainWindow()
    {
        Title = "CleanUSB — Préversion 0.2";
        Width = 900; Height = 820; MinWidth = 660; MinHeight = 580;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = BackgroundBrush; Foreground = Brushes.White;
        FontFamily = new FontFamily("Segoe UI"); FontSize = 14;

        var root = new DockPanel { Margin = new Thickness(22) };
        Content = root;
        var header = new StackPanel { Margin = new Thickness(0,0,0,16) };
        DockPanel.SetDock(header, Dock.Top); root.Children.Add(header);
        header.Children.Add(new TextBlock { Text = "CleanUSB", FontSize = 30, FontWeight = FontWeights.SemiBold });
        header.Children.Add(new TextBlock { Text = "Préparation Windows 11 | Aucune écriture de média bootable dans cette préversion", Foreground = Muted, TextWrapping = TextWrapping.Wrap });

        var footer = new StackPanel { Margin = new Thickness(0,16,0,0) };
        DockPanel.SetDock(footer, Dock.Bottom); root.Children.Add(footer);
        var actions = new WrapPanel();
        footer.Children.Add(actions);
        prepare = MakeButton("Préparer un dossier local", async (_, _) => await PrepareAsync());
        cancel = MakeButton("Annuler", (_, _) => active?.Cancel()); cancel.IsEnabled = false;
        actions.Children.Add(prepare); actions.Children.Add(cancel);
        footer.Children.Add(log);
        Log("Prêt. Les paramètres Windows sont exportés, mais pas appliqués.");

        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Content = inputs };
        root.Children.Add(scroll);
        var i = Section("Image Windows officielle");
        var isoRow = new DockPanel();
        var browse = MakeButton("Parcourir…", (_, _) => {
            var dialog = new OpenFileDialog { Filter = "Images ISO (*.iso)|*.iso", CheckFileExists = true };
            if (dialog.ShowDialog(this) == true) iso.Text = dialog.FileName;
        });
        DockPanel.SetDock(browse, Dock.Right); isoRow.Children.Add(browse); isoRow.Children.Add(iso);
        i.Children.Add(isoRow);
        i.Children.Add(MakeButton("Télécharger Windows chez Microsoft", (_, _) => OpenUrl("https://www.microsoft.com/software-download/windows11")));

        var a = Section("Logiciels à récupérer");
        foreach (var item in Catalog.Apps)
        {
            CheckBox cb = Check(item.Name, item.DefaultSelected);
            apps.Add(item.Id, cb); a.Children.Add(cb);
            cb.Checked += (_, _) => UpdateMedia(); cb.Unchecked += (_, _) => UpdateMedia();
        }
        UpdateMedia(); a.Children.Add(media);
        a.Children.Add(new TextBlock { Foreground = Muted, TextWrapping = TextWrapping.Wrap, Text = "WinGet : dernière version du canal standard disponible dans son catalogue après actualisation. Steam peut utiliser un programme d'amorçage 32 bits. Aucun installateur n'est lancé." });

        var w = Section("Profil Windows — export uniquement");
        foreach (string label in new[] { "Compte local", "Installation hors ligne", "Français", "Clavier AZERTY", "Fuseau horaire Paris", "Ignorer les questions de confidentialité", "Afficher les extensions", "Afficher les fichiers cachés", "Activer la restauration système", "Limiter la réinstallation d'applications supprimées" })
        {
            var cb = Check(label, true); options.Add(cb); w.Children.Add(cb);
        }
        w.Children.Add(new TextBlock { Text = "BitLocker, TPM, Secure Boot, exigences CPU/RAM, sécurité, mises à jour, Edge, Store, Xbox et Photos : conservés.", Foreground = Muted, TextWrapping = TextWrapping.Wrap });

        var m = Section("Migration Chrome — préférences et aide");
        foreach (string label in new[] { "Favoris", "Mots de passe (export officiel)", "Historique", "Extensions", "Paramètres et préférences", "Adresses" })
        {
            var cb = Check(label, true); migration.Add(cb); m.Children.Add(cb);
        }
        m.Children.Add(new TextBlock { Text = "Aucun accès aux mots de passe, cookies ou fichiers du navigateur. La migration chiffrée n'est pas encore implémentée.", Foreground = Muted, TextWrapping = TextWrapping.Wrap });
        m.Children.Add(MakeButton("Aide officielle Chrome", (_, _) => OpenUrl("https://support.google.com/chrome/")));
        var p = Section("Enregistrer le profil");
        p.Children.Add(MakeButton("Exporter JSON", (_, _) => ExportProfile()));
        Closing += (_, e) => { if (active is not null) { e.Cancel = true; active.Cancel(); Log("Annulation demandée ; fermez après l'arrêt."); } };
    }

    private StackPanel Section(string title)
    {
        var body = new StackPanel { Margin = new Thickness(15) };
        body.Children.Add(new TextBlock { Text = title, FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,0,0,10) });
        inputs.Children.Add(new Border { Background = PanelBrush, CornerRadius = new CornerRadius(8), Child = body, Margin = new Thickness(0,0,0,12) });
        return body;
    }
    private static Button MakeButton(string caption, RoutedEventHandler action)
    {
        var b = new Button { Content = caption, Padding = new Thickness(12,7,12,7), Margin = new Thickness(0,4,8,4), Background = Accent, Foreground = Brushes.White, BorderThickness = new Thickness(0) };
        b.Click += action; return b;
    }
    private static CheckBox Check(string label, bool enabled) => new() { Content = label, IsChecked = enabled, Foreground = Brushes.White, Margin = new Thickness(0,3,0,3) };
    private void UpdateMedia() => media.Text = apps.TryGetValue("VideoLAN.VLC", out var cb) && cb.IsChecked == true
        ? "Politique prévue : conserver le lecteur Windows tant que VLC n'a pas été installé avec succès."
        : "Politique prévue : conserver le lecteur multimédia Windows.";
    private bool O(int n) => options[n].IsChecked == true;
    private bool M(int n) => migration[n].IsChecked == true;
    private PreparationProfile Profile() => new(apps.Where(p => p.Value.IsChecked == true).Select(p => p.Key).ToArray(),
        new WindowsOptions(O(0), O(1), O(2), O(3), O(4), O(5), O(6), O(7), O(8), O(9)),
        new MigrationOptions(M(0), M(1), M(2), M(3), M(4), M(5)));
    private void Log(string text) { log.AppendText(text + Environment.NewLine); log.ScrollToEnd(); }
    private void ExportProfile()
    {
        try {
            var dialog = new SaveFileDialog { FileName = "CleanUSB-profile.json", Filter = "JSON (*.json)|*.json", OverwritePrompt = true };
            if (dialog.ShowDialog(this) == true) { File.WriteAllText(dialog.FileName, Profile().ToJson()); Log("Profil exporté."); }
        } catch (Exception ex) { Log("Erreur : " + ex.Message); }
    }
    private void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch (Exception ex) { Log(ex.Message); }
    }

    private async Task PrepareAsync()
    {
        if (!File.Exists(iso.Text)) { Log("Sélectionnez d'abord une image ISO."); return; }
        var profile = Profile(); string source = iso.Text;
        var folder = new OpenFolderDialog { Title = "Choisir un dossier parent local" };
        if (folder.ShowDialog(this) != true) return;
        try {
            var drive = new DriveInfo(Path.GetPathRoot(folder.FolderName) ?? "");
            if (drive.DriveType != DriveType.Fixed) { Log("Préversion : choisissez un disque local fixe, pas une clé USB."); return; }
        } catch (Exception ex) { Log(ex.Message); return; }
        if (MessageBox.Show(this, "Créer un nouveau dossier local, calculer le SHA-256 de l'ISO et télécharger les logiciels cochés via WinGet ? Aucun formatage ni installation.", "Préparation locale", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        active = new CancellationTokenSource(); var token = active.Token;
        inputs.IsEnabled = false; prepare.IsEnabled = false; cancel.IsEnabled = true;
        string? workspace = null;
        try
        {
            workspace = Preparation.CreateNewWorkspace(folder.FolderName);
            await File.WriteAllTextAsync(Path.Combine(workspace, "profile.json"), profile.ToJson(), token);
            Log("Calcul de l'empreinte ISO (lecture seule)…");
            string sha = await Preparation.HashIsoAsync(source, token);
            await File.WriteAllTextAsync(Path.Combine(workspace, "iso-sha256.txt"), sha + "  " + Path.GetFileName(source), token);
            Log("SHA-256 : " + sha + " (à comparer à une référence Microsoft).");
            var progress = new Progress<string>(Log);
            bool ok = true;
            if (profile.AppIds.Length > 0) await InstallerDownloads.UpdateSourceAsync(token);
            foreach (var id in profile.AppIds)
            {
                token.ThrowIfCancellationRequested();
                Log("Téléchargement de " + Catalog.Find(id).Name + "…");
                ok &= await InstallerDownloads.DownloadAsync(Catalog.Find(id), workspace, progress, token);
            }
            await File.WriteAllTextAsync(Path.Combine(workspace, "status.txt"), ok ? "Préparation locale réussie. Ne constitue pas un média bootable." : "INCOMPLET : des installateurs n'ont pas été validés.", token);
            Log(ok ? "Préparation locale terminée : " + workspace : "Préparation incomplète : " + workspace);
        }
        catch (OperationCanceledException) { Log("Annulé. Les fichiers partiels sont conservés : " + workspace); }
        catch (Exception ex) { Log("Préparation interrompue : " + ex.Message); }
        finally { active.Dispose(); active = null; inputs.IsEnabled = true; prepare.IsEnabled = true; cancel.IsEnabled = false; }
    }
}
