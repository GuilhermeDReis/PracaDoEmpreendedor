using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.BLL;
using FEESC.Framework;
using NHibernate;


namespace FEESC.Model.CDL.Cartografia.ClasseBase
{
    [Serializable]
    public class ConsultaCDL : GenericCDL
    {
        private string _contatoConsulta;

        public string ContatoConsulta
        {
            get { return _contatoConsulta; }
            set { _contatoConsulta = value; }
        }

        private DateTime _dataConsulta;
        public DateTime DataConsulta
        {
            get { return _dataConsulta; }
            set { _dataConsulta = value; }
        }

        private DateTime _dataValidade;
        public DateTime DataValidade
        {
            get { return _dataValidade; }
            set { _dataValidade = value; }
        }

        private string _hash;
        public string Hash
        {
            get { return _hash; }
            set { _hash = value; }
        }

        private LancamentoCDL _lancamento;
        public LancamentoCDL Lancamento
        {
            get { return _lancamento; }
            set { _lancamento = value; }
        }

        private IList<CaConsultaInterferenciasCDL> _zonasInterferencia;
        public IList<CaConsultaInterferenciasCDL> ZonasInterferencia
        {
            get { return _zonasInterferencia; }
            set { _zonasInterferencia = value; }
        }

        public string desc_lancamento
        {
            get
            {
                if (_lancamento != null)
                {
                    if ((_lancamento.LancamentoSituacao != null) && (_lancamento.LancamentoSituacaoMotivo != null))
                        return _lancamento.LancamentoSituacao.Descricao + "/" + _lancamento.LancamentoSituacaoMotivo.Descricao;
                    else
                        return "Não se aplica";
                }
                else
                    return "Não se aplica";
            }
        }


        private bool _finalizada;

        /// <summary>
        /// Determina quando uma consulta é Oficial.
        /// 0 = Especulativa
        /// 1 = Oficial. (Gera lançamento e encaminha para análise)
        /// </summary>
        public bool Finalizada
        {
            get { return _finalizada; }
            set { _finalizada = value; }
        }

        public String desc_Oficial
        {
            get
            {
                if (!_finalizada)
                    return "Especulativa";
                else
                    return "Oficial";
            }
        }

        private CaConsultaLocalizacaoCDL _localizacao;
        public CaConsultaLocalizacaoCDL Localizacao
        {
            get { return _localizacao; }
            set { _localizacao = value; }
        }

        private CaSituacaoCDL _situacao;
        public CaSituacaoCDL Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        public string DescricaoSituacao
        {
            get
            {
                if (_situacao != null)
                    return _situacao.Descricao;
                else
                    return string.Empty;
            }
        }

        private CaTipoConsultaImobCDL _tipoConsulta;
        public CaTipoConsultaImobCDL TipoConsultaImob
        {
            get { return _tipoConsulta; }
            set { _tipoConsulta = value; }
        }

        public string DescTipoConsulta
        {
            get
            {
                switch (_tipoConsulta.Id)
                {
                    case (int)CartografiaConstantes.ConsultaConstruir: return "Construir";
                    case (int)CartografiaConstantes.ConsultaDesmembrar: return "Desmembrar";
                    case (int)CartografiaConstantes.ConsultaEstabelecer: return "Estabelecer";
                    case (int)CartografiaConstantes.ConsultaLotear: return "Lotear";
                    default: return "";
                }
            }
        }

        private byte[] _imagemMapa;
        public byte[] ImagemMapa
        {
            get { return _imagemMapa; }
            set { _imagemMapa = value; }
        }

        private string _numeroConsulta;
        public string NumeroConsulta
        {
            get { return _numeroConsulta; }
            set { _numeroConsulta = value; }
        }

        /// <summary>
        /// Retorna uma lista contendo a instância das consultas 
        /// </summary>
        /// <param name="pListaId">ID das consultas a serem instânciadas</param>
        /// <returns>lista CaConsultaCDL</returns>
        public IList<ConsultaCDL> retornaListaConsultaPorId(IList<int> pListaId)
        {
            if (pListaId.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (int id in pListaId)
                    sb.Append(id.ToString() + ", ");
                if (pListaId.Count > 0)
                    sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

                String sql = "SELECT * FROM CA_CONSULTA WHERE ID IN (" + sb.ToString() + ") ORDER BY DATA_CONSULTA DESC";
                IQuery query = Singleton<GenericBLL<ConsultaCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ConsultaCDL));
                IList<ConsultaCDL> lista = query.List<ConsultaCDL>();
                return lista;
            }
            else
                return new List<ConsultaCDL>();
        }

    }
}
