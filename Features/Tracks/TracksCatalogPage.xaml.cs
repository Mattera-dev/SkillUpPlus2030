using System.Collections.ObjectModel;
using aula.Contracts;
using aula.Domain;
using aula.Shared;

namespace aula.Features.Tracks;

public partial class TracksCatalogPage : ContentPage, IFormContract<TrackFilterFormModel>
{
    private readonly ILearningRepository _learningRepository;
    private readonly IReadOnlyList<string> _levels = ["Todos", "Iniciante", "Intermediário", "Avançado"];
    private bool _isReady;
    private int _staggerIndex;

    public ObservableCollection<LearningTrack> FilteredTracks { get; } = [];

    public TracksCatalogPage(ILearningRepository learningRepository)
    {
        InitializeComponent();
        _learningRepository = learningRepository;
        BindingContext = this;

        AreaPicker.ItemsSource = _learningRepository.Areas.ToList();
        LevelPicker.ItemsSource = _levels.ToList();
        SetForm(new TrackFilterFormModel());
        _isReady = true;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ApplyFilter();
    }

    public bool ValidaForm() => GetForm().Validate().IsValid;

    public TrackFilterFormModel GetForm() => new()
    {
        SearchQuery = TrackSearchBar.Text?.Trim() ?? string.Empty,
        SelectedArea = AreaPicker.SelectedItem as string ?? "Todas",
        SelectedLevel = LevelPicker.SelectedItem as string ?? "Todos"
    };

    public void SetForm(TrackFilterFormModel dados)
    {
        TrackSearchBar.Text = dados.SearchQuery;

        var areas = _learningRepository.Areas;
        var areaIdx = -1;
        for (var i = 0; i < areas.Count; i++)
        {
            if (string.Equals(areas[i], dados.SelectedArea, StringComparison.OrdinalIgnoreCase))
            {
                areaIdx = i;
                break;
            }
        }
        AreaPicker.SelectedIndex = areaIdx >= 0 ? areaIdx : 0;

        var lvlIdx = -1;
        for (var i = 0; i < _levels.Count; i++)
        {
            if (string.Equals(_levels[i], dados.SelectedLevel, StringComparison.OrdinalIgnoreCase))
            {
                lvlIdx = i;
                break;
            }
        }
        LevelPicker.SelectedIndex = lvlIdx >= 0 ? lvlIdx : 0;
    }

    public void ClearForm()
    {
        SetForm(new TrackFilterFormModel());
    }

    private void ApplyFilter()
    {
        if (!ValidaForm())
            return;

        var results = _learningRepository.FilterTracks(GetForm());
        _staggerIndex = 0;
        FilteredTracks.Clear();
        foreach (var track in results)
        {
            FilteredTracks.Add(track);
        }

        CountLabel.Text = $"{results.Count} trilha(s) encontrada(s)";
    }

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        if (_isReady)
            ApplyFilter();
    }

    private void OnApplyFilterClicked(object? sender, EventArgs e) => ApplyFilter();

    private void OnClearClicked(object? sender, EventArgs e)
    {
        ClearForm();
        ApplyFilter();
    }

    private void OnTrackCardLoaded(object? sender, EventArgs e)
    {
        if (sender is not VisualElement card)
            return;

        var idx = Math.Min(_staggerIndex++, 6);
        _ = MotionEffects.AnimateItemAsync(card, idx * 65);
    }

    private async void OnTrackTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not LearningTrack track)
            return;

        await MotionEffects.AnimateTapAsync(sender as VisualElement);
        await Shell.Current.GoToAsync($"{nameof(TrackDetailPage)}?trackId={Uri.EscapeDataString(track.Id)}");
    }
}
