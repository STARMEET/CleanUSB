using System.Security.Cryptography;

namespace CleanUSB.Core;

public static class Preparation
{
    public static async Task<string> HashIsoAsync(string path, CancellationToken token = default)
    {
        if (!string.Equals(Path.GetExtension(path), ".iso", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Sélectionnez un fichier ISO.");
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
            1024 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        if (stream.Length == 0) throw new InvalidDataException("ISO vide.");
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
    }

    public static string CreateNewWorkspace(string parent)
    {
        if (!Directory.Exists(parent)) throw new DirectoryNotFoundException(parent);
        var path = Path.Combine(parent, $"CleanUSB-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    public static IReadOnlyList<string> DownloadArguments(AppChoice app, string directory)
    {
        var safeApp = Catalog.Find(app.Id);
        var args = new List<string>
        {
            "download", "--id", safeApp.Id, "--exact", "--source", "winget",
            "--download-directory", directory, "--disable-interactivity", "--skip-dependencies"
        };
        if (safeApp.Architecture is not null)
        {
            args.Add("--architecture"); args.Add(safeApp.Architecture);
        }
        return args;
    }
}
