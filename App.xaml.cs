using aula.Contracts;

namespace aula;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
        _services.GetRequiredService<IThemePreferenceService>().ApplyTheme();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_services.GetRequiredService<AppShell>())
        {
            Title = "SkillUpPlus 2030+"
        };
    }
}
