using System;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Cartografia;
using System.Collections.Generic;

namespace FEESC.Model.BLL.Cartografia
{
    public class CaCadastroAvisoBLL : GenericBLL<CaCadastroAvisoCDL>
    {
        public IList<CaCadastroAvisoCDL> RetornaAvisosPorAplicacao(int idAplicacao)
        {
            var sql = string.Format(@"select aviso.* from ca_cadastro_aviso aviso
                                        inner join ca_cadastro_aviso_aplicacao avisoApp 
                                            on avisoApp.Id_Aviso = aviso.Id
                                        where avisoApp.id_aplicacao = {0}", idAplicacao);

            return ExecutaSqlQuery(sql);
        }

        public CaCadastroAvisoCDL RetornaAvisosAtivosPorAplicacao(int idAplicacao)
        {
            var sql = string.Format(@"select aviso.* from ca_cadastro_aviso aviso
                                        inner join ca_cadastro_aviso_aplicacao avisoApp 
                                            on avisoApp.Id_Aviso = aviso.Id
                                        where avisoApp.id_aplicacao = {0}
                                        and aviso.data_vigencia_final >= '{1}'", idAplicacao, DateTime.Today.ToShortDateString());

            return ExecutaSqlQueryUniqueResultEntity(sql);
        }

        public bool ExisteAvisoAtivo(int idAplicacao, DateTime dataInicio)
        {
            var sql = string.Format(@"select count(aviso.id) from ca_cadastro_aviso aviso
                                        inner join ca_cadastro_aviso_aplicacao avisoApp 
                                            on avisoApp.Id_Aviso = aviso.Id
                                        where avisoApp.id_aplicacao = {0}
                                        and aviso.data_vigencia_final >= '{1}'", idAplicacao, dataInicio.ToShortDateString());

            return Convert.ToBoolean(ExecutaSqlQueryUniqueResult(sql));
        }
    }
}
