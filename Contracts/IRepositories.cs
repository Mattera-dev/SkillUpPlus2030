using aula.Domain;

namespace aula.Contracts;

public interface IAuthRepository
{
    UserAccount? CurrentUser { get; }
    bool IsAuthenticated { get; }

    Task InitializeAsync();
    Task<(bool Success, string Message)> RegisterAsync(SignUpFormModel form);
    Task<(bool Success, string Message)> LoginAsync(LoginFormModel form);
    Task<(bool Success, string Message)> UpdateProfileAsync(ProfileFormModel form);
    Task LogoutAsync();
}

public interface ILearningRepository
{
    IReadOnlyList<string> Areas { get; }
    IReadOnlyList<LearningTrack> GetAllTracks();
    IReadOnlyList<LearningTrack> FilterTracks(TrackFilterFormModel filter);
    LearningTrack? GetTrackById(string trackId);

    Task<IReadOnlyList<EnrollmentRecord>> GetUserEnrollmentsAsync(string userEmail);
    Task<EnrollmentRecord?> GetEnrollmentAsync(string userEmail, string trackId);
    Task<EnrollmentRecord> EnrollAsync(string userEmail, string trackId);
    Task<EnrollmentRecord> AdvanceModuleAsync(string userEmail, string trackId);
    Task<IReadOnlyList<TimelineMilestone>> BuildTimelineAsync(string userEmail);
    Task<double> GetOverallProgressAsync(string userEmail);
    Task<int> GetTotalXpAsync(string userEmail);

    Task<IReadOnlyList<LearningTrack>> GetRecommendedTracksAsync(string userEmail, string? primaryArea);
    Task<SkillAssessment> SaveAssessmentAsync(string userEmail, AssessmentFormModel form);
    Task<IReadOnlyList<SkillAssessment>> GetAssessmentsAsync(string userEmail);
}

public interface IThemePreferenceService
{
    event EventHandler<bool>? ThemeChanged;
    bool IsDarkMode { get; set; }
    void ApplyTheme();
}
