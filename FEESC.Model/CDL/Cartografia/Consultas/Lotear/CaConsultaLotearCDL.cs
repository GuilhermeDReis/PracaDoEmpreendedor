using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using NHibernate.Type;

namespace FEESC.Model.CDL.Cartografia.Consultas.Lotear
{
    [Serializable]
    public class CaConsultaLotearCDL : ConsultaCDL
    {
        private IList<CaConsultaLotearAtivFaemaCDL> _atividadesFaema;

        public IList<CaConsultaLotearAtivFaemaCDL> AtividadesFaema
        {
            get { return _atividadesFaema; }
            set { _atividadesFaema = value; }
        }

        
        private IList<CaConsultaResultSecretariaCDL> _resultadosSecretaria;

        public IList<CaConsultaResultSecretariaCDL> ResultadosSecretaria
        {
            get { return _resultadosSecretaria; }
            set { _resultadosSecretaria = value; }
        }

        private int _idPessoa;
        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        private int _idPessoaContador;
        public int IdPessoaContador
        {
            get { return _idPessoaContador; }
            set { _idPessoaContador = value; }
        }

        public CaConsultaLotearCDL()
        {
            _atividadesFaema = new List<CaConsultaLotearAtivFaemaCDL>();
            this.ZonasInterferencia = new List<CaConsultaInterferenciasCDL>();
            _resultadosSecretaria = new List<CaConsultaResultSecretariaCDL>();
            //_lotes = new List<int>();
            base.Lancamento = null;
            base.NumeroConsulta = string.Empty;
            base.Situacao = null;
        }
    }
}
