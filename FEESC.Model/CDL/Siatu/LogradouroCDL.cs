using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class LogradouroCDL : GenericCDL, IComparable
    {
        private int _codigo;
        private string _descricao;
        private double _extensao;
        private string _oficial;
        private string _cep;
        private string _numeroLei;
        private DateTime _leiData;
        private string _ativo;
        private BairroCDL _bairro;
        private LogradouroTipoCDL _logradouroTipo;
        private LegislacaoCDL _legislacao;

        public LegislacaoCDL Legislacao
        {
            get { return _legislacao; }
            set { _legislacao = value; }
        }

        public override string ToString() {
            return Descricao;
        }

        public int Codigo {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
    
        public double Extensao {
            get { return _extensao; }
            set { _extensao = value; }
        }

        public string Oficial {
            get { return _oficial; }
            set { _oficial = value; }
        }

        public string Cep {
            get { return _cep; }
            set { _cep = value; }
        }

        public string NumeroLei {
            get { return _numeroLei; }
            set { _numeroLei = value; }
        }

        public DateTime LeiData {
            get { return _leiData; }
            set { _leiData = value; }
        }

        public string Ativo {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public BairroCDL Bairro {
            get { return _bairro; }
            set { _bairro = value; }
        }

        public LogradouroTipoCDL LogradouroTipo {
            get { return _logradouroTipo; }
            set { _logradouroTipo = value; }
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            LogradouroCDL outroMunicipio = obj as LogradouroCDL;

            if (this.Codigo.CompareTo(outroMunicipio.Codigo) != 0)
            {
                return this.Codigo.CompareTo(outroMunicipio.Codigo);
            }
            else if (this.Descricao.CompareTo(outroMunicipio.Descricao) != 0)
            {
                return this.Descricao.CompareTo(outroMunicipio.Descricao);
            }
            else if (this.Id.CompareTo(outroMunicipio.Id) != 0)
            {
                return this.Id.CompareTo(outroMunicipio.Id);
            }
            else
            {
                return 0;
            }
        }
    }
}

