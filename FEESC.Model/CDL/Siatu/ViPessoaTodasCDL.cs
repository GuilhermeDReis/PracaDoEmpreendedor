using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using System.Runtime.Serialization;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.IFe;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;


namespace FEESC.Model.CDL.Siatu
{

    [Serializable]
    public class ViPessoaTodasCDL : FEESC.Framework.CDL.GenericCDL
    {

        private string _tipo;
        private string _nome;
        private string _nomeFantasia;
        private string _cpfCnpj;
        private string _cpfCnpjFormatado;
        private string _crc;
        private string _inscricaoEstadual;
        private string _cmc;
        private string _situacao;
        private string _telefone;
        private string _fax;
        private string _email;
        private DateTime _dataInicioAtividades;
        private string _logradouro;
        private string _numero;
        private string _cep;
        private string _bairro;
        private string _complemento;
        private string _municipio;
        private string _estado;
        private string _CxPostal;
        private IList<ViPessoaTodasCDL> _socios;
        private int _chaveErp;
        private int _IdPessoaSituacaoAlvara;
        private IList<ViImovelCDL> _imoveis;
        private ViEnderecoCDL _enderecoFisico;
        private ViEnderecoCDL _enderecoCorrespondencia;
        private string _nomeResponsavel;
        private string _socio;
        private string _codigoBanco;
        private int _idEnderecoFisico;        
        private int _idEnderecoCorrespondencia;

        

        
       
        public IList<ViImovelCDL> Imoveis
        {
            get { return _imoveis; }
            set { _imoveis = value; }
        }

        public int IdPessoaSituacaoAlvara
        {
            get { return _IdPessoaSituacaoAlvara; }
            set { _IdPessoaSituacaoAlvara = value; }
        }

        public int ChaveErp
        {
            get { return _chaveErp; }
            set { _chaveErp = value; }
        }

        public IList<ViPessoaTodasCDL> Socios
        {
            get { return _socios; }
            set { _socios = value; }
        }

        public string Fax
        {
            get { return _fax; }
            set { _fax = value; }
        }

        public string Crc
        {
            get { return _crc; }
            set { _crc = value; }
        }

        public string InscricaoEstadual
        {
            get { return _inscricaoEstadual; }
            set { _inscricaoEstadual = value; }
        }

        public DateTime DataInicioAtividades
        {
            get { return _dataInicioAtividades; }
            set { _dataInicioAtividades = value; }
        }

        public string CxPostal
        {
            get { return _CxPostal; }
            set { _CxPostal = value; }
        }

        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public string Municipio
        {
            get { return _municipio; }
            set { _municipio = value; }
        }

        public string Tipo
        {
            get { return _tipo; }
            set { _tipo = value; }
        }

        public string Logradouro
        {
            get { return _logradouro; }
            set { _logradouro = value; }
        }

        public string Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public string Complemento
        {
            get { return _complemento; }
            set { _complemento = value; }
        }

        public string Bairro
        {
            get { return _bairro; }
            set { _bairro = value; }
        }

        public string Cep
        {
            get { return _cep; }
            set { _cep = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }

        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        private IList<AtividadeEconomicaCNAECDL> _atividadesCNAE;

        public IList<AtividadeEconomicaCNAECDL> AtividadesCNAE
        {
            get { return _atividadesCNAE; }
            set { _atividadesCNAE = value; }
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

        public virtual string NomeFantasia
        {
            get { return _nomeFantasia; }
            set { _nomeFantasia = value; }
        }

        public int IdEnderecoFisico
        {
            get { return _idEnderecoFisico; }
            set { _idEnderecoFisico = value; }
        }

        public virtual ViEnderecoCDL EnderecoFisico
        {
            get
            {
                if (_idEnderecoFisico > 0)
                    return Singleton<ViEnderecoBLL>.Instance.SelectByKey(_idEnderecoFisico);
                else
                    return null;
            }
            
        }

        public int IdEnderecoCorrespondencia
        {
            get { return _idEnderecoCorrespondencia; }
            set { _idEnderecoCorrespondencia = value; }
        }    

        public virtual ViEnderecoCDL EnderecoCorrespondencia
        {
            get
            {
                if (_idEnderecoCorrespondencia > 0)
                    return Singleton<ViEnderecoBLL>.Instance.SelectByKey(_idEnderecoCorrespondencia);
                else
                    return null;
            }            
        }

        public virtual string NomeResponsavel
        {
            get { return _nomeResponsavel; }
            set { _nomeResponsavel = value; }
        }

        public virtual string Socio
        {
            get { return _socio; }
            set { _socio = value; }
        }
        public virtual string CodigoBanco 
        {
            get { return _codigoBanco; }
            set { _codigoBanco = value; }
        }

    }
}
