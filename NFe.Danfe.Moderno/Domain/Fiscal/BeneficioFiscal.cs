namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Value Object para representar um benefício fiscal aplicado
/// </summary>
public sealed class BeneficioFiscal
{
    public string Codigo { get; }
    public string Descricao { get; }
    public Rate? PercentualReducao { get; }
    public Money? ValorReducao { get; }
    public string? FundamentoLegal { get; }
    
    public BeneficioFiscal(
        string codigo, 
        string descricao, 
        Rate? percentualReducao = null,
        Money? valorReducao = null,
        string? fundamentoLegal = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("Código do benefício não pode ser vazio", nameof(codigo));
            
        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentException("Descrição do benefício não pode ser vazia", nameof(descricao));
            
        Codigo = codigo;
        Descricao = descricao;
        PercentualReducao = percentualReducao;
        ValorReducao = valorReducao;
        FundamentoLegal = fundamentoLegal;
    }
    
    public override string ToString()
    {
        var result = $"{Codigo} - {Descricao}";
        if (PercentualReducao != null)
            result += $" (Redução: {PercentualReducao.FormatarBr()})";
        if (ValorReducao != null)
            result += $" (Valor: {ValorReducao.FormatarBr()})";
        return result;
    }
}
