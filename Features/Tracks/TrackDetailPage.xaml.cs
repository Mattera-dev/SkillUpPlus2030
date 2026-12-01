using System.Collections.ObjectModel;
using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Tracks;

public partial class TrackDetailPage : ContentPage, IQueryAttributable, IDetailContract<LearningTrack>
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;
    private LearningTrack? _track;
    private EnrollmentRecord? _enrollment;

    public ObservableCollection<TrackModule> Modules { get; } = [];

    public TrackDetailPage(IAuthRepository authRepository, ILearningRepository learningRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;
        BindingContext = this;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("trackId", out var raw) || raw is not string trackId)
        {
            ClearForm();
            return;
        }

        var track = _learningRepository.GetTrackById(Uri.UnescapeDataString(trackId));
        if (track is null)
        {
            ClearForm();
            return;
        }

        SetForm(track);
        await RefreshEnrollmentAsync();
    }

    public void SetForm(LearningTrack dados)
    {
        _track = dados;
        Title = dados.Title;
        HeroBorder.BackgroundColor = dados.AccentColor;
        IconLabel.Text = dados.IconGlyph;
        OdsBadgeLabel.Text = dados.OdsTag;
        TitleLabel.Text = dados.Title;
        MetaLabel.Text = dados.MetaLine;
        DescriptionLabel.Text = dados.ShortDescription;
    }

    public void ClearForm()
    {
        _track = null;
        _enrollment = null;
        Modules.Clear();
    }

    private async Task RefreshEnrollmentAsync()
    {
        if (_track is null || _authRepository.CurrentUser is null)
            return;

        _enrollment = await _learningRepository.GetEnrollmentAsync(_authRepository.CurrentUser.Email, _track.Id);
        var completedCount = _enrollment?.CompletedModules ?? 0;

        Modules.Clear();
        foreach (var m in _track.Modules)
        {
            Modules.Add(new TrackModule
            {
                Order = m.Order,
                Title = m.Title,
                Duration = m.Duration,
                Summary = m.Summary,
                IsCompleted = m.Order <= completedCount
            });
        }

        var progress = _enrollment?.ProgressFraction ?? 0.0;
        TrackProgressBar.Progress = progress;
        ProgressPercentLabel.Text = $"{(int)Math.Round(progress * 100)}%";

        if (_enrollment is null)
        {
            EnrollmentStatusLabel.Text = "Você ainda não está inscrito nesta trilha.";
            ActionButton.Text = "Inscrever-se na Trilha";
            ActionButton.IsEnabled = true;
        }
        else if (_enrollment.IsCompleted)
        {
            EnrollmentStatusLabel.Text = $"Trilha concluída! Você conquistou +{_enrollment.EarnedXp} XP.";
            ActionButton.Text = "✓ Trilha Concluída";
            ActionButton.IsEnabled = false;
        }
        else
        {
            EnrollmentStatusLabel.Text = $"{_enrollment.ModulesSummary} • +{_enrollment.EarnedXp} XP acumulados";
            ActionButton.Text = $"Concluir Módulo {_enrollment.CompletedModules + 1} de {_enrollment.TotalModules}";
            ActionButton.IsEnabled = true;
        }
    }

    private async void OnActionClicked(object? sender, EventArgs e)
    {
        if (_track is null || _authRepository.CurrentUser is null)
            return;

        var email = _authRepository.CurrentUser.Email;
        if (_enrollment is null)
        {
            await _learningRepository.EnrollAsync(email, _track.Id);
            await DisplayAlertAsync("Inscrição confirmada", $"Você entrou na trilha \"{_track.Title}\"!", "OK");
        }
        else
        {
            var updated = await _learningRepository.AdvanceModuleAsync(email, _track.Id);
            if (updated.IsCompleted)
            {
                await DisplayAlertAsync("Parabéns!", $"Você concluiu a trilha \"{_track.Title}\" e ganhou +{updated.EarnedXp} XP!", "Excelente");
            }
        }

        await RefreshEnrollmentAsync();
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
