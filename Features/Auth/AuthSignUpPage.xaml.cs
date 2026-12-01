using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Auth;

public partial class AuthSignUpPage : ContentPage, IFormContract<SignUpFormModel>
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;

    public AuthSignUpPage(IAuthRepository authRepository, ILearningRepository learningRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;

        InterestPicker.ItemsSource = _learningRepository.Areas.Where(a => a != "Todas").ToList();
        InterestPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    public bool ValidaForm() => GetForm().Validate().IsValid;

    public SignUpFormModel GetForm() => new()
    {
        FullName = FullNameEntry.Text?.Trim() ?? string.Empty,
        Email = EmailEntry.Text?.Trim() ?? string.Empty,
        Password = PasswordEntry.Text ?? string.Empty,
        ConfirmPassword = ConfirmPasswordEntry.Text ?? string.Empty,
        InterestArea = InterestPicker.SelectedItem as string ?? "Inteligência Artificial",
        CareerGoal = GoalEntry.Text?.Trim() ?? string.Empty
    };

    public void SetForm(SignUpFormModel dados)
    {
        FullNameEntry.Text = dados.FullName;
        EmailEntry.Text = dados.Email;
        PasswordEntry.Text = dados.Password;
        ConfirmPasswordEntry.Text = dados.ConfirmPassword;
        GoalEntry.Text = dados.CareerGoal;

        if (InterestPicker.ItemsSource is IList<string> areas)
        {
            var idx = areas.IndexOf(dados.InterestArea);
            InterestPicker.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    public void ClearForm()
    {
        SetForm(new SignUpFormModel());
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        var form = GetForm();
        var (isValid, error) = form.Validate();
        if (!isValid)
        {
            await DisplayAlertAsync("Dados inválidos", error, "OK");
            return;
        }

        var (success, message) = await _authRepository.RegisterAsync(form);
        if (!success)
        {
            await DisplayAlertAsync("Atenção", message, "OK");
            return;
        }

        await DisplayAlertAsync("Sucesso", message, "Começar");
        await Shell.Current.GoToAsync("//app/dashboard");
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
