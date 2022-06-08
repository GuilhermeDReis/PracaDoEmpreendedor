<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCContador.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCContador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="True" HeaderText="Contador" Width="100%" AllowCollapsingByHeaderClick="True" Collapsed="True">
    <HeaderStyle>
    <Paddings PaddingBottom="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent>
            <table>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Nome"></dx:ASPxLabel>
                    </td>
                    <td colspan="5">
                        <dx:ASPxTextBox ID="tbxNome" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CPF/CNPJ"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCpfCnpj" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="E-mail"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxEmail" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Telefone"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTelefone" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
