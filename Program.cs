using System.Net;
using System.Text;
using Treppenlauf_2027_Mamadou_Lenn;
using Treppenlauf_2027_Mamadou_Lenn.Models;
using Treppenlauf_2027_Mamadou_Lenn.Services;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://127.0.0.1:8027");
var app = builder.Build();
var daten = Path.Combine(app.Environment.ContentRootPath, "Daten");
var ausgabe = Path.Combine(app.Environment.ContentRootPath, "Ausgabe");
var dienst = new Auswertung(daten, ausgabe);
var zustand = dienst.FuehreAus();

app.MapGet("/",
    () => Results.Content(Seite("/", zustand.Lauf, zustand.Sponsoren, zustand.Ergebnis), "text/html; charset=utf-8"));
app.MapGet("/rangliste",
    () => Results.Content(Seite("/rangliste", zustand.Lauf, zustand.Sponsoren, zustand.Ergebnis),
        "text/html; charset=utf-8"));
app.MapGet("/klassen",
    () => Results.Content(Seite("/klassen", zustand.Lauf, zustand.Sponsoren, zustand.Ergebnis),
        "text/html; charset=utf-8"));
app.MapGet("/laeufer/{nummer:int}",
    (int nummer) => Results.Content(Seite($"/laeufer/{nummer}", zustand.Lauf, zustand.Sponsoren, zustand.Ergebnis),
        "text/html; charset=utf-8"));
app.MapPost("/neu", () =>
{
    zustand = dienst.FuehreAus();
    return Results.Redirect("/");
});
app.MapGet("/ergebnis.json", () => Results.File(Path.Combine(ausgabe, "ergebnis.json"), "application/json"));
app.MapGet("/startkarten", () => Results.File(Path.Combine(ausgabe, "startkarten.pdf"), "application/pdf"));
app.MapGet("/stationskarten", () => Results.File(Path.Combine(ausgabe, "stationskarten.pdf"), "application/pdf"));
app.MapGet("/logo.png",
    () => Results.File(Path.Combine(app.Environment.ContentRootPath, "ausgabe", "logo.png"), "image/png"));

//app.MapGet("/scan", (string? station) => Results.Content("scan_station/html; charset=utf-8"));

app.MapGet("/scan", (string? station) =>
{
    string html = File.ReadAllText("Ausgabe/scan_station.html");

    return Results.Content(html, "text/html; charset=utf-8");
});


app.MapPost("/scan", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();
    string station = form["station"].ToString();
    string code = form["code"].ToString().Trim();
    if (code == "STATION-EG" || code == "STATION-OG9")
        return Results.Redirect("/scan?station=" + code[8..]);
    if (station is not ("EG" or "OG9") || string.IsNullOrEmpty(code))
        return Results.BadRequest("Station oder Code fehlt.");
    ScanStation.Buchen(Path.Combine(daten, "scans.json"), code, station);
    return Results.Redirect("/scan?station=" + station);
});
app.Run();

static string Esc(string? s) => WebUtility.HtmlEncode(s ?? "");
static string Euro(decimal d) => d.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("de-DE")) + " €";

static string Kachel(string name, string wert, bool gold = false) =>
    $"<div class='kachel {(gold ? "gold" : "")}'><div class='wert'>{Esc(wert)}</div><div class='name'>{Esc(name)}</div></div>";

