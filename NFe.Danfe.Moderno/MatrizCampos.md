# Matriz de Campos - Modernização DANFE NF-e

## Objetivo
Este documento mapeia os campos do XML NFe para os ViewModels da arquitetura modernizada, suportando regime Legacy e Reforma Tributária.

## Mapeamento de Campos

### Emitente (EmitenteViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| RazaoSocial | emit.xNome | string | Obrigatório |
| NomeFantasia | emit.xFant | string? | Opcional |
| Cnpj | emit.CNPJ | string | Obrigatório |
| InscricaoEstadual | emit.IE | string? | Opcional |
| EnderecoCompleto | emit.enderEmit (composição) | string | Combinação de xLgr, nro, xCpl, xBairro |
| Uf | emit.enderEmit.UF | string | Obrigatório |
| Municipio | emit.enderEmit.xMun | string | Obrigatório |
| Cep | emit.enderEmit.CEP | string | Obrigatório |
| Telefone | emit.enderEmit.fone | string? | Opcional |

### Destinatário (DestinatarioViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| Nome | dest.xNome | string | Obrigatório |
| CnpjCpf | dest.CNPJ ?? dest.CPF | string | Obrigatório (um dos dois) |
| InscricaoEstadual | dest.IE | string? | Opcional |
| EnderecoCompleto | dest.enderDest (composição) | string | Combinação de xLgr, nro, xCpl, xBairro |
| Uf | dest.enderDest.UF | string | Obrigatório |
| Municipio | dest.enderDest.xMun | string | Obrigatório |
| Cep | dest.enderDest.CEP | string? | Opcional |
| Telefone | dest.enderDest.fone | string? | Opcional |
| Email | dest.email | string? | Opcional |
| IndicadorPresenca | dest.indIEDest | string? | Opcional |

### Documento (DocumentoViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| Serie | ide.serie | string | Obrigatório |
| Numero | ide.nNF | string | Obrigatório |
| DataEmissao | ide.dhEmi | DateTime | Obrigatório, convertido de DateTimeOffset |
| ChaveAcesso | infNFe.Id (sem "NFe") | string | Obrigatório, 44 dígitos |
| Protocolo | protNFe.infProt.nProt | string? | Opcional (ausente se não autorizado) |
| DataAutorizacao | protNFe.infProt.dhRecbto | DateTime? | Opcional, convertido de DateTimeOffset |
| TipoEmissao | ide.tpEmis | string | Obrigatório |
| Ambiente | ide.tpAmb | string | "Produção" ou "Homologação" |
| NaturezaOperacao | ide.natOp | string? | Opcional |

### Produto (ProdutoViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| NumeroItem | det.nItem | int | Obrigatório |
| CodigoProduto | det.prod.cProd | string | Obrigatório |
| Descricao | det.prod.xProd | string | Obrigatório |
| Ncm | det.prod.NCM | string? | Opcional |
| Cfop | det.prod.CFOP | string? | Opcional |
| Unidade | det.prod.uCom | string? | Opcional |
| Quantidade | det.prod.qCom | decimal? | Opcional |
| ValorUnitario | det.prod.vUnCom | decimal? | Opcional |
| ValorTotal | det.prod.vProd | decimal | Obrigatório |
| OrigemMercadoria | det.prod.orig | string? | Opcional |
| TributosItemLegacy | det.imposto (mapeado) | List<TributoDetalheViewModel> | Vazio se não houver tributos |
| TributosItemReforma | det.imposto.IBSCBS (mapeado) | List<TributoDetalheViewModel> | Vazio no regime Legacy |

### Totais Legacy (TotaisViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| ValorIcms | total.ICMSTot.vICMS | decimal? | Opcional |
| ValorIcmsSt | total.ICMSTot.vST | decimal? | Opcional |
| ValorIpi | total.ICMSTot.vIPI | decimal? | Opcional |
| ValorPis | total.ICMSTot.vPIS | decimal? | Opcional |
| ValorCofins | total.ICMSTot.vCOFINS | decimal? | Opcional |
| ValorFcp | total.ICMSTot.vFCP | decimal? | Opcional |
| ValorProdutos | total.ICMSTot.vProd | decimal | Obrigatório |
| ValorFrete | total.ICMSTot.vFrete | decimal? | Opcional |
| ValorSeguro | total.ICMSTot.vSeg | decimal? | Opcional |
| ValorDesconto | total.ICMSTot.vDesc | decimal? | Opcional |
| ValorOutrasDespesas | total.ICMSTot.vOutro | decimal? | Opcional |
| ValorTotal | total.ICMSTot.vNF | decimal | Obrigatório |

