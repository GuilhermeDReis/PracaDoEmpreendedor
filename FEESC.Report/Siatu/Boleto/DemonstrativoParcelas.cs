using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using System.Collections.Generic;
using FEESC.Model.BLL;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class DemonstrativoParcelas : DevExpress.XtraReports.UI.XtraReport
    {
        public DemonstrativoParcelas()
        {
            InitializeComponent();
        }

        public void CarregarDados(ViParcRefisAbertoPessoaCDL parcelamentoBoleto)
        {
            IList<ParcelaCDL> parcelasParc = Singleton<ParcelaBLL>.Instance.GetParcelasRefisPorParcelamento(parcelamentoBoleto.IdTributo, parcelamentoBoleto.Id);
            IList<ParcelaCDL> listaParcelas = new List<ParcelaCDL>();
            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio(parcelamentoBoleto.DataGeracao.Year);
            foreach (var item in parcelasParc)
            {
                ParcelaCDL parcela = Singleton<ParcelaBLL>.Instance.SelectByKey(item.Id);
                parcela.ValorParcela = Math.Round(parcela.ValorParcela * u, 2);

                listaParcelas.Add(parcela);
            }
            bsParcelas.DataSource = listaParcelas;
        }

        public void CarregarDadosSimulacao(IList<ParcelaCDL> parcelasParc)
        {
            bsParcelas.DataSource = parcelasParc;
        }
    }
}
