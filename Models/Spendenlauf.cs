using Treppenlauf_2027_Mamadou_Lenn.Models;

namespace Treppenlauf_2027_Mamadou_Lenn.Models;

public class Spendenlauf
{
    public string Titel { get; }
    public IReadOnlyList<Laeufer> Laeufer => _laeufer.AsReadOnly();
    private readonly List<Laeufer> _laeufer = new();

    public Spendenlauf(string titel)
    {
        Titel = titel;
    }

    public void Registriere(Laeufer laeufer)
    {
        if (_laeufer.Any(l => l.Startnummer == laeufer.Startnummer))
        {
            throw new InvalidOperationException(
                "Diese Startnummer ist bereits registriert");
        }

        _laeufer.Add(laeufer);
    }

    public Laeufer? Finde(int startnummer)
    {
        return _laeufer.FirstOrDefault(l => l.Startnummer == startnummer);
    }

    public void WerteScansAus(Laeufer laeufer, List<Scan> scans)
    {
        var sortierteScans = scans
            .Where(s => s.Startnummer == laeufer.Startnummer)
            .OrderBy(s => s.Zeit)
            .ToList();

        for (int i = 0; i < sortierteScans.Count - 1; i++)
        {
            Scan ersterScan = sortierteScans[i];
            Scan zweiterScan = sortierteScans[i + 1];

            TimeSpan dauer = zweiterScan.Zeit - ersterScan.Zeit;

            if (ersterScan.Station == zweiterScan.Station)
            {
                laeufer.BucheVerworfen();
            }
            else if (dauer.TotalSeconds < 30)
            {
                laeufer.BucheVerworfen();
            }
            else if (ersterScan.Station == "EG" &&
                     zweiterScan.Station == "OG9")
            {
                laeufer.BucheAufstiege();
            }
            else if (ersterScan.Station == "OG9" &&
                     zweiterScan.Station == "EG")
            {
                laeufer.BucheAbstiege();
            }
        }
    }
}