namespace NFe.Danfe.Moderno.Domain.Fiscal;

/// <summary>
/// Define o regime tributário aplicável ao documento fiscal
/// </summary>
public enum RegimeTributario
{
    /// <summary>
    /// Regime anterior à reforma tributária (ICMS, IPI, PIS, COFINS, ISS)
    /// </summary>
    Legacy,
    
    /// <summary>
    /// Regime de transição - coexistência de tributos legacy e reforma
    /// </summary>
    ReformaTransicao,
    
    /// <summary>
    /// Regime definitivo da reforma tributária (IBS, CBS, Imposto Seletivo)
    /// </summary>
    ReformaDefinitiva
}
