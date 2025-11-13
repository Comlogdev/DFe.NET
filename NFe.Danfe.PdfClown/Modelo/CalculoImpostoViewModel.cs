namespace NFe.Danfe.PdfClown.Modelo
{
    public class CalculoImpostoViewModel
    {
        /// <summary>
        /// <para>Base de Cálculo do ICMS</para>
        /// <para>Tag vBC</para>
        /// </summary>
        public double BaseCalculoIcms { get; set; }

        /// <summary>
        /// <para>Valor Total do ICMS</para>
        /// <para>Tag vICMS</para>
        /// </summary>
        public double ValorIcms { get; set; }

        /// <summary>
        /// <para>Tag vICMSUFDest</para>
        /// </summary>
        public double? vICMSUFDest { get; set; }

        /// <summary>
        /// <para>Tag vICMSUFRemet</para>
        /// </summary>
        public double? vICMSUFRemet { get; set; }

        /// <summary>
        /// <para>Tag vFCPUFDest</para>
        /// </summary>
        public double? vFCPUFDest { get; set; }

        /// <summary>
        /// <para>Base de Cálculo do ICMS ST</para>
        /// <para>Tag vBCST</para>
        /// </summary>
        public double BaseCalculoIcmsSt { get; set; }

        /// <summary>
        /// <para>Valor Total do ICMS ST</para>
        /// <para>Tag vST</para>
        /// </summary>
        public double ValorIcmsSt { get; set; }

        /// <summary>
        /// <para>Valor Total dos produtos e serviços</para>
        /// <para>Tag vProd</para>
        /// </summary>
        public double? ValorTotalProdutos { get; set; }

        /// <summary>
        /// <para>Valor Total do Frete</para>
        /// <para>Tag vFrete</para>
        /// </summary>
        public double ValorFrete { get; set; }

        /// <summary>
        /// <para>Valor Total do Seguro</para>
        /// <para>Tag vSeg</para>
        /// </summary>
        public double ValorSeguro { get; set; }

        /// <summary>
        /// <para>Valor Total do Desconto </para>
        /// <para>Tag vDesc</para>
        /// </summary>
        public double Desconto { get; set; }

        /// <summary>
        /// <para>Outras Despesas acessórias</para>
        /// <para>Tag vOutro</para>
        /// </summary>
        public double OutrasDespesas { get; set; }

        /// <summary>
        /// Valor do imposto de importação.
        /// </summary>
        public double ValorII { get; set; }

        /// <summary>
        /// <para>Valor Total do IPI</para>
        /// <para>Tag vIPI</para>
        /// </summary>
        public double ValorIpi { get; set; }

        /// <summary>
        /// Valor do PIS
        /// </summary>
        public double ValorPis { get; set; }

        /// <summary>
        /// Valor do COFINS
        /// </summary>
        public double ValorCofins { get; set; }

        /// <summary>
        /// <para>Valor Total da NF-e </para>
        /// <para>Tag vNF</para>
        /// </summary>
        public double ValorTotalNota { get; set; }


        /// <summary>
        /// <para>Valor aproximado total de tributos federais, estaduais e municipais (NT 2013.003)</para>
        /// <para>Tag vTotTrib</para>
        /// </summary>
        public double? ValorAproximadoTributos { get; set; }

        // ========== Campos da Reforma Tributária (IBS/CBS/IS) ==========

        /// <summary>
        /// <para>Base de Cálculo do IBS e CBS</para>
        /// <para>Tag vBCIBSCBS</para>
        /// </summary>
        public double? BaseCalculoIbsCbs { get; set; }

        /// <summary>
        /// <para>Valor Total do IBS</para>
        /// <para>Tag vIBS</para>
        /// </summary>
        public double? ValorIbs { get; set; }

        /// <summary>
        /// <para>Valor Total da CBS</para>
        /// <para>Tag vCBS</para>
        /// </summary>
        public double? ValorCbs { get; set; }

        /// <summary>
        /// <para>Valor Total do Imposto Seletivo</para>
        /// <para>Tag vIS</para>
        /// </summary>
        public double? ValorImpostoSeletivo { get; set; }

        /// <summary>
        /// <para>Valor do IBS Monofásico</para>
        /// <para>Tag vIBSMono</para>
        /// </summary>
        public double? ValorIbsMonofasico { get; set; }

        /// <summary>
        /// <para>Valor da CBS Monofásica</para>
        /// <para>Tag vCBSMono</para>
        /// </summary>
        public double? ValorCbsMonofasica { get; set; }

        /// <summary>
        /// <para>Valor do Estorno de Crédito IBS</para>
        /// <para>Tag vEstornoCredIBS</para>
        /// </summary>
        public double? ValorEstornoCreditoIbs { get; set; }

        /// <summary>
        /// <para>Valor do Estorno de Crédito CBS</para>
        /// <para>Tag vEstornoCredCBS</para>
        /// </summary>
        public double? ValorEstornoCreditoCbs { get; set; }

        /// <summary>
        /// Indica se existem campos da Reforma Tributária para exibir
        /// </summary>
        public bool PossuiCamposReformaTributaria =>
            BaseCalculoIbsCbs.HasValue ||
            ValorIbs.HasValue ||
            ValorCbs.HasValue ||
            ValorImpostoSeletivo.HasValue ||
            ValorIbsMonofasico.HasValue ||
            ValorCbsMonofasica.HasValue ||
            ValorEstornoCreditoIbs.HasValue ||
            ValorEstornoCreditoCbs.HasValue;
    }
}
