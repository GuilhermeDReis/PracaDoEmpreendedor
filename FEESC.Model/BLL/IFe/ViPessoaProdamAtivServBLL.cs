namespace FEESC.Model.BLL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.IFe;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Data;
    using FEESC.Framework.DAL;

    public class ViPessoaProdamAtivServBLL : GenericBLL<ViPessoaProdamAtivServCDL>
    {
        public IList<ViPessoaProdamAtivServCDL> BuscaCodigoGrupoporId(int id)
        {
            string sql = @" SELECT vi.codigo_grupo_servico
                              FROM vi_pessoa_prodam_ativ_serv vi
                             WHERE vi.id_fiscaliz_servico = " + id.ToString();
            
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ViPessoaProdamAtivServCDL));
            return query.List<ViPessoaProdamAtivServCDL>();
        }
    }


}

