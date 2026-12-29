using System.Text.RegularExpressions;
using StockTvBlazor.Settings;

namespace StockTvBlazor.Tests.Settings;

/// <summary>
/// Die Ziel-Kacheln (/ziel-kacheln) folgen den Layout- und Schriftstaerke-Einstellungen wie die
/// uebrigen Anzeigeseiten: jede gesendete Variable wird im CSS gelesen und umgekehrt.
/// </summary>
public class ZielKachelnLayoutTests
{
	[Fact]
	public void Vorgaben_entsprechen_dem_bisherigen_CSS_und_ergeben_100()
	{
		var l = new TableLayoutSettings();

		Assert.Equal(100, l.KachelKopfHeight + l.KachelReiheHeight + l.KachelAufgabeHeight + l.KachelFussHeight, precision: 6);
		Assert.Equal(100, l.KachelNameHeight + l.KachelSummeHeight + l.KachelPunkteHeight, precision: 6);
		Assert.Equal(100, l.KachelAufgabeTextWidth + l.KachelErlaubtWidth, precision: 6);
		Assert.Equal(100, l.KachelLetzterWidth + l.KachelEingabeWidth + l.KachelGesamtWidth, precision: 6);
		Assert.Equal(30, l.KachelUhrWidth);

		var w = new CellFontWeightSettings();
		Assert.Equal([600, 700, 400, 700, 600, 700, 700, 700],
		[
			w.KachelSpielernameWeight, w.KachelUhrWeight, w.KachelTeilWeight, w.KachelSummeWeight,
			w.KachelAufgabeWeight, w.KachelLetzterWertWeight, w.KachelEingabeWeight, w.KachelGesamtWeight,
		]);
	}

	[Fact]
	public void Geaenderte_Werte_landen_in_den_Variablen()
	{
		var l = new TableLayoutSettings { KachelReiheHeight = 45.5, KachelUhrWidth = 25 };
		var w = new CellFontWeightSettings { KachelSummeWeight = 900 };

		Assert.Contains("--layout-zk-reihe-height:45.5%;", l.ToCssVariables());
		Assert.Contains("--layout-zk-uhr-width:25vw;", l.ToCssVariables());
		Assert.Contains("--fontweight-zk-summe:900;", w.ToCssVariables());
	}

	[Fact]
	public void Jede_Kachel_Variable_wird_gesendet_und_im_CSS_gelesen()
	{
		var gesendet = Variablen(new TableLayoutSettings().ToCssVariables() + new CellFontWeightSettings().ToCssVariables(), @"(--(?:layout|fontweight)-zk-[a-z-]+):");
		var css = File.ReadAllText(Pfad("StockTvBlazor", "Components", "Pages", "ZielKacheln.razor.css"));
		var gelesen = Variablen(css, @"var\((--(?:layout|fontweight)-zk-[a-z-]+)");

		Assert.Equal(13 + 8, gesendet.Count);
		Assert.Equal(gesendet, gelesen);
	}

	[Fact]
	public void Seite_haengt_beide_Variablensaetze_an()
	{
		var razor = File.ReadAllText(Pfad("StockTvBlazor", "Components", "Pages", "ZielKacheln.razor"));

		Assert.Contains("GetTableLayoutCssVariables()", razor);
		Assert.Contains("GetCellFontWeightCssVariables()", razor);
	}

	private static SortedSet<string> Variablen(string text, string muster)
		=> new(Regex.Matches(text, muster).Select(m => m.Groups[1].Value));

	private static string Pfad(params string[] teile)
	{
		var dir = new DirectoryInfo(AppContext.BaseDirectory);
		while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "StockTV.slnx")))
			dir = dir.Parent;
		return Path.Combine([dir?.FullName ?? throw new InvalidOperationException("StockTV.slnx nicht gefunden"), .. teile]);
	}
}
