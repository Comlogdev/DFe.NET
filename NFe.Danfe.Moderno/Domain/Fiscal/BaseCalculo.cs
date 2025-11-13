namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Value Object para representar a base de cálculo de um tributo
/// </summary>
public sealed class BaseCalculo
{
    public Money Valor { get; }
    public string TipoBase { get; }
    
    /// <summary>
    /// Cria uma base de cálculo
    /// </summary>
    /// <param name="valor">Valor da base de cálculo</param>
    /// <param name="tipoBase">Tipo da base (ex: "Operação", "ST", "Reduzida")</param>
    public BaseCalculo(Money valor, string tipoBase)
    {
        if (string.IsNullOrWhiteSpace(tipoBase))
            throw new ArgumentException("Tipo da base de cálculo não pode ser vazio", nameof(tipoBase));
            
        Valor = valor;
        TipoBase = tipoBase;
    }
    
    public override string ToString() => $"{TipoBase}: {Valor.FormatarBr()}";
}
