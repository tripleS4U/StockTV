using StockTvBlazor.Services;

namespace StockTvBlazor.Tests.Services;

/// <summary>Nur mitgelieferte Schriften sind waehlbar; alte Systemschriften fallen auf den Standard.</summary>
public class FontServiceTests
{
	[Fact]
	public void Waehlbar_sind_nur_die_mitgelieferten_Schriften()
	{
		Assert.Equal(["Inter", "Roboto Condensed"], new FontService().GetAvailableFonts());
	}

	[Theory]
	[InlineData(null, "")]
	[InlineData("", "")]
	[InlineData("Inter", "")]                 // Standard wird leer gespeichert
	[InlineData("Segoe UI", "")]              // alte Einstellung vom Windows-Server
	[InlineData("DejaVu Sans", "")]           // alte Einstellung vom Pi
	[InlineData("Roboto Condensed", "Roboto Condensed")]
	[InlineData(" roboto condensed ", "Roboto Condensed")]
	public void Normalisieren(string? gespeichert, string erwartet)
	{
		Assert.Equal(erwartet, FontService.Normalisieren(gespeichert));
	}

	[Fact]
	public void CssFamily_endet_immer_bei_der_mitgelieferten_Standardschrift()
	{
		Assert.Equal("\"Inter\", sans-serif", FontService.CssFamily(""));
		Assert.Equal("\"Inter\", sans-serif", FontService.CssFamily("Arial"));
		Assert.Equal("\"Roboto Condensed\", \"Inter\", sans-serif", FontService.CssFamily("Roboto Condensed"));
	}

	[Fact]
	public void Schmale_Schrift_bekommt_groesseren_Zeichenfaktor()
	{
		Assert.Equal(150, FontService.ZeichenFaktor(""));
		Assert.Equal(150, FontService.ZeichenFaktor("Segoe UI"));
		Assert.Equal(170, FontService.ZeichenFaktor("Roboto Condensed"));
	}

	[Fact]
	public void Schriftdateien_und_Lizenzen_liegen_in_wwwroot()
	{
		var fonts = Path.Combine(ProjektOrdner(), "StockTvBlazor", "wwwroot", "fonts");
		foreach (var datei in new[] { "Inter.woff2", "RobotoCondensed.woff2", "OFL-Inter.txt", "OFL-RobotoCondensed.txt" })
			Assert.True(File.Exists(Path.Combine(fonts, datei)), datei);

		var css = File.ReadAllText(Path.Combine(ProjektOrdner(), "StockTvBlazor", "wwwroot", "app.css"));
		Assert.Contains("url(\"fonts/Inter.woff2\")", css);
		Assert.Contains("url(\"fonts/RobotoCondensed.woff2\")", css);
	}

	private static string ProjektOrdner()
	{
		var dir = new DirectoryInfo(AppContext.BaseDirectory);
		while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StockTV.slnx")))
			dir = dir.Parent;
		return dir?.FullName ?? throw new InvalidOperationException("StockTV.slnx nicht gefunden");
	}
}
