using System.Globalization;

namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Value Object imutável para representação de valores monetários
/// </summary>
public sealed class Money
{
    public decimal Valor { get; }
    
    public Money(decimal valor)
    {
        // Arredonda para 2 casas decimais usando MidpointRounding.ToEven
        Valor = Math.Round(valor, 2, MidpointRounding.ToEven);
    }
    
    /// <summary>
    /// Formata o valor monetário para exibição em pt-BR
    /// </summary>
    public string FormatarBr() => Valor.ToString("N2", new CultureInfo("pt-BR"));
    
    /// <summary>
    /// Formata o valor monetário usando cultura invariante
    /// </summary>
    public string FormatarInvariant() => Valor.ToString("N2", CultureInfo.InvariantCulture);
    
    public override string ToString() => FormatarInvariant();
    
    public override bool Equals(object? obj)
    {
        if (obj is Money other)
            return Valor == other.Valor;
        return false;
    }
    
    public override int GetHashCode() => Valor.GetHashCode();
    
    public static implicit operator decimal(Money money) => money.Valor;
    public static implicit operator Money(decimal valor) => new Money(valor);
}
