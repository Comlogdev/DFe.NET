# NFe.Danfe.Moderno

Biblioteca modernizada para geração de DANFE (Documento Auxiliar da Nota Fiscal Eletrônica) em PDF com suporte completo à **Reforma Tributária**.

## 🎯 Objetivo

Rearquitetar a geração de DANFE NF-e para suportar simultaneamente:

1. **Regime Legacy**: ICMS, IPI, PIS, COFINS, ISS quando aplicável
2. **Regime Reforma**: IBS (Imposto sobre Bens e Serviços), CBS (Contribuição sobre Bens e Serviços), Imposto Seletivo
3. **Fase de Transição**: coexistência de campos legacy e novos em períodos definidos por legislação

## ✨ Características

- **Multi-target**: .NET 6.0 e .NET Standard 2.0 (compatibilidade até 2026-06-30)
- **Type-safe**: Uso extensivo de records e value objects imutáveis
- **Extensível**: Arquitetura preparada para novos tributos sem quebrar código existente
- **Performance**: Meta de <120ms média por DANFE (p95 <250ms)
- **Modern C#**: Utiliza recursos do C# 12+/13 (records, pattern matching, init-only properties)
- **QuestPDF**: Engine de layout moderna e poderosa

## 📦 Estrutura do Projeto

```
NFe.Danfe.Moderno/
├── Domain/
│   ├── Fiscal/              # Value Objects (Money, Rate, BaseCalculo, TributoValor, etc.)
│   ├── Mapping/             # Interfaces e Factories para mapeamento
│   └── Exceptions/          # Exceções customizadas
├── ViewModels/              # DTOs para renderização
├── Rendering/
│   ├── Components/          # Componentes de layout modulares
│   └── Documents/           # Documentos finais (DanfeNfeDocument)
├── Helpers/                 # Utilitários (formatação, etc.)
└── MatrizCampos.md          # Documentação de mapeamento de campos
```

## 🚀 Uso Básico

### Instalação

```bash
dotnet add package Zeus.Net.NFe.Danfe.Moderno
```

### Exemplo - Regime Legacy

```csharp
using NFe.Danfe.Moderno.Domain.Fiscal;
using NFe.Danfe.Moderno.Domain.Mapping;

// Carregar XML da NF-e
var xmlNfe = File.ReadAllText("caminho/para/nfe.xml");

// Criar mappers
var mapperLegacy = new XmlNfeMapperLegacy();
var mapperReforma = new XmlNfeMapperReforma(); // Placeholder

// Criar factory
var factory = new DanfeViewModelFactory(mapperLegacy, mapperReforma);

// Mapear para ViewModel (regime Legacy)
var viewModel = factory.Criar(RegimeTributario.Legacy, xmlNfe);

// Gerar PDF (quando implementado)
// var document = new DanfeNfeDocument(viewModel);
// document.GeneratePdf("saida.pdf");
```

### Exemplo - Regime Transição

```csharp
// Para regime de transição (Legacy + Reforma coexistindo)
var viewModel = factory.Criar(RegimeTributario.ReformaTransicao, xmlNfe);

// O ViewModel terá ambos TotaisLegacy e TotaisReforma preenchidos
Console.WriteLine($"ICMS Legacy: {viewModel.TotaisLegacy?.ValorIcms}");
Console.WriteLine($"IBS Reforma: {viewModel.TotaisReforma?.ValorIbs}");
```

## 🏗️ Arquitetura

### Value Objects

Objetos imutáveis que garantem consistência e type-safety:

```csharp
// Valores monetários com arredondamento automático (2 casas decimais)
var valor = new Money(123.456m);  // Arredonda para 123.46

// Alíquotas com 4 casas decimais
var aliquota = new Rate(18.0m);
Console.WriteLine(aliquota.FormatarBr());  // "18,0000%"

// Tributos estruturados
var tributo = new TributoValor(
    codigo: "ICMS",
    nome: "ICMS",
    valor: new Money(180.00m),
    baseCalculo: new BaseCalculo(new Money(1000.00m), "Operação"),
    aliquota: new Rate(18.0m)
);
```

### ViewModels

Records imutáveis que representam o documento para renderização:

