<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorDocumentosRequeridos.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorDocumentosRequeridos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" HeaderText="Documentos requeridos BICIM" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxButton ID="btDocumentos" runat="server" Text="Documentos" Theme="MetropolisBlue" AutoPostBack="False">
                    <ClientSideEvents Click="function(s, e) {popupDocumentos.Show();}" />
                    <Image IconID="reports_groupheader_16x16">
                    </Image>
                </dx:ASPxButton>
                <br />
                <br />
                <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" ActiveTabIndex="0" Width="100%">
                    <TabPages>
                        <dx:TabPage Text="Documentos para emissão de alvarás">
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <dx:ASPxGridView ID="gridDocsRequeridos" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" DataSourceID="odsBcDocumentosRequeridos" Width="100%" OnRowInserting="gridDocsRequeridos_RowInserting" OnRowUpdating="gridDocsRequeridos_RowUpdating">
                                        <Columns>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                                            </dx:GridViewCommandColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="4">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataComboBoxColumn FieldName="Tipo" ShowInCustomizationForm="True" VisibleIndex="3" Width="150px">
                                                <PropertiesComboBox ValueType="System.Int32">
                                                    <Items>
                                                        <dx:ListEditItem Text="Solicitar" Value="1" />
                                                        <dx:ListEditItem Text="Não solicitar" Value="0" />
                                                    </Items>
                                                </PropertiesComboBox>
                                            </dx:GridViewDataComboBoxColumn>
                                            <dx:GridViewDataComboBoxColumn Caption="Documento" FieldName="Documento.Id" ShowInCustomizationForm="True" VisibleIndex="2">
                                                <PropertiesComboBox DataSourceID="odsVsDocumentos" TextField="Descricao" ValueField="Id" ValueType="System.Int32" DropDownRows="5" DropDownStyle="DropDown" DropDownWidth="250px" IncrementalFilteringMode="Contains" PopupVerticalAlign="Above" Width="250px">
                                                    <ItemStyle Wrap="True" />
                                                </PropertiesComboBox>
                                                <EditCellStyle Wrap="True">
                                                </EditCellStyle>
                                                <CellStyle Wrap="True">
                                                </CellStyle>
                                            </dx:GridViewDataComboBoxColumn>
                                        </Columns>
                                        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <Settings ShowTitlePanel="True" />
                                        <SettingsText ConfirmDelete="Deseja tirar este documento da lista dos requeridos?" Title="Documentos requeridos para emissão de alvarás" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                    </dx:ASPxGridView>
                                    <asp:ObjectDataSource ID="odsBcDocumentosRequeridos" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcDocumentoRequeridoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaDocumentosRequeridosParaBoletim" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcDocumentoRequeridoBLL" UpdateMethod="Update">
                                    </asp:ObjectDataSource>
                                    <asp:ObjectDataSource ID="odsVsDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTodosDocumentosPorAplicacao" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" UpdateMethod="Update">
                                        <SelectParameters>
                                            <asp:Parameter DefaultValue="1" Name="idAplicacao" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Documentos para boletim de baixa retroativa">
                            <ContentCollection>
                                <dx:ContentControl runat="server">
                                    <dx:ASPxGridView ID="gridBoletinsBaixa" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" DataSourceID="odsDocumentosRequeridosBaixa" Width="100%" OnRowInserting="gridBoletinsBaixa_RowInserting" OnRowUpdating="gridBoletinsBaixa_RowUpdating">
                                        <Columns>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                                            </dx:GridViewCommandColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="4">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataComboBoxColumn Caption="Documento" FieldName="Documento.Id" ShowInCustomizationForm="True" VisibleIndex="2">
                                                <PropertiesComboBox DataSourceID="odsVsDocumentos2" TextField="Descricao" ValueField="Id" ValueType="System.Int32" DropDownRows="5" DropDownStyle="DropDown" DropDownWidth="250px" IncrementalFilteringMode="Contains" PopupVerticalAlign="Above" Width="250px">
                                                    <ItemStyle Wrap="True" />
                                                </PropertiesComboBox>
                                                <EditCellStyle Wrap="True">
                                                </EditCellStyle>
                                                <CellStyle Wrap="True">
                                                </CellStyle>
                                            </dx:GridViewDataComboBoxColumn>
                                        </Columns>
                                        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <Settings ShowTitlePanel="True" />
                                        <SettingsText ConfirmDelete="Deseja tirar este documento da lista dos requeridos?" Title="Documentos requeridos para boletim de baixa retroativa" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                    </dx:ASPxGridView>
                                    <asp:ObjectDataSource ID="odsDocumentosRequeridosBaixa" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcDocumentoRequeridoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaDocumentosRequeridosParaBoletimBaixa" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcDocumentoRequeridoBLL" UpdateMethod="Update">
                                    </asp:ObjectDataSource>
                                    <asp:ObjectDataSource ID="odsVsDocumentos2" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTodosDocumentosPorAplicacao" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" UpdateMethod="Update">
                                        <SelectParameters>
                                            <asp:Parameter DefaultValue="1" Name="idAplicacao" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                    </TabPages>
                </dx:ASPxPageControl>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxPopupControl ID="popupDocumentos" runat="server" ClientInstanceName="popupDocumentos" HeaderText="Documentos" LoadingPanelDelay="100" LoadingPanelText="Carregando&amp;hellip;" Width="700px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue">
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle Font-Size="19pt">
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridDocumentos" runat="server" ClientInstanceName="gridDocumentos" Width="100%" AutoGenerateColumns="False" DataSourceID="odsDocumentosPopup" KeyFieldName="Id" Theme="MetropolisBlue" OnRowInserting="gridDocumentos_RowInserting" OnRowUpdating="gridDocumentos_RowUpdating">
                    <Columns>
                        <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Documentos" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsDocumentosPopup" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTodosDocumentosPorAplicacao" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="1" Name="idAplicacao" Type="Int32"></asp:Parameter>
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
</asp:Content>
