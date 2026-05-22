using CustomTeamRacingLauncher.Services;
using Microsoft.Extensions.Logging;

namespace CustomTeamRacingLauncher;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		builder.Services.AddSingleton(sp =>
		{
			var client = new HttpClient();
			client.DefaultRequestHeaders.UserAgent.ParseAdd("CustomTeamRacingLauncher/1.0");
			return client;
		});
		builder.Services.AddSingleton<CtrApiService>();
		builder.Services.AddTransient<MainPage>();

		return builder.Build();
	}
}
