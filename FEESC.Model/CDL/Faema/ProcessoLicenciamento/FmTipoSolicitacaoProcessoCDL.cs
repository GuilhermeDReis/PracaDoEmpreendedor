using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Faema.ProcessoLicenciamento
{
    public class FmTipoSolicitacaoProcessoCDL : GenericCDL
    {
        private String descricao;
        public String Descricao {
            get { return descricao; }
            set { descricao = value; }
        }

        private Boolean ativo;
        public Boolean Ativo
        {
            get { return ativo; }
            set { ativo = value; }
        }
    }
}
