<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCEndereco.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCEndereco" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="True" Width="100%" HeaderText="Endereço" AllowCollapsingByHeaderClick="True" Theme="MetropolisBlue" Collapsed="True">
    <HeaderStyle>
    <Paddings PaddingBottom="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent>
            <table style="width: 100%">
                <tr>
                    <td style="width: 103px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Endereço completo"></dx:ASPxLabel>
                    </td>
                    <td colspan="2">
                        <dx:ASPxTextBox ID="tbxEndereco" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Área utilizada"></dx:ASPxLabel>
                    </td>
                    <td style="width: 100px">
                        <dx:ASPxTextBox ID="tbxAreaUtilizada" HorizontalAlign="Right" runat="server" Width="100px"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="m²" Font-Bold="False"></dx:ASPxLabel>

                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>