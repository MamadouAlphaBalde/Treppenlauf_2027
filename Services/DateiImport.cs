using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using Treppenlauf_2027_Mamadou_Lenn.Models;

namespace Treppenlauf_2027_Mamadou_Lenn.Services;
public static class DateiImport
{
    public static EinleseErgebnis<TeilnehmerDaten> LiesTeilnehmer(string pfad)
    {
        var gueltig = new List<TeilnehmerDaten>();
        int abgelehnt = 0;
        foreach (var zeile in File.ReadLines(pfad).Skip(1))
        {
            var spalten = zeile.Split(';').Select(s => s.Trim()).ToArray();
            if (spalten.Length < 4 || !int.TryParse(spalten[0], out int nr) || nr < 0 || nr > 999)
            { abgelehnt++; continue; }
            gueltig.Add(new(nr, spalten[1], spalten[2], spalten[3]));
        }
        return new(gueltig, abgelehnt);
    }

    public static EinleseErgebnis<Scan> LiesScans(string pfad, HashSet<int> startnummern)
    {
        var gueltig = new List<Scan>();
        int abgelehnt = 0;
        using var dokument = JsonDocument.Parse(File.ReadAllText(pfad));
        foreach (var eintrag in dokument.RootElement.EnumerateArray())
        {
            try
            {
                int? nummer = CodePruefung.StartNummerAusCode(eintrag.GetProperty("code").GetString());
                string station = eintrag.GetProperty("station").GetString() ?? "";
                string zeitText = eintrag.GetProperty("zeit").GetString() ?? "";
                if (nummer is null || !startnummern.Contains(nummer.Value) ||
                    (station != "EG" && station != "OG9") ||
                    !DateTime.TryParseExact(zeitText, "yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out var zeit))
                { abgelehnt++; continue; }
                gueltig.Add(new(nummer.Value, station, zeit));
            }
            catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException)
            { abgelehnt++; }
        }
        return new(gueltig, abgelehnt);
    }

    public static EinleseErgebnis<ZusageDaten> LiesZusagen(string pfad, HashSet<int> startnummern)
    {
        var gueltig = new List<ZusageDaten>();
        int abgelehnt = 0;
        foreach (var element in XDocument.Load(pfad).Root!.Elements("zusage"))
        {
            if (!int.TryParse((string?)element.Attribute("startnummer"), out int nr) ||
                !startnummern.Contains(nr) ||
                !decimal.TryParse((string?)element.Element("betrag_je_10_punkte"), NumberStyles.Number,
                    CultureInfo.GetCultureInfo("de-DE"), out decimal betrag) ||
                !decimal.TryParse((string?)element.Element("hoechstbetrag"), NumberStyles.Number,
                    CultureInfo.GetCultureInfo("de-DE"), out decimal maximum) ||
                betrag <= 0 || maximum <= 0)
            { abgelehnt++; continue; }
            gueltig.Add(new((string?)element.Element("sponsor") ?? "", nr, betrag, maximum));
        }
        return new(gueltig, abgelehnt);
    }
}
