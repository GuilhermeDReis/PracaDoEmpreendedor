using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.CDL;
using FEESC.Framework.List;
using NHibernate.Criterion;
using System.Data;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Visa;


namespace FEESC.Model.BLL.Siatu
{

    public class LancamentoComponenteBLL : GenericBLL<LancamentoComponenteCDL>
    {

        public IList<LancamentoComponenteCDL> VerificaComponenteLancProgem(int idLancamento, int idReceitaConta)
        {
            string sql = "SELECT * FROM SIATUBLU.lancamento_componente lc WHERE lc.id_lancamento = " + idLancamento + " and lc.id_receita_conta=" + idReceitaConta;
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(LancamentoComponenteCDL));
            return query.List<LancamentoComponenteCDL>();
        }
    }
}

