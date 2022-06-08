using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Faema.ProcessoLicenciamento;

namespace FEESC.Model.BLL.Faema.ProcessoLicenciamento
{
    public class FmTipoSolicitacaoProcessoBLL : GenericBLL<FmTipoSolicitacaoProcessoCDL>
    {
        public IList<FmTipoSolicitacaoProcessoCDL> RetornaTipoAtivo()
        {
            String sql = @"select * 
                            from fm_tipo_solicitacao_processo t
                            where t.ativo = 1";
            IList<FmTipoSolicitacaoProcessoCDL> lista = ExecutaSqlQuery(sql);
            return lista;
        }

        public IList<FmTipoSolicitacaoProcessoCDL> RetornaTipoAtivoNaoRevalidacao()
        {
            String sql = @"select * 
                            from fm_tipo_solicitacao_processo t
                            where t.ativo = 1 and id != 3";
            IList<FmTipoSolicitacaoProcessoCDL> lista = ExecutaSqlQuery(sql);
            return lista;
        }

        public IList<FmTipoSolicitacaoProcessoCDL> RetornaTipoAtivoSemRenovacao()
        {
            String sql = @"select * 
                            from fm_tipo_solicitacao_processo t
                            where t.ativo = 1 and t.ID != 3";
            IList<FmTipoSolicitacaoProcessoCDL> lista = ExecutaSqlQuery(sql);
            return lista;
        }

        public Boolean TipoJaCadastrado(String txtTipo)
        {
            String sql = "Select * from fm_tipo_solicitacao_processo";
            IList<FmTipoSolicitacaoProcessoCDL> lista = this.ExecutaSqlQuery(sql);
            foreach (FmTipoSolicitacaoProcessoCDL tipo in lista)
            {
                if (tipo.Descricao == txtTipo)
                    return true;
            }
            return false;
        }
    }
}