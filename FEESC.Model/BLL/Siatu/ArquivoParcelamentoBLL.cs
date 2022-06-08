using FEESC.Framework.BLL;
using FEESC.Framework.DAL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Siatu
{
    public class ArquivoParcelamentoBLL : GenericBLL<ArquivoParcelamentoCDL>
    {
        public ArquivoCDL retornaArquivoParcelamento(int idParcelamento, int idTipoParcelamento)
        {
            var aSql = @"select a.* from arquivo a, arquivo_parcelamento ap
                        where a.id_arquivo = ap.id_arquivo
                        and ap.id_parcelamento = " + idParcelamento +
                       "and ap.id_tipo_parcelamento = " + idTipoParcelamento;

            IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(aSql)
                        .AddEntity(typeof(ArquivoCDL));

            return query.UniqueResult<ArquivoCDL>();

        }

        public ArquivoCDL retornaArquivoParcelamento(int idParcelamento)
        {
            var aSql = @"select a.* from siatublu.arquivo a, siatublu.arquivo_parcelamento ap
                        where a.id_arquivo = ap.id_arquivo
                        and ap.id_parcelamento = " + idParcelamento;

            IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(aSql)
                        .AddEntity(typeof(ArquivoCDL));

            return query.UniqueResult<ArquivoCDL>();

        }

    }
}
