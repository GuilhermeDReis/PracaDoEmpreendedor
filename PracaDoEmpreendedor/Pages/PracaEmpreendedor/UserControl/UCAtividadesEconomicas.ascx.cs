using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl
{
    public partial class UCAtividadesEconomicas : System.Web.UI.UserControl
    {
        private PracaEmpreendedorAnaliseDocumento Pagina { get { return Page as PracaEmpreendedorAnaliseDocumento; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            var sql = string.Format(@"select bcim.id,
                                           cnae.codigo,
                                           cnae.descricao,
                                           bccnae.cnae_principal,
                                           szcnae.cnae_somente_escritorio,
                                           szcnae.executa_atividade_local,
                                           (select codigo
                                                     from siatublu.atividade_cnae_auxiliar
                                                    where id_atividade_cnae_auxiliar = szcnae.id_cnae_auxiliar) atividade_auxiliar
                                      from bc_boletim_informacao bcim
                                     inner join bc_boletim_informacao_cnae bccnae
                                        on bccnae.id_boletim_informacao = bcim.id
                                      left join ca_consulta cons
                                        on cons.id = bcim.id_consulta
                                      left join ca_sefaz sefaz
                                        on sefaz.id = cons.id_sefaz
                                      left join ca_sefaz_cnae szcnae
                                        on szcnae.id_sefaz = sefaz.id
                                       and bccnae.id_cnae = szcnae.id_cnae
                                     inner join siatublu.atividade_economica_cnae cnae
                                        on cnae.id_atividade_economica_cnae = bccnae.id_cnae
                                     where bcim.id = {0}
                                     order by cnae.codigo", Pagina.RetornarIdBoletim());

            fdsCnaeBCIM.SelectCommand = sql;
            gvCnaes.DataBind();
        }
    }
}