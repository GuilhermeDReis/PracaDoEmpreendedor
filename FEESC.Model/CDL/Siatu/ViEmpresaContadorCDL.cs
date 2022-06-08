using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.IFe;


namespace FEESC.Model.CDL.Siatu
{

    [Serializable]
    public class ViEmpresaContadorCDL : FEESC.Framework.CDL.GenericCDL
    {
        private string _tipo;
        private string _nome;
        private string _cpfCnpj;
        private string _cpfCnpjFormatado;
        private string _cmc;
        private string _situacao;
        private int _IdPessoaSituacaoAlvara;
        private ViEnderecoCDL _enderecoFisico;
        private ViEnderecoCDL _enderecoCorrespondencia;
        private int _id_pessoa_contador;
        private string _revaliadoAlvExercicio;

        public string RevaliadoAlvExercicio
        {
            get { return _revaliadoAlvExercicio; }
            set { _revaliadoAlvExercicio = value; }
        }

        public int IdPessoaSituacaoAlvara
        {
            get { return _IdPessoaSituacaoAlvara; }
            set { _IdPessoaSituacaoAlvara = value; }
        }

        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

      

        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }     

        public virtual string Nome
        {
            get
            {
                return this._nome;
            }
            set
            {
                this._nome = value;
            }
        }

        public virtual string CpfCnpj
        {
            get
            {
                return this._cpfCnpj;
            }
            set
            {
                this._cpfCnpj = value;
            }
        }

        public string CpfCnpjFormatado
        {
            get { return _cpfCnpjFormatado; }
            set { _cpfCnpjFormatado = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public override string ToString()
        {
            return _nome;
        }

        public virtual ViEnderecoCDL EnderecoFisico
        {
            get { return _enderecoFisico; }
            set { _enderecoFisico = value; }
        }

        public virtual ViEnderecoCDL EnderecoCorrespondencia
        {
            get { return _enderecoCorrespondencia; }
            set { _enderecoCorrespondencia = value; }
        }

        public virtual int IdPessoaContador
        {
            get { return _id_pessoa_contador; }
            set { _id_pessoa_contador = value; }
        }

    }
}
