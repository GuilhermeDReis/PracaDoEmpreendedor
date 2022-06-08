using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCEndereco : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            tbxEndereco.Text = MontaEnderecoCompleto(boletim);
            tbxAreaUtilizada.Text = boletim.AreaUtilizada.ToString();
        }

        private string MontaEnderecoCompleto(BcBoletimInformacaoCDL boletim)
        {
            var endereco = "";

            bool temLogradouro = false;
            bool temBairro = false;

            if (boletim.IdLogradouro != null && boletim.IdLogradouro != 0)
            {
                var logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(boletim.IdLogradouro);
                endereco = logradouro.LogradouroTipo.Descricao + " " + logradouro.Descricao;
                temLogradouro = true;
            }

            if (boletim.Numero != null && !boletim.Numero.Trim().Equals("") && temLogradouro)
                endereco += ", " + boletim.Numero;

            if (boletim.IdBairro != null && boletim.IdBairro != 0)
            {
                var bairro = Singleton<BairroBLL>.Instance.SelectByKey(boletim.IdBairro);

                if (temLogradouro)
                    endereco += " - ";

                endereco += bairro.Descricao;

                temBairro = true;
            }

            if (!boletim.Cep.Trim().Equals(""))
            {
                if (temLogradouro || temBairro)
                    endereco += ", ";

                endereco += Convert.ToDouble(boletim.Cep).ToString("00000-000");
            }

            return endereco;
        }
    }
}