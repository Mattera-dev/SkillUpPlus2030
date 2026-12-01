# SkillUpPlus 2030+ (.NET MAUI)

Projeto desenvolvido para a disciplina **Programação para Dispositivos Móveis I (PDM I)** — Curso **Desenvolvimento de Software Multiplataforma (DSM)** — Fatec Zona Leste (A3 • 2026.2).

- **Aluno:** Vinicius Mattera
- **Tema:** O Futuro do Trabalho e a Requalificação Digital com .NET MAUI
- **ODS da ONU:** ODS 4 (Educação de Qualidade), ODS 8 (Trabalho Decente e Crescimento Econômico), ODS 9 (Indústria, Inovação e Infraestrutura) e ODS 10 (Redução das Desigualdades).

## Arquitetura (Clean Modular + Repository Pattern + OOP)

```text
aula/
├── Contracts/          # Interfaces (IFormContract<T>, IDetailContract<T>, IAuthRepository, ILearningRepository)
├── Domain/             # Entidades OOP (EntityBase, ValidatedFormBase, UserAccount, LearningTrack, EnrollmentRecord, SkillAssessment)
├── Infrastructure/     # Persistência JSON local (JsonStorageEngine, AuthRepository, LearningRepository, ThemePreferenceService)
├── Features/           # Telas organizadas por domínio funcional
│   ├── Auth/           # AuthLoginPage, AuthSignUpPage
│   ├── Dashboard/      # DashboardPage
│   ├── Tracks/         # TracksCatalogPage, TrackDetailPage
│   ├── Progress/       # LearningTimelinePage (Barra progressiva + Linha do tempo visual)
│   ├── Assessment/     # CompetencyCheckPage (Autoavaliação de competências)
│   ├── Profile/        # AccountProfilePage (Edição de perfil, Modo Escuro e Logout)
│   └── About/          # ProjectAboutPage (Dados acadêmicos e ODS da ONU)
└── Shared/             # MotionEffects (animações em cascata / stagger e micro-interações)
```

## Navegação Híbrida (`AppShell`)
1. **Menu Lateral (Flyout/Drawer):** acesso rápido a Painel SkillUp, Autoavaliação, Meu Perfil, Sobre & ODS, Modo Escuro e Sair.
2. **Menu por Abas (Tabs):** alternância entre Início, Trilhas e Progresso.
3. **Navegação por Pilha (Stack):** Cadastro (`AuthSignUpPage`) e Detalhes/Módulos da Trilha (`TrackDetailPage`).

## Diferenciais Implementados
- **Persistência de dados real:** cadastro, login com hash SHA-256 de senha, sessão ativa, matrículas, módulos concluídos e histórico de autoavaliações salvos em JSON (`FileSystem.AppDataDirectory`).
- **Barra progressiva e Linha do Tempo de estudos:** visualização cronológica dos marcos com progresso individual, percentual geral, XP acumulado e níveis gamificados.
- **Conta de teste pré-cadastrada:** `aluno@skillup.com` / `123456`.

## Como Executar
```powershell
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```
