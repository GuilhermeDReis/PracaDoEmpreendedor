using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model;
using System.Data;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;

namespace FEESC.Report.Siatu.Boleto
{
    public partial class PeriodoRefParcRefisIssHomolog : DevExpress.XtraReports.UI.XtraReport
    {
        public const string VALORFORMATADO = "#,0.00";
        public PeriodoRefParcRefisIssHomolog()
        {
            InitializeComponent();
        }


        public void CarregarDados(ViParcRefisAbertoPessoaCDL parcelamentoBoleto)
        {
            double TotalPrincipal = 0;
            double TotalJuros = 0;
            double TotalMulta = 0;
            double TotalSubtotal = 0;
            IList<LancamentoCDL> lancs = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.RetornaLancamentosDoParcelamento(parcelamentoBoleto.Id, parcelamentoBoleto.IdTributo);
            IList<RetornaValoresDA> listaValores = new List<RetornaValoresDA>();
            foreach (var item in lancs)
            {
                //Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, DateTime.Today.ToString("dd/MM/yyyy"));
                RetornaValoresDA valoresDa = new RetornaValoresDA();
                valoresDa.CarregaValoresDaPorLancamento(item.Id, parcelamentoBoleto.IdTributo, parcelamentoBoleto.DataGeracao.ToString("dd/MM/yyyy"));

                valoresDa.Subtotal = valoresDa.Principal + valoresDa.Correcao + valoresDa.Juros + valoresDa.Multa;

                if ((parcelamentoBoleto.IdTributo == 19) || (parcelamentoBoleto.IdTributo == 16) || (parcelamentoBoleto.IdTributo == 173))
                {
                    valoresDa.Subtotal = valoresDa.Subtotal + valoresDa.MultaInfracao + valoresDa.JurosFiscais;

                    // multas - (proporcao multas * valor pago)
                    valoresDa.Multa = valoresDa.Multa - ((valoresDa.Multa / valoresDa.Subtotal) * valoresDa.ValorPago);
                    valoresDa.MultaInfracao = valoresDa.MultaInfracao - ((valoresDa.MultaInfracao / valoresDa.Subtotal) * valoresDa.ValorPago);

                    // juros - (proporcao juros * valor pago)
                    valoresDa.Juros = valoresDa.Juros - ((valoresDa.Juros / valoresDa.Subtotal) * valoresDa.ValorPago);
                    valoresDa.JurosFiscais = valoresDa.JurosFiscais - ((valoresDa.JurosFiscais / valoresDa.Subtotal) * valoresDa.ValorPago);
                }
                else
                {
                    valoresDa.Correcao = 0;
                    valoresDa.Subtotal = valoresDa.Principal + valoresDa.Juros + valoresDa.Multa;
                }

                listaValores.Add(valoresDa);
                TotalPrincipal += valoresDa.Principal;
                TotalJuros += valoresDa.Juros;
                TotalMulta += valoresDa.Multa;
                TotalSubtotal += valoresDa.Subtotal;
            }
            // xrTotalPrincipal.Text = TotalPrincipal.ToString(VALORFORMATADO);
            // xrTotalJuros.Text = TotalJuros.ToString(VALORFORMATADO);
            // xrTotalMulta.Text = TotalMulta.ToString(VALORFORMATADO);
            // xrTotalSubtotal.Text = TotalSubtotal.ToString(VALORFORMATADO);
            bsLancamentos.DataSource = OrdenarLancs(listaValores, parcelamentoBoleto.IdTributo);
        }

        public void CarregarDadosSimulacao(IList<LancamentoCDL> lancs)
        {
            double TotalPrincipal = 0;
            double TotalJuros = 0;
            double TotalMulta = 0;
            double TotalSubtotal = 0;
            //IList<LancamentoCDL> lancs = Singleton<ViParcRefisAbertoPessoaBLL>.Instance.RetornaLancamentosDoParcelamento(parcelamentoBoleto.Id, parcelamentoBoleto.IdTributo);
            IList<RetornaValoresDA> listaValores = new List<RetornaValoresDA>();
            foreach (var item in lancs)
            {
                //Singleton<ViParcelamentosAbertoPessoaBLL>.Instance.AtualizaFichaHomologado(item.Id, DateTime.Today.ToString("dd/MM/yyyy"));
                RetornaValoresDA valoresDa = new RetornaValoresDA();
                valoresDa.CarregaValoresDaPorLancamento(item.Id, item.Tributo.Id, DateTime.Today.ToString("dd/MM/yyyy"));

                valoresDa.Subtotal = valoresDa.Principal + valoresDa.Correcao + valoresDa.Juros + valoresDa.Multa;

                if ((item.Tributo.Id == 19) || (item.Tributo.Id == 16) || (item.Tributo.Id == 173))
                {
                    valoresDa.Subtotal = valoresDa.Subtotal + valoresDa.MultaInfracao + valoresDa.JurosFiscais;

                    // multas - (proporcao multas * valor pago)
                    valoresDa.Multa = valoresDa.Multa - ((valoresDa.Multa / valoresDa.Subtotal) * valoresDa.ValorPago);
                    valoresDa.MultaInfracao = valoresDa.MultaInfracao - ((valoresDa.MultaInfracao / valoresDa.Subtotal) * valoresDa.ValorPago);

                    // juros - (proporcao juros * valor pago)
                    valoresDa.Juros = valoresDa.Juros - ((valoresDa.Juros / valoresDa.Subtotal) * valoresDa.ValorPago);
                    valoresDa.JurosFiscais = valoresDa.JurosFiscais - ((valoresDa.JurosFiscais / valoresDa.Subtotal) * valoresDa.ValorPago);
                }
                else
                {
                    valoresDa.Correcao = 0;
                    valoresDa.Subtotal = valoresDa.Principal + valoresDa.Juros + valoresDa.Multa;
                }

                valoresDa.DataEmissao = valoresDa.DataEmissao.ToString();
                listaValores.Add(valoresDa);
                TotalPrincipal += valoresDa.Principal;
                TotalJuros += valoresDa.Juros;
                TotalMulta += valoresDa.Multa;
                TotalSubtotal += valoresDa.Subtotal;
            }
            // xrTotalPrincipal.Text = TotalPrincipal.ToString(VALORFORMATADO);
            // xrTotalJuros.Text = TotalJuros.ToString(VALORFORMATADO);
            // xrTotalMulta.Text = TotalMulta.ToString(VALORFORMATADO);
            // xrTotalSubtotal.Text = TotalSubtotal.ToString(VALORFORMATADO);
            bsLancamentos.DataSource = OrdenarLancs(listaValores, lancs[0].Tributo.Id);
        }

        public IList<RetornaValoresDA> OrdenarLancs(IList<RetornaValoresDA> lista, int id_tributo)
        {
            IList<RetornaValoresDA> novalista = new List<RetornaValoresDA>();

            var ListaOrdenada = new List<RetornaValoresDA>(lista);
            if ((id_tributo == 19) || (id_tributo == 16) || (id_tributo == 173))
                ListaOrdenada.Sort(delegate(RetornaValoresDA x, RetornaValoresDA y) { return x.Notificacao.CompareTo(y.Notificacao); });
            else
                ListaOrdenada.Sort(delegate(RetornaValoresDA x, RetornaValoresDA y) { return x.Exercicio.CompareTo(y.Exercicio); });

            foreach (var item in ListaOrdenada)
            {
                novalista.Add(item);
            }

            return novalista;
        }
    }
}
