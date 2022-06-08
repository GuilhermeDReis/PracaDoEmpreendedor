<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCEncerrarAnalise.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCEncerrarAnalise" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<div align="right">
    <dx:ASPxButton ID="btAbrirPopupEncerrarAnalise" runat="server" Text="Encerra análise da baixa" AutoPostBack="False" Height="25px" Width="175px">
        <ClientSideEvents Click="function(s, e) { 
                //cbVerifcarPodeEncerar.PerformCallback(); <%--Desligado esta verificaçao pois Preferiram nao fazer análise individual dos documentos--%>
                 popupEncerrarAnalise.Show();
            }" />
        <Image IconID="actions_apply_16x16">
        </Image>
    </dx:ASPxButton>

    <%--Desligado esta verificaçao pois Preferiram nao fazer análise individual dos documentos--%>
   <%-- <dx:ASPxCallback ID="cbVerifcarPodeEncerar" runat="server" ClientInstanceName="cbVerifcarPodeEncerar" OnCallback="cbVerifcarPodeEncerar_Callback">
        <ClientSideEvents CallbackComplete="function(s,e){
        memoParecer.SetText('');
        if (e.result == 'analise') {
            MostrarAvisoPopup('Existem documentos aguardando análise!');
        } else {
            popupEncerrarAnalise.Show();
        }
    }" />
    </dx:ASPxCallback>--%>

