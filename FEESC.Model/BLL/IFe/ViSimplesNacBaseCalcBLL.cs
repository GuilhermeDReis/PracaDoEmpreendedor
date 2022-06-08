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

    public class ViSimplesNacBaseCalcBLL : GenericBLL<ViSimplesNacBaseCalcCDL>
    {
        public IList<ViSimplesNacBaseCalcCDL> RetornaGuiasNaoEnviadas()
        {
            string sql = @" SELECT VI.ID, VI.CPF_CNPJ, VI.BASECALCULO, VI.INCIDENCIA, VI.COMPETENCIA_CONSTANTE_GUIA " +
                          "   FROM SIATUBLU.VI_SIMPLES_NAC_BASE_CALC VI where rownum<=200 "; //  where vi.cpf_cnpj = '00055620000128'

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ViSimplesNacBaseCalcCDL));
            return query.List<ViSimplesNacBaseCalcCDL>();
        }
        public Boolean RetornaSeTemRegistroAEnviar()
        {
            string sql = "SELECT count(*) QTD from SIATUBLU.VI_SIMPLES_NAC_BASE_CALC";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql);
            Int32 count = Convert.ToInt32(query.UniqueResult());
            if (count > 0)
            {
                return true;
            }
            else
                return false;
        }
    }
}

