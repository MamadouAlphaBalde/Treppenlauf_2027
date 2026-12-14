using System.Text.Json;

namespace Treppenlauf_2027_Mamadou_Lenn.Services;

public static class ScanStation
{
    public static void Buchen(string datei, string code, string station)
    {
        if (station != "EG" && station != "OG9") throw new ArgumentException("Station muss EG oder OG9 sein.");
        var scans = File.Exists(datei)
            ? JsonSerializer.Deserialize<List<Dictionary<string, string>>>(File.ReadAllText(datei)) ?? new()
            : new List<Dictionary<string, string>>();
        scans.Add(new() { ["code"] = code, ["station"] = station,
            ["zeit"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") });
        File.WriteAllText(datei, JsonSerializer.Serialize(scans, new JsonSerializerOptions { WriteIndented = true }));
    }
    public static void Zusammenfuehren(IEnumerable<string> quellen, string ziel)
    {
        var alle = new List<Dictionary<string, string>>();
        foreach (var datei in quellen)
            if (File.Exists(datei))
                alle.AddRange(JsonSerializer.Deserialize<List<Dictionary<string, string>>>(File.ReadAllText(datei)) ?? new());
        File.WriteAllText(ziel, JsonSerializer.Serialize(alle, new JsonSerializerOptions { WriteIndented = true }));
    }
}
