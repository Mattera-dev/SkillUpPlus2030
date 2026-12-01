namespace aula.Contracts;

/// <summary>
/// Contrato OOP para telas com formulários validados (ValidaForm, GetForm, SetForm, ClearForm).
/// </summary>
public interface IFormContract<TForm>
{
    bool ValidaForm();
    TForm GetForm();
    void SetForm(TForm dados);
    void ClearForm();
}

/// <summary>
/// Contrato OOP para telas de exibição de detalhes.
/// </summary>
public interface IDetailContract<in TModel>
{
    void SetForm(TModel dados);
    void ClearForm();
}
