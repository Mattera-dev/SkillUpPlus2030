namespace aula.Domain;

public sealed class EnrollmentRecord : EntityBase
{
    public string UserEmail { get; set; } = string.Empty;
    public string TrackId { get; set; } = string.Empty;
    public string TrackTitle { get; set; } = string.Empty;
    public string TrackArea { get; set; } = string.Empty;
    public int CompletedModules { get; set; }
    public int TotalModules { get; set; }
    public int EarnedXp { get; set; }
    public DateTimeOffset LastActivityAt { get; set; } = DateTimeOffset.Now;

    public double ProgressFraction => TotalModules > 0
        ? Math.Clamp((double)CompletedModules / TotalModules, 0.0, 1.0)
        : 0.0;

    public int ProgressPercent => (int)Math.Round(ProgressFraction * 100);
    public bool IsCompleted => TotalModules > 0 && CompletedModules >= TotalModules;
    public string StatusLabel => IsCompleted ? "Concluída" : CompletedModules > 0 ? "Em andamento" : "Inscrita";
    public string ModulesSummary => $"{CompletedModules}/{TotalModules} módulos • {ProgressPercent}%";

    public override string GetDisplaySummary() => $"{TrackTitle} — {StatusLabel} ({ProgressPercent}%)";
}

/// <summary>
/// Representa um marco na barra progressiva / linha do tempo de estudos do usuário.
/// </summary>
public sealed class TimelineMilestone
{
    public string TrackId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public double Progress { get; set; }
    public int ProgressPercent => (int)Math.Round(Progress * 100);
    public string ProgressBadge => $"{ProgressPercent}%";
    public bool IsCompleted { get; set; }
    public bool IsInProgress { get; set; }
    public bool ShowConnectorLine { get; set; } = true;

    public Color NodeColor => IsCompleted
        ? Color.FromArgb("#15803D")
        : IsInProgress
            ? Color.FromArgb("#0F766E")
            : Color.FromArgb("#94A3B8");

    public string NodeGlyph => IsCompleted ? "✓" : IsInProgress ? "●" : "○";
}
