using System.Globalization;

namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Value Object imutável para representação de alíquotas e percentuais
/// </summary>
public sealed class Rate
{
    public decimal Percentual { get; }
    
    public Rate(decimal percentual)
    {
        // Arredonda para 4 casas decimais usando MidpointRounding.ToEven
        Percentual = Math.Round(percentual, 4, MidpointRounding.ToEven);
    }
    
    /// <summary>
    /// Formata a alíquota para exibição em pt-BR (ex: 18,00%)
    /// </summary>
    public string FormatarBr() => Percentual.ToString("N4", new CultureInfo("pt-BR")) + "%";
    
    /// <summary>
    /// Formata a alíquota usando cultura invariante
    /// </summary>
    public string FormatarInvariant() => Percentual.ToString("N4", CultureInfo.InvariantCulture) + "%";
    
    public override string ToString() => FormatarInvariant();
    
    public override bool Equals(object? obj)
    {
        if (obj is Rate other)
            return Percentual == other.Percentual;
        return false;
    }
    
    public override int GetHashCode() => Percentual.GetHashCode();
    
    public static implicit operator decimal(Rate rate) => rate.Percentual;
    public static implicit operator Rate(decimal percentual) => new Rate(percentual);
}
