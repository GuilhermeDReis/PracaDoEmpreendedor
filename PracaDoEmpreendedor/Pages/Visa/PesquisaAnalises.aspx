<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PesquisaAnalises.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.Visa.PesquisaAnalises" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        #header {
            width: 95%;
            z-index: 1;
        }

        .dxEditors_edtRadioButtonUnchecked_MetropolisBlue {
            background-position: -180px -49px;
            width: 16px;
            height: 16px;
        }

        .dxichCellSys{
            width:16px;
        }

        body, form {
            padding: 0;
            margin: 0;
            overflow: hidden;
            min-height: 240px;
            min-width: 340px;
        }

        .title {
            float: left;
            padding: 1px 4px 2px;
            font-size: 2.2em;
        }

        .main-menu {
            float: right !important;
            margin: 8px 0 4px;
        }

        .grid,
        .grid .dxgvHSDC,
        .grid .dxgvCSD {
            border-left: 0 !important;
            border-right: 0 !important;
            border-bottom: 0 !important;
        }
    </style>
    <script type="text/javascript">
        function OnListBoxValueChanged() {
            sampleGrid.Refresh();
        }
        function UpdateGridHeight() {
            sampleGrid.SetHeight(0);
            var containerHeight = ASPxClientUtils.GetDocumentClientHeight();
            if (document.body.scrollHeight > containerHeight)
                containerHeight = document.body.scrollHeight;
            sampleGrid.SetHeight(containerHeight - topPanel.GetHeight() - employeeSelectorPanel.GetHeight());
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxCallbackPanel ID="cbpMenuLateral" runat="server" DefaultButton="btnPesquisar" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral" OnCallback="cbpMenuLateral_Callback">
        <ClientSideEvents Init="function(s, e) {
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="400px">
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem Caption="" ShowCaption="False">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="flFiltro_E2"  GroupName="TipoBusca" runat="server" Text="Processos com solicitação de análise de documentos em aberto" Checked="True">
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="" ShowCaption="False">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButton ID="rbEncerradas" ClientInstanceName="rbEncerradas" GroupName="TipoBusca" Text="Análises de documento encerradas" runat="server">
                                                        <ClientSideEvents ValueChanged="function(s, e) {
cbDataConcDe.SetEnabled(rbEncerradas.GetValue());
cbDataConcAte.SetEnabled(rbEncerradas.GetValue());
cbDataConcDe.SetValue(null);
cbDataConcAte.SetValue(null);
}"></ClientSideEvents>
                                                    </dx:ASPxRadioButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Processo">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="tbProcesso" runat="server" Width="100%">
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Atos">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTokenBox ID="tkAtos" runat="server" AllowCustomTokens="False" AllowMouseWheel="True" ClientInstanceName="tkAtos" ItemValueType="System.Int32" TextField="CodigoDesc" Theme="MetropolisBlue" Tokens="" ValueField="Id" Width="100%">
                                                    </dx:ASPxTokenBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                        <dx:LayoutGroup Caption="Data de conclus&#227;o" ColCount="2" VerticalAlign="NotSet" GroupBoxDecoration="Box">
                                            <Items>
                                                <dx:LayoutItem ShowCaption="True" Caption="De">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="cbDataConcDe" ClientEnabled="false" ValidationSettings-ValidationGroup="ValidationFilter" ValidationSettings-RequiredField-IsRequired="true" ClientInstanceName="cbDataConcDe" runat="server" Width="120px" Theme="MetropolisBlue" ValidationSettings-Display="Dynamic">
                                                                <CaptionSettings VerticalAlign="Middle" />
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem ShowCaption="True" Caption="At&#233;">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ClientInstanceName="cbDataConcAte" ClientEnabled="false" ID="cbDataConcAte" ValidationSettings-ValidationGroup="ValidationFilter" ValidationSettings-RequiredField-IsRequired="true" runat="server" Width="120px" Theme="MetropolisBlue" ValidationSettings-Display="Dynamic">
                                                                <CaptionSettings VerticalAlign="Middle" />
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                            </Items>
                                            <SettingsItems ShowCaption="False" />
                                        </dx:LayoutGroup>
                                        <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnPesquisar" runat="server" AutoPostBack="False" ClientInstanceName="btnPesquisar" Height="20px" Text="Pesquisar" Theme="MetropolisBlue" Width="30px">
                                                        <ClientSideEvents Click="function(s, e) {

                                                                cbpMenuLateral.Toggle(); 
	                                                            gvAnalises.PerformCallback();
                                                            
}" />
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                        <dx:NavBarGroup Text="Ações">
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>


    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" OnCallback="pnGrid_Callback" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Análises de documentação" Theme="MetropolisBlue">
                </dx:ASPxLabel>
                <dx:ASPxGridView ID="gvAnalises" ClientInstanceName="gvAnalises" runat="server" Theme="MetropolisBlue" Width="100%" KeyFieldName="Id" OnCustomUnboundColumnData="gvAnalises_CustomUnboundColumnData" OnHtmlRowPrepared="gvAnalises_HtmlRowPrepared" SettingsLoadingPanel-Text="Carregando análises de documentação..." SettingsPager-PageSize="20">
                    <SettingsPager PageSize="12"></SettingsPager>

                    <Settings ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" FilterRowMode="OnClick" />

                    <SettingsLoadingPanel Text="Carregando an&#225;lises de documenta&#231;&#227;o..."></SettingsLoadingPanel>
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" VisibleIndex="0" Width="80px">
                            <Settings AutoFilterCondition="Contains" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" FieldName="NomeRequerente" VisibleIndex="3">
                            <Settings AutoFilterCondition="Contains" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" VisibleIndex="4" Width="120px">
                            <Settings AutoFilterCondition="Contains" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de petição" FieldName="DataSolicitacao" VisibleIndex="7" Width="120px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" VisibleIndex="10" Width="35px" Name="Ação">
                            <Settings ShowFilterRowMenu="False" />
                            <DataItemTemplate>
                                <dx:ASPxButton RenderMode="Link" ID="bntVisualizar" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                                    <Image IconID="actions_show_16x16office2013" ToolTip="Visualizar processo">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="IdAnalise" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="IdProcesso" FieldName="IdProcesso" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="IdTipoProcesso" Visible="false" FieldName="IdTipoProcesso" VisibleIndex="13">
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataComboBoxColumn Caption="SegundaAnalise" Visible="false" FieldName="SegundaAnalise" VisibleIndex="14">
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Destacar" Visible="false" FieldName="Destacar" VisibleIndex="15">
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TipoProcesso" ShowInCustomizationForm="True" VisibleIndex="2">
                            <Settings AutoFilterCondition="Contains" />
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <br />
                <dx:ASPxPanel ID="ASPxPanel1" runat="server" Height="25px" Width="300px">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table style="margin: 1px;">
                                <tr>
                                    <td>
                                        <div style="width: 15px; height: 15px; background-color: rgb(250, 74, 74); border: 1px solid black;">
                                        </div>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Atos importantes"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <div style="margin-left: 5px; width: 15px; height: 15px; background-color: rgb(129, 193, 249); border: 1px solid black">
                                        </div>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Processos que voltaram"></dx:ASPxLabel>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                    <Border BorderColor="Black" BorderWidth="1px" />
                </dx:ASPxPanel>
                <dx:ASPxTimer ID="timerAtualiza" runat="server" ClientInstanceName="timerAtualiza" Interval="300000">
                    <ClientSideEvents Tick="function(s, e) {
		                                                            gvAnalises.PerformCallback();
}" />
                </dx:ASPxTimer>
                <br />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>

