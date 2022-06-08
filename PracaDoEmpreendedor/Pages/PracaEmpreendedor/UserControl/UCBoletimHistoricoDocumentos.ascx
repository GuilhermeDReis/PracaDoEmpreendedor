<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCBoletimHistoricoDocumentos.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCBoletimHistoricoDocumentos" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<script type="text/javascript">
    function AtualizarHistoricoDeDocumentos(idBoletim) {
        if (gridHistoricoDoumentos.GetVisibleRowsOnPage() == 0)
            gridHistoricoDoumentos.PerformCallback(idBoletim);
    }
</script>

<dx:ASPxGridView ID="gridHistoricoDoumentos" ClientInstanceName="gridHistoricoDoumentos" Width="100%" runat="server" OnCustomCallback="gridHistoricoDoumentos_CustomCallback" OnCustomButtonInitialize="gridHistoricoDoumentos_CustomButtonInitialize" OnCustomButtonCallback="gridHistoricoDoumentos_CustomButtonCallback">
    <Settings ShowTitlePanel="True" />
    <SettingsBehavior AllowSort="False" ColumnResizeMode="NextColumn" />
    <SettingsText Title="Histórico de documentos" />
    <Columns>
        <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="0" Width="80px">
            <CustomButtons>
                <dx:GridViewCommandColumnCustomButton ID="visualizar" Text="Visualizar">
                </dx:GridViewCommandColumnCustomButton>
            </CustomButtons>
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DataEnvio" VisibleIndex="2" Width="130px"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" VisibleIndex="3"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Parecer" FieldName="Parecer" VisibleIndex="4"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn Caption="Documento" FieldName="DescricaoDocumento" VisibleIndex="1"></dx:GridViewDataTextColumn>
        <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Deferido" VisibleIndex="5" Width="120px">
            <PropertiesComboBox>
                <Items>
                    <dx:ListEditItem Text="Aguardando envio" Value="1" />
                    <dx:ListEditItem Text="Aguardando análise" Value="2" />
                    <dx:ListEditItem Text="Deferido" Value="3" />
                    <dx:ListEditItem Text="Indeferido" Value="4" />
                </Items>
            </PropertiesComboBox>
        </dx:GridViewDataComboBoxColumn>
        <dx:GridViewDataTextColumn FieldName="IdDocumentoUpload" Visible="false"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IdArquivo" Visible="false"></dx:GridViewDataTextColumn>
    </Columns>
</dx:ASPxGridView>
