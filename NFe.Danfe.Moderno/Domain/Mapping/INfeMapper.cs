using NFe.Danfe.Moderno.ViewModels;

namespace NFe.Danfe.Moderno.Domain.Mapping;

/// <summary>
/// Interface para mapeamento de XML NF-e para ViewModel
/// </summary>
public interface INfeMapper
{
    /// <summary>
    /// Mapeia o XML da NF-e para o ViewModel
    /// </summary>
    /// <param name="xmlNfe">XML da NF-e ou nfeProc serializado</param>
    /// <returns>ViewModel preenchido</returns>
    DanfeNfeViewModel MapearParaViewModel(string xmlNfe);
}

/// <summary>
/// Interface para hook de pós-processamento do mapeamento
/// </summary>
public interface IPosMapperHook
{
    /// <summary>
    /// Executa processamento adicional após o mapeamento base
    /// </summary>
    /// <param name="viewModel">ViewModel mapeado</param>
    /// <returns>ViewModel modificado</returns>
    DanfeNfeViewModel ProcessarPosMapping(DanfeNfeViewModel viewModel);
}
