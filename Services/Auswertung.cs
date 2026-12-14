using System.Text.Json;
using System.Text.Json.Serialization;
using Treppenlauf_2027_Mamadou_Lenn.Models;
using Treppenlauf_2027_Mamadou_Lenn.Services;
using TreppenlaufCSharp.Services;

namespace Treppenlauf_2027_Mamadou_Lenn;
public sealed class Auswertung
{
    private readonly string _daten;
    private readonly string _ausgabe;
    public Auswertung(string daten, string ausgabe) { _daten = daten; _ausgabe = ausgabe; }
    public (Spendenlauf Lauf, List<Sponsor> Sponsoren, Ergebnis Ergebnis) FuehreAus()
    {
        Directory.CreateDirectory(_ausgabe);
        var teilnehmer = DateiImport.LiesTeilnehmer(Path.Combine(_daten, "teilnehmer.csv"));
        var nummern = teilnehmer.Gueltig.Select(t => t.Startnummer).ToHashSet();
        var scans = DateiImport.LiesScans(Path.Combine(_daten, "scans.json"), nummern);
        var zusagen = DateiImport.LiesZusagen(Path.Combine(_daten, "sponsoren.xml"), nummern);
        using var db = new Datenbank(Path.Combine(_ausgabe, "treppenlauf.db"), Path.Combine(_daten, "schema.sql"));
        db.LeereTabellen();
        db.SpeichereLaeufer(teilnehmer.Gueltig.Select(t => new Laeufer(t.Startnummer, t.Vorname, t.Klasse, t.Betrieb)));
        db.SpeichereScans(scans.Gueltig);
        db.SpeichereZusagen(zusagen.Gueltig);
        int klasse = db.AendereKlasse(12, "ITM1");
        int geloescht = db.LoescheZusage(14, "Elektrobau Dreyerhoff GmbH");
        var lauf = new Spendenlauf("Treppenlauf 2027");
        foreach (var laeufer in db.LadeLaeufer()) lauf.Registriere(laeufer);
        var sponsoren = db.LadeSponsoren(lauf);
        foreach (var laeufer in lauf.Laeufer)
        {
            lauf.WerteScansAus(laeufer, db.LadeScans(laeufer.Startnummer));
            decimal spende = sponsoren.Where(s => s.Laeufer == laeufer).Sum(s => s.Spende());
            db.SpeichereErgebnis(laeufer, spende);
        }
        var rangliste = db.Rangliste();
        var ergebnis = new Ergebnis(lauf.Titel, lauf.Laeufer.Count,
            new(teilnehmer.Abgelehnt, scans.Abgelehnt, zusagen.Abgelehnt),
            new(klasse, geloescht), rangliste.Sum(r => r.Punkte), rangliste.Sum(r => r.Spende), rangliste);
        var optionen = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
        File.WriteAllText(Path.Combine(_ausgabe, "ergebnis.json"), JsonSerializer.Serialize(ergebnis, optionen));
        Startkarten.Schreibe(db.KartenDaten(), _ausgabe);
        KartenPdf.Erzeuge(db.KartenDaten(), _ausgabe, Path.Combine(_daten, "..", "Assets", "logo.png"));
        return (lauf, sponsoren, ergebnis);
    }
}
