using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.SiatuWeb
{
    [Serializable]
    public class CdaValoresCDL
    {
        private int _idDaCda;
        private int _idLancamento;
        private int _numeroDA;
        private DateTime? _dataInscricaoDA;
        private double _valorInscritoDA;
        private DateTime _dataEmissaoCDA;
        private int _numeroCDA;
        private int _exercicioCDA;
        private double _valorOriginalCDA;
        private DateTime _dataAtualizacaoCDA;
        private double _valorCorrigidoCDA;
        private double _valorJurosCDA;
        private double _valorMultaCDA;
        private double _valorTotalCDA;
        private double _valorDescontoCDA;
        private string _nomeArquivo;
        private byte[] _arquivo;

        public double ValorDescontoCDA
        {
            get { return _valorDescontoCDA; }
            set { _valorDescontoCDA = value; }
        }        

        public double ValorTotalCDA
        {
            get { return _valorTotalCDA; }
            set { _valorTotalCDA = value; }
        }
      
        public int IdDaCda
        {
            get { return _idDaCda; }
            set { _idDaCda = value; }
        }

        public int IdLancamento
        {
            get { return _idLancamento; }
            set { _idLancamento = value; }
        }

        public int NumeroDA
        {
            get { return _numeroDA; }
            set { _numeroDA = value; }
        }

        public DateTime? DataInscricaoDA
        {
            get { return _dataInscricaoDA; }
            set { _dataInscricaoDA = value; }
        }

        public double ValorInscritoDA
        {
            get { return _valorInscritoDA; }
            set { _valorInscritoDA = value; }
        }

        public DateTime DataEmissaoCDA
        {
            get { return _dataEmissaoCDA; }
            set { _dataEmissaoCDA = value; }
        }

        public int NumeroCDA
        {
            get { return _numeroCDA; }
            set { _numeroCDA = value; }
        }

        public int ExercicioCDA
        {
            get { return _exercicioCDA; }
            set { _exercicioCDA = value; }
        }

        public double ValorOriginalCDA
        {
            get { return _valorOriginalCDA; }
            set { _valorOriginalCDA = value; }
        }

        public DateTime DataAtualizacaoCDA
        {
            get { return _dataAtualizacaoCDA; }
            set { _dataAtualizacaoCDA = value; }
        }

        public double ValorCorrigidoCDA
        {
            get { return _valorCorrigidoCDA; }
            set { _valorCorrigidoCDA = value; }
        }

        public double ValorJurosCDA
        {
            get { return _valorJurosCDA; }
            set { _valorJurosCDA = value; }
        }

        public double ValorMultaCDA
        {
            get { return _valorMultaCDA; }
            set { _valorMultaCDA = value; }
        }

        public string NomeArquivo
        {
            get { return _nomeArquivo; }
            set { _nomeArquivo = value; }
        }

        public byte[] Arquivo
        {
            get { return _arquivo; }
            set { _arquivo = value; }
        }
    }
}
