namespace StockTvBlazor.Services;

/// <summary>
/// Die Schriften, die StockTV selbst mitbringt (<c>wwwroot/fonts</c>, SIL Open Font License).
/// </summary>
/// <remarks>
/// Gezeichnet wird im Browser, nicht auf dem Server: Schriften des Servers (Registry, <c>fc-list</c>)
/// fehlen dem Browser oft - auf dem Pi gibt es kein Segoe UI, am Windows-PC keine Pi-Schriften. Die
/// AutoFit-Groessen haengen an der Zeichenbreite; nur eine mitgelieferte Schrift sieht ueberall gleich
/// aus. Die <c>@font-face</c>-Regeln stehen in <c>app.css</c>.
/// </remarks>
public class FontService
{
	/// <summary>Standardschrift (leerer Einstellungswert).</summary>
	public const string Standard = "Inter";

	/// <summary>Schmale Schrift fuer lange Namen.</summary>
	public const string Schmal = "Roboto Condensed";

	private static readonly IReadOnlyList<string> Schriften = [Standard, Schmal];

	/// <summary>Die waehlbaren Schriften, Standard zuerst.</summary>
	public IReadOnlyList<string> GetAvailableFonts() => Schriften;

	/// <summary>
	/// Der gespeicherte Wert, wenn er eine mitgelieferte Schrift nennt, sonst <c>""</c> (Standard) -
	/// alte Einstellungen wie "Segoe UI" oder "Arial" fallen so auf den Standard zurueck.
	/// </summary>
	public static string Normalisieren(string? schrift)
		=> Schriften.FirstOrDefault(s => string.Equals(s, schrift?.Trim(), StringComparison.OrdinalIgnoreCase)) is { } s
			&& s != Standard
			? s
			: "";

	/// <summary>
	/// Der Wert fuer die CSS-Variable <c>--zeichen-faktor</c> (<c>StockTV_AutoFit.css</c>): etwa
	/// 100 / mittlere Zeichenbreite in em. Die schmale Schrift darf dadurch groesser werden - sonst
	/// saehe sie nur duenner aus. Gemessen mit langen Vereinsnamen: beide fuellen gut 90 %.
	/// </summary>
	public static int ZeichenFaktor(string? schrift)
		=> Normalisieren(schrift) == Schmal ? 170 : 150;

	/// <summary>Der Wert fuer die CSS-Variable <c>--font-family</c>.</summary>
	public static string CssFamily(string? schrift)
		=> Normalisieren(schrift) is { Length: > 0 } s
			? $"\"{s}\", \"{Standard}\", sans-serif"
			: $"\"{Standard}\", sans-serif";
}
