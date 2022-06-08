using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa
{
    public partial class PracaEmpreendedorAnaliseBaixa : System.Web.UI.Page
    {
        private int _idBoletim { get; set; }
        private int _idAnalise { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("ANÁLISE DE BOLETIM DE BAIXA");

            if (Request.Params["idbl"] != null && _idBoletim == 0)
            {
                _idBoletim = Convert.ToInt32(Request.Params["idbl"]);
                _idAnalise = Convert.ToInt32(Request.Params["ian"]);
                
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(_idBoletim);
                var analise = Singleton<BcAnaliseDocumentacaoBLL>.Instance.RetornarUltimaAnaliseDocumentacao(_idBoletim);

                if (!boletim.IdResponsavelAnalise.HasValue)
                {
                    var trans = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.BeginTransaction();

                    try
                    {
                        boletim.IdResponsavelAnalise = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
                        Singleton<BcBoletimInformacaoBLL>.Instance.Update(boletim);
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        Global.Log("Erro ao assumir análise de documentação na página PracaEmpreendedorAnaliseBaixa", ex);
                    }
                }

                UCInformacoes.CarregarInformacoes(boletim, analise);
                UCEndereco.CarregarInformacoes(boletim);
                UCContador.CarregarInformacoes(boletim);
                UCAtividadesEconomicas.CarregarInformacoes(boletim.Id);
                UCDocumentos.CarregarInformacoes(boletim.Id, _idAnalise);
                UCDocumentos.DefineControlesVisiveisPorStatus(boletim.Status);
                UCEncerrarAnalise.CarregarInformacoes(boletim, analise);
            }
        }
    }
}