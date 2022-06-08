using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.CDL.Cartografia.Consultas.Geral
{
    public class CaOcorrenciaAnaliseCDL : GenericCDL
    {
        private ConsultaCDL _consulta;
        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }

        private String _nome;
        public String Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }        

        private CaConsultaInterferenciasCDL _interferenciaConsulta;
        public CaConsultaInterferenciasCDL InterferenciaConsulta
        {
            get { return _interferenciaConsulta; }
            set { _interferenciaConsulta = value; }
        }

        private string _descricao;
        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        private DateTime _dataOcorrencia;
        public DateTime DataOcorrencia
        {
            get { return _dataOcorrencia; }
            set { _dataOcorrencia = value; }
        }
    }
}
