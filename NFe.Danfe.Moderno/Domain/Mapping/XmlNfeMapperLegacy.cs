using NFe.Classes;
using NFe.Danfe.Moderno.Domain.Exceptions;
using NFe.Danfe.Moderno.Domain.Fiscal;
using NFe.Danfe.Moderno.ViewModels;
using DFe.Utils;

namespace NFe.Danfe.Moderno.Domain.Mapping;

/// <summary>
/// Mapper para regime Legacy (ICMS, IPI, PIS, COFINS, ISS)
/// </summary>
public class XmlNfeMapperLegacy : INfeMapper
{
    public DanfeNfeViewModel MapearParaViewModel(string xmlNfe)
    {
        if (string.IsNullOrWhiteSpace(xmlNfe))
            throw new ArgumentException("XML da NF-e não pode ser vazio", nameof(xmlNfe));
        
        try
        {
            // Desserializa o XML
            var nfeProc = FuncoesXml.ArquivoXmlParaClasse<nfeProc>(xmlNfe);
            var nfe = nfeProc.NFe;
            var infNfe = nfe.infNFe;
            
            // Validação de campos obrigatórios
            if (string.IsNullOrEmpty(infNfe.Id))
                throw new CampoObrigatorioAusenteException("ChaveAcesso");
            
            // Mapeia Emitente
            var emitente = MapearEmitente(infNfe.emit);
            
            // Mapeia Destinatário
            var destinatario = MapearDestinatario(infNfe.dest);
            
            // Mapeia Documento
            var documento = MapearDocumento(infNfe, nfeProc.protNFe);
            
            // Mapeia Produtos
            var produtos = MapearProdutos(infNfe.det);
            
            // Mapeia Totais Legacy
            var totaisLegacy = MapearTotaisLegacy(infNfe.total);
            
            // Mapeia Pagamentos
            var pagamentos = MapearPagamentos(infNfe.pag);
            
            return new DanfeNfeViewModel
            {
                Emitente = emitente,
                Destinatario = destinatario,
                Documento = documento,
                Produtos = produtos,
                TotaisLegacy = totaisLegacy,
                TotaisReforma = null,
                Pagamentos = pagamentos,
                Observacoes = infNfe.infAdic?.infCpl,
                Regime = RegimeTributario.Legacy,
                Flags = new FlagsExibicaoViewModel
                {
                    ExibirBlocoLegacy = true,
                    ExibirBlocoReforma = false,
                    ExibirComparativo = false,
                    RegimeTransitorioAplicado = false
                }
            };
        }
        catch (CampoObrigatorioAusenteException)
        {
            throw;
        }
        catch (ValorInvalidoException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new FiscalMappingException("FISCAL_MAP_003", 
                "Erro ao mapear XML da NF-e", ex);
        }
    }
    
    private EmitenteViewModel MapearEmitente(Classes.Informacoes.Emitente.emit emit)
    {
        if (emit == null)
            throw new CampoObrigatorioAusenteException("Emitente");
            
        var endereco = emit.enderEmit;
        var enderecoCompleto = $"{endereco.xLgr}, {endereco.nro}";
        if (!string.IsNullOrEmpty(endereco.xCpl))
            enderecoCompleto += $", {endereco.xCpl}";
        enderecoCompleto += $" - {endereco.xBairro}";
        
        return new EmitenteViewModel
        {
            RazaoSocial = emit.xNome,
            NomeFantasia = emit.xFant,
            Cnpj = emit.CNPJ,
            InscricaoEstadual = emit.IE,
            EnderecoCompleto = enderecoCompleto,
            Uf = endereco.UF.ToString(),
            Municipio = endereco.xMun,
            Cep = endereco.CEP,
            Telefone = emit.enderEmit.fone?.ToString()
        };
    }
    
    private DestinatarioViewModel MapearDestinatario(Classes.Informacoes.Destinatario.dest? dest)
    {
        if (dest == null)
            throw new CampoObrigatorioAusenteException("Destinatario");
            
        var endereco = dest.enderDest;
        var enderecoCompleto = $"{endereco.xLgr}, {endereco.nro}";
        if (!string.IsNullOrEmpty(endereco.xCpl))
            enderecoCompleto += $", {endereco.xCpl}";
        enderecoCompleto += $" - {endereco.xBairro}";
        
        return new DestinatarioViewModel
        {
            Nome = dest.xNome,
            CnpjCpf = dest.CNPJ ?? dest.CPF ?? "",
            InscricaoEstadual = dest.IE,
            EnderecoCompleto = enderecoCompleto,
            Uf = endereco.UF?.ToString() ?? "",
            Municipio = endereco.xMun,
            Cep = endereco.CEP,
            Telefone = endereco.fone?.ToString(),
            Email = dest.email
        };
    }
    
