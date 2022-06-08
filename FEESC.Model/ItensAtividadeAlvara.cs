using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model
{
    public class ItensAtividadeAlvara
    {
        public const string STR_EXECUTA_ATVIDADE_LOCAL = "Executa atividade no cliente";

        public bool CnaePrimario { get; private set; }
        public int IdCnaePrimario { get; set; }
        public int IdCnae { get; private set; }
        public string DescricaoAtvMEI { get; private set; }
        public string CnaeDescricao { get; private set; }
        public string CodigoCnaeFormatado { get; private set; }
        public string AtividadeAuxiliarCodigo { get; private set; }
        public bool CnaeExecutaAtividadeLocal { get; private set; }
        public string HtmlDecricaoMei { get; set; }
  
        public ItensAtividadeAlvara(Hashtable item, bool ehMei)
        {
            this.CnaePrimario = item["PRIMARIO"].Equals("S") || item["PRIMARIO"].Equals("1");

            this.IdCnae = Convert.ToInt32(item["CNAE_ID"]);

            if (ehMei)
            {
                DescricaoAtvMEI = item["DESCRICAOMEI"].ToString();
            }

            CodigoCnaeFormatado = string.Format("{0:0000-0/00}", Convert.ToInt32(item["CNAE_CODIGO"]));
            CnaeDescricao = item["CNAE_DESCRICAO"].ToString();
            AtividadeAuxiliarCodigo = item["ATIVIDADE_AUXILIAR_CODIGO"].ToString();
            CnaeExecutaAtividadeLocal = item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals("1");

            HtmlDecricaoMei = RetornaDescricaoMeiHtml(DescricaoAtvMEI);

        }

        public string RetornaDescricaoMeiHtml(string descricaoMei)
        {
            var html = string.Empty;

            html = string.Format(" MEI: {0} <br/>", descricaoMei);

            return html;
        }
    }
}