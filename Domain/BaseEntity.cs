namespace aula.Domain;

/// <summary>
/// Classe base abstrata de domínio (Herança e Polimorfismo).
/// </summary>
public abstract class EntityBase
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public abstract string GetDisplaySummary();
}

/// <summary>
/// Classe base para modelos de formulário com regra de validação encapsulada.
/// </summary>
public abstract class ValidatedFormBase
{
    public abstract (bool IsValid, string ErrorMessage) Validate();
}
