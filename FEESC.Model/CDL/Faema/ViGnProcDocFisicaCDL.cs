using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Model.CDL.Fluxo;

namespace FEESC.Model.CDL.Faema
{
    public class ViGnProcDocFisicaCDL : GenericCDL
    {

        private GnProcessoCDL _gnProcesso;
        public GnProcessoCDL GnProcesso
        {
            get { return _gnProcesso; }
            set { _gnProcesso = value; }
        }
        private PessoaCDL _pessoa;
        public PessoaCDL Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }
        private SwFiscTipoProcessoCDL _tipoProcesso;
        public SwFiscTipoProcessoCDL TipoProcesso
        {
            get { return _tipoProcesso; }
            set { _tipoProcesso = value; }
        }
        private ProcessoCDL _processo;
        public ProcessoCDL Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }
        private DateTime _dataInclusao;
        public DateTime DataInclusao
        {
            get { return _dataInclusao; }
            set { _dataInclusao = value; }
        }
        private DateTime _dataConclusao;
        public DateTime DataConclusao
        {
            get { return _dataConclusao; }
            set { _dataConclusao = value; }
        }
        private ConsultaCDL _consulta;
        public ConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }
        private String _nomePessoa;
        public String NomePessoa
        {
            get { return _nomePessoa; }
            set { _nomePessoa = value; }
        }
        private int _numProcesso;
        public int NumProcesso
        {
            get { return _numProcesso; }
            set { _numProcesso = value; }
        }
        private String _nomeAssunto;
        public String NomeAssunto
        {
            get { return _nomeAssunto; }
            set { _nomeAssunto = value; }
        }
        private String _statusStr;
        public String StatusStr
        {
            get { return _statusStr; }
            set { _statusStr = value; }
        }
        private SwFiscStatusFiscalizacaoCDL _status;
        public SwFiscStatusFiscalizacaoCDL Status
        {
            get { return _status; }
            set { _status = value; }
        }
        private DateTime _dataRecebimento;
        public DateTime DataRecebimento
        {
            get { return _dataRecebimento; }
            set { _dataRecebimento = value; }
        }
        private String _setor;
        public String Setor
        {
            get { return _setor; }
            set { _setor = value; }
        }
        private String _numExercProcesso;
        public String NumExercProcesso
        {
            get { return _numExercProcesso; }
            set { _numExercProcesso = value; }
        }
    }
}
