using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace FEESC.Report.Siatu.Imovel
{
    public partial class ProprietariosImovel : DevExpress.XtraReports.UI.XtraReport
    {
        public ProprietariosImovel()
        {
            InitializeComponent();
        }

        public void CarregarDados(int idImovel)
        {
            IList<PessoaCDL> proprietarios = Singleton<PessoaBLL>.Instance.RetornaOutrosProprietariosImovel(idImovel);
            bsProprietariosImovel.DataSource = proprietarios;
        }
    }
}
