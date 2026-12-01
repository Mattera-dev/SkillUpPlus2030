using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Profile;

public partial class AccountProfilePage : ContentPage, IFormContract<ProfileFormModel>
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;
    private readonly IThemePreferenceService _themeService;
    private bool _isSyncingTheme;

    public AccountProfilePage(
        IAuthRepository authRepository,
        ILearningRepository learningRepository,
        IThemePreferenceService themeService)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;
        _themeService = themeService;

        InterestPicker.ItemsSource = _learningRepository.Areas.Where(a => a != "Todas").ToList();
        _themeService.ThemeChanged += (_, isDark) => SyncThemeSwitch(isDark);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        SyncThemeSwitch(_themeService.IsDarkMode);

        var user = _authRepository.CurrentUser;
        if (user is not null)
        {
            AvatarInitialsLabel.Text = user.Initials;
            ProfileNameHeader.Text = user.FullName;
            ProfileEmailHeader.Text = user.Email;
            SetForm(new ProfileFormModel
            {
                FullName = user.FullName,
                InterestArea = user.InterestArea,
                CareerGoal = user.CareerGoal
            });
        }

        _ = MotionEffects.AnimatePageAsync(Content);
    }

    public bool ValidaForm() => GetForm().Validate().IsValid;

    public ProfileFormModel GetForm() => new()
    {
        FullName = FullNameEntry.Text?.Trim() ?? string.Empty,
        InterestArea = InterestPicker.SelectedItem as string ?? "Inteligência Artificial",
        CareerGoal = GoalEntry.Text?.Trim() ?? string.Empty
    };

    public void SetForm(ProfileFormModel dados)
    {
        FullNameEntry.Text = dados.FullName;
        GoalEntry.Text = dados.CareerGoal;

        if (InterestPicker.ItemsSource is IList<string> areas)
        {
            var idx = areas.IndexOf(dados.InterestArea);
            InterestPicker.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    public void ClearForm()
    {
        SetForm(new ProfileFormModel());
    }

    private void SyncThemeSwitch(bool isDark)
    {
        _isSyncingTheme = true;
        DarkModeSwitch.IsToggled = isDark;
        _isSyncingTheme = false;
    }

    private void OnDarkModeToggled(object? sender, ToggledEventArgs e)
    {
        if (_isSyncingTheme)
            return;

        _themeService.IsDarkMode = e.Value;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var form = GetForm();
        var (isValid, error) = form.Validate();
        if (!isValid)
        {
            await DisplayAlertAsync("Atenção", error, "OK");
            return;
        }

        var (success, message) = await _authRepository.UpdateProfileAsync(form);
        if (!success)
        {
            await DisplayAlertAsync("Erro", message, "OK");
            return;
        }

        if (_authRepository.CurrentUser is not null)
        {
            AvatarInitialsLabel.Text = _authRepository.CurrentUser.Initials;
            ProfileNameHeader.Text = _authRepository.CurrentUser.FullName;
        }

        await DisplayAlertAsync("Sucesso", message, "OK");
    }

    private void OnClearClicked(object? sender, EventArgs e) => ClearForm();

    private async void OnBackClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//app/dashboard");

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        await _authRepository.LogoutAsync();
        await Shell.Current.GoToAsync("//login");
    }
}
