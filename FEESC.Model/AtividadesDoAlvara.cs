using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model
{
    public class AtividadesDoAlvara
    {
        public IList<ItensAtividadeAlvara> ListaItensAtividadeAlvara { get; private set; }
        public ItensAtividadeAlvara ItensAtividadeAlvara { get; set; }
        //private IList<string> _htmlDescricaoMei { get; set; }

        public AtividadePrimariaAlvara AtividadePrimaria { get; set; }
        public AtividadesSecundariasAlvara AtividadeSecundaria { get; set; }

        public AtividadesDoAlvara(IList<Hashtable> atividades, bool ehMei)
        {
            ListaItensAtividadeAlvara = new List<ItensAtividadeAlvara>();
            AtividadeSecundaria = new AtividadesSecundariasAlvara();
            AtividadePrimaria = new AtividadePrimariaAlvara();

            foreach (var item in atividades)
            {
                ItensAtividadeAlvara = new ItensAtividadeAlvara(item, ehMei);
                //_htmlDescricaoMei = new List<string>();

                if (ItensAtividadeAlvara.CnaePrimario)
                {
                    AtividadePrimaria.ItensAtividadeAlvara = ItensAtividadeAlvara;

                    if (!ListaItensAtividadeAlvara.Any(x => x.IdCnae == ItensAtividadeAlvara.IdCnae))
                    {
                        AtividadePrimaria._htmlDescricaoMei.Add(AtividadePrimaria.ItensAtividadeAlvara.HtmlDecricaoMei);
                        //_htmlDescricaoMei.Add(ItensAtividadeAlvara.HtmlDecricaoMei);

                        ListaItensAtividadeAlvara.Add(ItensAtividadeAlvara);
                    }
                }
                else
                {
                    AtividadeSecundaria.ItensAtividadeAlvara = ItensAtividadeAlvara;

                    if (ListaItensAtividadeAlvara.Any(x => x.IdCnae == ItensAtividadeAlvara.IdCnae))
                    {
                        AtividadeSecundaria._htmlDescricaoMei.Add(AtividadeSecundaria.ItensAtividadeAlvara.HtmlDecricaoMei);

                        //AtividadeSecundaria.MontaHtlmSecundariasPorCnae(AtividadeSecundaria.ItensAtividadeAlvara.HtmlDecricaoMei);
                    }
                    else
                    {
                        AtividadeSecundaria._htmlDescricaoMei.Clear();
                        AtividadeSecundaria._htmlDescricaoMei.Add(AtividadeSecundaria.ItensAtividadeAlvara.HtmlDecricaoMei);
                        AtividadeSecundaria.MontaHtlmSecundariasPorCnae();
                    }
                    ListaItensAtividadeAlvara.Add(ItensAtividadeAlvara);
                }
            }
        }

        //public string ToHtml()
        //{
        //    var descricaoMeiFormatado = AgrupaDescricaoMeiHtml(_htmlDescricaoMei);

        //    var html = (@"<span style='font-size:8,25pt; font-family: arial'> {0} CNAE: {1} - {2}, <b>{3}</b>");

        //    html = string.Format(html, descricaoMeiFormatado,
        //           ItensAtividadeAlvara.CodigoCnaeFormatado,
        //           ItensAtividadeAlvara.CnaeDescricao,
        //           ItensAtividadeAlvara.AtividadeAuxiliarCodigo);

        //    //    if (item["CNAE_EXECUTA_ATIVIDADE_LOCAL"] != null && item["CNAE_EXECUTA_ATIVIDADE_LOCAL"].Equals ("1"))
        //    //        html += ", Executa atividade no cliente";

        //    //    if (atos != null)
        //    //        foreach (var ato in atos.Where (x => x.CnaeId == idCnae))
        //    //            html += string.Format ("<br/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp Ato: {0}", ato.CodigoDesc);

        //    //    html += @"</span>";

        //    //    if (ehCnaePrimario) {
        //    //        idCnaePrimario = idCnae;
        //    //        htmlAtvPrim = html;
        //    //    } else {
        //    //        if (htmlAtvSec.Length > 0)
        //    //            htmlAtvSec.Append ("<br/>");

        //    //        htmlAtvSec.Append (html);
        //    //    }

        //    return html;
        //}

        //public StringBuilder AgrupaDescricaoMeiHtml(IList<string> descricaoMei)
        //{
        //    var html = new StringBuilder();

        //    foreach (var item in _htmlDescricaoMei)
        //    {
        //        html.Append(item);
        //    }

        //    return html;
        //}

    }
}