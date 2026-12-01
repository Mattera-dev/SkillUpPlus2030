namespace aula.Domain;

public sealed class TrackModule
{
    public int Order { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }

    public string StatusIcon => IsCompleted ? "✓" : Order.ToString();
    public Color StatusColor => IsCompleted ? Color.FromArgb("#0F766E") : Color.FromArgb("#94A3B8");
}

public sealed class LearningTrack : EntityBase
{
    public string Title { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Level { get; set; } = "Iniciante";
    public string DurationLabel { get; set; } = string.Empty;
    public int XpReward { get; set; } = 150;
    public string OdsTag { get; set; } = "ODS 4 • ODS 8";
    public string ShortDescription { get; set; } = string.Empty;
    public string AccentHex { get; set; } = "#0F766E";
    public string IconGlyph { get; set; } = "⚡";
    public List<TrackModule> Modules { get; set; } = [];

    public Color AccentColor => Color.TryParse(AccentHex, out var c) ? c : Color.FromArgb("#0F766E");
    public string MetaLine => $"{Area} • {Level} • {DurationLabel} • +{XpReward} XP";

    public override string GetDisplaySummary() => $"{Title} ({Area} - {Level})";
}

public sealed class TrackFilterFormModel : ValidatedFormBase
{
    public string SearchQuery { get; set; } = string.Empty;
    public string SelectedArea { get; set; } = "Todas";
    public string SelectedLevel { get; set; } = "Todos";

    public override (bool IsValid, string ErrorMessage) Validate() => (true, string.Empty);

    public bool Matches(LearningTrack track)
    {
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            var term = SearchQuery.Trim();
            var matchTitle = track.Title.Contains(term, StringComparison.OrdinalIgnoreCase);
            var matchDesc = track.ShortDescription.Contains(term, StringComparison.OrdinalIgnoreCase);
            var matchArea = track.Area.Contains(term, StringComparison.OrdinalIgnoreCase);
            if (!matchTitle && !matchDesc && !matchArea)
                return false;
        }

        if (!string.IsNullOrWhiteSpace(SelectedArea) && SelectedArea != "Todas" &&
            !string.Equals(track.Area, SelectedArea, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SelectedLevel) && SelectedLevel != "Todos" &&
            !string.Equals(track.Level, SelectedLevel, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }
}
