using aula.Contracts;
using aula.Domain;

namespace aula.Infrastructure;

/// <summary>
/// Repositório de trilhas de aprendizado, matrículas, linha do tempo progressiva e autoavaliações.
/// </summary>
public sealed class LearningRepository : ILearningRepository
{
    private const string EnrollmentsFile = "enrollments.json";
    private const string AssessmentsFile = "assessments.json";

    private readonly JsonStorageEngine _storage;
    private readonly IReadOnlyList<LearningTrack> _catalog;

    public IReadOnlyList<string> Areas { get; } =
    [
        "Todas",
        "Inteligência Artificial",
        "Tecnologia",
        "Sustentabilidade",
        "Gestão e Soft Skills"
    ];

    public LearningRepository(JsonStorageEngine storage)
    {
        _storage = storage;
        _catalog = BuildCatalog();
    }

    public IReadOnlyList<LearningTrack> GetAllTracks() => _catalog;

    public IReadOnlyList<LearningTrack> FilterTracks(TrackFilterFormModel filter) =>
        _catalog.Where(filter.Matches).ToList();

    public LearningTrack? GetTrackById(string trackId) =>
        _catalog.FirstOrDefault(t => string.Equals(t.Id, trackId, StringComparison.OrdinalIgnoreCase));

    public async Task<IReadOnlyList<EnrollmentRecord>> GetUserEnrollmentsAsync(string userEmail)
    {
        var all = await _storage.ReadAsync(EnrollmentsFile, new List<EnrollmentRecord>());
        return all
            .Where(e => string.Equals(e.UserEmail, userEmail, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(e => e.LastActivityAt)
            .ToList();
    }

    public async Task<EnrollmentRecord?> GetEnrollmentAsync(string userEmail, string trackId)
    {
        var list = await GetUserEnrollmentsAsync(userEmail);
        return list.FirstOrDefault(e => string.Equals(e.TrackId, trackId, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<EnrollmentRecord> EnrollAsync(string userEmail, string trackId)
    {
        var track = GetTrackById(trackId)
            ?? throw new InvalidOperationException("Trilha não encontrada.");

        var all = await _storage.ReadAsync(EnrollmentsFile, new List<EnrollmentRecord>());
        var existing = all.FirstOrDefault(e =>
            string.Equals(e.UserEmail, userEmail, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(e.TrackId, trackId, StringComparison.OrdinalIgnoreCase));

        if (existing is not null)
            return existing;

        var record = new EnrollmentRecord
        {
            UserEmail = userEmail.ToLowerInvariant(),
            TrackId = track.Id,
            TrackTitle = track.Title,
            TrackArea = track.Area,
            CompletedModules = 0,
            TotalModules = track.Modules.Count,
            EarnedXp = 0,
            LastActivityAt = DateTimeOffset.Now
        };

        all.Add(record);
        await _storage.WriteAsync(EnrollmentsFile, all);
        return record;
    }

    public async Task<EnrollmentRecord> AdvanceModuleAsync(string userEmail, string trackId)
    {
        var track = GetTrackById(trackId)
            ?? throw new InvalidOperationException("Trilha não encontrada.");

        var all = await _storage.ReadAsync(EnrollmentsFile, new List<EnrollmentRecord>());
        var record = all.FirstOrDefault(e =>
            string.Equals(e.UserEmail, userEmail, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(e.TrackId, trackId, StringComparison.OrdinalIgnoreCase));

        if (record is null)
        {
            record = new EnrollmentRecord
            {
                UserEmail = userEmail.ToLowerInvariant(),
                TrackId = track.Id,
                TrackTitle = track.Title,
                TrackArea = track.Area,
                CompletedModules = 0,
                TotalModules = track.Modules.Count,
                EarnedXp = 0
            };
            all.Add(record);
        }

        if (record.CompletedModules < record.TotalModules)
        {
            record.CompletedModules++;
            var xpPerModule = Math.Max(25, track.XpReward / Math.Max(1, track.Modules.Count));
            record.EarnedXp = record.CompletedModules >= record.TotalModules
                ? track.XpReward
                : record.CompletedModules * xpPerModule;
            record.LastActivityAt = DateTimeOffset.Now;
            await _storage.WriteAsync(EnrollmentsFile, all);
        }

        return record;
    }

    public async Task<IReadOnlyList<TimelineMilestone>> BuildTimelineAsync(string userEmail)
    {
        var enrollments = await GetUserEnrollmentsAsync(userEmail);
        var milestones = new List<TimelineMilestone>();

        foreach (var item in enrollments)
        {
            milestones.Add(new TimelineMilestone
            {
                TrackId = item.TrackId,
                Title = item.TrackTitle,
                Area = item.TrackArea,
                StatusText = $"{item.StatusLabel} • {item.CompletedModules}/{item.TotalModules} módulos",
                DateText = item.LastActivityAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                Progress = item.ProgressFraction,
                IsCompleted = item.IsCompleted,
                IsInProgress = !item.IsCompleted && item.CompletedModules > 0
            });
        }

        if (milestones.Count > 0)
        {
            milestones[^1].ShowConnectorLine = false;
        }

        return milestones;
    }

    public async Task<double> GetOverallProgressAsync(string userEmail)
    {
        var enrollments = await GetUserEnrollmentsAsync(userEmail);
        if (enrollments.Count == 0)
            return 0.0;

        var totalModules = enrollments.Sum(e => e.TotalModules);
        var completed = enrollments.Sum(e => e.CompletedModules);
        return totalModules > 0 ? (double)completed / totalModules : 0.0;
    }

    public async Task<int> GetTotalXpAsync(string userEmail)
    {
        var enrollments = await GetUserEnrollmentsAsync(userEmail);
        return enrollments.Sum(e => e.EarnedXp);
    }

    public async Task<IReadOnlyList<LearningTrack>> GetRecommendedTracksAsync(string userEmail, string? primaryArea)
    {
        var enrollments = await GetUserEnrollmentsAsync(userEmail);
        var enrolledIds = enrollments.Select(e => e.TrackId).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var prioritized = _catalog
            .Where(t => !enrolledIds.Contains(t.Id))
            .OrderByDescending(t => string.Equals(t.Area, primaryArea, StringComparison.OrdinalIgnoreCase))
            .Take(3)
            .ToList();

        return prioritized.Count > 0 ? prioritized : _catalog.Take(3).ToList();
    }

    public async Task<SkillAssessment> SaveAssessmentAsync(string userEmail, AssessmentFormModel form)
    {
        var (isValid, error) = form.Validate();
        if (!isValid)
            throw new InvalidOperationException(error);

        var all = await _storage.ReadAsync(AssessmentsFile, new List<SkillAssessment>());
        var assessment = new SkillAssessment
        {
            UserEmail = userEmail.ToLowerInvariant(),
            FocusArea = form.FocusArea,
            DigitalFluencyScore = form.DigitalFluency,
            AiReadinessScore = form.AiReadiness,
            SoftSkillsScore = form.SoftSkills,
            SustainabilityScore = form.Sustainability,
            RecommendationSummary = form.GenerateRecommendation(),
            CreatedAt = DateTimeOffset.Now
        };

        all.Add(assessment);
        await _storage.WriteAsync(AssessmentsFile, all);
        return assessment;
    }

    public async Task<IReadOnlyList<SkillAssessment>> GetAssessmentsAsync(string userEmail)
    {
        var all = await _storage.ReadAsync(AssessmentsFile, new List<SkillAssessment>());
        return all
            .Where(a => string.Equals(a.UserEmail, userEmail, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }

    private static List<LearningTrack> BuildCatalog() =>
    [
        new()
        {
            Id = "ai-prompts-2030",
            Title = "IA Generativa e Engenharia de Prompts",
            Area = "Inteligência Artificial",
            Level = "Iniciante",
            DurationLabel = "3h 30min",
            XpReward = 200,
            OdsTag = "ODS 4 • ODS 9",
            AccentHex = "#0F766E",
            IconGlyph = "🤖",
            ShortDescription = "Aprenda a estruturar prompts eficazes, automatizar rotinas de trabalho e validar respostas de modelos de IA.",
            Modules =
            [
                new() { Order = 1, Title = "Fundamentos de LLMs no Trabalho", Duration = "45 min", Summary = "Como modelos generativos transformam profissões." },
                new() { Order = 2, Title = "Estruturação de Prompts Eficientes", Duration = "55 min", Summary = "Contexto, restrições e exemplos práticos." },
                new() { Order = 3, Title = "Ética, Viés e Segurança de Dados", Duration = "50 min", Summary = "Uso responsável da IA no ambiente corporativo." },
                new() { Order = 4, Title = "Projeto Prático: Copiloto de Produtividade", Duration = "60 min", Summary = "Fluxo real de automação para o dia a dia." }
            ]
        },
        new()
        {
            Id = "data-literacy-bi",
            Title = "Análise de Dados para Tomada de Decisão",
            Area = "Tecnologia",
            Level = "Intermediário",
            DurationLabel = "4h 15min",
            XpReward = 240,
            OdsTag = "ODS 8 • ODS 9",
            AccentHex = "#0284C7",
            IconGlyph = "📊",
            ShortDescription = "Interprete métricas, monte indicadores-chave (KPIs) e conte histórias com dados de forma clara.",
            Modules =
            [
                new() { Order = 1, Title = "Cultura Data-Driven e KPIs", Duration = "50 min", Summary = "Definindo métricas que realmente importam." },
                new() { Order = 2, Title = "Limpeza e Organização de Bases", Duration = "65 min", Summary = "Qualidade de dados antes da análise." },
                new() { Order = 3, Title = "Visualização e Storytelling", Duration = "70 min", Summary = "Gráficos claros para equipes multidisciplinares." },
                new() { Order = 4, Title = "Estudo de Caso: Painel Executivo", Duration = "70 min", Summary = "Diagnóstico completo com recomendações." }
            ]
        },
        new()
        {
            Id = "green-tech-esg",
            Title = "Tecnologia Verde e Práticas ESG",
            Area = "Sustentabilidade",
            Level = "Iniciante",
            DurationLabel = "2h 45min",
            XpReward = 180,
            OdsTag = "ODS 9 • ODS 10",
            AccentHex = "#15803D",
            IconGlyph = "🌱",
            ShortDescription = "Entenda como a economia circular, a computação sustentável e os critérios ESG geram empregos verdes.",
            Modules =
            [
                new() { Order = 1, Title = "Agenda 2030 e os ODS na Prática", Duration = "40 min", Summary = "Conexão entre impacto social e carreira." },
                new() { Order = 2, Title = "Green Software e Eficiência Energética", Duration = "45 min", Summary = "Reduzindo pegada de carbono digital." },
                new() { Order = 3, Title = "Indicadores ESG em Empresas", Duration = "40 min", Summary = "Governança, diversidade e inclusão." },
                new() { Order = 4, Title = "Plano de Ação Sustentável", Duration = "40 min", Summary = "Aplicando metas ESG no seu setor." }
            ]
        },
        new()
        {
            Id = "agile-leadership",
            Title = "Liderança Adaptativa e Comunicação Ágil",
            Area = "Gestão e Soft Skills",
            Level = "Intermediário",
            DurationLabel = "3h 00min",
            XpReward = 200,
            OdsTag = "ODS 4 • ODS 8",
            AccentHex = "#D97706",
            IconGlyph = "🧭",
            ShortDescription = "Desenvolva escuta ativa, feedback construtivo e colaboração em equipes híbridas e remotas.",
            Modules =
            [
                new() { Order = 1, Title = "Comunicação Não-Violenta no Trabalho", Duration = "45 min", Summary = "Clareza e empatia em times remotos." },
                new() { Order = 2, Title = "Gestão do Tempo e Priorização", Duration = "45 min", Summary = "Foco em entregas de alto valor." },
                new() { Order = 3, Title = "Cultura de Feedback Contínuo", Duration = "45 min", Summary = "Crescimento coletivo sem atritos." },
                new() { Order = 4, Title = "Resolução Colaborativa de Problemas", Duration = "45 min", Summary = "Dinâmicas práticas para times ágeis." }
            ]
        },
        new()
        {
            Id = "mobile-maui-inclusion",
            Title = "Desenvolvimento Mobile Inclusivo (.NET MAUI)",
            Area = "Tecnologia",
            Level = "Avançado",
            DurationLabel = "5h 00min",
            XpReward = 300,
            OdsTag = "ODS 9 • ODS 10",
            AccentHex = "#0D9488",
            IconGlyph = "📱",
            ShortDescription = "Crie aplicativos multiplataforma acessíveis com foco em inclusão digital e experiência do usuário.",
            Modules =
            [
                new() { Order = 1, Title = "Arquitetura Multiplataforma com .NET MAUI", Duration = "70 min", Summary = "Um código para Android, iOS e Windows." },
                new() { Order = 2, Title = "Acessibilidade e Design Responsivo", Duration = "75 min", Summary = "Contraste, leitores de tela e ergonomia." },
                new() { Order = 3, Title = "Navegação Híbrida e Persistência Local", Duration = "75 min", Summary = "Flyout, Tabs, Stack e JSON local." },
                new() { Order = 4, Title = "Publicação e Boas Práticas", Duration = "80 min", Summary = "Performance e entrega contínua." }
            ]
        },
        new()
        {
            Id = "ai-automation-nocode",
            Title = "Automação de Fluxos com IA para PMEs",
            Area = "Inteligência Artificial",
            Level = "Intermediário",
            DurationLabel = "3h 20min",
            XpReward = 220,
            OdsTag = "ODS 8 • ODS 9",
            AccentHex = "#0369A1",
            IconGlyph = "⚙️",
            ShortDescription = "Mapeie tarefas repetitivas e construa automações inteligentes sem depender de grandes infraestruturas.",
            Modules =
            [
                new() { Order = 1, Title = "Mapeamento de Gargalos Operacionais", Duration = "45 min", Summary = "Onde a automação gera mais retorno." },
                new() { Order = 2, Title = "Integração de APIs e Webhooks", Duration = "55 min", Summary = "Conectando sistemas de forma segura." },
                new() { Order = 3, Title = "Agentes Assistivos no Atendimento", Duration = "50 min", Summary = "Triagem e respostas assistidas." },
                new() { Order = 4, Title = "Monitoramento e Melhoria Contínua", Duration = "50 min", Summary = "Medindo ganhos de produtividade." }
            ]
        }
    ];
}
