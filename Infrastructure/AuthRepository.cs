using System.Security.Cryptography;
using System.Text;
using aula.Contracts;
using aula.Domain;

namespace aula.Infrastructure;

/// <summary>
/// Repositório de autenticação com persistência local de usuários, hash SHA-256 de senha e sessão ativa.
/// </summary>
public sealed class AuthRepository : IAuthRepository
{
    private const string UsersFile = "users.json";
    private const string ActiveUserEmailKey = "skillup_active_user_email";

    private readonly JsonStorageEngine _storage;
    private List<UserAccount> _users = [];
    private bool _initialized;

    public UserAccount? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser is not null;

    public AuthRepository(JsonStorageEngine storage)
    {
        _storage = storage;
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        _users = await _storage.ReadAsync(UsersFile, new List<UserAccount>());

        if (_users.Count == 0)
        {
            // Conta inicial para facilitar testes rápidos na avaliação
            _users.Add(new UserAccount
            {
                FullName = "Vinicius Mattera",
                Email = "aluno@skillup.com",
                PasswordHash = HashPassword("123456"),
                InterestArea = "Inteligência Artificial",
                CareerGoal = "Dominar IA aplicada e desenvolvimento multiplataforma até 2030"
            });
            await _storage.WriteAsync(UsersFile, _users);
        }

        var savedEmail = Preferences.Default.Get(ActiveUserEmailKey, string.Empty);
        if (!string.IsNullOrWhiteSpace(savedEmail))
        {
            CurrentUser = _users.FirstOrDefault(u =>
                string.Equals(u.Email, savedEmail, StringComparison.OrdinalIgnoreCase));
        }

        _initialized = true;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(SignUpFormModel form)
    {
        await InitializeAsync();

        var (isValid, error) = form.Validate();
        if (!isValid)
            return (false, error);

        var normalizedEmail = form.Email.Trim().ToLowerInvariant();
        if (_users.Any(u => string.Equals(u.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            return (false, "Já existe uma conta cadastrada com este e-mail.");

        var account = new UserAccount
        {
            FullName = form.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = HashPassword(form.Password),
            InterestArea = form.InterestArea,
            CareerGoal = string.IsNullOrWhiteSpace(form.CareerGoal)
                ? "Requalificação profissional contínua para o futuro do trabalho"
                : form.CareerGoal.Trim()
        };

        _users.Add(account);
        await _storage.WriteAsync(UsersFile, _users);

        CurrentUser = account;
        Preferences.Default.Set(ActiveUserEmailKey, account.Email);

        return (true, "Cadastro realizado com sucesso!");
    }

    public async Task<(bool Success, string Message)> LoginAsync(LoginFormModel form)
    {
        await InitializeAsync();

        var (isValid, error) = form.Validate();
        if (!isValid)
            return (false, error);

        var normalizedEmail = form.Email.Trim().ToLowerInvariant();
        var user = _users.FirstOrDefault(u =>
            string.Equals(u.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase));

        if (user is null || user.PasswordHash != HashPassword(form.Password))
            return (false, "E-mail ou senha inválidos.");

        CurrentUser = user;
        Preferences.Default.Set(ActiveUserEmailKey, user.Email);
        return (true, $"Bem-vindo(a), {user.FirstName}!");
    }

    public async Task<(bool Success, string Message)> UpdateProfileAsync(ProfileFormModel form)
    {
        await InitializeAsync();

        if (CurrentUser is null)
            return (false, "Nenhum usuário autenticado.");

        var (isValid, error) = form.Validate();
        if (!isValid)
            return (false, error);

        CurrentUser.FullName = form.FullName.Trim();
        CurrentUser.InterestArea = form.InterestArea;
        CurrentUser.CareerGoal = form.CareerGoal.Trim();

        await _storage.WriteAsync(UsersFile, _users);
        return (true, "Perfil atualizado com sucesso!");
    }

    public Task LogoutAsync()
    {
        CurrentUser = null;
        Preferences.Default.Remove(ActiveUserEmailKey);
        return Task.CompletedTask;
    }

    private static string HashPassword(string rawPassword)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"skillup2030::{rawPassword}"));
        return Convert.ToHexString(bytes);
    }
}
