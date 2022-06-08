using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.Cartografia.ClasseBase
{

    public class BaseCampo
    {
        private string _descricao;
        private BaseTipoCampo _tipoDado;
        private bool _obrigatorio;
        private Type _classeOrigem;
        private int _idRegistroOrigem;
        private string _tooltip;
        private bool _multiSelecao;

        public bool MultiSelecao
        {
            get { return _multiSelecao; }
            set { _multiSelecao = value; }
        }

        public string Tooltip
        {
            get { return _tooltip; }
            set { _tooltip = value; }
        }

        public string Descricao
        {
            get { return _descricao; }
            set { _descricao = value; }
        }

        public BaseTipoCampo TipoDado
        {
            get { return _tipoDado; }
            set { _tipoDado = value; }
        }


        public bool Obrigatorio
        {
            get { return _obrigatorio; }
            set { _obrigatorio = value; }
        }

        public Type ClasseOrigem
        {
            get { return _classeOrigem; }
            set { _classeOrigem = value; }
        }

        public int IdRegistroOrigem
        {
            get { return _idRegistroOrigem; }
            set { _idRegistroOrigem = value; }
        }


        public BaseCampo() { }

        public BaseCampo(String pDescricao, BaseTipoCampo pTipoDado, bool pObrigatorio, Type pClasseOrigem, int pIdRegistroOrigem)
        {
            _descricao = pDescricao;
            _tipoDado = pTipoDado;
            _obrigatorio = pObrigatorio;
            _classeOrigem = pClasseOrigem;
            _idRegistroOrigem = pIdRegistroOrigem;

            MultiSelecao = false;
        }

        
        
        
    }
}