    private DocumentoViewModel MapearDocumento(Classes.Informacoes.infNFe infNfe, 
        Classes.Protocolo.protNFe? protNfe)
    {
        var ide = infNfe.ide;
        var chaveAcesso = infNfe.Id.Replace("NFe", "");
        
        return new DocumentoViewModel
        {
            Serie = ide.serie.ToString(),
            Numero = ide.nNF.ToString(),
            DataEmissao = ide.dhEmi.DateTime,
            ChaveAcesso = chaveAcesso,
            Protocolo = protNfe?.infProt?.nProt,
            DataAutorizacao = protNfe?.infProt != null && protNfe.infProt.dhRecbto != null 
                ? protNfe.infProt.dhRecbto.DateTime 
                : (DateTime?)null,
            TipoEmissao = ide.tpEmis.ToString(),
            Ambiente = ide.tpAmb.ToString(),
            NaturezaOperacao = ide.natOp
        };
    }
    
    private List<ProdutoViewModel> MapearProdutos(List<Classes.Informacoes.Detalhe.det> detalhes)
    {
        if (detalhes == null || !detalhes.Any())
            return new List<ProdutoViewModel>();
            
        return detalhes.Select(det => new ProdutoViewModel
        {
            NumeroItem = det.nItem,
            CodigoProduto = det.prod.cProd,
            Descricao = det.prod.xProd,
            Ncm = det.prod.NCM,
            Cfop = det.prod.CFOP != null ? det.prod.CFOP.ToString() : null,
            Unidade = det.prod.uCom,
            Quantidade = det.prod.qCom,
            ValorUnitario = det.prod.vUnCom,
            ValorTotal = det.prod.vProd,
            TributosItemLegacy = MapearTributosItem(det.imposto)
        }).ToList();
    }
    
    private List<TributoDetalheViewModel> MapearTributosItem(
        Classes.Informacoes.Detalhe.Tributacao.imposto? imposto)
    {
        var tributos = new List<TributoDetalheViewModel>();
        
        if (imposto == null)
            return tributos;
            
        // Mapeia ICMS
        if (imposto.ICMS != null)
        {
            var icmsValor = ObterValorIcms(imposto.ICMS);
            if (icmsValor > 0)
            {
                tributos.Add(new TributoDetalheViewModel
                {
                    Codigo = "ICMS",
                    Nome = "ICMS",
                    Valor = icmsValor
                });
            }
        }
        
        // Mapeia IPI
        if (imposto.IPI?.TipoIPI != null)
        {
            var ipiValor = ObterValorIpi(imposto.IPI);
            if (ipiValor > 0)
            {
                tributos.Add(new TributoDetalheViewModel
                {
                    Codigo = "IPI",
                    Nome = "IPI",
                    Valor = ipiValor
                });
            }
        }
        
        // Mapeia PIS
        if (imposto.PIS != null)
        {
            var pisValor = ObterValorPis(imposto.PIS);
            if (pisValor > 0)
            {
                tributos.Add(new TributoDetalheViewModel
                {
                    Codigo = "PIS",
                    Nome = "PIS",
                    Valor = pisValor
                });
            }
        }
        
        // Mapeia COFINS
        if (imposto.COFINS != null)
        {
            var cofinsValor = ObterValorCofins(imposto.COFINS);
            if (cofinsValor > 0)
            {
                tributos.Add(new TributoDetalheViewModel
                {
                    Codigo = "COFINS",
                    Nome = "COFINS",
                    Valor = cofinsValor
                });
            }
        }
        
        return tributos;
    }
    
    private decimal ObterValorIcms(Classes.Informacoes.Detalhe.Tributacao.Estadual.ICMS icms)
    {
        // Extrai o valor do ICMS baseado no tipo
        var icmsType = icms.GetType();
        var vIcmsProperty = icmsType.GetProperty("vICMS");
        if (vIcmsProperty != null)
        {
            var valor = vIcmsProperty.GetValue(icms);
            if (valor != null && decimal.TryParse(valor.ToString(), out var vIcms))
                return vIcms;
        }
        return 0;
    }
    
