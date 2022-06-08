using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using NHibernate.Type;

namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class AlvaraSanitarioDocsPendentesCDL : GenericCDL
    {

        private int _exercicio;
        private System.DateTime? _dataValidade;
        private System.DateTime? _dataEmissao;
        private System.DateTime? _dataPeticao;
        private ProcessoCDL _processo;
        private int _numeroAlvara;
        private string _razaosocial;
        private bool _documentacaoPendente;
        private string _cpfCnpj;
        private string _cmc;
        private string _tipoProcesso;
        private int _idSetor;

        public int NumeroAlvara
        {
            get { return _numeroAlvara; }
            set { _numeroAlvara = value; }
        }

        public virtual System.DateTime? DataValidade
        {
            get { return this._dataValidade; }
            set { this._dataValidade = value; }
        }

        public virtual int Exercicio
        {
            get { return this._exercicio; }
            set { this._exercicio = value; }
        }

        public virtual System.DateTime? DataEmissao
        {
            get { return this._dataEmissao; }
            set { this._dataEmissao = value; }
        }

        public virtual System.DateTime? DataPeticao
        {
            get { return this._dataPeticao; }
            set { this._dataPeticao = value; }
        }

        public virtual ProcessoCDL Processo
        {
            get { return this._processo; }
            set { this._processo = value; }
        }

        public String NroAlvaraAno
        {
            get { return _numeroAlvara.ToString("000000") + "/" + _exercicio; }
        }

        public string RazaoSocial
        {
            get { return this._razaosocial; }
            set { this._razaosocial = value; }
        }

        public bool DocumentacaoPendente
        {
            get { return _documentacaoPendente; }
            set { _documentacaoPendente = value; }
        }

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public string TipoProcesso
        {
            get { return _tipoProcesso; }
            set { _tipoProcesso = value; }
        }

        public int IdSetor
        {
            get { return _idSetor; }
            set { _idSetor = value; }
        }

        public virtual string CpfCnpjFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(CpfCnpj))
                    return "";

                if (CpfCnpj.Length == 11)
                    return string.Format(@"{0:000\.000\.000\-00}", long.Parse(CpfCnpj));
                return string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(CpfCnpj));
            }
        }
    }
}
