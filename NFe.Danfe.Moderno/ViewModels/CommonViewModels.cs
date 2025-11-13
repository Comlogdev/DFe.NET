using NFe.Danfe.Moderno.Domain.Fiscal;

namespace NFe.Danfe.Moderno.ViewModels;

/// <summary>
/// ViewModel para detalhes de um tributo específico
/// </summary>
public record TributoDetalheViewModel
{
    public string Codigo { get; init; } = string.Empty;
    public string Nome { get; init; } = string.Empty;
    public decimal? BaseCalculo { get; init; }
    public string? TipoBase { get; init; }
    public decimal? Aliquota { get; init; }
    public decimal Valor { get; init; }
    public decimal? Credito { get; init; }
    public string? FundamentoLegal { get; init; }
}

/// <summary>
/// ViewModel para totais tributários
/// </summary>
public record TotaisViewModel
{
    // Tributos Legacy
    public decimal? ValorIcms { get; init; }
    public decimal? ValorIcmsSt { get; init; }
    public decimal? ValorIpi { get; init; }
    public decimal? ValorPis { get; init; }
    public decimal? ValorCofins { get; init; }
    public decimal? ValorIss { get; init; }
    public decimal? ValorFcp { get; init; }
    public decimal? ValorDifal { get; init; }
    
    // Tributos Reforma
    public decimal? ValorIbs { get; init; }
    public decimal? ValorCbs { get; init; }
    public decimal? ValorIs { get; init; }
    public decimal? CreditoIbs { get; init; }
    public decimal? CreditoCbs { get; init; }
    
    // Valores operacionais
    public decimal ValorProdutos { get; init; }
    public decimal? ValorFrete { get; init; }
    public decimal? ValorSeguro { get; init; }
    public decimal? ValorDesconto { get; init; }
    public decimal? ValorOutrasDespesas { get; init; }
    public decimal ValorTotal { get; init; }
    public decimal? ValorTotalTributosEstimados { get; init; }
}

/// <summary>
/// ViewModel para informações de pagamento
/// </summary>
public record PagamentoViewModel
{
    public string FormaPagamento { get; init; } = string.Empty;
    public decimal Valor { get; init; }
    public string? Bandeira { get; init; }
    public string? CodigoAutorizacao { get; init; }
}

/// <summary>
/// ViewModel para eventos do documento fiscal
/// </summary>
public record EventoViewModel
{
    public string TipoEvento { get; init; } = string.Empty;
    public DateTime DataHora { get; init; }
    public string Descricao { get; init; } = string.Empty;
    public string? Protocolo { get; init; }
    public string? Justificativa { get; init; }
}
