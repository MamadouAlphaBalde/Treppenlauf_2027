using System.Net;
using System.Text;
namespace Treppenlauf_2027_Mamadou_Lenn.Services;
public static class Startkarten
{
    public static void Schreibe(IEnumerable<(int Nummer, string Vorname, string Klasse, string Code)> daten, string ordner)
    {
        var html = new StringBuilder("<html lang='de'><meta charset='utf-8'><title>Startkarten</title><style>body{font-family:Arial}.karte{display:inline-block;border:2px solid #236;padding:22px;margin:12px;border-radius:12px;min-width:200px}strong{font-size:24px}</style><h1>Startkarten</h1>");
        foreach (var (nummer, vorname, klasse, code) in daten)
            html.Append($"<section class='karte'><strong>#{nummer:D3}</strong><p>{WebUtility.HtmlEncode(vorname)} | {WebUtility.HtmlEncode(klasse)}</p><code>{WebUtility.HtmlEncode(code)}</code></section>");
        html.Append("</html>");
        File.WriteAllText(Path.Combine(ordner, "startkarten.html"), html.ToString());
    }
}