### Totais Reforma (TotaisViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| ValorIbs | total.IBSCBSTot.gIBS.vIBS | decimal? | Opcional |
| ValorCbs | total.IBSCBSTot.gCBS.vCBS | decimal? | Opcional |
| ValorIs | total.ISTot.vIS | decimal? | Opcional (Imposto Seletivo) |
| CreditoIbs | total.IBSCBSTot.gIBS.vCredIBS | decimal? | Opcional |
| CreditoCbs | total.IBSCBSTot.gCBS.vCredCBS | decimal? | Opcional |
| ValorProdutos | total.ICMSTot.vProd | decimal | Obrigatório |
| ValorTotal | total.ICMSTot.vNF | decimal | Obrigatório |

### Pagamento (PagamentoViewModel)

| Campo ViewModel | Origem XML (NFe.Classes) | Tipo | Observações |
|-----------------|--------------------------|------|-------------|
| FormaPagamento | pag.detPag.tPag | string | Mapeado para descrição legível |
| Valor | pag.detPag.vPag | decimal | Obrigatório |
| Bandeira | pag.detPag.card.tBand | string? | Opcional (apenas se cartão) |
| CodigoAutorizacao | pag.detPag.card.cAut | string? | Opcional (apenas se cartão) |

## Regras de Mapeamento

### Regime Tributário

O regime é determinado pela presença de campos específicos no XML:

1. **Legacy**: Apenas campos ICMS, IPI, PIS, COFINS presentes
2. **ReformaTransicao**: Campos legacy E campos IBS/CBS presentes
3. **ReformaDefinitiva**: Apenas campos IBS/CBS/IS presentes

### Validações Obrigatórias

Os seguintes campos são validados e lançam `CampoObrigatorioAusenteException` se ausentes:
- ChaveAcesso (infNFe.Id)
- Emitente completo
- Destinatário completo
- Totais (total.ICMSTot)

### Conversões de Tipo

- **DateTimeOffset → DateTime**: Usa propriedade `.DateTime`
- **Enum → String**: Usa `.ToString()` ou mapeamento customizado
- **Valores monetários**: Arredondados para 2 casas decimais
- **Alíquotas**: Arredondadas para 4 casas decimais

### Tributação por Item

#### Legacy
Extrai tributos de:
- `det.imposto.ICMS` → Valor do ICMS
- `det.imposto.IPI.TipoIPI` → Valor do IPI
- `det.imposto.PIS` → Valor do PIS
- `det.imposto.COFINS` → Valor do COFINS

#### Reforma
Extrai tributos de:
- `det.imposto.IBSCBS.gIBSUF` → IBS UF
- `det.imposto.IBSCBS.gIBSMun` → IBS Município
- `det.imposto.IBSCBS.gCBS` → CBS
- `det.imposto.IS` → Imposto Seletivo (se aplicável)

## Extensibilidade

### Adicionando Novo Tributo

1. Adicionar campo no `TotaisViewModel`
2. Adicionar mapeamento no método apropriado (`MapearTotaisLegacy` ou `MapearTotaisReforma`)
3. Não é necessário alterar componentes de renderização (eles iteram sobre listas)

### Adicionando Nova Validação

1. Adicionar verificação no mapper apropriado
2. Lançar exceção específica (`CampoObrigatorioAusenteException` ou `ValorInvalidoException`)
3. Incluir código de erro (ex: FISCAL_MAP_001)

## Campos Futuros (Reforma Tributária)

Campos que serão preenchidos quando a especificação oficial estiver completa:

### IBS Detalhado
- Alíquotas por UF
- Alíquotas por Município
- Reduções e benefícios específicos
- Créditos presumidos IBS

### CBS Detalhado
- Alíquotas diferenciadas
- Créditos apropriados vs não apropriados
- Monofásica

### Imposto Seletivo (IS)
- Tipo de cálculo (ad valorem / específico)
- Base de cálculo
- Alíquota ou valor unitário
- Justificativa de incidência

### Campos de Transição
- Identificadores de benefícios migrados
- Códigos de enquadramento transitório
- Percentuais de aplicação gradual

## Versão
Documento versão 1.0 - Criado em Nov/2025
