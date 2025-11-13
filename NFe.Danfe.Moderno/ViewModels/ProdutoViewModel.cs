namespace NFe.Danfe.Moderno.ViewModels;

/// <summary>
/// ViewModel para produto na NF-e
/// </summary>
public record ProdutoViewModel
{
    public int NumeroItem { get; init; }
    public string CodigoProduto { get; init; } = string.Empty;
    public string Descricao { get; init; } = string.Empty;
    public string? Ncm { get; init; }
    public string? Cfop { get; init; }
    public string? Unidade { get; init; }
    public decimal? Quantidade { get; init; }
    public decimal? ValorUnitario { get; init; }
    public decimal ValorTotal { get; init; }
    public string? OrigemMercadoria { get; init; }
    
    /// <summary>
    /// Tributos do item no regime Legacy
    /// </summary>
    public List<TributoDetalheViewModel> TributosItemLegacy { get; init; } = new();
    
    /// <summary>
    /// Tributos do item no regime Reforma
    /// </summary>
    public List<TributoDetalheViewModel> TributosItemReforma { get; init; } = new();
}