```csharp
public record DanfeNfeViewModel
{
    public EmitenteViewModel Emitente { get; init; }
    public DestinatarioViewModel Destinatario { get; init; }
    public DocumentoViewModel Documento { get; init; }
    public List<ProdutoViewModel> Produtos { get; init; }
    public TotaisViewModel? TotaisLegacy { get; init; }
    public TotaisViewModel? TotaisReforma { get; init; }
    public RegimeTributario Regime { get; init; }
    public FlagsExibicaoViewModel Flags { get; init; }
    // ...
}
```

### Mappers

Responsáveis por transformar XML NFe em ViewModels:

- **XmlNfeMapperLegacy**: Mapeia tributos do regime anterior (ICMS, IPI, PIS, COFINS)
- **XmlNfeMapperReforma**: Mapeia tributos da reforma (IBS, CBS, IS) - Em desenvolvimento
- **DanfeViewModelFactory**: Decide qual mapper usar baseado no regime

## 📊 Reforma Tributária

### Tributos Suportados

#### Regime Legacy
- ICMS (Base, Alíquota, CST, BC ST, FCP, Partilha Interestadual)
- IPI
- PIS
- COFINS
- ISS (quando aplicável)

#### Regime Reforma (em desenvolvimento)
- **IBS**: Imposto sobre Bens e Serviços (unifica ICMS + ISS)
  - Alíquota UF
  - Alíquota Município
  - Códigos de exceção/redução
- **CBS**: Contribuição sobre Bens e Serviços (substitui PIS/COFINS)
  - Base de cálculo
  - Alíquota
  - Créditos apropriados vs não apropriados
- **IS**: Imposto Seletivo
  - Base de cálculo
  - Tipo (ad valorem / específico)
  - Alíquota ou valor unitário

### Flags de Controle

```csharp
public record FlagsExibicaoViewModel
{
    public bool ExibirBlocoLegacy { get; init; }
    public bool ExibirBlocoReforma { get; init; }
    public bool ExibirComparativo { get; init; }
    public bool RegimeTransitorioAplicado { get; init; }
}
```

## ⚙️ Decisões Técnicas

### Arredondamento
- Valores monetários: 2 casas decimais, `MidpointRounding.ToEven`
- Alíquotas: 4 casas decimais, `MidpointRounding.ToEven`

### Cultura
- Internamente: `InvariantCulture`
- Formatação final: `pt-BR` (apenas na renderização)

### Exceções
- `CampoObrigatorioAusenteException`: Campo essencial ausente (ex: ChaveAcesso)
- `ValorInvalidoException`: Valor inválido ou fora do esperado
- `FiscalMappingException`: Erro genérico de mapeamento

Todas exceções contêm código de erro interno (ex: `FISCAL_MAP_001`).

## 🔧 Extensibilidade

### Adicionar Novo Tributo

1. Criar Value Object se necessário
2. Adicionar campo em `TotaisViewModel`
3. Adicionar mapeamento no mapper apropriado
4. Os componentes de renderização iterarão automaticamente

```csharp
// Exemplo: adicionar novo tributo na reforma
public record TotaisViewModel
{
    // Tributos existentes...
    public decimal? ValorNovoTributo { get; init; }  // Novo campo
}
```

### Adicionar Hook de Pós-Processamento

```csharp
public class MeuHook : IPosMapperHook
{
    public DanfeNfeViewModel ProcessarPosMapping(DanfeNfeViewModel viewModel)
    {
        // Lógica customizada
        return viewModel with { /* modificações */ };
    }
}
```

## 📝 Documentação Adicional

- [Matriz de Campos](MatrizCampos.md): Mapeamento completo XML → ViewModels
- [Issues Reforma Tributária](https://github.com/ZeusAutomacao/DFe.NET/issues/1615)

## ⚠️ Status

**EM DESENVOLVIMENTO**

- ✅ Domain (Value Objects, Exceções)
- ✅ ViewModels
- ✅ Mapper Legacy
- ⏳ Mapper Reforma (placeholders)
- ⏳ Componentes de Renderização
- ⏳ Documento Final
- ⏳ Testes

## 🤝 Contribuindo

Contribuições são bem-vindas! Veja [CONTRIBUTING.md](../CONTRIBUTING.md) para detalhes.

## 📜 Licença

LGPL - Veja [LICENSE](../LICENSE) para detalhes.

## 🔗 Links

- [Repositório Principal](https://github.com/ZeusAutomacao/DFe.NET)
- [NuGet Package](https://www.nuget.org/packages/Zeus.Net.NFe.Danfe.Moderno/)
- [Portal NFe](http://www.nfe.fazenda.gov.br/)
