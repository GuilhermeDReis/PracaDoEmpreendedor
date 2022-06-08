<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCDocumentos.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCDocumentos" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCUploadDocs.ascx" TagPrefix="uc1" TagName="UCUpload" %>


<!-- CSS -->
<style rel="stylesheet" type="text/css">
    .tudo {
        display: table;
        width: 100%;
        background-color: transparent;
        /*background-color: #808080;*/
    }

    .rpEsquerda {
        float: left;
        width: 200px;
        /*margin-right:30px;*/
        background-color: transparent;
        /*background-color: #b6ff00;*/
    }

    .rpDireita {
        width: 80%;
        margin-left: 0px;
        float: left;
        background-color: transparent;
        /*background-color: #00ffff;*/
    }

    .btDireita {
        float: right;
        /*background-color: #00ffff;*/
    }
</style>

<script type="text/javascript">
   
    function Mudarestado(el) {
        var display = document.getElementById(el).style.display;
        if (display == "none")
            document.getElementById(el).style.display = 'block';
        else
            document.getElementById(el).style.display = 'none';
    }

</script>
<dx:ASPxRoundPanel ID="rpAjustesDocumentacao" runat="server" ShowCollapseButton="true" Width="100%" HeaderText="Ajustes Documentação" AllowCollapsingByHeaderClick="True" Theme="MetropolisBlue" Collapsed="True">
    <HeaderStyle>
        <Paddings PaddingBottom="15px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">

            <!-- HTML -->
            <div class="tudo">
                <div class="rpEsquerda" id="deferirDocumentoFisico">
                    <dx:ASPxButton AutoPostBack="false" ID="btDeferirDocumentoFisico" ClientInstanceName ="btDeferirDocumentoFisico" runat="server" Text="Deferir Documentação física" RenderMode="Button">
                        <ClientSideEvents Click="function(s,e){popupParecer.Hide();}" />
                    </dx:ASPxButton>
                </div>

                <div class="rpDireita">
                    <uc1:UCUpload runat="server" ID="UCUpload" />
                </div>
            </div>

        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<br />

<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Documentos" Theme="MetropolisBlue">
    <HeaderStyle>
        <Paddings PaddingBottom="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvDocumentos" OnHtmlRowPrepared="gvDocumentos_HtmlRowPrepared" runat="server" AutoGenerateColumns="False" DataSourceID="odsDocumentos" Width="100%" OnCustomButtonCallback="gvDocumentos_CustomButtonCallback" OnCustomButtonInitialize="gvDocumentos_CustomButtonInitialize" ClientInstanceName="gvDocumentos" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="IdArquivo" ShowInCustomizationForm="True" VisibleIndex="5" Visible="False">
                    </dx:GridViewDataTextColumn>
                    
                    <dx:GridViewDataDateColumn FieldName="DataEnvio" Width="75px" ShowInCustomizationForm="True" VisibleIndex="8">
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                     <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="7" Width="100px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="pareceres" Text="pareceres">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                    <%-- <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>--%>
                    <%--  <dx:GridViewDataTextColumn FieldName="DeferidoStr" Caption="Situação" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="4">
                    </dx:GridViewDataTextColumn>--%>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="9" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="0" Width="100px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="visualizar" Text="Visualizar">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                    <%--   <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="1" Width="120px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="parecer" Text="Informar parecer">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>--%>
                    <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Deferido" ShowInCustomizationForm="True" VisibleIndex="3" Width="200px">
                        <PropertiesComboBox Width="150px">
                            <Items>
                                <dx:ListEditItem Text="Aguardando envio" Value="1" />
                                <dx:ListEditItem Text="Aguardando análise" Value="2" />
                                <dx:ListEditItem Text="Deferido" Value="3" />
                                <dx:ListEditItem Text="Indeferido" Value="4" />
                            </Items>
                        </PropertiesComboBox>
                    </dx:GridViewDataComboBoxColumn>
                    <dx:GridViewDataTextColumn FieldName="BoletimDocumento.Documento" ShowInCustomizationForm="True" Width="220px" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Documentos" />
                <ClientSideEvents CustomButtonClick="function(s,e){
                     if(e.buttonID == 'pareceres') {
                        cpExibePareceres.PerformCallback(e.visibleIndex);
                        popupExibePareceres.Show();
                    }

                    if(e.buttonID == 'parecer') {
                        cpParecer.PerformCallback(e.visibleIndex);
                        popupParecer.Show();
                    } else {
                        e.processOnServer = true;
                    }
                }" />
            </dx:ASPxGridView>

            <asp:ObjectDataSource ID="odsDocumentos" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornarDocumentosParaAnalise" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimDocumentoUploadBLL" OnSelecting="odsDocumentos_Selecting" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimDocumentoUploadCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idBoletim" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>

        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>


