using aula.Contracts;

namespace aula.Infrastructure;

public sealed class ThemePreferenceService : IThemePreferenceService
{
    private const string DarkModeKey = "skillup_dark_mode";

    public event EventHandler<bool>? ThemeChanged;

    public bool IsDarkMode
    {
        get => Preferences.Default.Get(DarkModeKey, false);
        set
        {
            if (Preferences.Default.Get(DarkModeKey, false) == value &&
                Application.Current?.UserAppTheme == (value ? AppTheme.Dark : AppTheme.Light))
            {
                return;
            }

            Preferences.Default.Set(DarkModeKey, value);
            ApplyTheme();
            ThemeChanged?.Invoke(this, value);
        }
    }

    public void ApplyTheme()
    {
        if (Application.Current is null)
            return;

        Application.Current.UserAppTheme = Preferences.Default.Get(DarkModeKey, false)
            ? AppTheme.Dark
            : AppTheme.Light;
    }
}
