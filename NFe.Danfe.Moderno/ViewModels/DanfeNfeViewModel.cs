using NFe.Danfe.Moderno.Domain.Fiscal;

namespace NFe.Danfe.Moderno.ViewModels;

/// <summary>
/// ViewModel principal para geração de DANFE NF-e
/// </summary>
public record DanfeNfeViewModel
{
    // Informações do Emitente
    public EmitenteViewModel Emitente { get; init; } = null!;
    
    // Informações do Destinatário
    public DestinatarioViewModel Destinatario { get; init; } = null!;
    
    // Informações do Documento
    public DocumentoViewModel Documento { get; init; } = null!;
    
    // Produtos
    public List<ProdutoViewModel> Produtos { get; init; } = new();
    
    // Totais Legacy e Reforma
    public TotaisViewModel? TotaisLegacy { get; init; }
    public TotaisViewModel? TotaisReforma { get; init; }
    
    // Tributos Detalhados
    public List<TributoDetalheViewModel> TributosDetalhadosLegacy { get; init; } = new();
    public List<TributoDetalheViewModel> TributosDetalhadosReforma { get; init; } = new();
    
    // Pagamentos
    public List<PagamentoViewModel> Pagamentos { get; init; } = new();
    
    // QR Code (para NFCe ou NF-e com consulta)
    public QrCodeViewModel? QrCode { get; init; }
    
    // Observações
    public string? Observacoes { get; init; }
    
    // Regime Tributário
    public RegimeTributario Regime { get; init; }
    
    // Flags de Controle
    public FlagsExibicaoViewModel Flags { get; init; } = null!;
    
    // Eventos (Cancelamento, Carta de Correção, etc)
    public List<EventoViewModel> Eventos { get; init; } = new();
}

/// <summary>
/// Informações do emitente
/// </summary>
public record EmitenteViewModel
{
    public string RazaoSocial { get; init; } = string.Empty;
    public string? NomeFantasia { get; init; }
    public string Cnpj { get; init; } = string.Empty;
    public string? InscricaoEstadual { get; init; }
    public string EnderecoCompleto { get; init; } = string.Empty;
    public string Uf { get; init; } = string.Empty;
    public string Municipio { get; init; } = string.Empty;
    public string Cep { get; init; } = string.Empty;
    public string? Telefone { get; init; }
}

/// <summary>
/// Informações do destinatário
/// </summary>
public record DestinatarioViewModel
{
    public string Nome { get; init; } = string.Empty;
    public string CnpjCpf { get; init; } = string.Empty;
    public string? InscricaoEstadual { get; init; }
    public string EnderecoCompleto { get; init; } = string.Empty;
    public string Uf { get; init; } = string.Empty;
    public string Municipio { get; init; } = string.Empty;
    public string? Cep { get; init; }
    public string? Telefone { get; init; }
    public string? Email { get; init; }
    public string? IndicadorPresenca { get; init; }
}

/// <summary>
/// Informações do documento fiscal
/// </summary>
public record DocumentoViewModel
{
    public string Serie { get; init; } = string.Empty;
    public string Numero { get; init; } = string.Empty;
    public DateTime DataEmissao { get; init; }
    public string ChaveAcesso { get; init; } = string.Empty;
    public string? Protocolo { get; init; }
    public DateTime? DataAutorizacao { get; init; }
    public string TipoEmissao { get; init; } = string.Empty;
    public string Ambiente { get; init; } = string.Empty;
    public string? NaturezaOperacao { get; init; }
}

/// <summary>
/// Informações do QR Code
/// </summary>
public record QrCodeViewModel
{
    public string Url { get; init; } = string.Empty;
}

/// <summary>
/// Flags para controle de exibição
/// </summary>
public record FlagsExibicaoViewModel
{
    public bool ExibirBlocoLegacy { get; init; }
    public bool ExibirBlocoReforma { get; init; }
    public bool ExibirComparativo { get; init; }
    public bool RegimeTransitorioAplicado { get; init; }
}