static string Seite(string pfad, Spendenlauf lauf, List<Sponsor> sponsoren, Ergebnis ergebnis)
{
    var rang = lauf.Laeufer.OrderByDescending(l => l.Punkte).ThenBy(l => l.Startnummer).ToList();
    decimal Spende(Laeufer l) => sponsoren.Where(s => s.Laeufer == l).Sum(s => s.Spende());
    var b = new StringBuilder();
    if (pfad == "/")
    {
        int strecken = rang.Sum(l => l.Aufstiege + l.Abstiege);
        int gestartet = rang.Count(l => l.Aufstiege + l.Abstiege + l.Verworfen > 0);
        b.Append("<div class='kacheln'>");
        b.Append(Kachel("Punkte", ergebnis.PunkteGesamt.ToString(), true));
        b.Append(Kachel("Spenden", Euro(ergebnis.SpendeGesamt), true));
        b.Append(Kachel("Angemeldet", rang.Count.ToString()));
        b.Append(Kachel("Gestartet", gestartet.ToString()));
        b.Append(Kachel("Gültige Strecken", strecken.ToString()));
        b.Append(Kachel("Stockwerke", (strecken * 9).ToString()));
        b.Append("</div><h2>Die ersten drei</h2><div class='treppe'>");
        foreach (int platz in new[] { 2, 1, 3 })
            if (rang.Count >= platz)
            {
                var l = rang[platz - 1];
                b.Append(
                    $"<a class='stufe p{platz}' href='/laeufer/{l.Startnummer}'><div class='leise'>Platz {platz}</div>" +
                    $"<strong>{Esc(l.Vorname)}</strong><div class='leise'>Nr. {l.Startnummer}, {Esc(l.Klasse)}</div><div>" +
                    $"{l.Punkte} Punkte</div></a>");
            }

        b.Append("</div>");
    }
    else if (pfad == "/rangliste")
    {
        int max = Math.Max(1, rang.FirstOrDefault()?.Punkte ?? 0);
        b.Append(
            "<h2>Rangliste</h2><div class='scroll'><table><thead><tr><th>Platz</th><th>Nr.</th><th>Vorname</th><th>" +
            "Klasse</th><th>Punkte</th><th>Leistung</th><th>Spende</th></tr></thead><tbody>");
        for (int i = 0; i < rang.Count; i++)
        {
            var l = rang[i];
            int prozent = 100 * l.Punkte / max;
            b.Append(
                $"<tr><td>{i + 1}</td><td>{l.Startnummer}</td><td><a href='/laeufer/{l.Startnummer}'>{Esc(l.Vorname)}" +
                $"</a></td><td>{Esc(l.Klasse)}</td><td>{l.Punkte}</td><td><div class='balken'><span style='width:" +
                $"{prozent}%'></span></div></td><td>{Euro(Spende(l))}</td></tr>");
        }

        b.Append("</tbody></table></div>");
    }
    else if (pfad.StartsWith("/laeufer/") && int.TryParse(pfad[9..], out int nummer))
    {
        var l = lauf.Finde(nummer);
        if (l is null) b.Append("<p>Diese Startnummer ist nicht angemeldet.</p>");
        else
        {
            b.Append(
                $"<div class='spalten'><div class='karte'><div class='nr'>{l.Startnummer}</div><div class='wer'>" +
                $"{Esc(l.Vorname)}</div><p class='leise'>{Esc(l.Klasse)}, {Esc(l.Betrieb)}</p><code>" +
                $"{Esc(l.Code())}</code></div><div><div class='kacheln'>");
            b.Append(Kachel("Platz", (rang.IndexOf(l) + 1).ToString()));
            b.Append(Kachel("Punkte", l.Punkte.ToString(), true));
            b.Append(Kachel("Aufstiege", l.Aufstiege.ToString()));
            b.Append(Kachel("Abstiege", l.Abstiege.ToString()));
            b.Append(Kachel("Verworfen", l.Verworfen.ToString()));
            b.Append(Kachel("Spende", Euro(Spende(l)), true));
            b.Append("</div><h2>Zusagen</h2><table><tr><th>Sponsor</th><th>Spende</th></tr>");
            foreach (var s in sponsoren.Where(s => s.Laeufer == l))
                b.Append($"<tr><td>{Esc(s.Name)}</td><td>{Euro(s.Spende())}</td></tr>");
            b.Append("</table></div></div>");
        }
    }
    else if (pfad == "/klassen")
    {
        b.Append(
            "<h2>Wertung je Klasse</h2><table><tr><th>Klasse</th><th>Aktive Starter</th><th>Punkte im Schnitt</th>" +
            "<th>Spenden</th></tr>");
        foreach (var gruppe in rang.GroupBy(l => l.Klasse)
                     .OrderBy(g => g.Key))
        {
            var aktive = gruppe.Where(l => l.Aufstiege + l.Abstiege + l.Verworfen > 0).ToList();
            decimal durchschnitt = aktive.Count == 0 ? 0 : (decimal)aktive.Average(l => l.Punkte);
            b.Append(
                $"<tr><td>{Esc(gruppe.Key)}</td><td>{aktive.Count}</td><td>{durchschnitt:N1}</td><td>" +
                $"{Euro(gruppe.Sum(Spende))}</td></tr>");
        }

        b.Append("</table>");
    }

    string nav = string.Join("", new[] { ("/", "Übersicht"), ("/rangliste", "Rangliste"), ("/klassen", "Klassen") }
        .Select(x => $"<a {(x.Item1 == pfad ? "aria-current='page'" : "")} href='{x.Item1}'>{x.Item2}</a>"));
    return """
           <!doctype html><html lang="de"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Treppenlauf 2027</title>
           <style>
           :root{--bg:#12161b;--panel:#1b2128;--border:#333c47;--text:#eef1f4;--muted:#a4afbb;--gold:#f2c14e}
           *{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--text);font:17px/1.5 system-ui,
           Segoe UI,sans-serif}
           header{display:flex;align-items:center;gap:24px;flex-wrap:wrap;padding:22px 32px 0}
           header img{width:115px;height:58px;object-fit:contain;background:black;border-radius:8px;padding:4px}
           h1{font-size:1.6rem;margin:0}nav{display:flex;gap:6px;flex-wrap:wrap}nav a{padding:8px 
           14px;border-radius:30px;color:var(--muted);text-decoration:none}nav a[aria-current]
           {background:var(--gold);color:#1b1400;font-weight:700}
           main{padding:22px 32px 40px;max-width:1180px}h2{font-size:1.2rem;margin:30px 0 12px}
           .kacheln{display:grid;grid-template-columns:repeat(auto-fit,minmax(175px,1fr));gap:14px}
           .kachel,.karte{background:var(--panel);border:1px solid var(--border);border-radius:14px;padding:18px 20px}
           .wert{font-size:2.25rem;font-weight:750;overflow-wrap:anywhere}.name,.leise{color:var(--muted)}.gold 
           .wert{color:var(--gold)}
           .treppe{display:flex;align-items:flex-end;gap:14px;margin-top:8px}.stufe{flex:1;min-width:0;
           background:var(--panel);border:1px solid var(--border);border-radius:14px 14px 0 0;
           padding:16px;text-align:center;text-decoration:none;color:var(--text)}.stufe strong{display:block;
           font-size:1.3rem}.p1{min-height:190px;border-color:var(--gold)}.p1 
           strong{color:var(--gold)}.p2{min-height:150px}.p3{min-height:120px}
           table{width:100%;border-collapse:collapse}td,th{padding:11px 12px;text-align:left;border-bottom:1px 
           solid var(--border)}th{color:var(--muted)}td a{color:var(--text)}.scroll{overflow-x:auto}.balken
           {min-width:100px;background:var(--border);height:10px;border-radius:5px}.balken 
           span{display:block;height:100%;background:var(--gold);border-radius:5px}
           .spalten{display:grid;grid-template-columns:minmax(240px,1fr) minmax(300px,2fr);gap:20px}.nr{font-size:4rem;
           font-weight:800;color:var(--gold)}.wer{font-size:1.5rem;font-weight:700}code{background:#12161b;padding:5px 
           10px;border-radius:5px}
           button,.btn{background:#28303a;color:var(--text);border:1px solid var(--border);
           border-radius:10px;padding:10px 15px;cursor:pointer;text-decoration:none;
           font:inherit}button:hover,.btn:hover{border-color:var(--gold)}form{margin:0}
           footer{padding:0 32px 30px;color:var(--muted);font-size:.85rem}
           @media(max-width:800px){header,main{padding-left:16px;padding-right:16px}.spalten{grid-template-columns:1fr}
           .treppe{gap:5px}.stufe{padding:9px}}
           </style></head><body><header><img src="../logo.png" alt="ibbtown lab Logo"><h1>Treppenlauf 2027</h1>
           <nav aria-label="Ansichten">__NAV__</nav>
           <form method="post" action="/neu"><button type="submit">Neu auswerten</button></form></header><main>__BODY__
           <p><a class="btn" href="/startkarten">Startkarten PDF</a> <a class="btn" href="/stationskarten">
           Stationskarten PDF</a> <a class="btn" href="/scan">Scan-Station</a> 
           <a class="btn" href="/ergebnis.json">Ergebnis JSON</a></p></main>
           <footer>Mamadou Alpha Balde und Lenn Wiesch | ITM1 | Margot Friedländer Berufskolleg <br> Die ibbtown lab GmbH
           ist ein erfundenes Modellunternehmen. Alle Personen und Betriebe sind erfunden. Die Oberfläche läuft nur auf 
           diesem Rechner.</footer></body></html>
           """.Replace("__NAV__", nav).Replace("__BODY__", b.ToString());
}