</div>
<dx:ASPxPopupControl ID="popupEncerrarAnalise" ClientInstanceName="popupEncerrarAnalise" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" HeaderText="Parecer final" Width="600px" PopupVerticalOffset="-100">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table style="width: 100%">
                <tr>
                    <td style="width: 45px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Situação"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxRadioButtonList ID="rbListSituacao" ClientInstanceName="rbListSituacao" runat="server" SelectedIndex="0" RepeatDirection="Horizontal" RepeatLayout="OrderedList">
                            <ClientSideEvents ValueChanged="function(s, e) {
                                                                panelSolicitarDocumentos.SetVisible(s.GetValue() == 'indeferir');
                                                            }" />
                            <Items>
                                <dx:ListEditItem Text="Deferido" Value="deferir" />
                                <dx:ListEditItem Text="Pendências" Value="indeferir" />
                            </Items>
                        </dx:ASPxRadioButtonList>

                        <%--   <dx:ASPxButton ID="btTramitarDa" ClientInstanceName="btTramitarDa" runat="server" AutoPostBack="false" Text="Tramitar DA" Height="25px">
                            <ClientSideEvents Click="function(s, e) {
                                                if (rbListSituacao.GetValue() == 'indeferir') {
                                                    e.processOnServer = true;
                                                 alert('tramitarDA');   
                                                } else {
                                                    e.processOnServer = false;
                                    alert('tramitarDA');   
                                                }
                                            }" />
                            <Image IconID="actions_apply_16x16">
                            </Image>
                        </dx:ASPxButton>

                         <dx:ASPxButton ID="btTramitarEF" ClientInstanceName="btTramitarEF" runat="server" AutoPostBack="false" Text="Tramitar DA" Height="25px">
                            <ClientSideEvents Click="function(s, e) {
                                                if (rbListSituacao.GetValue() == 'indeferir') {
                                                    e.processOnServer = true;
                                                 alert('tramitarEF');   
                                                } else {
                                                    e.processOnServer = false;
                                    alert('tramitarEF');   
                                                }
                                            }" />
                            <Image IconID="actions_apply_16x16">
                            </Image>
                        </dx:ASPxButton>--%>

                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Parecer"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxMemo ID="memoParecer" ClientInstanceName="memoParecer" runat="server" Height="71px" Width="100%"></dx:ASPxMemo>
                    </td>
                </tr>
            </table>
            <dx:ASPxPanel ID="panelSolicitarDocumentos" ClientInstanceName="panelSolicitarDocumentos" runat="server" Width="100%" ClientVisible="false">
                <PanelCollection>
                    <dx:PanelContent>

                     <%--   <br />
                        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="false" Width="100%" HeaderText="Solicitar documentos">
                            <ContentPaddings PaddingLeft="5px" PaddingRight="5px" />
                            <HeaderStyle Font-Size="12pt">
                                <Paddings PaddingBottom="0px" PaddingLeft="5px" />
                            </HeaderStyle>
                            <PanelCollection>
                                <dx:PanelContent>
                                    <dx:ASPxGridView ID="gridDocumentosSolicitados" KeyFieldName="Id" ClientInstanceName="gridDocumentosSolicitados" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="odsDocumentos" OnCustomCallback="gridDocumentosSolicitados_CustomCallback">
                                        <SettingsText EmptyDataRow="Nenhum documento solicitado" />
                                        <Columns>
                                            <dx:GridViewDataTextColumn FieldName="IdUltimoUpload" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="DeferidoStr" ReadOnly="True" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="3">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Documentos solicitados" FieldName="Documento.Descricao" ShowInCustomizationForm="True" VisibleIndex="5">
                                                <EditFormSettings Visible="False" />
                                                <HeaderStyle Font-Bold="True"></HeaderStyle>
                                            </dx:GridViewDataTextColumn>
                                        </Columns>
                                    </dx:ASPxGridView>
                                    <br />
                                    <div style="float: right">
                                        <dx:ASPxButton ID="btAdicionarNovosDocumentos" runat="server" Text="Solicitar novo documento" AutoPostBack="False" Height="25px">
                                            <ClientSideEvents Click="function(s, e) { popupNovosDocumentos.Show(); }" />
                                            <Image IconID="actions_addfile_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                    <asp:ObjectDataSource ID="odsDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimDocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsDocumentos_Selecting" SelectMethod="RetornarDocumentosBoletimOrdenadosDescricao" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimDocumentoBLL" UpdateMethod="Update">
                                        <SelectParameters>
                                            <asp:Parameter Name="idBoletim" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxRoundPanel>
                        <br />--%>

                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
            <div align="center">
                <table>
                    <tr><td>
                        <dx:ASPxCheckBox ID="cbEnviaEmail" ClientInstanceName="cbEnviaEmail" Text="Enviar e-mail?" runat="server" CheckState="Checked">
                            </dx:ASPxCheckBox>
                        </td></tr>
                    <tr>
                        <td>
                            
                            <dx:ASPxButton ID="btAbrirEncerrandoAnalise" ClientInstanceName="btAbrirEncerrandoAnalise" runat="server" AutoPostBack="false" Text="Encerrar análise" Height="25px" OnClick="btAbrirPopupEncerrarAnalise2_Click">
                                <ClientSideEvents Click="function(s, e) {
                                                if (rbListSituacao.GetValue() == 'indeferir') {
                                                    e.processOnServer = true;
                                                    loadPanelEncerrarAnalise.Show();
                                                } else {
                                                    e.processOnServer = false;
                                                    popupEncerrarDeferindo.Show();
                                                }
                                            }" />
                                <Image IconID="actions_apply_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                        <td>&nbsp
                        </td>
                        <td>
                            <dx:ASPxButton ID="btCancelarPopupEncerrarAnalise" AutoPostBack="false" RenderMode="Link" runat="server" Text="Cancelar">
                                <ClientSideEvents Click="function(s, e) { popupEncerrarAnalise.Hide(); }" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl ID="popupNovosDocumentos" runat="server" ClientInstanceName="popupNovosDocumentos" HeaderText="Adicionar novos documentos" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxGridView ID="gridAdicionarNovosDocs" KeyFieldName="Id" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="odsVsDocumentos">
                <SettingsPager PageSize="5">
                </SettingsPager>
                <Settings ShowFilterRow="True" ShowTitlePanel="True" />
                <SettingsText Title="Documentos" />
                <Columns>
                    <dx:GridViewCommandColumn SelectAllCheckboxMode="Page" ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="30px">
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn FieldName="TamanhoMaximoUpload" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="TamanhoMaximoUploadBytes" ReadOnly="True" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="Fisico" ShowInCustomizationForm="True" Visible="False" VisibleIndex="3">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Aplicacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="4">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="5">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <br />
            <div style="float: right">
                <dx:ASPxButton ID="btCadastrarDocumentos" runat="server" Text="Adicionar selecionado(s)" AutoPostBack="False" Height="25px">
                    <ClientSideEvents Click="function(s, e) {
    loadAdicionarDocumentos.Show();
	callbackCadastrarNovosDocs.PerformCallback();
}" />
                    <Image IconID="actions_add_16x16">
                    </Image>
                </dx:ASPxButton>
            </div>
            <asp:ObjectDataSource ID="odsVsDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTodosDocumentosPorAplicacao" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="1" Name="idAplicacao" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <dx:ASPxCallback ID="callbackCadastrarNovosDocs" runat="server" ClientInstanceName="callbackCadastrarNovosDocs" OnCallback="callbackCadastrarNovosDocs_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
                                                        loadAdicionarDocumentos.Hide();
                                                        if (e.result == 'ok') {
                                                            popupNovosDocumentos.Hide();
                                                            gridDocumentosSolicitados.PerformCallback();
                                                        }
                                                    }" />
            </dx:ASPxCallback>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl ID="popupEncerrarDeferindo" HeaderText="Informações complementares" ClientInstanceName="popupEncerrarDeferindo" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" Width="600px">
    <ContentCollection>
        <dx:PopupControlContentControl>

            <table style="width: 100%">

                <tr>
                    <td>
                        <div align="Center">
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data de encerramento"></dx:ASPxLabel>
                        </div>
                    </td>
                </tr>
                <tr>
                    
                    <td>
                        <div align="Center">
                            <dx:ASPxDateEdit ID="dateEditDataEncerramento" runat="server" Width="75%">
                                <ValidationSettings Display="Dynamic" ValidationGroup="grInformacoesComplementares">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxDateEdit>
                        </div>
                    </td>
                </tr>

            </table>


            <table style="width: 100%">

                <tr>

                    <td>
                        <div align="right">
                            <dx:ASPxButton ID="btEncerrarAnaliseDeferindo" AutoPostBack="false" runat="server" Text="Encerrar análise da baixa" Height="25px" OnClick="btEncerrarAnaliseDeferindo_Click">
                                <ClientSideEvents
                                    Click="function(s, e) {
                                                            if (ASPxClientEdit.ValidateGroup('grInformacoesComplementares')) {
                                                                e.processOnServer = true;   
                                                                loadPanelEncerrarAnalise.Show();
                                                            } else {
                                                                e.processOnServer = false;
                                                                MostrarAvisoPopupBarra('Favor preencher todos os dados necessários', '#FF0000', 'white', 3000);
                                                            }
                                                        }" />
                                <Image IconID="actions_apply_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </div>
                    </td>

                    <td>
                        <div align="center">
                            <dx:ASPxButton ID="bttramitarDA" ClientInstanceName="bttramitarDA" AutoPostBack="false" runat="server" Text="Tramitar para DA" Height="25px" OnClick="bttramitarDA_Click">
                                <ClientSideEvents Click="function(s, e) {
                                                            if (ASPxClientEdit.ValidateGroup('grInformacoesComplementares')) {
                                                                e.processOnServer = true;   
                                                                loadPanelEncerrarAnalise.Show();
                                                            } else {
                                                                e.processOnServer = false;
                                                                MostrarAvisoPopupBarra('Favor preencher todos os dados necessários', '#FF0000', 'white', 3000);
                                                            }
                                                        }" />
                                <Image IconID="actions_apply_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </div>
                    </td>

                    <td>
                        <div align="left">
                            <dx:ASPxButton ID="bttramitarEF" ClientInstanceName="bttramitarEF" AutoPostBack="false" runat="server" Text="Tramitar para EF" Height="25px" OnClick="bttramitarEF_Click">
                                <ClientSideEvents Click="function(s, e) {
                                                            if (ASPxClientEdit.ValidateGroup('grInformacoesComplementares')) {
                                                                e.processOnServer = true;   
                                                                loadPanelEncerrarAnalise.Show();
                                                            } else {
                                                                e.processOnServer = false;
                                                                MostrarAvisoPopupBarra('Favor preencher todos os dados necessários', '#FF0000', 'white', 3000);
                                                            }
                                                        }" />
                                <Image IconID="actions_apply_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </div>
                    </td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="odsMotivoEncerramento" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaSituacaoMotivoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaSituacaoMotivoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String"></asp:Parameter>
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxLoadingPanel ID="loadAdicionarDocumentos" ClientInstanceName="loadAdicionarDocumentos" Modal="true" Text="Cadastrando novos documentos para boletim, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
<dx:ASPxLoadingPanel ID="loadPanelEncerrarAnalise" ClientInstanceName="loadPanelEncerrarAnalise" Modal="true" Text="Encerrando análise, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
