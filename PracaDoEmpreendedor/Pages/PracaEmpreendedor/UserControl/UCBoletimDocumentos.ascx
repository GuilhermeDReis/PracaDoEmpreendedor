<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCBoletimDocumentos.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCBoletimDocumentos" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>






<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Documentos">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvDocumentos" OnHtmlRowPrepared="gvDocumentos_HtmlRowPrepared" runat="server" AutoGenerateColumns="False" DataSourceID="odsDocumentos" Width="100%" KeyFieldName="Id" OnCustomButtonCallback="gvDocumentos_CustomButtonCallback" OnCustomButtonInitialize="gvDocumentos_CustomButtonInitialize" ClientInstanceName="gvDocumentos" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="6" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="IdUltimoUpload" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Documento.Descricao" ShowInCustomizationForm="True" VisibleIndex="4" Caption="Documento">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="visualizar" Text="Visualizar">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="3" Width="120px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="parecer" Text="Informar parecer">
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Deferido" ShowInCustomizationForm="True" VisibleIndex="7" Width="200px">
                        <PropertiesComboBox Width="150px">
                            <Items>
                                <dx:ListEditItem Text="Aguardando envio" Value="1" />
                                <dx:ListEditItem Text="Aguardando análise" Value="2" />
                                <dx:ListEditItem Text="Deferido" Value="3" />
                                <dx:ListEditItem Text="Indeferido" Value="4" />
                            </Items>
                        </PropertiesComboBox>
                    </dx:GridViewDataComboBoxColumn>
                    <dx:GridViewDataMemoColumn FieldName="Observacao" Caption="Observação" VisibleIndex="8" UnboundType="String"></dx:GridViewDataMemoColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Documentos" />
                <ClientSideEvents CustomButtonClick="function(s,e){
                    if(e.buttonID == 'parecer') {
                        cpParecer.PerformCallback(e.visibleIndex);
                        popupParecer.Show();
                    } else {
                        e.processOnServer = true;
                    }
                }" />
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimDocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornarDocumentosBoletimOrdenadosDescricao" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimDocumentoBLL" UpdateMethod="Update" OnSelecting="odsDocumentos_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="idBoletim" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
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
                                            <dx:ListEditItem Text="Indeferido" Value="4" />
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
                                    <dx:ASPxButton AutoPostBack="false" ID="btGravar" UseSubmitBehavior="false" runat="server" Text="Gravar parecer" Height="30px" Width="150px" ValidationGroup="valParecer">
                                        <Image IconID="actions_apply_16x16">
                                        </Image>
                                        <ClientSideEvents Click="function(s,e){
                                            if (ASPxClientEdit.ValidateGroup('valParecer')) {
                                                MostrarFLoadingPanel();
                                                cbGravarParecer.PerformCallback();
                                            }
                                            }" />
                                    </dx:ASPxButton>
                                    &nbsp;&nbsp;
                        <dx:ASPxButton AutoPostBack="false" ID="btCancelar" UseSubmitBehavior="false" runat="server" Text="Cancelar" RenderMode="Link">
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
        EsconderFLoadingPanel();
        if (e.result == 'ok') {
            popupParecer.Hide();
            gvDocumentos.Refresh();
        } else {
            MostrarAvisoPopup(e.result);
        }
        }" />
</dx:ASPxCallback>
