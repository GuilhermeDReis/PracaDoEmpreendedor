using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.Siatu
{
    public class MunicipioBLL : GenericBLL<MunicipioCDL>
    {
        //Criado especialmente para o concurso público - James Kuehl
        public MunicipioCDL RetornaMunicipioPorCodigo(Int32 Codigo)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Codigo", Convert.ToString(Codigo)));
            MunicipioCDL municipio = criteria.UniqueResult<MunicipioCDL>();
            return municipio;
        }

        public MunicipioCDL RetornaMunicipioPorDescricao(string Descricao)
        {
            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Like("Descricao", Descricao.ToUpper()));
            MunicipioCDL municipio = criteria.UniqueResult<MunicipioCDL>();
            return municipio;
        }

        public IList<MunicipioCDL> GetMunicipiosByFiltro(string filtro, int startIndex, int endIndex)
        {
            string sql = string.Format(@"select unique * from 
                                        (select unique ID_MUNICIPIO, CODIGO, DESCRICAO,
                                            row_number()over(order by descricao) numeros 
                                        from siatublu.municipio m where (descricao like Upper('%{0}%'))
                                        ) 
                                        WHERE numeros between {1} and {2} order by descricao asc", filtro, startIndex, endIndex);
            IQuery consulta = CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(MunicipioCDL));
            return consulta.List<MunicipioCDL>();
        }

    }
}
