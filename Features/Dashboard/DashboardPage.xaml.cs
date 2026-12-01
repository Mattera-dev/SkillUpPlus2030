using System.Collections.ObjectModel;
using aula.Contracts;
using aula.Domain;
using aula.Features.Tracks;
using aula.Shared;

namespace aula.Features.Dashboard;

public partial class DashboardPage : ContentPage
{
    private readonly IAuthRepository _authRepository;
    private readonly ILearningRepository _learningRepository;

    public ObservableCollection<EnrollmentRecord> ActiveEnrollments { get; } = [];
    public ObservableCollection<LearningTrack> RecommendedTracks { get; } = [];

    public DashboardPage(IAuthRepository authRepository, ILearningRepository learningRepository)
    {
        InitializeComponent();
        _authRepository = authRepository;
        _learningRepository = learningRepository;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _authRepository.InitializeAsync();

        if (!_authRepository.IsAuthenticated || _authRepository.CurrentUser is null)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        await LoadDashboardAsync(_authRepository.CurrentUser);
        _ = MotionEffects.AnimatePageAsync(Content);
    }

    private async Task LoadDashboardAsync(UserAccount user)
    {
        GreetingLabel.Text = $"Olá, {user.FirstName}!";
        InterestSubtitleLabel.Text = $"Foco atual: {user.InterestArea} • {user.CareerGoal}";

        var progress = await _learningRepository.GetOverallProgressAsync(user.Email);
        var xp = await _learningRepository.GetTotalXpAsync(user.Email);

        OverallProgressBar.Progress = progress;
        OverallPercentLabel.Text = $"{(int)Math.Round(progress * 100)}%";
        XpBadgeLabel.Text = $"★ {xp} XP";

        var enrollments = await _learningRepository.GetUserEnrollmentsAsync(user.Email);
        ActiveEnrollments.Clear();
        foreach (var item in enrollments.Take(3))
        {
            ActiveEnrollments.Add(item);
        }
        NoEnrollmentsLabel.IsVisible = ActiveEnrollments.Count == 0;

        var recommended = await _learningRepository.GetRecommendedTracksAsync(user.Email, user.InterestArea);
        RecommendedTracks.Clear();
        foreach (var track in recommended)
        {
            RecommendedTracks.Add(track);
        }

        _ = MotionEffects.AnimateListStaggerAsync(RecommendedList, 70);
    }

    private async void OnEnrollmentTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not EnrollmentRecord enrollment)
            return;

        await MotionEffects.AnimateTapAsync(sender as VisualElement);
        await Shell.Current.GoToAsync($"{nameof(TrackDetailPage)}?trackId={Uri.EscapeDataString(enrollment.TrackId)}");
    }

    private async void OnTrackTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not LearningTrack track)
            return;

        await MotionEffects.AnimateTapAsync(sender as VisualElement);
        await Shell.Current.GoToAsync($"{nameof(TrackDetailPage)}?trackId={Uri.EscapeDataString(track.Id)}");
    }

    private async void OnGoToTracksClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//app/tracks");

    private async void OnGoToProgressClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//app/timeline");

    private async void OnGoToAssessmentClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync("//assessment");
}
