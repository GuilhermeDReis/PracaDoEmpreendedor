using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model
{
    public class AtividadesSecundariasAlvara
    {
        public IList<string> _htmlDescricaoMei { get; set; }

        public IList<string> _htmlMeiCnae { get; set; }

        public ItensAtividadeAlvara ItensAtividadeAlvara { get; set; }

        public AtividadesSecundariasAlvara()
        {
            _htmlDescricaoMei = new List<string>();
            _htmlMeiCnae = new List<string>();
        }

        public void MontaHtlmSecundariasPorCnae()
        {
            var descricaoMeiFormatado = AgrupaDescricaoMeiHtml(_htmlDescricaoMei);

            _htmlMeiCnae.Add(string.Format(@" {0} CNAE: {1} - {2}, <b>{3}</b><br/>", 
                descricaoMeiFormatado, 
                ItensAtividadeAlvara.CodigoCnaeFormatado, 
                ItensAtividadeAlvara.CnaeDescricao, 
                ItensAtividadeAlvara.AtividadeAuxiliarCodigo));

            //return string.Format(html);
        }

        public string ToHtml()
        {
            var html = (@"<span style='font-size:8,25pt; font-family: arial'> {0}");

            var strCnaeMei = string.Empty;

            foreach (var item in _htmlMeiCnae)
            {
                strCnaeMei += string.Format(item);
       
            }


            html = string.Format( html + "</span>",strCnaeMei );

            //    if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals ("1"))
            //        html += ", Executa atividade no cliente";

            //    if (atos != null)
            //        foreach (var ato in atos.Where (x => x.CnaeId == idCnae))
            //            html += string.Format ("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

            //    html += @"</span>";

            //    if (ehCnaePrimario) {
            //        idCnaePrimario = idCnae;
            //        htmlAtvPrim = html;
            //    } else {
            //        if (htmlAtvSec.Length > 0)
            //            htmlAtvSec.Append ("<br/>");

            //        htmlAtvSec.Append (html);
            //    }

            return html;
        }

        public StringBuilder AgrupaDescricaoMeiHtml(IList<string> descricaoMei)
        {
            var html = new StringBuilder();

            foreach (var item in _htmlDescricaoMei)
            {
                html.Append(item);
            }

            return html;
        }
    }
}
