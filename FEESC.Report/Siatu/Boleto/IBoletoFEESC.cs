using System.Drawing;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Siatu;

namespace FEESC.Report.Siatu.Boleto
{
    public interface IBoletoFEESC
    {
        string Parcelas { get; set; }
        byte[] Imagem { get; set; }
        string CadastrosParcelamento { get; set; }
        ViParcRefisAbertoPessoaCDL InformacoesParcelamento { get; set; }
        void EsconderLinhaDeCorte();
        float RetornarTamanhoBoleto();
        ParansBancoFichaCompCDL GetParansBancoFichaComp(TributoCDL tributo);
        Image GetImagem();
        Image InserirImagem(byte[] logoBanco);
        void GerarBoleto(ParansBancoFichaCompCDL paransBanco, LancamentoCDL lancamento, DocArrecadacaoCDL docArrecadacao, bool ehrefis, int? parcela);
        XtraReport GetXtraReport();
    }
}
