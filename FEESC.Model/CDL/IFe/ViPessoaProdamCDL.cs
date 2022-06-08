namespace FEESC.Model.CDL.IFe {

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    public class ViPessoaProdamCDL : GenericCDL {

        private string _codCtbuMobi;
        private string _codTipCtbuMobi;
        private string _nomRzaoSociCtbu;
        private string _codNroCgcCpf;
        private int    _indCpfCnpj;
        private string _codNroImov;
        private string _txtNomeLogCtbu;
        private string _txtCplmEndeCtbu;
        private string _codTipLogCtbu;
        private string _nomBaiCtbu;
        private string _codCep;
        private string _nomMuncCtbu;       
        private int    _codStatCtbu;
        private int    _indPrsdTmdr;
        private int _indTmdrSbst;
        private int _codTipOrgPblc;
        private DateTime _dataInicioAtividade;
        private int _status;
        private DateTime _dataHoraAlteracao;
        private string _enviado;
        private string _uf;              
        private int _codigoMunicipio;
        private string _orgaoPublico;
        private string _ehMei;
        private string _dataMei;
        private string _dataFimMei;                
        private string _ehSimplesNacional;
        private string _dataIniSn;
        private string _dataFimSn;                
        private string _condominioResidencial;

        public string CondominioResidencial
        {
            get { return _condominioResidencial; }
            set { _condominioResidencial = value; }
        }

                                     
        public string CodCtbuMobi
        {
            get { return _codCtbuMobi; }
            set { _codCtbuMobi = value; }
        }

        public string CodTipCtbuMobi
        {
            get { return _codTipCtbuMobi; }
            set { _codTipCtbuMobi = value; }
        }

        public string NomRzaoSociCtbu
        {
            get { return _nomRzaoSociCtbu; }
            set { _nomRzaoSociCtbu = value; }
        }

        public string CodNroCgcCpf
        {
            get { return _codNroCgcCpf; }
            set { _codNroCgcCpf = value; }
        }

        public int IndCpfCnpj
        {
            get { return _indCpfCnpj; }
            set { _indCpfCnpj = value; }
        }

        public string CodNroImov
        {
            get { return _codNroImov; }
            set { _codNroImov = value; }
        }

        public string TxtNomeLogCtbu
        {
            get { return _txtNomeLogCtbu; }
            set { _txtNomeLogCtbu = value; }
        }

        public string TxtCplmEndeCtbu
        {
            get { return _txtCplmEndeCtbu; }
            set { _txtCplmEndeCtbu = value; }
        }

        public string CodTipLogCtbu
        {
            get { return _codTipLogCtbu; }
            set { _codTipLogCtbu = value; }
        }

        public string NomBaiCtbu
        {
            get { return _nomBaiCtbu; }
            set { _nomBaiCtbu = value; }
        }

        public string CodCep
        {
            get { return _codCep; }
            set { _codCep = value; }
        }

        public string NomMuncCtbu
        {
            get { return _nomMuncCtbu; }
            set { _nomMuncCtbu = value; }
        }

        public int CodStatCtbu
        {
            get { return _codStatCtbu; }
            set { _codStatCtbu = value; }
        }

        public int IndPrsdTmdr
        {
            get { return _indPrsdTmdr; }
            set { _indPrsdTmdr = value; }
        }

        public int IndTmdrSbst
        {
            get { return _indTmdrSbst; }
            set { _indTmdrSbst = value; }
        }

        public int CodTipOrgPblc
        {
            get { return _codTipOrgPblc; }
            set { _codTipOrgPblc = value; }
        }

        public DateTime DataInicioAtividade
        {
            get { return _dataInicioAtividade; }
            set { _dataInicioAtividade = value; }
        }

        public int Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public DateTime DataHoraAlteracao
        {
            get { return _dataHoraAlteracao; }
            set { _dataHoraAlteracao = value; }
        }

        public string Enviado
        {
            get { return _enviado; }
            set { _enviado = value; }
        }

        public string Uf
        {
            get { return _uf; }
            set { _uf = value; }
        }


        public int CodigoMunicipio
        {
            get { return _codigoMunicipio; }
            set { _codigoMunicipio = value; }
        }

        public string OrgaoPublico
        {
            get { return _orgaoPublico; }
            set { _orgaoPublico = value; }
        }

        public string EhMei
        {
            get { return _ehMei; }
            set { _ehMei = value; }
        }

        public string DataMei
        {
            get { return _dataMei; }
            set { _dataMei = value; }
        }

        public string DataFimMei
        {
            get { return _dataFimMei; }
            set { _dataFimMei = value; }
        }
         
        public string EhSimplesNacional
        {
            get { return _ehSimplesNacional; }
            set { _ehSimplesNacional = value; }
        }

        public string DataIniSn
        {
            get { return _dataIniSn; }
            set { _dataIniSn = value; }
        }

        public string DataFimSn
        {
            get { return _dataFimSn; }
            set { _dataFimSn = value; }
        }
    }
}