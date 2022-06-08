<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorAnaliseBaixa.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.PracaEmpreendedorAnaliseBaixa" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCInformacoes.ascx" TagPrefix="uc1" TagName="UCInformacoes" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCEndereco.ascx" TagPrefix="uc1" TagName="UCEndereco" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCContador.ascx" TagPrefix="uc1" TagName="UCContador" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCAtividadesEconomicas.ascx" TagPrefix="uc1" TagName="UCAtividadesEconomicas" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCDocumentos.ascx" TagPrefix="uc1" TagName="UCDocumentos" %>
<%@ Register Src="~/Pages/PracaEmpreendedor/PracaEmpreendedorBaixa/UserControlsAnalisarBaixa/UCEncerrarAnalise.ascx" TagPrefix="uc1" TagName="UCEncerrarAnalise" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Praça do Empreendedor - Baixa de Contribuinte">
        <HeaderStyle Font-Size="18pt">
            <Paddings PaddingBottom="0px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent>
                <uc1:UCInformacoes runat="server" id="UCInformacoes" />
                <br />
                <uc1:UCEndereco runat="server" id="UCEndereco" />
                <br />
                <uc1:UCContador runat="server" id="UCContador" />
                <br />
                <uc1:UCAtividadesEconomicas runat="server" id="UCAtividadesEconomicas" />
                <br />
                <uc1:UCDocumentos runat="server" id="UCDocumentos" />
                <br />
                <uc1:UCEncerrarAnalise runat="server" id="UCEncerrarAnalise" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
