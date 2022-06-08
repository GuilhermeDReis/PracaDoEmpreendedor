using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Model.CDL.Fluxo;
using FEESC.Framework.BLL;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.Fluxo
{
    public class SwViewNotificacaoBLL : GenericBLL<SwViewNotificacaoCDL>
    {
        public IList<SwViewNotificacaoCDL> PesquisaNotificacao(string processo, int tipoNotificacao, string dataNotificacaoInicio, string dataNotificacaoFim, int situacao, string notificacao, int cadastro)
        {
            ICriteria criteria = this.CreateCriteria();
            if (!string.IsNullOrEmpty(processo))
                criteria.Add(Expression.Eq("Processo", processo));
            if (!string.IsNullOrEmpty(notificacao))
                criteria.Add(Expression.Eq("Notif_Entregue", notificacao));
            if (tipoNotificacao > 0)
                criteria.Add(Expression.Eq("IdTipo_Notificacao", tipoNotificacao));
            if ((situacao > -1) && (situacao != 3))
                criteria.Add(Expression.Eq("IdSituacao", situacao));
            if ((!string.IsNullOrEmpty(dataNotificacaoInicio)) && (!string.IsNullOrEmpty(dataNotificacaoFim)))
                criteria.Add(Expression.Between("Data_Notificacao", dataNotificacaoInicio, dataNotificacaoFim));
            if (cadastro > 0)
                criteria.Add(Expression.Eq("Cadastro_Imovel", cadastro));
            criteria.AddOrder(Order.Desc("Id"));
            return criteria.List<SwViewNotificacaoCDL>();
        }
    }
}
