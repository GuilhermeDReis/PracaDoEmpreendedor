using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class AtividadeEconomicaCNAECDL : GenericCDL
    {
        private string _descricao;
        private string _codigo;
        private bool _ativo;
        private IList<AtoCDL> _atos;
        private IList<AtivCnaeFiscalizServicoCDL> _ativCnaeFiscalizServico;

        public IList<AtivCnaeFiscalizServicoCDL> AtivCnaeFiscalizServico
        {
            get { return _ativCnaeFiscalizServico; }
            set { _ativCnaeFiscalizServico = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public bool Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public override string ToString()
        {
            return _codigo + " - " + _descricao;
        }

        public IList<AtoCDL> Atos
        {
            get { return _atos; }
            set { _atos = value; }
        }

    }
}
