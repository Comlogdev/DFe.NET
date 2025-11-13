using System.Globalization;

namespace NFe.Danfe.Moderno.Helpers;

/// <summary>
/// Helpers para formatação de valores conforme padrões do projeto
/// </summary>
public static class ValueFormatting
{
    private static readonly CultureInfo PtBrCulture = new CultureInfo("pt-BR");
    
    /// <summary>
    /// Arredonda um decimal para 2 casas decimais usando MidpointRounding.ToEven
    /// </summary>
    public static decimal ArredondarValorMonetario(this decimal valor)
    {
        return Math.Round(valor, 2, MidpointRounding.ToEven);
    }
    
    /// <summary>
    /// Arredonda um decimal para 4 casas decimais usando MidpointRounding.ToEven
    /// </summary>
    public static decimal ArredondarAliquota(this decimal aliquota)
    {
        return Math.Round(aliquota, 4, MidpointRounding.ToEven);
    }
    
    /// <summary>
    /// Formata um valor monetário para exibição em pt-BR
    /// </summary>
    public static string FormatarMoedaBr(this decimal valor)
    {
        return valor.ArredondarValorMonetario().ToString("N2", PtBrCulture);
    }
    
    /// <summary>
    /// Formata uma alíquota para exibição em pt-BR
    /// </summary>
    public static string FormatarAliquotaBr(this decimal aliquota)
    {
        return aliquota.ArredondarAliquota().ToString("N4", PtBrCulture) + "%";
    }
    
    /// <summary>
    /// Formata um valor monetário usando cultura invariante
    /// </summary>
    public static string FormatarMoedaInvariant(this decimal valor)
    {
        return valor.ArredondarValorMonetario().ToString("N2", CultureInfo.InvariantCulture);
    }
    
    /// <summary>
    /// Formata uma alíquota usando cultura invariante
    /// </summary>
    public static string FormatarAliquotaInvariant(this decimal aliquota)
    {
        return aliquota.ArredondarAliquota().ToString("N4", CultureInfo.InvariantCulture) + "%";
    }
}
