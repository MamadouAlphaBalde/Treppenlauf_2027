namespace Treppenlauf_2027_Mamadou_Lenn.Models;

public class Sponsor
{
    public string Name {get;}
    public decimal BetragJe10Punkte {get;}
    public decimal Hoechstbetrag {get;}
    public Laeufer Laeufer {get;}

    public Sponsor(string name, decimal betragJe10Punkte, decimal hoechstbetrag, Laeufer laeufer)
    {
        Name = name;
        BetragJe10Punkte = betragJe10Punkte;
        Hoechstbetrag = hoechstbetrag;
        Laeufer = laeufer;
    }

    public decimal Spende()
    {
        int zehnerpunkte = Laeufer.Punkte/10;
        decimal spendenbetrag = zehnerpunkte * BetragJe10Punkte;
        spendenbetrag = Math.Min(spendenbetrag, Hoechstbetrag);
        return Math.Round(spendenbetrag, 2, MidpointRounding.AwayFromZero);
    }
        
}