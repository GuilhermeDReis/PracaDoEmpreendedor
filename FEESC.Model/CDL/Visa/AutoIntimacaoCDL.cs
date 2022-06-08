using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;


namespace FEESC.Model.CDL.Visa
{

    [Serializable]
    public class AutoIntimacaoCDL : GenericCDL
    {

        private int _numeroIntimacao;
        private int _origem;
        private FiscalizacaoOcorrenciaCDL _fiscalizacaoOcorrencia;
        private System.DateTime _dataIntimacao;
        private System.DateTime? _dataRetorno;
        private string _observacao;
        private FiscalCDL _fiscal;
        private int? _numero;
        private int? _exercicio;
        private bool _concluido;
        private ViPessoaTodasCDL _pessoa;

        public virtual ViPessoaTodasCDL Pessoa
        {
            get { return _pessoa; }
            set { _pessoa = value; }
        }

        public virtual bool Concluido
        {
            get { return _concluido; }
            set { _concluido = value; }
        }

        public virtual int NumeroIntimacao
        {
            get
            {
                return this._numeroIntimacao;
            }
            set
            {
                this._numeroIntimacao = value;
            }
        }

        public virtual int Origem
        {
            get
            {
                return this._origem;
            }
            set
            {
                this._origem = value;
            }
        }

        public virtual FiscalizacaoOcorrenciaCDL FiscalizacaoOcorrencia
        {
            get
            {
                return this._fiscalizacaoOcorrencia;
            }
            set
            {
                this._fiscalizacaoOcorrencia = value;
            }
        }

        public virtual System.DateTime DataIntimacao
        {
            get
            {
                return this._dataIntimacao;
            }
            set
            {
                this._dataIntimacao = value;
            }
        }

        public virtual System.DateTime? DataRetorno
        {
            get
            {
                return this._dataRetorno;
            }
            set
            {
                this._dataRetorno = value;
            }
        }

        public virtual string Observacao
        {
            get
            {
                return this._observacao;
            }
            set
            {
                this._observacao = value;
            }
        }

        public virtual FiscalCDL Fiscal
        {
            get { return _fiscal; }
            set { _fiscal = value; }
        }

        public virtual int? Numero
        {
            get { return this._numero; }
            set { this._numero = value; }
        }

        public virtual int? Exercicio
        {
            get { return this._exercicio; }
            set { this._exercicio = value; }
        }
    }
}
