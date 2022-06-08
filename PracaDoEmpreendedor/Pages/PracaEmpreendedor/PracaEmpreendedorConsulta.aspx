<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorConsulta.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorConsulta" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCVisualizarIndeferimentosAnteriores.ascx" TagPrefix="uc1" TagName="UCVisualizarIndeferimentosAnteriores" %>


<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .dxrpControl_MetropolisBlue {
            border-style: none;
        }

        .dxgvTitlePanel_MetropolisBlue, .dxgvTable_MetropolisBlue caption {
            background-color: #f0f0f0;
            font-weight: 600;
            color: #333;
        }

        .dxgvHeader_MetropolisBlue td {
            font-weight: 800;
        }

        .UpperCaseStyle {
            text-transform: uppercase;
        }
    </style>
    <script type="text/javascript">
        function CancelarBoletim(values) {
            hfIdBoletimCancelar.Set('idBoletim', values[0]);
            lblCancelamentoBicim.SetText('Deseja realmente cancelar o BICIM para <b>' + values[1] + '</b>?');
        }

        function SalvarIdAssumirAnalise(id) {
            hfIdAssumirAnalise.Set('idAnalise', id);
            popupConfirmacaoAssumirAnalise.Show();
        }

        function VisualizarIndeferimentosAnteriores(id) {
            callbackVisualizarIndeferimentosAnteriores.PerformCallback(id);
        }

        function SalvarIdEnviarParaUsuario(id) {
            hfIdEnviarParaUsuario.Set('idBoletim', id);
        }

        function AplicarMascaraCpfCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascara()', 1)
        }

        function execmascara() {
            v_obj.SetText(cpfCnpj(v_obj.GetText()));
        }

        function cpfCnpj(v) {

            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            if (v.length <= 13) { //CPF
                //Coloca um ponto entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um ponto entre o terceiro e o quarto dígitos
                //de novo (para o segundo bloco de números)
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um hífen entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d{1,2})$/, "$1-$2")

            } else { //CNPJ

                //Coloca ponto entre o segundo e o terceiro dígitos
                v = v.replace(/^(\d{2})(\d)/, "$1.$2")

                //Coloca ponto entre o quinto e o sexto dígitos
                v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

                //Coloca uma barra entre o oitavo e o nono dígitos
                v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

                //Coloca um hífen depois do bloco de quatro dígitos
                v = v.replace(/(\d{4})(\d)/, "$1-$2")
            }
            return v

        }

        function DeletarBicim(value) {
            hfIdDeletarBicim.Set('idBoletim', value);
            popupDeletarBicim.Show();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="100%" HeaderText="Filtro">
        <HeaderStyle Font-Size="15pt" />
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btFiltrar">
                    <PanelCollection>
                        <dx:PanelContent>
                            <table>
                                <tr>
                                    <td colspan="3">
                                        <dx:ASPxRadioButtonList ID="rblFiltroNovosCmgConcl" runat="server" ValueType="System.String" RepeatDirection="Horizontal" Width="430px" SelectedIndex="0">
                                            <Items>
                                                <dx:ListEditItem Text="Novos/Alocados comigo" Value="novos_alocados_cmg" />
                                                <dx:ListEditItem Text="Concluídos" Value="concluidos" />
                                                <dx:ListEditItem Text="Todos" Value="todos" />
                                                <dx:ListEditItem Text="Cancelados" Value="cancelados" />
                                            </Items>
                                        </dx:ASPxRadioButtonList>
                                    </td>
                                </tr>
                            </table>
                            <table>
                                <tr>
                                    <td style="width: 120px">
                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número da consulta" Width="115px">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td style="width: 170px">
                                        <dx:ASPxTextBox ID="tbxNumConsulta" runat="server" Width="170px">
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>

                                <tr>
                                    <td style="width: 120px">
                                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Protocolo Viabilidade" Width="115px">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td style="width: 170px">
                                        <dx:ASPxTextBox ID="tbxProtocoloViabilidade" runat="server" Width="170px">
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 120px">
                                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Protocolo Legalizacao" Width="115px">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td style="width: 170px">
                                        <dx:ASPxTextBox ID="tbxProtocoloLegalizacao" runat="server" Width="170px">
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>

                                <tr>
                                    <td style="width: 120px">
                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CNPJ">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td style="width: 170px">
                                        <dx:ASPxTextBox ID="tbxCfpCnpj" MaxLength="18" runat="server" Width="170px">
                                            <ClientSideEvents KeyPress="function(s, e) {AplicarMascaraCpfCnpj(s);}" />
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 120px">
                                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="CMC"></dx:ASPxLabel>
                                    </td>
                                    <td style="width: 170px">
                                        <dx:ASPxSpinEdit ID="spinCmc" runat="server" AllowMouseWheel="False" MaxValue="999999" NumberType="Integer">
                                            <SpinButtons ShowIncrementButtons="False">
                                            </SpinButtons>
                                        </dx:ASPxSpinEdit>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 120px"></td>
                                    <td>
                                        <div align="right">
                                            <dx:ASPxButton ID="btFiltrar" runat="server" AutoPostBack="false" Text="Filtrar" Width="120px" Height="25px">
                                                <ClientSideEvents Click="function(s, e) { gvBoletins.PerformCallback('ATUALIZAR_GRID'); }" />
                                                <Image IconID="zoom_zoom_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>
            </dx:PanelContent>
        </PanelCollection>
        <BorderTop BorderColor="#C1C5C8" BorderStyle="Solid" BorderWidth="1px" />
        <BorderBottom BorderColor="#C1C5C8" BorderStyle="Solid" BorderWidth="1px" />
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxGridView ID="gvBoletins" ClientInstanceName="gvBoletins" KeyFieldName="ID" DataSourceID="fsqlBoletins" runat="server" AutoGenerateColumns="False" Width="100%" OnCustomButtonCallback="gvBoletins_CustomButtonCallback" OnCustomUnboundColumnData="gvBoletins_CustomUnboundColumnData" OnHtmlRowPrepared="gvBoletins_HtmlRowPrepared" OnCustomButtonInitialize="gvBoletins_CustomButtonInitialize">
        <ClientSideEvents CustomButtonClick="function(s, e) {
                                                 if (e.buttonID == 'assumir') {
                                                     e.processOnServer = false;
                                                     s.GetRowValues(e.visibleIndex, 'BC_INF_ID', SalvarIdAssumirAnalise);
                                                 } else if (e.buttonID == 'enviar_para_usuario') {
                                                     e.processOnServer = false;
                                                     popupEnviarParaUsuario.Show();
                                                     s.GetRowValues(e.visibleIndex, 'BC_INF_ID', SalvarIdEnviarParaUsuario);
                                                 } else if (e.buttonID == 'cancelar') {
                                                     e.processOnServer = false;
                                                     popupCancelarBicim.Show();
                                                     s.GetRowValues(e.visibleIndex, 'BC_INF_ID;BC_INF_RAZAO_SOCIAL', CancelarBoletim);
                                                 } else if (e.buttonID == 'visualizar_motivo_cancelamento') {
                                                     e.processOnServer = false;
                                                     popupVisualizarMotivCanc.Show();
                                                     callbackVisualizarMotivoCancBicim.PerformCallback(e.visibleIndex);
                                                 } else if (e.buttonID == 'deletar') {
                                                     MostrarFLoadingPanel();
                                                     s.GetRowValues(e.visibleIndex, 'BC_INF_ID', DeletarBicim);
                                                     e.processOnServer = false;
                                                 } else if (e.buttonID == 'visualizar_indeferimentos') {
                                                     MostrarFLoadingPanel(); 
                                                     s.GetRowValues(e.visibleIndex, 'BC_INF_ID', VisualizarIndeferimentosAnteriores);
                                                     e.processOnServer = false;
                                                 } else {
                                                     e.processOnServer = true;
                                                 }
                                             }" />
        <Columns>
            <dx:GridViewDataDateColumn Caption="Data de Solicit." FieldName="DATA_SOLITACAO" ShowInCustomizationForm="True" VisibleIndex="29" Width="108px">
                <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy HH:mm">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="BC_INF_RAZAO_SOCIAL" ShowInCustomizationForm="True" VisibleIndex="13">
                <Settings AutoFilterCondition="Contains" />
                <PropertiesTextEdit Style-CssClass="UpperCaseStyle">
                    <Style CssClass="UpperCaseStyle"></Style>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="BC_INF_CNPJ_FORMATADO_CUSTOM_UNBOUND" UnboundType="String" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="17" Width="110px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="BC_INF_CNPJ" Visible="false">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Contador" FieldName="BC_INF_NOME_CONTADOR" ShowInCustomizationForm="True" VisibleIndex="25">
                <Settings AutoFilterCondition="Contains" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID" Visible="False" VisibleIndex="30">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="BC_INF_ID" Visible="False" VisibleIndex="31">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn Caption="Serviço" FieldName="BC_INF_TIPO_SERVICO" ShowInCustomizationForm="True" VisibleIndex="28" Width="100px">
                <PropertiesComboBox>
                    <Items>
                        <dx:ListEditItem Text="Inclusão" Value="1" />
                        <dx:ListEditItem Text="Alteração" Value="2" />
                        <dx:ListEditItem Text="Exclusão" Value="3" />
                        <dx:ListEditItem Text="Alter. de ender. e ativ." Value="4" />
                        <dx:ListEditItem Text="Alter. de raz. social. e socios" Value="5" />
                        <dx:ListEditItem Text="Reativação" Value="6" />
                        <dx:ListEditItem Text="Baixa normal" Value="7" />
                        <dx:ListEditItem Text="Baixa retroativa" Value="8" />
                        <dx:ListEditItem Text="Metragem" Value="9" />
                    </Items>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
            <dx:GridViewDataTextColumn Caption="Consulta" FieldName="BC_INF_CONS_NUMERO" ShowInCustomizationForm="True" VisibleIndex="11" Width="65px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="8" Width="60px" ShowClearFilterButton="True">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="analisarBICIM" Text="Analisar">
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>
            </dx:GridViewCommandColumn>
            <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="35" Width="200px" CellStyle-Wrap="True">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="assumir" Text="Assumir">
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="enviar_para_usuario" Text="Enviar para usuário">
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="cancelar" Text="Cancelar">
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="deletar" Text="Deletar">
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="visualizar_motivo_cancelamento" Text="Sobre o cancelamento">
                    </dx:GridViewCommandColumnCustomButton>
                    <dx:GridViewCommandColumnCustomButton ID="visualizar_indeferimentos" Text="Indeferimentos">
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="Responsável" FieldName="RESPONSAVEL" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="33">
                <Settings AutoFilterCondition="Contains" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="BC_INF_ID_RESP_ANALISE" ShowInCustomizationForm="True" Visible="False" VisibleIndex="35">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CMC" FieldName="BC_INF_CMC" ShowInCustomizationForm="True" VisibleIndex="12" Width="50px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Parecer" FieldName="PARECER" ShowInCustomizationForm="True" VisibleIndex="32" Width="120px">
                <Settings AutoFilterCondition="Contains" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn Caption="Situação" ShowInCustomizationForm="True" VisibleIndex="10" FieldName="BC_INF_STATUS" Width="150px">
                <PropertiesComboBox>
                    <Items>
                        <dx:ListEditItem Text="Aguard. Envio de Docs." Value="1" />
                        <dx:ListEditItem Text="Aguard. Análise de Docs." Value="2" />
                        <dx:ListEditItem Text="Aguard. Retif. de Docs." Value="3" />
                        <dx:ListEditItem Text="Empreend. Inscrito" Value="4" />
                        <dx:ListEditItem Text="Cancelado" Value="5" />
                        <dx:ListEditItem Text="Aguard. Análise (baixa)" Value="7" />
                    </Items>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
            <dx:GridViewDataComboBoxColumn Caption="Def/Indef" ShowInCustomizationForm="True" VisibleIndex="34" FieldName="DEFERIDO" Width="100px">
                <PropertiesComboBox>
                    <Items>
                        <dx:ListEditItem Text="Aguard. Análise" Value="1" />
                        <dx:ListEditItem Text="Deferido" Value="2" />
                        <dx:ListEditItem Text="Indeferido" Value="3" />
                    </Items>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
        </Columns>
        <SettingsBehavior ColumnResizeMode="NextColumn" />
        <SettingsPager>
            <PageSizeItemSettings Visible="true" Items="10, 25, 50">
            </PageSizeItemSettings>
        </SettingsPager>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsText Title="Boletins" />
        <Styles>
            <CommandColumn Spacing="3px">
            </CommandColumn>
        </Styles>
    </dx:ASPxGridView>
    <cc1:FSqlDataSource ID="fsqlBoletins" runat="server"></cc1:FSqlDataSource>
    <dx:ASPxPanel ID="ASPxPanel2" runat="server" Width="100%" Height="30px">
        <Paddings Padding="5px" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div align="right">
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxPanel ID="ASPxPanel5" runat="server" Height="15px" Width="30px" BackColor="LightGreen">
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                        </dx:PanelContent>
                                    </PanelCollection>
                                    <Border BorderColor="Black" BorderWidth="1px" />
                                </dx:ASPxPanel>
                            </td>
                            <td>
                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel7" runat="server" Text="Aguardando análise de documentos">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxPanel ID="ASPxPanel3" runat="server" Height="15px" Width="30px" BackColor="#b3e5fc">
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                        </dx:PanelContent>
                                    </PanelCollection>
                                    <Border BorderColor="Black" BorderWidth="1px" />
                                </dx:ASPxPanel>
                            </td>
                            <td>
                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel5" runat="server" Text="Aguardando envio documentos">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxPanel ID="ASPxPanel4" runat="server" Height="15px" Width="30px" BackColor="#fff59d">
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                        </dx:PanelContent>
                                    </PanelCollection>
                                    <Border BorderColor="Black" BorderWidth="1px" />
                                </dx:ASPxPanel>
                            </td>
                            <td>
                                <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel6" runat="server" Text="Aguardando retificação documentos">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                    </table>
                </div>
            </dx:PanelContent>
        </PanelCollection>
        <Border BorderColor="Black" />
    </dx:ASPxPanel>
    <br />
    <dx:ASPxPopupControl ID="popupConfirmacaoAssumirAnalise" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" ClientInstanceName="popupConfirmacaoAssumirAnalise" ShowHeader="False" Width="400px">
        <ClientSideEvents Closing="function(s, e) {
                                                   hfIdAssumirAnalise.Clear();
                                               }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <div align="center">
                    <table>
                        <tr>
                            <td colspan="2">
                                <dx:ASPxLabel ID="ASPxLabel3" Font-Size="Medium" runat="server" Text="Deseja assumir esta análise de documentação?">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btConfirmar" runat="server" Text="Confirmar" AutoPostBack="false" Width="100px">
                                        <ClientSideEvents Click="function(s, e) {
                                                                                 callbackAssumirAnaliseDocumentacao.PerformCallback(hfIdAssumirAnalise.Get('idAnalise'));
                                                                             }" />
                                        <Image IconID="actions_apply_16x16">
                                        </Image>
                                    </dx:ASPxButton>
                                </div>
                            </td>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btCancelar" RenderMode="Link" runat="server" Text="Cancelar" AutoPostBack="false" Width="100px">
                                        <ClientSideEvents Click="function(s, e) {popupConfirmacaoAssumirAnalise.Hide();}" />
                                    </dx:ASPxButton>
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxCallback ID="callbackAssumirAnaliseDocumentacao" ClientInstanceName="callbackAssumirAnaliseDocumentacao" runat="server" OnCallback="callbackAssumirAnaliseDocumentacao_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
                                                         loadAssumindoAnalise.Show();
                                                     }"
            CallbackComplete="function(s, e) {
                                              popupConfirmacaoAssumirAnalise.Hide();
                                              loadAssumindoAnalise.Hide();
                                              MostrarAvisoPopup(e.result);
                                          }"
            EndCallback="function(s, e) {
                                             gvBoletins.PerformCallback('ATUALIZAR_GRID');
                                        }" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="loadAssumindoAnalise" ClientInstanceName="loadAssumindoAnalise" Modal="true" Text="Assumindo análise de documentação" runat="server"></dx:ASPxLoadingPanel>
    <dx:ASPxHiddenField ID="hfIdAssumirAnalise" ClientInstanceName="hfIdAssumirAnalise" runat="server"></dx:ASPxHiddenField>
    <dx:ASPxPopupControl ID="popupEnviarParaUsuario" ClientInstanceName="popupEnviarParaUsuario" runat="server" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" HeaderText="Enviar para usuário" Width="500px">
        <ClientSideEvents PopUp="function(s, e) {cbxUsuario.SetValue(null);}" />
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle Font-Size="20pt" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Usuário"></dx:ASPxLabel>
                        </td>
                        <td style="width: 100%">
                            <dx:ASPxComboBox ID="cbxUsuario" ClientInstanceName="cbxUsuario" ValueField="Id" TextField="Nome" ValueType="System.Int32" runat="server" Width="100%">
                                <ValidationSettings Display="Dynamic" ValidationGroup="envParaUsuario">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <table>
                                    <tr>
                                        <td style="width: 100px">
                                            <dx:ASPxButton ID="btConfirmarUsuario" AutoPostBack="false" runat="server" Text="Confirmar" ValidationGroup="envParaUsuario">
                                                <ClientSideEvents Click="function(s, e) {
                                                                                         if (ASPxClientEdit.ValidateGroup('envParaUsuario'))
                                                                                            callbackEnviarParaUsuario.PerformCallback(hfIdEnviarParaUsuario.Get('idBoletim'));
                                                                                     }" />
                                                <Image IconID="actions_apply_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>
                                        <td style="width: 100px">
                                            <dx:ASPxButton ID="btCancelarPopupUsuario" AutoPostBack="false" runat="server" Text="Cancelar" RenderMode="Link">
                                                <ClientSideEvents Click="function(s, e) {
                                                                                         popupEnviarParaUsuario.Hide();
                                                                                         hfIdEnviarParaUsuario.Clear();
                                                                                     }" />
                                            </dx:ASPxButton>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackEnviarParaUsuario" ClientInstanceName="callbackEnviarParaUsuario" runat="server" OnCallback="callbackEnviarParaUsuario_Callback">
                    <ClientSideEvents BeginCallback="function(s, e) {loadPanelEnvParaUsuario.Show();}"
                        EndCallback="function(s, e) {
                                                                     popupEnviarParaUsuario.Hide();
                                                                     loadPanelEnvParaUsuario.Hide();
                                                                     hfIdEnviarParaUsuario.Clear();
                                                                      gvBoletins.PerformCallback('ATUALIZAR_GRID');
                                                                 }"
                        CallbackComplete="function(s, e) {
                                                          if (e.result.contains('erro')) {
                                                              MostrarAvisoPopup('Ocorreu um erro ao tentar enviar a análise para outro usuário. Token: ' + e.result.split('|')[1]);
                                                          } else {
                                                              MostrarAvisoPopup(e.result);
                                                          }
                                                      }" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadPanelEnvParaUsuario" ClientInstanceName="loadPanelEnvParaUsuario" Modal="true" Text="Carregando..." runat="server"></dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxHiddenField ID="hfIdEnviarParaUsuario" ClientInstanceName="hfIdEnviarParaUsuario" runat="server"></dx:ASPxHiddenField>
    <dx:ASPxPopupControl ID="popupCancelarBicim" ClientInstanceName="popupCancelarBicim" Theme="MetropolisBlue" Width="500px" HeaderText="Cancelar BICIM" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" Modal="true" runat="server">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <%--O texto desta label é atribuido por JavaScript no momento do click do link no grid de boletins--%>
                            <dx:ASPxLabel ID="lblCancelamentoBicim" runat="server" Theme="MetropolisBlue" ClientInstanceName="lblCancelamentoBicim" Font-Bold="False" Font-Size="Medium" EncodeHtml="False"></dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Motivo do cancelamento" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Medium"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxMemo ID="memoMotivoCancelamento" ClientInstanceName="memoMotivoCancelamento" runat="server" Height="71px" Theme="MetropolisBlue" Width="495px"></dx:ASPxMemo>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="* Esta mensagem aparecerá para as contabilidades" Theme="MetropolisBlue" ForeColor="Aqua" Font-Bold="true" Font-Size="Medium"></dx:ASPxLabel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btConfirmarCancelamento" runat="server" Text="Confirmar" Theme="MetropolisBlue" Width="120px" AutoPostBack="False" Height="25px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 if (memoMotivoCancelamento.GetText() != '') {
                                                                     loadPanelCancelarBicim.Show();
                                                                     callbackCancelarBicim.PerformCallback(hfIdBoletimCancelar.Get('idBoletim'));
                                                                 } else {
                                                                     MostrarAvisoPopup('É necessário escrever um motivo para o cancelamento do BICIM.');
                                                                 }
                                                             }" />
                                    <Image IconID="content_checkbox_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btCancelarCancelamento" runat="server" Text="Cancelar" Theme="MetropolisBlue" Width="120px" AutoPostBack="False" Height="25px">
                                    <ClientSideEvents Click="function(s, e) {popupCancelarBicim.Hide();}" />
                                    <Image IconID="actions_close_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxHiddenField ID="hfIdBoletimCancelar" ClientInstanceName="hfIdBoletimCancelar" runat="server"></dx:ASPxHiddenField>
                <dx:ASPxCallback ID="callbackCancelarBicim" ClientInstanceName="callbackCancelarBicim" runat="server" OnCallback="callbackCancelarBicim_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                             gvBoletins.PerformCallback('ATUALIZAR_GRID');
                                                            loadPanelCancelarBicim.Hide();
                                                            MostrarAvisoPopup(e.result);
                                                            popupCancelarBicim.Hide();
                                                        }" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadPanelCancelarBicim" ClientInstanceName="loadPanelCancelarBicim" Modal="true" Text="Cancelando BICIM, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupVisualizarMotivCanc" Width="500px" Height="100px" ClientInstanceName="popupVisualizarMotivCanc" Modal="true" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" runat="server" HeaderText="Sobre o cancelamento">
        <HeaderStyle>
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxCallbackPanel ID="callbackVisualizarMotivoCancBicim" ClientInstanceName="callbackVisualizarMotivoCancBicim" LoadingPanelText="Carregando..." runat="server" Width="100%" OnCallback="callbackVisualizarMotivoCancBicim_Callback">
                    <ClientSideEvents EndCallback="function(s, e) { popupVisualizarMotivCanc.UpdatePosition(); }" />
                    <PanelCollection>
                        <dx:PanelContent>
                            <div align="left">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 160px">
                                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Font-Size="Small" Text="Usuário de cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblUsuarioCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel12" Font-Size="Small" runat="server" Text="Data do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblDataCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <dx:ASPxLabel ID="ASPxLabel14" Font-Size="Small" runat="server" Text="Motivo do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                            <br />
                                            <dx:ASPxLabel ID="lblMotivoCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDeletarBicim" ClientInstanceName="popupDeletarBicim" Theme="MetropolisBlue" HeaderText="Deletar BICIM" Modal="true" Width="350px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server">
        <ClientSideEvents PopUp="function(s, e) { EsconderFLoadingPanel(); }" />
        <HeaderStyle>
            <Paddings PaddingBottom="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <dx:ASPxLabel ID="ASPxLabel16" Theme="MetropolisBlue" Font-Size="Medium" Font-Bold="true" runat="server" Text="Deseja realmente deletar este BICIM?"></dx:ASPxLabel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton3" Theme="MetropolisBlue" runat="server" Text="Sim" AutoPostBack="false" Width="100px" ImageSpacing="5px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 MostrarFLoadingPanel();
                                                                 callbackDeletarBicim.PerformCallback(hfIdDeletarBicim.Get('idBoletim'));
                                                             }" />
                                    <Image IconID="actions_apply_16x16office2013">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton5" Theme="MetropolisBlue" runat="server" Text="Não" AutoPostBack="false" Width="100px" ImageSpacing="5px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 popupDeletarBicim.Hide();
                                                             }" />
                                    <Image IconID="actions_cancel_16x16office2013">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackDeletarBicim" ClientInstanceName="callbackDeletarBicim" runat="server" OnCallback="callbackDeletarBicim_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                            gvBoletins.PerformCallback('ATUALIZAR_GRID');
                                                            popupDeletarBicim.Hide();
                                                            EsconderFLoadingPanel();
                                                            var params = e.result.split(';');
                                                            ApresentarMensagemPopup(params[1], 'Deletar boletim', 400, params[0]);
                                                        }" />
                </dx:ASPxCallback>
                <dx:ASPxHiddenField ID="hfIdDeletarBicim" ClientInstanceName="hfIdDeletarBicim" runat="server"></dx:ASPxHiddenField>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <uc1:UCVisualizarIndeferimentosAnteriores runat="server" ID="UCVisualizarIndeferimentosAnteriores" />
</asp:Content>
