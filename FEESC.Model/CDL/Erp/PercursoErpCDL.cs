using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Erp {

    public class PercursoErpCDL : GenericCDL
    {
        private int _chaveUnica;
        private int _numeroProtocolo;
        private int _exercicio;
        private int _sequencia;
        private int _departamentoOrigem;
        private int _departamentoDestino;
        private string _codigoSituacao;
        private int _prazo;
        private DateTime _terminoPrazo;
        private string _descricao;
        private int _codigoUsuario;
        private DateTime _dataPercurso;
        private string _horario;
        private DateTime _dataEncerramento;
        private int _numeroFluxo;
        private int _departamentoFuturo;
        private int _prazoFuturo;
        private string _tramitacao;
        private int _grupoProtocolo;
        private DateTime _dataRecebimento;
        private int _tipoProtocolo;
        private int _percurso;
        private string _visibilidade;
        private string _recebido;

        public virtual int ChaveUnica
        {
            get { return this._chaveUnica; }
            set { this._chaveUnica = value; }
        }

        public virtual int NumeroProtocolo
        {
            get { return this._numeroProtocolo; }
            set { this._numeroProtocolo = value; }
        }

        public virtual int Exercicio
        {
            get { return this._exercicio; }
            set { this._exercicio = value; }
        }

        public virtual int Sequencia
        {
            get { return this._sequencia; }
            set { this._sequencia = value; }
        }
        public virtual int DepartamentoOrigem
        {
            get { return this._departamentoOrigem; }
            set { this._departamentoOrigem = value; }
        }
        public virtual int DepartamentoDestino
        {
            get { return this._departamentoDestino; }
            set { this._departamentoDestino = value; }
        }

        public virtual string CodigoSituacao
        {
            get { return this._codigoSituacao; }
            set { this._codigoSituacao = value; }
        }

        public virtual int Prazo
        {
            get { return this._prazo; }
            set { this._prazo = value; }
        }

        public virtual DateTime TerminoPrazo
        {
            get { return this._terminoPrazo; }
            set { this._terminoPrazo = value; }
        }

        public virtual string Descricao
        {
            get { return this._descricao; }
            set { this._descricao = value; }
        }

        public virtual int CodigoUsuario
        {
            get { return this._codigoUsuario; }
            set { this._codigoUsuario = value; }
        }

        public virtual DateTime DataPercurso
        {
            get { return this._dataPercurso; }
            set { this._dataPercurso = value; }
        }

        public virtual string Horario
        {
            get { return this._horario; }
            set { this._horario = value; }
        }

        public virtual DateTime DataEncerramento
        {
            get { return this._dataEncerramento; }
            set { this._dataEncerramento = value; }
        }

        public virtual int NumeroFluxo
        {
            get { return this._numeroFluxo; }
            set { this._numeroFluxo = value; }
        }

        public virtual int DepartamentoFuturo
        {
            get { return this._departamentoFuturo; }
            set { this._departamentoFuturo = value; }
        }

        public virtual int PrazoFuturo
        {
            get { return this._prazoFuturo; }
            set { this._prazoFuturo = value; }
        }

        public virtual string Tramitacao
        {
            get { return this._tramitacao; }
            set { this._tramitacao = value; }
        }

        public virtual int GrupoProtocolo
        {
            get { return this._grupoProtocolo; }
            set { this._grupoProtocolo = value; }
        }

        public virtual DateTime DataRecebimento
        {
            get { return this._dataRecebimento; }
            set { this._dataRecebimento = value; }
        }

        public virtual int TipoProtocolo
        {
            get { return this._tipoProtocolo; }
            set { this._tipoProtocolo = value; }
        }

        public virtual int Percurso
        {
            get { return this._percurso; }
            set { this._percurso = value; }
        }

        public virtual string Visibilidade
        {
            get { return this._visibilidade; }
            set { this._visibilidade = value; }
        }

        public virtual string Recebido
        {
            get { return this._recebido; }
            set { this._recebido = value; }
        }

        public override string ToString()
        {
            return NumeroProtocolo.ToString() + "/" + Exercicio.ToString();
        }
    }
}
