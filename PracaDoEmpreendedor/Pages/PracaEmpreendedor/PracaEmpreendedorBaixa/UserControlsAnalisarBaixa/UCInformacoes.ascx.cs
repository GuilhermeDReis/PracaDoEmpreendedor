using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa
{
    public partial class UCInformacoes : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim, BcAnaliseDocumentacaoCDL analise)
        {
            tbxTipoServico.Text = boletim.TipoServicoTexto;
            tbxDataDeCadastro.Text = boletim.DataCadastro.ToString("dd/MM/yyyy hh:mm:ss");
            tbxRazaoSocial.Text = boletim.RazaoSocial;
            tbxNomeFantasia.Text = boletim.NomeFantasia;
            tbxCnpj.Text = boletim.CpfCnpjFormatado;
            tbxCmc.Text = boletim.Cmc;
            tbxTipoDeEmpresa.Text = boletim.TipoEmpresaTexto;
            tbxDataDeAbertura.Text = boletim.DataAbertura.ToString("dd/MM/yyyy hh:mm:ss");
            tbxTelefone.Text = boletim.Telefone;
            tbxNrDeEmpredados.Text = boletim.NumeroEmpregados.HasValue ? boletim.NumeroEmpregados.ToString() : "Não encontrado";
            tbxEmail.Text = boletim.Email;
            memoObservacoes.Text = boletim.Observacao;
        }
    }
}