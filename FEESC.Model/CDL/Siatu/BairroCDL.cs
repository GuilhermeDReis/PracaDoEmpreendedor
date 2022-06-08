using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Siatu
{
    [Serializable]
    public class BairroCDL : GenericCDL, IComparable
    {
        private string _codigo;
        private string _descricao;


        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public override string ToString()
        {
            return Descricao;
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }
               
        public int CompareTo(object obj)
        {
            if (obj == null) return 1;

            BairroCDL x = obj as BairroCDL;

            if (this.Codigo.CompareTo(x.Codigo) != 0)
            {
                return this.Codigo.CompareTo(x.Codigo);
            }
            else if (this.Descricao.CompareTo(x.Descricao) != 0)
            {
                return this.Descricao.CompareTo(x.Descricao);
            }
            else if (this.Id.CompareTo(x.Id) != 0)
            {
                return this.Id.CompareTo(x.Id);
            }
            else
            {
                return 0;
            }
        }
    }
}
