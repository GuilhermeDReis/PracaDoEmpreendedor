namespace FEESC.Model.CDL.IFe
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    public class ViPessoaProdamAtivServCDL : GenericCDL
    {

        private int _codigo;
        private string _codigoGrupoServico;
        private string _descricaoServicoGrupo;
        private double _aliquotaServico;


        public int Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string CodigoGrupoServico
        {
            get { return _codigoGrupoServico; }
            set { _codigoGrupoServico = value; }
        }

        public string DescricaoServicoGrupo
        {
            get { return _descricaoServicoGrupo; }
            set { _descricaoServicoGrupo = value; }
        }

        public double AliquotaServico
        {
            get { return _aliquotaServico; }
            set { _aliquotaServico = value; }
        }

    }
}
