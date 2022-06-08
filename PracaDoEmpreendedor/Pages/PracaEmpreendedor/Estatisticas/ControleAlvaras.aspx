<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ControleAlvaras.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.Estatisticas.ControleAlvaras" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc2" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.XtraCharts.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraCharts.Web" TagPrefix="dxchartsui" %>
<%@ Register Assembly="DevExpress.XtraCharts.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraCharts" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function RetornarTamanhoTela() {
            var body = document.body, html = document.documentElement;
            var height = Math.max(body.scrollHeight, body.offsetHeight,
                                   html.clientHeight, html.scrollHeight, html.offsetHeight);
            return '' + (document.body.offsetWidth - 40) + ';' + 500;
        }

        function rdbFiltroOnSelectChanged(selectedItem) {
            escondeCamposData();
            escondeComboAnual();
            cbBicim.SetChecked(false);
            cbxTipoServico.SetVisible(false);

            if (selectedItem.value == 0)
                monstraCamposData();
            else
                monstraComboAnual();
        }

        function monstraComboAnual() {
            seAnos.SetVisible(true);
        }

        function escondeComboAnual() {
            seAnos.SetVisible(false);
        }

        function monstraCamposData() {
            dtInicio.SetVisible(true);
            dtFinal.SetVisible(true);
        }

        function escondeCamposData() {
            dtInicio.SetVisible(false);
            dtFinal.SetVisible(false);
        }

        function getFirstDayOfCurrentMonth() {
            var date = new Date();
            return new Date(date.getFullYear(), date.getMonth(), 1);
        }

        function getLastDayOfCurrentMonth() {
            var date = new Date();
            return new Date(date.getFullYear(), date.getMonth() + 1, 0);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" DefaultButton="btnPesquisa" runat="server" HeaderText="Filtros" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxRadioButtonList ID="rdbFiltro" ClientInstanceName="rdbFiltro" SelectedIndex="0" runat="server">
                                <ClientSideEvents SelectedIndexChanged="function(s,e){ rdbFiltroOnSelectChanged(s.GetSelectedItem()); }"
                                    Init="function(s,e){escondeComboAnual();}"></ClientSideEvents>
                                <Items>
                                    <dx:ListEditItem Selected="True" Text="Mensal" Value="0" />
                                    <dx:ListEditItem Text="Anual" Value="1" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                        </td>
                        <td>
                            <dx:ASPxSpinEdit ID="seAnos" runat="server" Caption="Ano" ClientInstanceName="seAnos" Number="0" OnLoad="seAnos_Load"
                                Theme="MetropolisBlue" Width="200px">
                                <CaptionSettings HorizontalAlign="Center" VerticalAlign="Middle" />
                            </dx:ASPxSpinEdit>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtInicio" ClientInstanceName="dtInicio" Caption="Data inicial" runat="server" Width="200px">
                                <ClientSideEvents Init="function(s,e){s.SetDate(getFirstDayOfCurrentMonth());}"></ClientSideEvents>
                                <TimeSectionProperties>
                                    <TimeEditProperties EditFormatString="dd/MM/yyyy" />
                                </TimeSectionProperties>
                            </dx:ASPxDateEdit>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtFinal" ClientInstanceName="dtFinal" runat="server" Caption="Data final" Width="200px">
                                <ClientSideEvents Init="function(s,e){s.SetDate(getLastDayOfCurrentMonth());}"></ClientSideEvents>
                                <TimeSectionProperties>
                                    <TimeEditProperties EditFormatString="dd/MM/yyyy" />
                                </TimeSectionProperties>
                            </dx:ASPxDateEdit>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxRadioButtonList ID="rdbListTipoEmpresa" runat="server" ValueType="System.String" ItemSpacing="10px" RepeatDirection="Horizontal" Width="360px">
                                <Items>
                                    <dx:ListEditItem Text="Todas" Value="0" Selected="true" />
                                    <dx:ListEditItem Text="Apenas ME" Value="1" />
                                    <dx:ListEditItem Text="Apenas MEI" Value="2" />
                                    <dx:ListEditItem Text="Outras" Value="3" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxCheckBox ID="cbBicim" runat="server" ClientInstanceName="cbBicim" Text="Somente Alvarás emitidos pelo BICIM Online">
                                <ClientSideEvents CheckedChanged="function(s,e){cbxTipoServico.SetVisible(s.GetChecked());cbxTipoServico.SetSelectedIndex(0);}"
                                    Init="function(s,e){cbxTipoServico.SetVisible(false);}" />
                            </dx:ASPxCheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxComboBox ID="cbxTipoServico" ClientInstanceName="cbxTipoServico" Caption="Tipo de serviço" runat="server" Width="200px"
                                Theme="MetropolisBlue" ValueType="System.Int32" DropDownWidth="200px" SelectedIndex="0" DropDownRows="9">
                                <Items>
                                    <dx:ListEditItem Text="Todos" Value="0" />
                                    <dx:ListEditItem Text="Inclusão" Value="1" />
                                    <dx:ListEditItem Text="Alteração de endereço e atividade" Value="4" />
                                    <dx:ListEditItem Text="Alteração de razão social e sócios" Value="5" />
                                    <dx:ListEditItem Text="Reativação" Value="6" />
                                    <dx:ListEditItem Text="Baixa normal" Value="7" />
                                    <dx:ListEditItem Text="Baixa retroativa" Value="8" />
                                </Items>
                                <ClearButton DisplayMode="Never">
                                </ClearButton>
                            </dx:ASPxComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnPesquisa" runat="server" Text="Pesquisar" Theme="MetropolisBlue" AutoPostBack="False" UseSubmitBehavior="False"
                                ClientInstanceName="btnPesquisa">
                                <ClientSideEvents Click="function(s, e) {gfControle.PerformCallback(RetornarTamanhoTela());}" />
                                <Image IconID="zoom_zoom_16x16gray">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <div align="right">
                    <dx:ASPxButton ID="btnExportar" runat="server" EnableTheming="True" Text="Exportar o gráfico" Theme="MetropolisBlue"
                        UseSubmitBehavior="False" OnClick="btnExportar_Click">
                        <Image IconID="export_export_16x16office2013">
                        </Image>
                    </dx:ASPxButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dxchartsui:WebChartControl ID="gfControle" runat="server" CrosshairEnabled="True" Height="350px" Width="1000px" ClientInstanceName="gfControle"
        OnCustomCallback="gfControle_CustomCallback">
        <BorderOptions Visibility="False" />
        <DiagramSerializable>
            <cc1:XYDiagram>
                <axisx visibleinpanesserializable="-1">
                </axisx>
                <axisy visibleinpanesserializable="-1">
                </axisy>
            </cc1:XYDiagram>
        </DiagramSerializable>
        <Legend Font="Arial, 8.25pt" UseCheckBoxes="True"></Legend>
        <AnnotationRepository>
            <cc1:TextAnnotation Name="Annotation 1" BackColor="White" ConnectorStyle="None" Font="Tahoma, 8pt, style=Bold" ShapeKind="Rectangle" TextColor="12, 12, 12">
                <border visibility="False" />
                <anchorpointserializable>
                    <cc1:ChartAnchorPoint X="73" Y="101" />
                </anchorpointserializable>
                <shapepositionserializable>
                    <cc1:FreePosition DockCorner="RightBottom">
                    </cc1:FreePosition>
                </shapepositionserializable>
            </cc1:TextAnnotation>
        </AnnotationRepository>
        <SeriesSerializable>
            <cc1:Series LabelsVisibility="True" Name="Emitidos">
                <points>
                    <cc1:SeriesPoint ArgumentSerializable="Indústria" Values="4.6">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Comércio" Values="3.9">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Prestadora de serviço" Values="1.8">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Bancos" Values="2">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Sociedade de profissionais" Values="4">
                    </cc1:SeriesPoint>
                </points>
                <viewserializable>
                    <cc1:SideBySideBarSeriesView>
                        <border thickness="2" />
                    </cc1:SideBySideBarSeriesView>
                </viewserializable>
                <labelserializable>
                    <cc1:SideBySideBarSeriesLabel Font="Arial, 8.25pt" TextColor="255, 255, 255">
                        <border visibility="False" />
                        <fillstyle fillmode="Empty">
                        </fillstyle>
                    </cc1:SideBySideBarSeriesLabel>
                </labelserializable>
            </cc1:Series>
            <cc1:Series LabelsVisibility="True" LegendText="Sócios" Name="Socios">
                <points>
                    <cc1:SeriesPoint ArgumentSerializable="Indústria" Values="0.4">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Comércio" Values="7.6">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Prestadora de serviço" Values="8.7">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Bancos" Values="4.5">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Sociedade de profissionais" Values="5.8">
                    </cc1:SeriesPoint>
                </points>
                <labelserializable>
                    <cc1:SideBySideBarSeriesLabel Font="Arial, 8.25pt" Position="Center" TextColor="255, 255, 255">
                        <border visibility="False" />
                        <fillstyle fillmode="Empty">
                        </fillstyle>
                    </cc1:SideBySideBarSeriesLabel>
                </labelserializable>
            </cc1:Series>
            <cc1:Series LabelsVisibility="True" LegendText="Funcionários" Name="Funcionarios">
                <points>
                    <cc1:SeriesPoint ArgumentSerializable="Indústria" Values="1.9">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Comércio" Values="2.7">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Prestadora de serviço" Values="7.2">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Bancos" Values="7.6">
                    </cc1:SeriesPoint>
                    <cc1:SeriesPoint ArgumentSerializable="Sociedade de profissionais" Values="5.6">
                    </cc1:SeriesPoint>
                </points>
                <labelserializable>
                    <cc1:SideBySideBarSeriesLabel LineVisibility="False" TextColor="255, 255, 255">
                        <border visibility="False" />
                        <fillstyle fillmode="Empty">
                        </fillstyle>
                    </cc1:SideBySideBarSeriesLabel>
                </labelserializable>
            </cc1:Series>
        </SeriesSerializable>
        <Titles>
            <cc1:ChartTitle Font="Arial, 18pt" Indent="10" Text="Controle de Alvarás" Visibility="True" />
        </Titles>
        <ClientSideEvents Init="function(s, e) {
	gfControle.PerformCallback(RetornarTamanhoTela());
}" />
    </dxchartsui:WebChartControl>
    <dx:ASPxGridView ID="gvControle" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvControle" ClientVisible="False">
        <Columns>
            <dx:GridViewDataTextColumn Caption="Emitidos" FieldName="EMITIDOS" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Sócios" FieldName="SOCIOS" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Funcionários" FieldName="FUNCIONARIOS" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Atividade" FieldName="ATIVIDADE" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>
    <cc2:FSqlDataSource ID="FSqlDataSource1" runat="server"></cc2:FSqlDataSource>
    <dx:ASPxGridViewExporter ID="pdfGrid" runat="server" GridViewID="gvControle" PaperKind="A4">
    </dx:ASPxGridViewExporter>
</asp:Content>
