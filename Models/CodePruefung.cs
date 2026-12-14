namespace Treppenlauf_2027_Mamadou_Lenn.Models;

public static class CodePruefung
{
    public static int Pruefteil(int nummer) => (nummer * 37 + 2027) % 100;

    //  return $"TL-{Startnummer:D3}-{pruefteil:D2}";
    public static string Erzeuge(int nummer) => $"TL-{nummer:D3}-{Pruefteil(nummer):D2}";

    public static int? StartNummerAusCode(string? code)
    {
        if (string.IsNullOrEmpty(code))
        {
            return null;
        }

        if (!code.StartsWith("TL-"))
        {
            return null;
        }

        string[] teile = code.Split('-');

        if (teile.Length != 3)
        {
            return null;
        }

        if (teile[1].Length != 3 || teile[2].Length != 2)
        {
            return null;
        }

        if (!teile[1].All(char.IsAsciiDigit) ||
            !teile[2].All(char.IsAsciiDigit))
        {
            return null;
        }

        if (!int.TryParse(teile[1], out int nummer))
        {
            return null;
        }

        if (!int.TryParse(teile[2], out int nummer2))
        {
            return null;
        }

        if (Pruefteil(nummer) == nummer2)
        {
            return nummer;
        }

        return null;
    }
}