using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PracaDoEmpreendedor.Pages.Siatu
{
    public class ParametrosGuiaPadraoMaxicredito
    {
        public int IdTributo { get; set; }
        public int IdPessoa { get; set; }
        public string CpfCnpj { get; set; }
        public DocArrecadacaoCDL DocArrecadacao { get; set; }
        public List<ParcelaParametroMaxicredito> Parcelas { get; set; }
        public double CustasCartorio { get; set; }
        public double Honorarios { get; set; }
        public string Observacoes { get; set; }

    }

    public class ParcelaParametroMaxicredito
    {
        public double NumeroParcela { get; set; }
        public DateTime Vencimento { get; set; }
        public double PrincipalAtualizado { get; set; }
        public double Juros { get; set; }
        public double Multa { get; set; }
        public double SubTotal { get; set; }
        public double Desconto { get; set; }
        public double Total { get; set; }
    }
}