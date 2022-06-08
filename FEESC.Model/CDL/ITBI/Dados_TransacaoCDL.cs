using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Report.ITBI
{
    class Dados_TransacaoCDL
    {

        private double _ValorDeclarado;
        private double _ValorFinanciado;
        private string _NaturezaTransmissao;
        private int _QtdParcela;
        private double _Aliquotas;
        private double _Total;
        private double _Imposto;
        private string _Modalidade;
        private string _Legislacao;

        public double ValorDeclarado
        {
            get { return _ValorDeclarado; }
            set { _ValorDeclarado = value; }
        }

        public double ValorFinanciado
        {
            get { return _ValorFinanciado; }
            set { _ValorFinanciado = value; }
        }

        public string NaturezaTransmissao
        {
            get { return _NaturezaTransmissao; }
            set { _NaturezaTransmissao = value; }
        }

        public int QtdParcela
        {
            get { return _QtdParcela; }
            set { _QtdParcela = value; }
        }

        public double Aliquotas
        {
            get { return _Aliquotas; }
            set { _Aliquotas = value; }
        }

        public double Total
        {
            get { return _Total; }
            set { _Total = value; }
        }

        public double Imposto
        {
            get { return _Imposto; }
            set { _Imposto = value; }
        }

        public string Modalidade
        {
            get { return _Modalidade; }
            set { _Modalidade = value; }
        }

        public string Legislacao
        {
            get { return _Legislacao; }
            set { _Legislacao = value; }
        }

    }
}
