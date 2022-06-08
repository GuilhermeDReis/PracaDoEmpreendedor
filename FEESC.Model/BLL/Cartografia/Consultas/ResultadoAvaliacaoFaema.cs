using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;

namespace FEESC.Model.BLL.Cartografia.Consultas
{
    /// <summary>
    /// Resultado da avaliação da Faema obtido atráves da validação da atividade
    /// </summary>
    public class ResultadoAvaliacaoFaema : IComparable
    {
      private ArrayList condicoes;
                
        private int _id_criterio;
        private int _id_zona;
        private int _id_porte;
        private int _id_consema;
        private int _id_campo;
        private int _id_adequacao_ativ_zona;
        private int _id_cnae;
        private List<int> _id_criterio_condicao;
        
        private Condicao condicao;
        private string _sigla_porte;
        private string _situacao_zoneamento;
        private string _desc_campo;
        private string _desc_porte;
        private string _desc_criterio;
        private string _desc_consema;
        private string _desc_zona;
        private string _cd_zona;
        private double _valor_informado;
        private string _codigo_consema;
        private string _assunto;
        private string _tipoDado;

        public string TipoDado
        {
            get { return _tipoDado; }
            set { _tipoDado = value; }
        }
        

        public Int32 Id {
            get { return Convert.ToInt32(_id_consema.ToString() + _id_porte.ToString() + _id_campo.ToString()); }
        }

        public int id_cnae
        {
            get
            {
                return _id_cnae;
            }
            set
            {
                if (_id_cnae == value)
                    return;
                _id_cnae = value;
            }
        }

        public string Assunto
        {
            get
            {
                return _assunto;
            }
            set
            {
                if (_assunto == value)
                    return;
                _assunto = value;
            }
        }

        public int id_adequacao_ativ_zona
        {
            get
            {
                return _id_adequacao_ativ_zona;
            }
            set
            {
                if (_id_adequacao_ativ_zona == value)
                    return;
                _id_adequacao_ativ_zona = value;
            }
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

        public ResultadoAvaliacaoFaema()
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

        public int id_consema
        {
            get
            {
                return _id_consema;
            }
            set
            {
                if (_id_consema == value)
                    return;
                _id_consema = value;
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

        public string codigo_consema
        {
            get
            {
                return _codigo_consema;
            }
            set
            {
                if (_codigo_consema == value)
                    return;
                _codigo_consema = value;
            }
        }
                
        public string desc_consema
        {
            get
            {
                return _desc_consema;
            }
            set
            {
                if (_desc_consema == value)
                    return;
                _desc_consema = value;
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
            ResultadoAvaliacaoFaema compara = (ResultadoAvaliacaoFaema)obj;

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
