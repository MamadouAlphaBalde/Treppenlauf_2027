namespace Treppenlauf_2027_Mamadou_Lenn.Models;

public class Laeufer
{
    public int Startnummer { get; }
    public string Vorname { get; }
    public string Klasse { get; }
    public string Betrieb { get; }
    public int Aufstiege { get; private set;}
    public int Abstiege { get; private set;}
    public int Verworfen { get; private set;}
    public int Punkte => (Aufstiege + Abstiege) * 5;

    public Laeufer(int startnummer, string vorname, string klasse, string betrieb)
    {
        Startnummer = startnummer;
        Vorname = vorname;
        Klasse = klasse;
        Betrieb = betrieb;
    }

    public void BucheAufstiege() => Aufstiege++;
    public void BucheAbstiege() => Abstiege++;
    public void BucheVerworfen() => Verworfen++;

    public string Code()
    {
        int pruefteil = (Startnummer * 37 + 2027) % 100;
        return $"TL-{Startnummer:D3}-{pruefteil:D2}";
    }
}