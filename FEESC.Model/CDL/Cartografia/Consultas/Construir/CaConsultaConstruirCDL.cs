using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using NHibernate.Type;

namespace FEESC.Model.CDL.Cartografia.Consultas.Construir
{
    [Serializable]
    public class CaConsultaConstruirCDL : ConsultaCDL
    {
        private IList<CaConsultaConstruirUsoSeplanCDL> _atividadesSeplan;

        public IList<CaConsultaConstruirUsoSeplanCDL> AtividadesSeplan
        {
            get { return _atividadesSeplan; }
            set { _atividadesSeplan = value; }
        }
        private IList<CaConsultaConstruirAtivFaemaCDL> _atividadesFaema;

        public IList<CaConsultaConstruirAtivFaemaCDL> AtividadesFaema
        {
            get { return _atividadesFaema; }
            set { _atividadesFaema = value; }
        }
        private IList<CaConsultaConstruirAtivVisaCDL> _atividadesVisa;

        public IList<CaConsultaConstruirAtivVisaCDL> AtividadesVisa
        {
            get { return _atividadesVisa; }
            set { _atividadesVisa = value; }
        }

        private IList<CaConsultaConstruirAtivSimCDL> _atividadesSim;

        public IList<CaConsultaConstruirAtivSimCDL> AtividadesSim
        {
            get { return _atividadesSim; }
            set { _atividadesSim = value; }
        }

        
        private IList<CaConsultaResultSecretariaCDL> _resultadosSecretaria;

        public IList<CaConsultaResultSecretariaCDL> ResultadosSecretaria
        {
            get { return _resultadosSecretaria; }
            set { _resultadosSecretaria = value; }
        }



        private int _idPessoa;
        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }

        private int _idPessoaContador;
        public int IdPessoaContador
        {
            get { return _idPessoaContador; }
            set { _idPessoaContador = value; }
        }

        private EnumTipoConsultaFAEMA _tipoConsultaFaema;
        public EnumTipoConsultaFAEMA TipoConsultaFaema
        {
            get { return _tipoConsultaFaema; }
            set { _tipoConsultaFaema = value; }
        }

        private EnumTipoConsultaConstruir _tipoConsultaConstruir;
        public EnumTipoConsultaConstruir TipoConsultaConstruir
        {
            get { return _tipoConsultaConstruir; }
            set { _tipoConsultaConstruir = value; }
        }

        public string TipoConsultaConstruirDescricao
        {
            get
            {
                switch (_tipoConsultaConstruir)
                {
                    case EnumTipoConsultaConstruir.Ampliar: return "Ampliar";
                    case EnumTipoConsultaConstruir.Construir: return "Construir";
                    case EnumTipoConsultaConstruir.Nenhum: return "Nenhum";
                    case EnumTipoConsultaConstruir.Reformar: return "Reformar";
                    default: return "Nenhum";
                }
            }
        }

        public CaConsultaConstruirCDL()
        {
            _atividadesFaema = new List<CaConsultaConstruirAtivFaemaCDL>();
            _atividadesSeplan = new List<CaConsultaConstruirUsoSeplanCDL>();
            _atividadesVisa = new List<CaConsultaConstruirAtivVisaCDL>();
            base.ZonasInterferencia = new List<CaConsultaInterferenciasCDL>();
            _resultadosSecretaria = new List<CaConsultaResultSecretariaCDL>();
            //_lotes = new List<int>();
            base.Lancamento = null;
            base.NumeroConsulta = string.Empty;
            base.Situacao = null;
        }
    }

    public enum EnumTipoConsultaFAEMA
    {
        Nenhum = 0,
        GalpaoIndustrial = 1,
        NaoConheceAtividadeExecutadaNoLocal = 2,
        ConheceAtividadeExecutadaNoLocal = 3
    }

    public class PersistentEnumTipoConsultaFAEMA : PersistentEnumType
    {
        public PersistentEnumTipoConsultaFAEMA()
            : base(typeof(EnumTipoConsultaFAEMA))
        {
        }
    }

    public enum EnumTipoConsultaConstruir
    {
        Nenhum = 0,
        Construir = 1,
        Reformar = 2,
        Ampliar = 3
    }

    public class PersistentEnumTipoConsultaConstruir : PersistentEnumType
    {
        public PersistentEnumTipoConsultaConstruir()
            : base(typeof(EnumTipoConsultaConstruir))
        {
        }
    }


}
