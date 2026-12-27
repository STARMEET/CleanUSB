using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using CleanUSB.Core;

namespace CleanUSB;

internal static class InstallerDownloads
{
    private static async Task<(int ExitCode, string Output)> RunAsync(string executable,
        IEnumerable<string> arguments, CancellationToken token, string? installer = null)
    {
        var info = new ProcessStartInfo(executable)
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        foreach (var arg in arguments) info.ArgumentList.Add(arg);
        if (installer is not null) info.Environment["CLEANUSB_VERIFY_FILE"] = installer;
        using var process = Process.Start(info) ?? throw new InvalidOperationException("Impossible de lancer le processus.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        using var registration = token.Register(() =>
        {
            try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
        });
        await process.WaitForExitAsync(token);
        return (process.ExitCode, (await stdout) + Environment.NewLine + (await stderr));
    }

    private static string WingetPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "WindowsApps", "winget.exe");

    internal static async Task UpdateSourceAsync(CancellationToken token)
    {
        var result = await RunAsync(WingetPath,
            new[] { "source", "update", "--name", "winget" }, token);
        if (result.ExitCode != 0)
            throw new InvalidOperationException("Actualisation WinGet impossible : " + result.Output);
    }

    internal static async Task<bool> DownloadAsync(AppChoice app, string workspace,
        IProgress<string> progress, CancellationToken token)
    {
        var dir = Path.Combine(workspace, "installers", app.Id);
        Directory.CreateDirectory(dir);
        var result = await RunAsync(WingetPath, Preparation.DownloadArguments(app, dir), token);
        await File.WriteAllTextAsync(Path.Combine(dir, "winget.log"), result.Output, token);
        if (result.ExitCode != 0)
        {
            progress.Report($"{app.Name} : téléchargement échoué ({result.ExitCode}).");
            return false;
        }
        var files = Directory.EnumerateFiles(dir, "*", SearchOption.TopDirectoryOnly)
            .Where(p => Path.GetExtension(p).Equals(".exe", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(p).Equals(".msi", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (files.Length != 1)
        {
            progress.Report($"{app.Name} : format ou nombre de fichiers inattendu ; non validé.");
            return false;
        }

        // WinGet vérifie le hachage du manifeste. Ce contrôle supplémentaire vérifie la
        // chaîne Authenticode locale, sans jamais exécuter l'installateur.
        string powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
            "WindowsPowerShell", "v1.0", "powershell.exe");
        var sig = await RunAsync(powershell, new[] { "-NoProfile", "-NonInteractive", "-Command",
            "$s = Get-AuthenticodeSignature -LiteralPath $env:CLEANUSB_VERIFY_FILE; $s | Format-List Status,StatusMessage,SignerCertificate; if ($s.Status -ne 'Valid') { exit 1 }; exit 0" }, token, files[0]);
        await File.WriteAllTextAsync(Path.Combine(dir, "signature.log"), sig.Output, token);
        if (sig.ExitCode != 0)
        {
            progress.Report($"{app.Name} : signature non valide ; ne pas utiliser.");
            return false;
        }
        await using var stream = File.OpenRead(files[0]);
        string sha = Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
        await File.WriteAllTextAsync(Path.Combine(dir, "SHA256.txt"),
            $"{sha}  {Path.GetFileName(files[0])}{Environment.NewLine}", token);
        progress.Report($"{app.Name} : récupéré, signature Authenticode valide.");
        return true;
    }
}
