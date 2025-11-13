namespace NFe.Danfe.Moderno.Domain.Exceptions;

/// <summary>
/// Exceção base para erros de mapeamento fiscal
/// </summary>
public class FiscalMappingException : Exception
{
    public string CodigoErro { get; }
    
    public FiscalMappingException(string codigoErro, string mensagem) 
        : base(mensagem)
    {
        CodigoErro = codigoErro;
    }
    
    public FiscalMappingException(string codigoErro, string mensagem, Exception innerException) 
        : base(mensagem, innerException)
    {
        CodigoErro = codigoErro;
    }
}

/// <summary>
/// Exceção lançada quando um campo obrigatório está ausente
/// </summary>
public class CampoObrigatorioAusenteException : FiscalMappingException
{
    public string NomeCampo { get; }
    
    public CampoObrigatorioAusenteException(string nomeCampo) 
        : base("FISCAL_MAP_001", $"Campo obrigatório ausente: {nomeCampo}")
    {
        NomeCampo = nomeCampo;
    }
}

/// <summary>
/// Exceção lançada quando um valor é inválido
/// </summary>
public class ValorInvalidoException : FiscalMappingException
{
    public string NomeCampo { get; }
    public object? ValorInvalido { get; }
    
    public ValorInvalidoException(string nomeCampo, object? valorInvalido, string motivo) 
        : base("FISCAL_MAP_002", $"Valor inválido no campo '{nomeCampo}': {motivo}. Valor recebido: {valorInvalido}")
    {
        NomeCampo = nomeCampo;
        ValorInvalido = valorInvalido;
    }
}
