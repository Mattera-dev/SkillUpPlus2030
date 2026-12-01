using System.Collections.ObjectModel;
using aula.Contracts;
using aula.Domain;
using aula.Features.Tracks;
using aula.Shared;

namespace aula.Features.Progress;

public partial class LearningTimelinePage : ContentPage
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;

    public ObservableCollection<TimelineMilestone> Milestones { get; } = [];

    public LearningTimelinePage(IAuthRepository authRepository, ILearningRepository learningRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_authRepository.CurrentUser is null)
            return;

        await LoadTimelineAsync(_authRepository.CurrentUser.Email);
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    private async Task LoadTimelineAsync(string email)
    {
        var overall = await _learningRepository.GetOverallProgressAsync(email);
        var xp = await _learningRepository.GetTotalXpAsync(email);
        var milestones = await _learningRepository.BuildTimelineAsync(email);

        GlobalProgressBar.Progress = overall;
        OverallPercentLabel.Text = $"{(int)Math.Round(overall * 100)}%";
        TotalXpLabel.Text = $"★ {xp} XP";
        EnrolledCountLabel.Text = milestones.Count.ToString();
        CompletedCountLabel.Text = milestones.Count(m => m.IsCompleted).ToString();

        var level = (xp / 200) + 1;
        var rankName = level switch
        {
            1 => "Explorador Digital",
            2 => "Aprendiz 2030",
            3 => "Especialista em Evolução",
            _ => "Líder de Requalificação"
        };
        LevelSubtitleLabel.Text = $"Nível {level} • {rankName}";

        Milestones.Clear();
        foreach (var item in milestones)
        {
            Milestones.Add(item);
        }

        EmptyTimelineLabel.IsVisible = Milestones.Count == 0;
        _ = MotionEffects.AnimateListStaggerAsync(TimelineList, 75);
    }

    private async void OnMilestoneTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not TimelineMilestone milestone)
            return;

        await MotionEffects.AnimateTapAsync(sender as VisualElement);
        await Shell.Current.GoToAsync($"{nameof(TrackDetailPage)}?trackId={Uri.EscapeDataString(milestone.TrackId)}");
    }
}
