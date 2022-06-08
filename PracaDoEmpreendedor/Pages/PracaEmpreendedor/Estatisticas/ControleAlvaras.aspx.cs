using DevExpress.Export;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.PracaEmpreendedor;

namespace PracaDoEmpreendedor.Pages.PracaEmpreendedor.Estatisticas
{
    public partial class ControleAlvaras : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.SetTituloFuncao("CONTROLE DE ALVARÁS");

            if (cbBicim.Checked)
                if (cbxTipoServico.SelectedIndex > 0)
                    FSqlDataSource1.SelectCommand = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaSQLListaHashtableParaControleAlvaraDoBicim(dtInicio.Date, dtFinal.Date, (BcBoletimTipoServico)cbxTipoServico.SelectedItem.Value, Convert.ToInt32(rdbListTipoEmpresa.Value));
                else
                    FSqlDataSource1.SelectCommand = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaSQLListaHashtableParaControleAlvaraDoBicim(dtInicio.Date, dtFinal.Date, Convert.ToInt32(rdbListTipoEmpresa.Value));
            else
                FSqlDataSource1.SelectCommand = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaSQLListaHashtableParaControleAlvara(dtInicio.Date, dtFinal.Date, Convert.ToInt32(rdbListTipoEmpresa.Value));

            gvControle.DataSource = FSqlDataSource1;
            gvControle.DataBind();
        }

        protected void gfControle_CustomCallback(object sender, DevExpress.XtraCharts.Web.CustomCallbackEventArgs e)
        {
            var tamanho = e.Parameter.Split(';');
            gfControle.Width = Unit.Pixel(Convert.ToInt32(tamanho[0]));
            gfControle.Height = Unit.Pixel(Convert.ToInt32(tamanho[1]));

            gfControle.Series[0].Points.Clear();
            gfControle.Series[1].Points.Clear();
            gfControle.Series[2].Points.Clear();

            IList<Hashtable> lista;
            if (cbBicim.Checked)
                if (cbxTipoServico.SelectedIndex > 0)
                    lista = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaListaHashtableParaControleAlvaraDoBicim(dtInicio.Date, dtFinal.Date, (BcBoletimTipoServico)cbxTipoServico.SelectedItem.Value, Convert.ToInt32(rdbListTipoEmpresa.Value));
                else
                    lista = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaListaHashtableParaControleAlvaraDoBicim(dtInicio.Date, dtFinal.Date, Convert.ToInt32(rdbListTipoEmpresa.Value));
            else
                lista = Singleton<PessoaAtividadeTributacaoBLL>.Instance.RetornaListaHashtableParaControleAlvara(dtInicio.Date, dtFinal.Date, Convert.ToInt32(rdbListTipoEmpresa.Value));

            int totalEmitidos = 0;

            if (lista != null)
                foreach (var item in lista)
                {
                    var emitidos = Convert.ToInt32(item["EMITIDOS"]);
                    totalEmitidos += emitidos;
                    gfControle.Series[0].Points.Add(CriarSeriesPoint(emitidos, item["ATIVIDADE"]));
                    gfControle.Series[1].Points.Add(CriarSeriesPoint(Convert.ToDouble(item["SOCIOS"]), item["ATIVIDADE"]));
                    gfControle.Series[2].Points.Add(CriarSeriesPoint(Convert.ToDouble(item["FUNCIONARIOS"]), item["ATIVIDADE"]));
                }

            gfControle.Annotations.Clear();

            var annotation = new TextAnnotation("Annotation 1",
                "Total de alvarás emitidos: " + totalEmitidos)
            {
                ShapeKind = ShapeKind.Rectangle,
                ConnectorStyle = AnnotationConnectorStyle.None
            };
            annotation.Font = new Font(annotation.Font.FontFamily, annotation.Font.Size, FontStyle.Bold);
            gfControle.AnnotationRepository.Add(annotation);
        }

        private SeriesPoint CriarSeriesPoint(double value, object argument)
        {
            short result;
            if (Int16.TryParse(argument.ToString(), out result))
                return new SeriesPoint
                {
                    Values = new[] { value },
                    Argument = RetornarLabelBoletimTipoServico((BcBoletimTipoServico)result)
                };

            return new SeriesPoint
            {
                Values = new[] { value },
                Argument = RetornarLabelBoletim(argument.ToString())
            };
        }

        private string RetornarLabelBoletimTipoServico(BcBoletimTipoServico tipoServico)
        {
            switch (tipoServico)
            {
                case BcBoletimTipoServico.Inclusao:
                    return "Inclusão";
                case BcBoletimTipoServico.Alteracao:
                    return "Alteração";
                case BcBoletimTipoServico.Exclusao:
                    return "Exclusão";
                case BcBoletimTipoServico.AlterEnderecoEAtividade:
                    return "Alteração de endereço e atividade";
                case BcBoletimTipoServico.AlterRazaoSocialESocio:
                    return "Alteração de razão social e sócio.";
                case BcBoletimTipoServico.Reativacao:
                    return "Reativação";
                case BcBoletimTipoServico.BaixaNormal:
                    return "Baixa normal";
                case BcBoletimTipoServico.BaixaRetroativa:
                    return "Baixa retroativa";
                default:
                    return string.Empty;
            }
        }

        private string RetornarLabelBoletim(string atividade)
        {
            return atividade[0] + atividade.Substring(1, atividade.Length - 1).ToLower();
        }

        protected void seAnos_Load(object sender, EventArgs e)
        {
            if (seAnos.Value == null || Convert.ToInt32(seAnos.Value) == 0)
                seAnos.Value = DateTime.Now.Year;
        }


        protected void btnExportar_Click(object sender, EventArgs e)
        {
            pdfGrid.WriteXlsToResponse("Controle de alvaras", true, new XlsExportOptionsEx { ExportType = ExportType.WYSIWYG });
        }
    }
}