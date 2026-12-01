namespace aula.Domain;

public sealed class SkillAssessment : EntityBase
{
    public string UserEmail { get; set; } = string.Empty;
    public string FocusArea { get; set; } = string.Empty;
    public int DigitalFluencyScore { get; set; }
    public int AiReadinessScore { get; set; }
    public int SoftSkillsScore { get; set; }
    public int SustainabilityScore { get; set; }
    public string RecommendationSummary { get; set; } = string.Empty;

    public double AverageScore => (DigitalFluencyScore + AiReadinessScore + SoftSkillsScore + SustainabilityScore) / 4.0;
    public string FormattedDate => CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    public string FormattedScore => $"{AverageScore:F1} / 5.0";

    public override string GetDisplaySummary() => $"{FocusArea} • Média {FormattedScore} ({FormattedDate})";
}

public sealed class AssessmentFormModel : ValidatedFormBase
{
    public string FocusArea { get; set; } = "Inteligência Artificial";
    public int DigitalFluency { get; set; } = 3;
    public int AiReadiness { get; set; } = 3;
    public int SoftSkills { get; set; } = 3;
    public int Sustainability { get; set; } = 3;
    public string MainChallenge { get; set; } = string.Empty;

    public override (bool IsValid, string ErrorMessage) Validate()
    {
        if (string.IsNullOrWhiteSpace(FocusArea))
            return (false, "Selecione sua área de foco profissional.");

        if (DigitalFluency is < 1 or > 5 ||
            AiReadiness is < 1 or > 5 ||
            SoftSkills is < 1 or > 5 ||
            Sustainability is < 1 or > 5)
        {
            return (false, "Todas as notas de competência devem estar entre 1 e 5.");
        }

        return (true, string.Empty);
    }

    public string GenerateRecommendation()
    {
        var lowest = new (string Area, int Score)[]
        {
            ("Tecnologia", DigitalFluency),
            ("Inteligência Artificial", AiReadiness),
            ("Gestão e Soft Skills", SoftSkills),
            ("Sustentabilidade", Sustainability)
        }.OrderBy(x => x.Score).First();

        return $"Foco escolhido: {FocusArea}. Ponto prioritário de evolução: {lowest.Area} (nível {lowest.Score}/5). Recomendamos iniciar microcursos curtos nessa trilha para elevar sua empregabilidade até 2030.";
    }
}