/*static string ScanSeite(string? station) => ("""
                                             <!doctype html><html lang="de"><meta charset="utf-8"><meta name="viewport" 
                                             content="width=device-width,initial-scale=1"><title>Scan-Station</title>
                                             <style>body{background:#12161b;color:#eef1f4;font:18px system-ui;
                                             max-width:580px;margin:50px auto;padding:20px}input,select,
                                             button{font:inherit;padding:12px;margin:8px 0;width:100%;
                                             border-radius:8px}button{background:#f2c14e;border:0;cursor:pointer}</style>
                                             <h1>Scan-Station</h1><p>Handscanner oder Tastatur: 

                                             Code eingeben und Enter drücken. Stationskarten STATION-EG und STATION-OG9 
                                             wechseln die Station.</p>
                                             <form method="post" action="/scan"><label>Station<select name="station" 
                                             id="station"><option>EG</option><option>OG9</option></select></label><label>
                                             Teilnehmercode<input name="code" autofocus required placeholder="TL-001-64">
                                             </label><button type="submit">Scan speichern</button></form><a href="/">Zur
                                              Übersicht</a>
                                             </html>
                                             """).Replace("<option>EG</option>",
        station == "OG9" ? "<option>EG</option>" : "<option selected>EG</option>")
    .Replace("<option>OG9</option>", station == "OG9" ? "<option selected>OG9</option>" : "<option>OG9</option>");*/