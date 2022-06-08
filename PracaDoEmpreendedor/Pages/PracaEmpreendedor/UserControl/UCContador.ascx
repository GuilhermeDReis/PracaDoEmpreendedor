<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCContador.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCContador" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel3" HeaderText="Contador" runat="server" Width="100%">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td style="width: 40px">
                        <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="Nome"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxNomeContador" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 60px">
                        <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="CNPJ/CPF"></dx:ASPxLabel>
                    </td>
                    <td style="width: 115px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxCnpjCpfContador" runat="server" Width="115px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 55px">
                        <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="Telefone"></dx:ASPxLabel>
                    </td>
                    <td style="width: 170px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxTelContador" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 50px">
                        <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="E-mail"></dx:ASPxLabel>
                    </td>
                    <td style="width: 200px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxEmailContador" runat="server" Width="200px"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