    private decimal ObterValorIpi(Classes.Informacoes.Detalhe.Tributacao.Federal.IPI ipi)
    {
        var ipiType = ipi.TipoIPI.GetType();
        var vIpiProperty = ipiType.GetProperty("vIPI");
        if (vIpiProperty != null)
        {
            var valor = vIpiProperty.GetValue(ipi.TipoIPI);
            if (valor != null && decimal.TryParse(valor.ToString(), out var vIpi))
                return vIpi;
        }
        return 0;
    }
    
    private decimal ObterValorPis(Classes.Informacoes.Detalhe.Tributacao.Federal.PIS pis)
    {
        var pisType = pis.GetType();
        var vPisProperty = pisType.GetProperty("vPIS");
        if (vPisProperty != null)
        {
            var valor = vPisProperty.GetValue(pis);
            if (valor != null && decimal.TryParse(valor.ToString(), out var vPis))
                return vPis;
        }
        return 0;
    }
    
    private decimal ObterValorCofins(Classes.Informacoes.Detalhe.Tributacao.Federal.COFINS cofins)
    {
        var cofinsType = cofins.GetType();
        var vCofinsProperty = cofinsType.GetProperty("vCOFINS");
        if (vCofinsProperty != null)
        {
            var valor = vCofinsProperty.GetValue(cofins);
            if (valor != null && decimal.TryParse(valor.ToString(), out var vCofins))
                return vCofins;
        }
        return 0;
    }
    
    private TotaisViewModel MapearTotaisLegacy(Classes.Informacoes.Total.total total)
    {
        if (total == null)
            throw new CampoObrigatorioAusenteException("Total");
            
        var icmsTot = total.ICMSTot;
        
        return new TotaisViewModel
        {
            ValorIcms = icmsTot.vICMS,
            ValorIcmsSt = icmsTot.vST,
            ValorIpi = icmsTot.vIPI,
            ValorPis = icmsTot.vPIS,
            ValorCofins = icmsTot.vCOFINS,
            ValorFcp = icmsTot.vFCP,
            ValorProdutos = icmsTot.vProd,
            ValorFrete = icmsTot.vFrete,
            ValorSeguro = icmsTot.vSeg,
            ValorDesconto = icmsTot.vDesc,
            ValorOutrasDespesas = icmsTot.vOutro,
            ValorTotal = icmsTot.vNF,
            ValorTotalTributosEstimados = total.retTrib?.vRetPIS != null || total.retTrib?.vRetCOFINS != null 
                ? (total.retTrib.vRetPIS ?? 0) + (total.retTrib.vRetCOFINS ?? 0) 
                : null
        };
    }
    
    private List<PagamentoViewModel> MapearPagamentos(List<Classes.Informacoes.Pagamento.pag>? pagamentos)
    {
        if (pagamentos == null || !pagamentos.Any())
            return new List<PagamentoViewModel>();
        
        var result = new List<PagamentoViewModel>();
        foreach (var pag in pagamentos)
        {
            if (pag.detPag != null && pag.detPag.Any())
            {
                result.AddRange(pag.detPag.Select(det => new PagamentoViewModel
                {
                    FormaPagamento = ObterDescricaoFormaPagamento(det.tPag),
                    Valor = det.vPag,
                    Bandeira = det.card?.tBand?.ToString(),
                    CodigoAutorizacao = det.card?.cAut
                }));
            }
        }
        return result;
    }
    
    private string ObterDescricaoFormaPagamento(Classes.Informacoes.Pagamento.FormaPagamento formaPag)
    {
        return formaPag switch
        {
            Classes.Informacoes.Pagamento.FormaPagamento.fpDinheiro => "Dinheiro",
            Classes.Informacoes.Pagamento.FormaPagamento.fpCheque => "Cheque",
            Classes.Informacoes.Pagamento.FormaPagamento.fpCartaoCredito => "Cartão de Crédito",
            Classes.Informacoes.Pagamento.FormaPagamento.fpCartaoDebito => "Cartão de Débito",
            Classes.Informacoes.Pagamento.FormaPagamento.fpValeAlimentacao => "Vale Alimentação",
            Classes.Informacoes.Pagamento.FormaPagamento.fpValeRefeicao => "Vale Refeição",
            Classes.Informacoes.Pagamento.FormaPagamento.fpValePresente => "Vale Presente",
            Classes.Informacoes.Pagamento.FormaPagamento.fpValeCombustivel => "Vale Combustível",
            Classes.Informacoes.Pagamento.FormaPagamento.fpOutro => "Outros",
            Classes.Informacoes.Pagamento.FormaPagamento.fpSemPagamento => "Sem Pagamento",
            _ => "Outros"
        };
    }
}