<dx:ASPxPopupControl ID="popupExibePareceres" ClientInstanceName="popupExibePareceres" runat="server" HeaderText="Pareceres da análise" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="800px">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cpExibePareceres" ClientInstanceName="cpExibePareceres" OnCallback="cpExibePareceres_Callback" runat="server" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table style="width: 100%">
                           <%-- <tr>
                                <td style="width: 70px">
                                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Documento">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Situação">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxRadioButtonList ID="ASPxRadioButtonList2" runat="server" ValueType="System.String" ItemSpacing="30px" RepeatDirection="Horizontal">

                                        <Items>
                                            <dx:ListEditItem Text="Deferido" Value="3" />
                                            <dx:ListEditItem Text="Pendente" Value="4" />
                                        </Items>
                                        <ValidationSettings Display="Dynamic" ValidationGroup="valParecer">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>

                                    </dx:ASPxRadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Parecer">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxMemo ID="ASPxMemo1" runat="server" Rows="10" Width="100%"></dx:ASPxMemo>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <dx:ASPxButton AutoPostBack="false" ID="ASPxButton1" runat="server" Text="Gravar parecer" Height="30px" Width="150px" ValidationGroup="valParecer">
                                        <Image IconID="actions_apply_16x16">
                                        </Image>
                                        <ClientSideEvents Click="function(s,e){
                                            if (ASPxClientEdit.ValidateGroup('valParecer')) {
                                                cbGravarParecer.PerformCallback();
                                            }
                                            }" />
                                    </dx:ASPxButton>
                                    &nbsp;&nbsp;
                                    <dx:ASPxButton AutoPostBack="false" ID="ASPxButton2" runat="server" Text="Cancelar" RenderMode="Link">
                                        <ClientSideEvents Click="function(s,e){popupParecer.Hide();}" />
                                    </dx:ASPxButton>
                                </td>
                            </tr>--%>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

<dx:ASPxPopupControl ID="popupParecer" ClientInstanceName="popupParecer" runat="server" HeaderText="Parecer" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="800px">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cpParecer" ClientInstanceName="cpParecer" OnCallback="cpParecer_Callback" runat="server" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table style="width: 100%">
                            <tr>
                                <td style="width: 70px">
                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Documento">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxLabel ID="labelDocumento" runat="server" Text="">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Situação">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxRadioButtonList ID="ASPxRadioButtonList1" runat="server" ValueType="System.String" ItemSpacing="30px" RepeatDirection="Horizontal">

                                        <Items>
                                            <dx:ListEditItem Text="Deferido" Value="3" />
                                            <dx:ListEditItem Text="Pendente" Value="4" />
                                        </Items>
                                        <ValidationSettings Display="Dynamic" ValidationGroup="valParecer">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>

                                    </dx:ASPxRadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top">
                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Parecer">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxMemo ID="memoParecer" runat="server" Rows="10" Width="100%"></dx:ASPxMemo>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center">
                                    <dx:ASPxButton AutoPostBack="false" ID="btGravar" runat="server" Text="Gravar parecer" Height="30px" Width="150px" ValidationGroup="valParecer">
                                        <Image IconID="actions_apply_16x16">
                                        </Image>
                                        <ClientSideEvents Click="function(s,e){
                                            if (ASPxClientEdit.ValidateGroup('valParecer')) {
                                                cbGravarParecer.PerformCallback();
                                            }
                                            }" />
                                    </dx:ASPxButton>
                                    &nbsp;&nbsp;
                                    <dx:ASPxButton AutoPostBack="false" ID="btCancelar" runat="server" Text="Cancelar" RenderMode="Link">
                                        <ClientSideEvents Click="function(s,e){popupParecer.Hide();}" />
                                    </dx:ASPxButton>
                                </td>
                            </tr>
                        </table>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

<dx:ASPxCallback ID="cbGravarParecer" ClientInstanceName="cbGravarParecer" OnCallback="cbGravarParecer_Callback" runat="server">
    <ClientSideEvents CallbackComplete="function(s,e){
        if (e.result == 'ok') {
            popupParecer.Hide();
            gvDocumentos.Refresh();
        } else {
            MostrarAvisoPopup(e.result);
        }
        }" />
</dx:ASPxCallback>
