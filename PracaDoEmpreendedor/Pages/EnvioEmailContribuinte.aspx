<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EnvioEmailContribuinte.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.EnvioEmailContribuinte" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function ExcluirContribuinteEmail(id) {
            gridContribuintesQueReceberaoEmail.PerformCallback(id);
        }

        function LimparFiltro() {
            cbxListTipoDeServico.UnselectAll();
            rdbListTipoPessoa.SetSelectedIndex(0);
            rdbListTipoEmpresa.SetSelectedIndex(0);
            rdbListTipoEmpresa.SetEnabled(true);
            dateEditDataInicio.SetDate(null);
            dateEditDataFinal.SetDate(null);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="false" HeaderText="Contatos" Width="100%">
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" ShowCollapseButton="false" HeaderText="Filtro" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxCheckBox ID="cbxFiltrosPadroes" ClientInstanceName="cbxFiltrosPadroes" runat="server" Checked="false" Text="Somente alvarás emitidos pelo BICIM" Font-Size="Medium">
                                <ClientSideEvents ValueChanged="function(s, e) { panelFiltrosBicim.SetClientVisible(s.GetChecked()); panelFiltrosPadroes.SetClientVisible(!s.GetChecked()); LimparFiltro(); }" />
                            </dx:ASPxCheckBox>
                            <br />
                            <dx:ASPxPanel ID="panelFiltrosBicim" ClientInstanceName="panelFiltrosBicim" runat="server" Width="100%" ClientVisible="false">
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Tipo de serviço"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxCheckBoxList ID="cbxListTipoDeServico" ClientInstanceName="cbxListTipoDeServico" runat="server" ValueType="System.Int32">
                                                        <ValidationSettings Display="Dynamic" ValidationGroup="grEmailNFiltroPadrao">
                                                            <RequiredField IsRequired="true" />
                                                        </ValidationSettings>
                                                        <Items>
                                                            <dx:ListEditItem Text="Inclusão" Value="1" />
                                                            <dx:ListEditItem Text="Alteração de endereço e atividade" Value="4" />
                                                            <dx:ListEditItem Text="Alteração de razão social e sócios" Value="5" />
                                                            <dx:ListEditItem Text="Reativação" Value="6" />
                                                        </Items>
                                                    </dx:ASPxCheckBoxList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <dx:ASPxPanel ID="panelFiltrosPadroes" ClientInstanceName="panelFiltrosPadroes" runat="server" Width="100%">
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <table style="width: 100%">
                                            <tr>
                                                <td colspan="3">
                                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Tipo de pessoa"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <dx:ASPxRadioButtonList ID="rdbListTipoPessoa" ClientInstanceName="rdbListTipoPessoa" runat="server" ValueType="System.Int32" RepeatDirection="Horizontal" SelectedIndex="0" Width="320px">
                                                        <ClientSideEvents ValueChanged="function(s, e) {
                                                                    if (s.GetValue() != 1) {
                                                                        rdbListTipoEmpresa.SetEnabled(true);
                                                                        if (rdbListTipoEmpresa.GetSelectedIndex() == -1)
                                                                            rdbListTipoEmpresa.SetSelectedIndex(0);
                                                                    } else {
                                                                        rdbListTipoEmpresa.SetEnabled(false);
                                                                        rdbListTipoEmpresa.SetSelectedIndex(-1);
                                                                    }
                                                                }" />
                                                        <Items>
                                                            <dx:ListEditItem Selected="True" Text="Todos" Value="0" />
                                                            <dx:ListEditItem Text="Pessoa física" Value="1" />
                                                            <dx:ListEditItem Text="Pessoa jurídica" Value="2" />
                                                        </Items>
                                                    </dx:ASPxRadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Tipo de empresa"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <dx:ASPxRadioButtonList ID="rdbListTipoEmpresa" ClientInstanceName="rdbListTipoEmpresa" runat="server" ValueType="System.Int32" RepeatDirection="Horizontal" SelectedIndex="0" Width="200px">
                                                        <Items>
                                                            <dx:ListEditItem Selected="True" Text="Todos" Value="0" />
                                                            <dx:ListEditItem Text="MEI" Value="1" />
                                                            <dx:ListEditItem Text="ME" Value="2" />
                                                        </Items>
                                                    </dx:ASPxRadioButtonList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <table>
                                <tr>
                                    <td colspan="3">
                                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Período em que os alvarás foram emitidos:"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 150px">
                                        <dx:ASPxDateEdit ID="dateEditDataInicio" ClientInstanceName="dateEditDataInicio" runat="server" ClearButton-DisplayMode="OnHover" UseMaskBehavior="true" TimeSectionProperties-Visible="false" EditFormatString="dd/MM/yyyy" Width="180px">
                                            <ClientSideEvents DateChanged="function(s, e) {
                                                                   dateEditDataFinal.SetEnabled(s.GetValue() != null);
                                                                   dateEditDataFinal.SetMinDate(s.GetValue());
                                                                   dateEditDataFinal.SetDate(null);
                                                               }" />

                                            <ClearButton DisplayMode="OnHover"></ClearButton>
                                        </dx:ASPxDateEdit>
                                    </td>
                                    <td style="width: 30px">
                                        <div align="center">
                                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="até"></dx:ASPxLabel>
                                        </div>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dateEditDataFinal" ClientInstanceName="dateEditDataFinal" ClearButton-DisplayMode="OnHover" ClientEnabled="false" runat="server" UseMaskBehavior="true" TimeSectionProperties-Visible="false" EditFormatString="dd/MM/yyyy" Width="180px">
                                            <ClearButton DisplayMode="OnHover"></ClearButton>
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="* os registros são baseados na data de emissão do alvará"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <dx:ASPxButton ID="btFiltrar" runat="server" Text="Filtrar" AutoPostBack="false" Width="90px" Height="25px">
                                            <ClientSideEvents Click="function(s, e) {
                                                                        if (cbxFiltrosPadroes.GetChecked() && !ASPxClientEdit.ValidateGroup('grEmailNFiltroPadrao'))
                                                                            return;

                                                                        MostrarFLoadingPanel('Filtrando, por favor aguarde...');
                                                                        callbackPanelFiltrar.PerformCallback();
                                                                    }" />
                                            <Image IconID="zoom_zoom_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <br />
                <dx:ASPxRoundPanel ID="ASPxRoundPanel4" runat="server" Width="100%" HeaderText="Contribuintes encontrados">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxCallbackPanel ID="callbackPanelFiltrar" SettingsLoadingPanel-Enabled="false" ClientInstanceName="callbackPanelFiltrar" runat="server" OnCallback="callbackPanelFiltrar_Callback">
                                <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>
                                <ClientSideEvents EndCallback="function(s, e) {
                                            EsconderFLoadingPanel();
                                        }" />
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <dx:ASPxGridView ID="gridContribuintesQueReceberaoEmail" ClientInstanceName="gridContribuintesQueReceberaoEmail" Width="100%" runat="server" OnBeforeColumnSortingGrouping="gridContribuintesQueReceberaoEmail_BeforeColumnSortingGrouping" AutoGenerateColumns="False" OnCustomCallback="gridContribuintesQueReceberaoEmail_CustomCallback" OnPageIndexChanged="gridContribuintesQueReceberaoEmail_PageIndexChanged">
                                            <ClientSideEvents CustomButtonClick="function(s, e) { MostrarFLoadingPanel('Excluindo, por favor aguarde...'); s.GetRowValues(e.visibleIndex, 'Id', ExcluirContribuinteEmail); }" EndCallback="function(s, e) { EsconderFLoadingPanel(); }" />
                                            <Settings ShowTitlePanel="True" />
                                            <SettingsText Title="Contribuintes" />
                                            <SettingsLoadingPanel Mode="Disabled" />
                                            <Columns>
                                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="3" Visible="false">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="1">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="E-mail" FieldName="Email" ShowInCustomizationForm="True" VisibleIndex="2">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="0" Width="80px">
                                                    <CustomButtons>
                                                        <dx:GridViewCommandColumnCustomButton ID="excluir" Text="Excluir">
                                                        </dx:GridViewCommandColumnCustomButton>
                                                    </CustomButtons>
                                                </dx:GridViewCommandColumn>
                                            </Columns>
                                        </dx:ASPxGridView>
                                        <br />
                                        <dx:ASPxButton ID="btExportarParaExcel" runat="server" Text="Exportar para excel" AutoPostBack="false">
                                            <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel('Carregando, por favor aguarde...'); callbackExportarParaExcel.PerformCallback(); }" />
                                            <Image IconID="export_exporttoxls_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                        <dx:ASPxCallback ID="callbackExportarParaExcel" ClientInstanceName="callbackExportarParaExcel" OnCallback="callbackExportarParaExcel_Callback" runat="server">
                                            <ClientSideEvents EndCallback="function(s, e) { window.open('DownloadXlsxEmailsContribuintes.aspx'); EsconderFLoadingPanel(); }" />
                                        </dx:ASPxCallback>
                                        <dx:ASPxGridViewExporter ID="ASPxGridViewExporter1" runat="server" GridViewID="gridContribuintesQueReceberaoEmail"></dx:ASPxGridViewExporter>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxCallbackPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <br />
                <%--<dx:ASPxRoundPanel ID="ASPxRoundPanel3" runat="server" ShowCollapseButton="false" HeaderText="Enviar e-mail para os contribuintes" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent>
                            <table style="width: 100%">
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Assunto"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxTextBox ID="tbxAssunto" ClientInstanceName="tbxAssunto" runat="server" Width="100%">
                                            <ValidationSettings Display="Dynamic" ValidationGroup="grEmailFiltroPadrao">
                                                <RequiredField IsRequired="true" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Descrição"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxMemo ID="memoDescricao" runat="server" Height="180px" Width="100%">
                                            <ValidationSettings Display="Dynamic" ValidationGroup="grEmailFiltroPadrao">
                                                <RequiredField IsRequired="true" />
                                            </ValidationSettings>
                                        </dx:ASPxMemo>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxCheckBox ID="cbxAnexarAlvaraVigente" Text="Anexar o alvará vigente" runat="server"></dx:ASPxCheckBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div align="right">
                                            <dx:ASPxButton ID="btEnviar" runat="server" Text="Enviar e-mails" AutoPostBack="false">
                                                <ClientSideEvents Click="function(s, e) {
                                                                            if (!ASPxClientEdit.ValidateGroup('grEmailFiltroPadrao'))
                                                                                return;

                                                                            MostrarFLoadingPanel('Carregando, por favor aguarde...');
                                                                            callbackPanelConfirmacaoEnvioEmail.PerformCallback();
                                                                        }" />
                                                <Image IconID="mail_mail_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>--%>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxCallbackPanel ID="callbackPanelConfirmacaoEnvioEmail" ClientInstanceName="callbackPanelConfirmacaoEnvioEmail" runat="server" Width="100%" OnCallback="callbackPanelConfirmacaoEnvioEmail_Callback">
        <ClientSideEvents EndCallback="function(s, e) { EsconderFLoadingPanel(); popupConfirmarEnvioDeEmails.Show(); }" />
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxPopupControl ID="popupConfirmarEnvioDeEmails" ClientInstanceName="popupConfirmarEnvioDeEmails" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" Modal="true" Width="450px" HeaderText="Confirmar envio de e-mail">
                    <ContentStyle>
                        <Paddings PaddingTop="0px" />
                    </ContentStyle>
                    <ContentCollection>
                        <dx:PopupControlContentControl>
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="2">
                                        <dx:ASPxLabel ID="lblConfirmacaoEnvioDeEmails" runat="server" Text="O e-mail será enviado para {0} contribuinte(s), deseja realmente enviar o e-mail?" Font-Bold="True" Font-Size="Medium"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div align="right" style="padding-right: 5px">
                                            <dx:ASPxButton ID="btConfirmar" runat="server" Text="Confirmar" AutoPostBack="false" Width="100px">
                                                <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel('Carregando, por favor aguarde...'); callbackEnviarEmails.PerformCallback(); }" />
                                                <Image IconID="actions_apply_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </div>
                                    </td>
                                    <td>
                                        <div align="left" style="padding-left: 5px">
                                            <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" AutoPostBack="false" Width="100px">
                                                <ClientSideEvents Click="function(s, e) { popupConfirmarEnvioDeEmails.Hide(); }" />
                                                <Image IconID="actions_cancel_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxCallback ID="callbackEnviarEmails" ClientInstanceName="callbackEnviarEmails" OnCallback="callbackEnviarEmails_Callback" runat="server">
        <ClientSideEvents CallbackComplete="function(s, e) {
                                                popupConfirmarEnvioDeEmails.Hide();
                                                EsconderFLoadingPanel();
                                                ApresentarMensagemPopup(e.result, 'Aviso', 500, 'aviso');
                                            }" />
    </dx:ASPxCallback>
</asp:Content>
