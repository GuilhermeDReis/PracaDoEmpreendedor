using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas;

namespace FEESC.Model.CDL.Cartografia.ClasseBase
{
    public class BaseTipoCampo
    {        
        private CaTipoDadosCDL _tipoCampo;
        private Object _valor;
        private string[] _detalheValor;
        private Type _tipoValor;
        private string _mascara;

        /// <summary>
        /// Lista deve ser usada da seguinte forma:
        /// Para implementar lista de par valor, 
        /// ex: ListItem: new String[]{ "Texto", "Valor" }
        /// 
        /// Grid, especificando os campos da classe
        /// ex: GridView: new String[]{ "Campo A", "Campo B", "Campo C", "Campo D" }
        /// </summary>
        public string[] DetalheValor
        {
            get { return _detalheValor; }
            set { _detalheValor = value; }
        }

        public string Mascara
        {
            get { return _mascara; }
            set { _mascara = value; }
        }
                
        public CaTipoDadosCDL TipoCampo
        {
            get { return _tipoCampo; }
            set { _tipoCampo = value; }
        }

        public Object Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }

        /// <summary>
        /// Tipo do valor, no caso, pode ser a classe de um objeto para
        /// preencher um datasource de uma lista de itens que deve ser
        /// escolhidos.
        /// </summary>
        public Type TipoValor
        {
            get { return _tipoValor; }
            set { _tipoValor = value; }
        }

    }
}
