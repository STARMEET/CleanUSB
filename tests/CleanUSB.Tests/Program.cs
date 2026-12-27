using CleanUSB.Core;
using System.Text.Json;

static void Require(bool expected, string message)
{
    if (!expected) throw new Exception(message);
}
var profile = PreparationProfile.Default;
Require(Catalog.Apps.Count == 7, "Seven packages.");
Require(profile.Windows.KeepBitLocker && !profile.Windows.BypassHardwareRequirements, "Security defaults.");
Require(profile.MediaPlayerPolicy.Contains("until VLC"), "VLC fallback.");
Require((profile with { AppIds = [] }).MediaPlayerPolicy == "Keep Windows player", "Windows player fallback.");
using var json = JsonDocument.Parse(profile.ToJson());
Require(json.RootElement.GetProperty("SchemaVersion").GetInt32() == 1, "Schema version.");
try { (profile with { AppIds = ["unknown"] }).Validate(); throw new Exception("Unexpected acceptance."); }
catch (ArgumentException) { }
try { (profile with { AppIds = ["VideoLAN.VLC", "VideoLAN.VLC"] }).Validate(); throw new Exception("Unexpected duplicate."); }
catch (ArgumentException) { }
var downloadArgs = Preparation.DownloadArguments(Catalog.Find("VideoLAN.VLC"), "space directory");
Require(downloadArgs.Contains("--exact") && downloadArgs.Contains("--source") && downloadArgs.Contains("--architecture") && !downloadArgs.Contains("--ignore-security-hash"), "Safe download arguments.");
Require(!Preparation.DownloadArguments(Catalog.Find("Valve.Steam"), "path").Contains("--architecture"), "Steam compatibility.");
var root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
try
{
    var a = Preparation.CreateNewWorkspace(root); var b = Preparation.CreateNewWorkspace(root);
    Require(a != b && Directory.Exists(a) && Directory.Exists(b), "Unique staging folders.");
    var iso = Path.Combine(root, "sample.iso"); await File.WriteAllTextAsync(iso, "abc");
    Require(await Preparation.HashIsoAsync(iso) == "BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", "SHA256 known vector.");
    try { await Preparation.HashIsoAsync(Path.Combine(root, "test.txt")); throw new Exception("Expected ISO rejection."); }
    catch (ArgumentException) { }
}
finally { Directory.Delete(root, true); }
Console.WriteLine("All core smoke tests passed.");
