namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Value Object para representar um tributo com seus detalhes de cálculo
/// </summary>
public sealed class TributoValor
{
    public string Codigo { get; }
    public string Nome { get; }
    public BaseCalculo? Base { get; }
    public Rate? Aliquota { get; }
    public Money Valor { get; }
    public Money? Credito { get; }
    public string? FundamentoLegal { get; }
    
    public TributoValor(
        string codigo,
        string nome,
        Money valor,
        BaseCalculo? baseCalculo = null,
        Rate? aliquota = null,
        Money? credito = null,
        string? fundamentoLegal = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("Código do tributo não pode ser vazio", nameof(codigo));
            
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do tributo não pode ser vazio", nameof(nome));
            
        Codigo = codigo;
        Nome = nome;
        Base = baseCalculo;
        Aliquota = aliquota;
        Valor = valor;
        Credito = credito;
        FundamentoLegal = fundamentoLegal;
    }
    
    public override string ToString()
    {
        var result = $"{Nome} ({Codigo}): {Valor.FormatarBr()}";
        if (Base != null)
            result += $" | Base: {Base.Valor.FormatarBr()}";
        if (Aliquota != null)
            result += $" | Alíquota: {Aliquota.FormatarBr()}";
        if (Credito != null)
            result += $" | Crédito: {Credito.FormatarBr()}";
        return result;
    }
}
