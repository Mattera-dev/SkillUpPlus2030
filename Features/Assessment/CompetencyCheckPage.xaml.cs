using System.Collections.ObjectModel;
using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Assessment;

public partial class CompetencyCheckPage : ContentPage, IFormContract<AssessmentFormModel>
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;

    public ObservableCollection<SkillAssessment> History { get; } = [];

    public CompetencyCheckPage(IAuthRepository authRepository, ILearningRepository learningRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;
        BindingContext = this;

        FocusAreaPicker.ItemsSource = _learningRepository.Areas.Where(a => a != "Todas").ToList();
        SetForm(new AssessmentFormModel());
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadHistoryAsync();
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    public bool ValidaForm() => GetForm().Validate().IsValid;

    public AssessmentFormModel GetForm() => new()
    {
        FocusArea = FocusAreaPicker.SelectedItem as string ?? "Inteligência Artificial",
        DigitalFluency = (int)Math.Round(DigitalSlider.Value),
        AiReadiness = (int)Math.Round(AiSlider.Value),
        SoftSkills = (int)Math.Round(SoftSlider.Value),
        Sustainability = (int)Math.Round(EsgSlider.Value)
    };

    public void SetForm(AssessmentFormModel dados)
    {
        if (FocusAreaPicker.ItemsSource is IList<string> areas)
        {
            var idx = areas.IndexOf(dados.FocusArea);
            FocusAreaPicker.SelectedIndex = idx >= 0 ? idx : 0;
        }

        DigitalSlider.Value = dados.DigitalFluency;
        AiSlider.Value = dados.AiReadiness;
        SoftSlider.Value = dados.SoftSkills;
        EsgSlider.Value = dados.Sustainability;
        UpdateSliderLabels();
    }

    public void ClearForm()
    {
        SetForm(new AssessmentFormModel());
    }

    private void OnSliderChanged(object? sender, ValueChangedEventArgs e) => UpdateSliderLabels();

    private void UpdateSliderLabels()
    {
        DigitalValueLabel.Text = $"{(int)Math.Round(DigitalSlider.Value)} / 5";
        AiValueLabel.Text = $"{(int)Math.Round(AiSlider.Value)} / 5";
        SoftValueLabel.Text = $"{(int)Math.Round(SoftSlider.Value)} / 5";
        EsgValueLabel.Text = $"{(int)Math.Round(EsgSlider.Value)} / 5";
    }

    private async Task LoadHistoryAsync()
    {
        if (_authRepository.CurrentUser is null)
            return;

        var items = await _learningRepository.GetAssessmentsAsync(_authRepository.CurrentUser.Email);
        History.Clear();
        foreach (var item in items)
        {
            History.Add(item);
        }

        EmptyHistoryLabel.IsVisible = History.Count == 0;
    }

    private async void OnSaveAssessmentClicked(object? sender, EventArgs e)
    {
        if (_authRepository.CurrentUser is null)
            return;

        var form = GetForm();
        var (isValid, error) = form.Validate();
        if (!isValid)
        {
            await DisplayAlertAsync("Atenção", error, "OK");
            return;
        }

        var saved = await _learningRepository.SaveAssessmentAsync(_authRepository.CurrentUser.Email, form);
        await LoadHistoryAsync();
        await DisplayAlertAsync("Recomendação Gerada", saved.RecommendationSummary, "OK");
    }

    private void OnClearClicked(object? sender, EventArgs e) => ClearForm();

    private async void OnBackClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//app/dashboard");
}
