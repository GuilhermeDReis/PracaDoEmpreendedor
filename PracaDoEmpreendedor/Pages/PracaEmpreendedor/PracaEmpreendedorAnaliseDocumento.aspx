<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorAnaliseDocumento.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorAnaliseDocumento" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCAtividadesEconomicas.ascx" TagPrefix="uc1" TagName="UCAtividadesEconomicas" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCContador.ascx" TagPrefix="uc2" TagName="UCContador" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCInfoBoletim.ascx" TagPrefix="uc3" TagName="UCInfoBoletim" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCBoletimSocios.ascx" TagPrefix="uc4" TagName="UCBoletimSocios" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCBoletimDocumentos.ascx" TagPrefix="uc5" TagName="UCBoletimDocumentos" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCEncerrarAnaliseBoletim.ascx" TagPrefix="uc6" TagName="UCEncerrarAnaliseBoletim" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCBoletimHistoricoDocumentos.ascx" TagPrefix="uc7" TagName="UCBoletimHistoricoDocumentos" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/UserControl/UCVisualizarIndeferimentosAnteriores.ascx" TagPrefix="uc8" TagName="UCVisualizarIndeferimentosAnteriores" %>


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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" HeaderText="Praça do Empreendedor - Informações do BICIM" runat="server" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <uc3:UCInfoBoletim runat="server" ID="UCInfoBoletim" />
                <uc2:UCContador runat="server" ID="UCContador" />
                <uc1:UCAtividadesEconomicas runat="server" ID="UCAtividadesEconomicas" />
                <uc4:UCBoletimSocios runat="server" ID="UCBoletimSocios" />
                <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" ActiveTabIndex="0">
                    <TabPages>
                        <dx:TabPage Text="Documentos">
                            <ContentCollection>
                                <dx:ContentControl>
                                    <uc5:UCBoletimDocumentos runat="server" ID="UCBoletimDocumentos" />
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Histórico de documentos">
                            <ContentCollection>
                                <dx:ContentControl>
                                    <uc7:UCBoletimHistoricoDocumentos runat="server" ID="UCBoletimHistoricoDocumentos" />
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                    </TabPages>
                </dx:ASPxPageControl>
                <uc8:UCVisualizarIndeferimentosAnteriores runat="server" ID="UCVisualizarIndeferimentosAnteriores" />
                <uc6:UCEncerrarAnaliseBoletim runat="server" ID="UCEncerrarAnaliseBoletim" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
