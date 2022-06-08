using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    public class MunicipioCDL: GenericCDL, IComparable
    {
        private string _codigo;
        private string _descricao;
        private string _ordenacao;

        public string Ordenacao
        {
            get { return _ordenacao; }
            set { _ordenacao = value; }
        }

        public virtual string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public virtual string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            MunicipioCDL outroMunicipio = obj as MunicipioCDL;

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
                return this.Ordenacao.CompareTo(outroMunicipio.Id);
            }
            else
            {
                return 0;
            }            
        }
    }
}
