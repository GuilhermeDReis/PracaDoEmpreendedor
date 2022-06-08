using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.Consultas.Estabelecer
{
    [Serializable]
    public class DadosTransientEstabelecer
    {
        private double _totalAreaUtilizada;
        public double TotalAreaUtilizada
        {
            get { return _totalAreaUtilizada; }
            set { _totalAreaUtilizada = value; }
        }

        private int qtdPessoas;
        public int QtdPessoas
        {
            get { return qtdPessoas; }
            set { qtdPessoas = value; }
        }

        private int idPessoaRequerente;
        public int IdPessoaRequerente
        {
            get { return idPessoaRequerente; }
            set { idPessoaRequerente = value; }
        }

        private int chaveErpRequerente;
        public int ChaveErpRequerente
        {
            get { return chaveErpRequerente; }
            set { chaveErpRequerente = value; }
        }

        private int idPessoaResponsavel;
        public int IdPessoaResponsavel
        {
            get { return idPessoaResponsavel; }
            set { idPessoaResponsavel = value; }
        }

        private int chaveErpResponsavel;
        public int ChaveErpResponsavel
        {
            get { return chaveErpResponsavel; }
            set { chaveErpResponsavel = value; }
        }
    }
}
