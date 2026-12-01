namespace aula.Domain;

public sealed class UserAccount : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string InterestArea { get; set; } = "Inteligência Artificial";
    public string CareerGoal { get; set; } = "Transição para tecnologia e requalificação digital";

    public string FirstName =>
        string.IsNullOrWhiteSpace(FullName)
            ? "Estudante"
            : FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "SU",
                1 => parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant(),
                _ => $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}"
            };
        }
    }

    public override string GetDisplaySummary() => $"{FullName} ({InterestArea})";
}

public sealed class LoginFormModel : ValidatedFormBase
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public override (bool IsValid, string ErrorMessage) Validate()
    {
        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@'))
            return (false, "Informe um e-mail válido.");

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
            return (false, "A senha deve ter pelo menos 4 caracteres.");

        return (true, string.Empty);
    }
}

public sealed class SignUpFormModel : ValidatedFormBase
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string InterestArea { get; set; } = "Inteligência Artificial";
    public string CareerGoal { get; set; } = string.Empty;

    public override (bool IsValid, string ErrorMessage) Validate()
    {
        if (string.IsNullOrWhiteSpace(FullName) || FullName.Trim().Length < 3)
            return (false, "Informe seu nome completo (mínimo 3 caracteres).");

        if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
            return (false, "Informe um endereço de e-mail válido.");

        if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
            return (false, "Crie uma senha com pelo menos 4 caracteres.");

        if (Password != ConfirmPassword)
            return (false, "A confirmação de senha não confere.");

        if (string.IsNullOrWhiteSpace(InterestArea))
            return (false, "Selecione uma área de interesse.");

        return (true, string.Empty);
    }
}

public sealed class ProfileFormModel : ValidatedFormBase
{
    public string FullName { get; set; } = string.Empty;
    public string InterestArea { get; set; } = "Inteligência Artificial";
    public string CareerGoal { get; set; } = string.Empty;

    public override (bool IsValid, string ErrorMessage) Validate()
    {
        if (string.IsNullOrWhiteSpace(FullName) || FullName.Trim().Length < 3)
            return (false, "O nome deve ter pelo menos 3 caracteres.");

        if (string.IsNullOrWhiteSpace(InterestArea))
            return (false, "Selecione uma área de interesse.");

        return (true, string.Empty);
    }
}
