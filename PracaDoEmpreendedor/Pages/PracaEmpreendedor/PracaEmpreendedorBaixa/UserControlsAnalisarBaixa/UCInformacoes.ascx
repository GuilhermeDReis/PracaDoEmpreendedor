<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCInformacoes.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCInformacoes" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="false" HeaderText="Informações da Baixa" Width="100%">
    <HeaderStyle>
        <Paddings PaddingBottom="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent>
            <table>
                <tr>
                    <td style="width: 90px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Tipo de serviço"></dx:ASPxLabel>
                    </td>
                    <td style="width: 170px">
                        <dx:ASPxTextBox ID="tbxTipoServico" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 94px">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data de cadastro"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxDataDeCadastro" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Razão social"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxRazaoSocial" runat="server" Width="100%" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Nome fantasia"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxNomeFantasia" runat="server" Width="100%" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CNPJ"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCnpj" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="CMC"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxCmc" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Tipo de empresa"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTipoDeEmpresa" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Data de abertura"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxDataDeAbertura" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Telefone"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxTelefone" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Nrº de empregados"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ID="tbxNrDeEmpredados" runat="server" Width="170px" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="E-mail"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxTextBox ID="tbxEmail" runat="server" Width="100%" ReadOnly="true"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top">
                        <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Observações"></dx:ASPxLabel>
                    </td>
                    <td colspan="3">
                        <dx:ASPxMemo ID="memoObservacoes" runat="server" Height="80px" Width="100%" ReadOnly="true"></dx:ASPxMemo>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
