namespace Treppenlauf_2027_Mamadou_Lenn.Models;
public record Scan(int Startnummer, string Station, DateTime Zeit);
public record TeilnehmerDaten(int Startnummer, string Vorname, string Klasse, string Betrieb);
public record ZusageDaten(string Name, int Startnummer, decimal BetragJe10Punkte, decimal Hoechstbetrag);
public record EinleseErgebnis<T>(List<T> Gueltig, int Abgelehnt);
public record RangEintrag(int Platz, int Startnummer, string Vorname, string Klasse, int Punkte, decimal Spende);
public record AbgelehnteDaten(int Zeilen, int Scans, int Zusagen);
public record Korrekturen(int KlasseGeaendert, int ZusageGeloescht);
public record Ergebnis(string Lauf, int Angemeldet, AbgelehnteDaten Abgelehnt,
    Korrekturen Korrekturen, int PunkteGesamt, decimal SpendeGesamt, List<RangEintrag> Rangliste);