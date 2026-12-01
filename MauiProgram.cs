using aula.Contracts;
using aula.Features.About;
using aula.Features.Assessment;
using aula.Features.Auth;
using aula.Features.Dashboard;
using aula.Features.Profile;
using aula.Features.Progress;
using aula.Features.Tracks;
using aula.Infrastructure;
using Microsoft.Extensions.Logging;

namespace aula;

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

        // Infraestrutura e Repositórios (Clean Modular + Repository Pattern)
        builder.Services.AddSingleton<JsonStorageEngine>();
        builder.Services.AddSingleton<IThemePreferenceService, ThemePreferenceService>();
        builder.Services.AddSingleton<IAuthRepository, AuthRepository>();
        builder.Services.AddSingleton<ILearningRepository, LearningRepository>();
        builder.Services.AddSingleton<AppShell>();

        // Telas organizadas por Feature
        builder.Services.AddTransient<AuthLoginPage>();
        builder.Services.AddTransient<AuthSignUpPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<TracksCatalogPage>();
        builder.Services.AddTransient<TrackDetailPage>();
        builder.Services.AddTransient<LearningTimelinePage>();
        builder.Services.AddTransient<CompetencyCheckPage>();
        builder.Services.AddTransient<AccountProfilePage>();
        builder.Services.AddTransient<ProjectAboutPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
