using System.Text.Json;

namespace CleanUSB.Core;

public sealed record AppChoice(string Id, string Name, bool DefaultSelected, string? Architecture = "x64");

public static class Catalog
{
    public static IReadOnlyList<AppChoice> Apps { get; } = Array.AsReadOnly(new[]
    {
        new AppChoice("VideoLAN.VLC", "VLC Media Player", true),
        new AppChoice("Discord.Discord", "Discord", false),
        new AppChoice("Valve.Steam", "Steam", false, null),
        new AppChoice("Google.Chrome", "Google Chrome", false),
        new AppChoice("Mozilla.Firefox", "Mozilla Firefox", false),
        new AppChoice("Opera.Opera", "Opera", false),
        new AppChoice("Brave.Brave", "Brave", false)
    });

    public static AppChoice Find(string id) =>
        Apps.SingleOrDefault(a => a.Id == id) ?? throw new ArgumentException("Logiciel inconnu.");
}

public sealed record WindowsOptions(
    bool LocalAccount = true,
    bool OfflineSetup = true,
    bool FrenchLocale = true,
    bool AzertyKeyboard = true,
    bool ParisTimeZone = true,
    bool SkipPrivacyQuestions = true,
    bool ShowExtensions = true,
    bool ShowHiddenFiles = true,
    bool EnableSystemRestore = true,
    bool LimitAppReinstall = true)
{
    public bool KeepBitLocker => true;
    public bool BypassHardwareRequirements => false;
    public bool KeepSecurityAndUpdates => true;
    public bool KeepEdgeStoreXboxPhotos => true;
    public bool ChangeTaskbarAlignment => false;
    public bool ClassicContextMenu => false;
    public bool DisableFastStartup => false;
}

public sealed record MigrationOptions(
    bool Bookmarks = true,
    bool PasswordsViaOfficialExport = true,
    bool History = true,
    bool Extensions = true,
    bool Preferences = true,
    bool Addresses = true)
{
    public bool OpenTabs => false;
    public bool CookiesOrSessions => false;
}

public sealed record PreparationProfile(
    string[] AppIds,
    WindowsOptions Windows,
    MigrationOptions Chrome)
{
    public int SchemaVersion => 1;
    public string MediaPlayerPolicy => AppIds.Contains("VideoLAN.VLC")
        ? "Keep Windows player until VLC is installed and verified"
        : "Keep Windows player";
    public static PreparationProfile Default => new(
        Catalog.Apps.Where(a => a.DefaultSelected).Select(a => a.Id).ToArray(),
        new WindowsOptions(), new MigrationOptions());

    public void Validate()
    {
        ArgumentNullException.ThrowIfNull(AppIds);
        ArgumentNullException.ThrowIfNull(Windows);
        ArgumentNullException.ThrowIfNull(Chrome);
        if (AppIds.Distinct(StringComparer.Ordinal).Count() != AppIds.Length)
            throw new ArgumentException("Sélection de logiciels en double.");
        foreach (var id in AppIds) Catalog.Find(id);
    }

    public string ToJson()
    {
        Validate();
        return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
    }
}
