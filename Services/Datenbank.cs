using Microsoft.Data.Sqlite;
using System.Globalization;
using Treppenlauf_2027_Mamadou_Lenn.Models;

namespace TreppenlaufCSharp.Services;
public sealed class Datenbank : IDisposable
{
    private readonly SqliteConnection _db;
    public Datenbank(string pfad, string schemaPfad)
    {
        _db = new SqliteConnection($"Data Source={pfad}");
        _db.Open();
        Execute("PRAGMA foreign_keys = ON");
        Execute(File.ReadAllText(schemaPfad));
    }
    public void Dispose() => _db.Dispose();
    private SqliteCommand Befehl(string sql, params object[] werte)
    {
        var cmd = _db.CreateCommand();
        cmd.CommandText = sql;
        for (int i = 0; i < werte.Length; i++)
            cmd.Parameters.AddWithValue($"$p{i}", werte[i]);
        return cmd;
    }
    private int Execute(string sql, params object[] werte)
    {
        using var cmd = Befehl(sql, werte);
        return cmd.ExecuteNonQuery();
    }
    public void LeereTabellen()
    {
        foreach (string name in new[] { "ergebnis", "sponsor", "scan", "laeufer" })
            Execute($"DELETE FROM {name}");
    }
    public void SpeichereLaeufer(IEnumerable<Laeufer> laeufer)
    {
        foreach (var l in laeufer)
            Execute("INSERT INTO laeufer(startnummer,vorname,klasse,betrieb,code) VALUES($p0,$p1,$p2,$p3,$p4)",
                l.Startnummer, l.Vorname, l.Klasse, l.Betrieb, l.Code());
    }
    public void SpeichereScans(IEnumerable<Scan> scans)
    {
        foreach (var s in scans)
            Execute("INSERT INTO scan(startnummer,station,zeit) VALUES($p0,$p1,$p2)",
                s.Startnummer, s.Station, s.Zeit.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
    }
    public void SpeichereZusagen(IEnumerable<ZusageDaten> zusagen)
    {
        foreach (var s in zusagen)
            Execute("INSERT INTO sponsor(name,startnummer,betrag_je_10_punkte,hoechstbetrag) VALUES($p0,$p1,$p2,$p3)",
                s.Name, s.Startnummer, (double)s.BetragJe10Punkte, (double)s.Hoechstbetrag);
    }
    public int AendereKlasse(int nummer, string klasse) =>
        Execute("UPDATE laeufer SET klasse=$p0 WHERE startnummer=$p1", klasse, nummer);
    public int LoescheZusage(int nummer, string name) =>
        Execute("DELETE FROM sponsor WHERE startnummer=$p0 AND name=$p1", nummer, name);

    public List<Laeufer> LadeLaeufer()
    {
        using var cmd = Befehl("SELECT startnummer,vorname,klasse,betrieb FROM laeufer ORDER BY startnummer");
        using var reader = cmd.ExecuteReader();
        var liste = new List<Laeufer>();
        while (reader.Read()) liste.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        return liste;
    }
    public List<Scan> LadeScans(int nummer)
    {
        using var cmd = Befehl("SELECT station,zeit FROM scan WHERE startnummer=$p0 ORDER BY zeit,scan_id", nummer);
        using var reader = cmd.ExecuteReader();
        var liste = new List<Scan>();
        while (reader.Read()) liste.Add(new(nummer, reader.GetString(0),
            DateTime.ParseExact(reader.GetString(1), "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture)));
        return liste;
    }
    public List<Sponsor> LadeSponsoren(Spendenlauf lauf)
    {
        using var cmd = Befehl("SELECT name,startnummer,betrag_je_10_punkte,hoechstbetrag FROM sponsor ORDER BY sponsor_id");
        using var reader = cmd.ExecuteReader();
        var liste = new List<Sponsor>();
        while (reader.Read())
        {
            var laeufer = lauf.Finde(reader.GetInt32(1)) ?? throw new InvalidDataException("Läufer fehlt.");
            liste.Add(new(reader.GetString(0), Convert.ToDecimal(reader.GetDouble(2)),
                Convert.ToDecimal(reader.GetDouble(3)), laeufer));
        }
        return liste;
    }
    public void SpeichereErgebnis(Laeufer l, decimal spende) =>
        Execute("INSERT INTO ergebnis(startnummer,aufstiege,abstiege,verworfen,punkte,spende) VALUES($p0,$p1,$p2,$p3,$p4,$p5)",
            l.Startnummer, l.Aufstiege, l.Abstiege, l.Verworfen, l.Punkte, (double)spende);

    public List<RangEintrag> Rangliste()
    {
        using var cmd = Befehl("""
            SELECT l.startnummer,l.vorname,l.klasse,e.punkte,e.spende
            FROM ergebnis e JOIN laeufer l ON l.startnummer=e.startnummer
            ORDER BY e.punkte DESC,l.startnummer ASC
            """);
        using var reader = cmd.ExecuteReader();
        var liste = new List<RangEintrag>();
        while (reader.Read()) liste.Add(new(liste.Count + 1, reader.GetInt32(0), reader.GetString(1),
            reader.GetString(2), reader.GetInt32(3), Convert.ToDecimal(reader.GetDouble(4))));
        return liste;
    }
    public List<(int Nummer, string Vorname, string Klasse, string Code)> KartenDaten()
    {
        using var cmd = Befehl("SELECT startnummer,vorname,klasse,code FROM laeufer ORDER BY startnummer");
        using var reader = cmd.ExecuteReader();
        var liste = new List<(int, string, string, string)>();
        while (reader.Read()) liste.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        return liste;
    }
}
