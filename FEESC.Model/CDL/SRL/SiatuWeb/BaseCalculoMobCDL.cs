using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.SiatuWeb
{
    [Serializable]
    public class BaseCalculoMobCDL
    {
        private int _idLancamento;
        private int _exercicio;
        private DateTime _dataEmissao;
        private double _areaUtilizada;
        private string _lancamentoSituacao;
        private string _lancamentoSituacaoMotivo;

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }

        public DateTime DataEmissao
        {
            get { return _dataEmissao; }
            set { _dataEmissao = value; }
        }

        public double AreaUtilizada
        {
            get { return _areaUtilizada; }
            set { _areaUtilizada = value; }
        }

        public string LancamentoSituacao
        {
            get { return _lancamentoSituacao; }
            set { _lancamentoSituacao = value; }
        }

        public string LancamentoSituacaoMotivo
        {
            get { return _lancamentoSituacaoMotivo; }
            set { _lancamentoSituacaoMotivo = value; }
        } 
    }
}
