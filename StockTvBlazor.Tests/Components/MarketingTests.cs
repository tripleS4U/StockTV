using Bunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using StockTvBlazor.Api;
using StockTvBlazor.Components.Pages;
using StockTvBlazor.Services;

namespace StockTvBlazor.Tests.Components;

/// <summary>GoToImage ohne hochgeladenes Bild zeigt das StockTV-Logo.</summary>
[Collection("MarketingBild")]   // gemeinsamer Ordner _config/marketing
public class MarketingTests : BunitContext
{
	private readonly MarketingImageService _images = new(NullLogger<MarketingImageService>.Instance);
	private readonly SettingsService _settings = new(NullLogger<SettingsService>.Instance, new FileLoggerProvider());

	public MarketingTests()
	{
		_images.Clear();
		Services.AddSingleton(_images);
		Services.AddSingleton(_settings);
	}

	[Fact]
	public void Ohne_Bild_erscheint_das_StockTV_Logo()
	{
		var cut = Render<Marketing>();

		var img = cut.Find("img");
		Assert.Equal("/images/StockTV_Logo.png", img.GetAttribute("src"));
		Assert.DoesNotContain("Kein Bild", cut.Markup);
	}

	[Fact]
	public async Task Mit_Bild_erscheint_das_Werbebild()
	{
		byte[] png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0];
		await _images.SaveAsync(png, "werbung.png", ".png");
		try
		{
			var cut = Render<Marketing>();
			Assert.StartsWith("/marketing/image", cut.Find("img").GetAttribute("src"));
		}
		finally
		{
			_images.Clear();
		}
	}

	[Fact]
	public void Show_ohne_Bild_wechselt_trotzdem_und_meldet_das_Logo()
	{
		var queue = new GameCommandQueue(NullLogger<GameCommandQueue>.Instance);
		var controller = new ImageController(_images, _settings, queue, NullLogger<ImageController>.Instance);

		var antwort = Assert.IsType<AcceptedResult>(controller.Show().Result);

		Assert.Equal("Logo", Assert.IsType<ActionResponse>(antwort.Value).Status);
	}
}
