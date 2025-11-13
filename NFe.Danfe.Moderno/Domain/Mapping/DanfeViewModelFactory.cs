using NFe.Danfe.Moderno.Domain.Fiscal;
using NFe.Danfe.Moderno.ViewModels;

namespace NFe.Danfe.Moderno.Domain.Mapping;

/// <summary>
/// Factory para criação de mappers baseado no regime tributário
/// </summary>
public class DanfeViewModelFactory
{
    private readonly INfeMapper _mapperLegacy;
    private readonly INfeMapper _mapperReforma;
    
    public DanfeViewModelFactory(INfeMapper mapperLegacy, INfeMapper mapperReforma)
    {
        _mapperLegacy = mapperLegacy ?? throw new ArgumentNullException(nameof(mapperLegacy));
        _mapperReforma = mapperReforma ?? throw new ArgumentNullException(nameof(mapperReforma));
    }
    
    /// <summary>
    /// Cria o ViewModel apropriado baseado no regime tributário
    /// </summary>
    /// <param name="regime">Regime tributário a ser aplicado</param>
    /// <param name="xmlNfe">XML da NF-e</param>
    /// <returns>ViewModel mapeado</returns>
    public DanfeNfeViewModel Criar(RegimeTributario regime, string xmlNfe)
    {
        if (string.IsNullOrWhiteSpace(xmlNfe))
            throw new ArgumentException("XML da NF-e não pode ser vazio", nameof(xmlNfe));
            
        return regime switch
        {
            RegimeTributario.Legacy => _mapperLegacy.MapearParaViewModel(xmlNfe),
            RegimeTributario.ReformaTransicao => _mapperReforma.MapearParaViewModel(xmlNfe),
            RegimeTributario.ReformaDefinitiva => _mapperReforma.MapearParaViewModel(xmlNfe),
            _ => throw new ArgumentException($"Regime tributário não suportado: {regime}", nameof(regime))
        };
    }
}
