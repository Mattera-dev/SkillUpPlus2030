using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Auth;

public partial class AuthLoginPage : ContentPage, IFormContract<LoginFormModel>
{
    private readonly IAuthRepository _authRepository;

    public AuthLoginPage(IAuthRepository authRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _authRepository.InitializeAsync();

        if (_authRepository.IsAuthenticated)
        {
            await Shell.Current.GoToAsync("//app/dashboard");
            return;
        }

        _ = MotionEffects.AnimatePageAsync(Content);
    }

    public bool ValidaForm() => GetForm().Validate().IsValid;

    public LoginFormModel GetForm() => new()
    {
        Email = EmailEntry.Text?.Trim() ?? string.Empty,
        Password = PasswordEntry.Text ?? string.Empty
    };

    public void SetForm(LoginFormModel dados)
    {
        EmailEntry.Text = dados.Email;
        PasswordEntry.Text = dados.Password;
    }

    public void ClearForm()
    {
        SetForm(new LoginFormModel());
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        var form = GetForm();
        var (isValid, error) = form.Validate();
        if (!isValid)
        {
            await DisplayAlertAsync("Atenção", error, "OK");
            return;
        }

        LoginButton.IsEnabled = false;
        try
        {
            var (success, message) = await _authRepository.LoginAsync(form);
            if (!success)
            {
                await DisplayAlertAsync("Login inválido", message, "OK");
                return;
            }

            ClearForm();
            await Shell.Current.GoToAsync("//app/dashboard");
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }

    private async void OnGoToSignUpClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AuthSignUpPage));
    }

    private void OnFillDemoAccountClicked(object? sender, EventArgs e)
    {
        SetForm(new LoginFormModel
        {
            Email = "aluno@skillup.com",
            Password = "123456"
        });
    }
}
