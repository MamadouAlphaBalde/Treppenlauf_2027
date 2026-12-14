using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Treppenlauf_2027_Mamadou_Lenn.Models;
using IContainer = QuestPDF.Infrastructure.IContainer;

namespace TreppenlaufCSharp.Services;

/// <summary>Vier A6-Startkarten pro A4-Blatt, QR-Code und Stationskarten.</summary>
public static class KartenPdf
{
    public static void Erzeuge(IEnumerable<(int Nummer, string Vorname, string Klasse, string Code)> daten,
        string ausgabe, string logoPfad)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var karten = daten.ToList();
        foreach (var k in karten)
            if (CodePruefung.StartNummerAusCode(k.Code) != k.Nummer)
                throw new InvalidDataException($"Ungültiger Code für Startnummer {k.Nummer}.");
        byte[]? logo = File.Exists(logoPfad) ? File.ReadAllBytes(logoPfad) : null;
        Document.Create(container =>
        {
            foreach (var gruppe in karten.Chunk(4)) container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0);
                page.Content().Column(spalte =>
                {
                    {
                        spalte.Item().Height(420).Row(reihe =>
                        {
                            foreach (var k in gruppe.Take(2))
                                reihe.RelativeItem().Border(0.5f).Element(c => Karte(c, k.Nummer.ToString(), k.Vorname, k.Klasse, k.Code, logo));
                            for (int i = gruppe.Take(2).Count(); i < 2; i++) reihe.RelativeItem();
                        });
                        spalte.Item().Height(420).Row(reihe =>
                        {
                            foreach (var k in gruppe.Skip(2))
                                reihe.RelativeItem().Border(0.5f).Element(c => Karte(c, k.Nummer.ToString(), k.Vorname, k.Klasse, k.Code, logo));
                            for (int i = gruppe.Skip(2).Count(); i < 2; i++) reihe.RelativeItem();
                        });
                    }
                });
            });
        }).GeneratePdf(Path.Combine(ausgabe, "startkarten.pdf"));

        Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(0);
            page.Content().Row(row =>
            {
                row.RelativeItem().Height(420).Border(0.5f).Element(c => Karte(c, "EG", "Station", "Erdgeschoss", "STATION-EG", logo));
                row.RelativeItem().Height(420).Border(0.5f).Element(c => Karte(c, "OG9", "Station", "9. Obergeschoss", "STATION-OG9", logo));
            });
        })).GeneratePdf(Path.Combine(ausgabe, "stationskarten.pdf"));
    }

    private static void Karte(IContainer container, string nummer, string name, string klasse, string code, byte[]? logo)
    {
        container.Padding(16).Column(col =>
        {
            if (logo is not null) col.Item().Height(48).AlignCenter().Image(logo).FitArea();
            else col.Item().Height(48);
            col.Item().PaddingTop(8).AlignCenter().Text("Treppenlauf 2027").FontSize(16).Bold();
            col.Item().PaddingTop(8).AlignCenter().Text(nummer).FontSize(52).Bold();
            col.Item().PaddingTop(10).Height(140).AlignCenter().Image(Qr(code)).FitArea();
            col.Item().PaddingTop(12).AlignCenter().Text(name).FontSize(22).Bold();
            col.Item().AlignCenter().Text(klasse).FontSize(14);
            col.Item().PaddingTop(8).AlignCenter().Text(code).FontSize(10);
        });
    }
    private static byte[] Qr(string text)
    {
        using var generator = new QRCodeGenerator();
        using var daten = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.M);
        return new PngByteQRCode(daten).GetGraphic(8);
    }
}
