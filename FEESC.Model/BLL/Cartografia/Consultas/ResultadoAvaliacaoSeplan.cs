using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Model.BLL.Cartografia.Consultas
{

    /// <summary>
    /// Resultado da avaliação do Seplan obtido atráves da validação da atividade
    /// </summary>
    public class ResultadoAvaliacaoSeplan : IComparable
    {

        private ArrayList condicoes;
                
        private int _id_criterio;
        private int _id_zona;
        private int _id_porte;
        private int _id_atividade;
        private int _id_campo;
        private List<int> _id_criterio_condicao;
        
        
        private Condicao condicao;
        private string _sigla_porte;
        private string _situacao_zoneamento;
        private string _desc_campo;
        private string _desc_porte;
        private string _desc_criterio;
        private string _cd_ativdade;
        private string _desc_atividade;
        private string _desc_zona;
        private string _cd_zona;
        private double _valor_informado;
        private IList<CaObservacaoCDL> _observacoesAtividade;
        private string _observacaoAtividade;

        public string ObservacaoAtividade
        {
            get { return _observacaoAtividade; }
            set { _observacaoAtividade = value; }
        }

        public IList<CaObservacaoCDL> ObservacoesAtividade
        {
            get { return _observacoesAtividade; }
            set { _observacoesAtividade = value; }
        }

        public int id_campo
        {
            get
            {
                return _id_campo;
            }
            set
            {
                if (_id_campo == value)
                    return;
                _id_campo = value;
            }
        }

        public string cd_atividade
        {
            get
            {
                return _cd_ativdade;
            }
            set
            {
                if (_cd_ativdade == value)
                    return;
                _cd_ativdade = value;
            }
        }

        public Int32 Id {
            get { return Convert.ToInt32(_id_atividade.ToString() + _id_criterio.ToString() + _id_porte.ToString() + _id_zona.ToString()); }
        }

        public string cd_zona
        {
            get
            {
                return _cd_zona;
            }
            set
            {
                if (_cd_zona == value)
                    return;
                _cd_zona = value;
            }
        }
        
        public string desc_zona
        {
            get
            {
                return _desc_zona;
            }
            set
            {
                if (_desc_zona == value)
                    return;
                _desc_zona = value;
            }
        }
        public Condicao Condicao
        {
            get
            {
                return condicao;
            }
            set
            {
                if (condicao == value)
                    return;
                condicao = value;
            }
        }

        public ResultadoAvaliacaoSeplan()
        {
            condicoes = new ArrayList();
            _id_criterio_condicao = new List<int>();
        }

        public List<int> id_criterio_condicao
        {
            get
            {
                return _id_criterio_condicao;
            }
            set
            {
                if (_id_criterio_condicao == value)
                    return;
                _id_criterio_condicao = value;
            }
        }

        public ArrayList Condicoes
        {
            get
            {
                return condicoes;
            }
        }

        public int id_zona
        {
            get
            {
                return _id_zona;
            }
            set
            {
                if (_id_zona == value)
                    return;
                _id_zona = value;
            }
        }

        public int id_porte
        {
            get
            {
                return _id_porte;
            }
            set
            {
                if (_id_porte == value)
                    return;
                _id_porte = value;
            }
        }
        public int id_atividade
        {
            get
            {
                return _id_atividade;
            }
            set
            {
                if (_id_atividade == value)
                    return;
                _id_atividade = value;
            }
        }
        
        public double valor_informado
        {
            get
            {
                return _valor_informado;
            }
            set
            {
                if (_valor_informado == value)
                    return;
                _valor_informado = value;
            }
        }

        public string desc_campo
        {
            get
            {
                return _desc_campo;
            }
            set
            {
                if (_desc_campo == value)
                    return;
                _desc_campo = value;
            }
        }
        public string desc_porte
        {
            get
            {
                return _desc_porte;
            }
            set
            {
                if (_desc_porte == value)
                    return;
                _desc_porte = value;
            }
        }
        public string desc_criterio
        {
            get
            {
                return _desc_criterio;
            }
            set
            {
                if (_desc_criterio == value)
                    return;
                _desc_criterio = value;
            }
        }
        public string desc_atividade
        {
            get
            {
                return _desc_atividade;
            }
            set
            {
                if (_desc_atividade == value)
                    return;
                _desc_atividade = value;
            }
        }

        public string situacao_zoneamento
        {
            get
            {
                return _situacao_zoneamento;
            }
            set
            {
                if (_situacao_zoneamento == value)
                    return;
                _situacao_zoneamento = value;
            }
        }


        public int CompareTo(object obj)
        {

            ResultadoAvaliacaoSeplan compara = (ResultadoAvaliacaoSeplan)obj;
            int result = this.sigla_porte.CompareTo(compara.sigla_porte);
            if (result == 0)
                result = this.sigla_porte.CompareTo(compara.sigla_porte);

            return result;
        }

        public string sigla_porte
        {
            get
            {
                return _sigla_porte;
            }
            set
            {
                if (_sigla_porte == value)
                    return;
                _sigla_porte = value;
            }
        }

        public int id_criterio
        {
            get
            {
                return _id_criterio;
            }
            set
            {
                if (_id_criterio == value)
                    return;
                _id_criterio = value;
            }
        }
        
    }   
}
