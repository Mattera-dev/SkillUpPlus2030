using aula.Contracts;
using aula.Features.Auth;
using aula.Features.Tracks;

namespace aula;

public partial class AppShell : Shell
{
    private readonly IThemePreferenceService _themeService;
    private readonly IAuthRepository _authRepository;
    private bool _isSyncingTheme;

    public AppShell(IThemePreferenceService themeService, IAuthRepository authRepository)
    {
        InitializeComponent();
        _themeService = themeService;
        _authRepository = authRepository;

        // 3. Navegação por Pilhas (Stack Navigation)
        Routing.RegisterRoute(nameof(AuthSignUpPage), typeof(AuthSignUpPage));
        Routing.RegisterRoute(nameof(TrackDetailPage), typeof(TrackDetailPage));

        SyncDarkModeSwitch(_themeService.IsDarkMode);
        _themeService.ThemeChanged += (_, isDark) => SyncDarkModeSwitch(isDark);
    }

    private void SyncDarkModeSwitch(bool isDark)
    {
        _isSyncingTheme = true;
        FlyoutDarkModeSwitch.IsToggled = isDark;
        _isSyncingTheme = false;
    }

    private void OnFlyoutDarkModeToggled(object? sender, ToggledEventArgs e)
    {
        if (_isSyncingTheme)
            return;

        _themeService.IsDarkMode = e.Value;
    }

    private async void OnLogoutMenuClicked(object? sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        await _authRepository.LogoutAsync();
        await GoToAsync("//login");
    }
}
