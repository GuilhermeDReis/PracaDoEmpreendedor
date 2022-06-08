using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;

namespace FEESC.Model.CDL.Siatu
{

    [Serializable]
    public class ViCdaAssinadaNaoAjuizadaCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _numero;
        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        private int _exercicio;
        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        private DateTime _dataEmissao;
        public DateTime DataEmissao
        {
            get { return _dataEmissao; }
            set { _dataEmissao = value; }
        }

        private string _nome;
        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        private int _idDaCdaSituacao;
        public int IdDaCdaSituacao
        {
            get { return _idDaCdaSituacao; }
            set { _idDaCdaSituacao = value; }
        }

        private string _situacao;
        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        private int _idDaCdaSituacaoMotivo;
        public int IdDaCdaSituacaoMotivo
        {
            get { return _idDaCdaSituacaoMotivo; }
            set { _idDaCdaSituacaoMotivo = value; }
        }

        private string _motivo;
        public string Motivo
        {
            get { return _motivo; }
            set { _motivo = value; }
        }


    }
}