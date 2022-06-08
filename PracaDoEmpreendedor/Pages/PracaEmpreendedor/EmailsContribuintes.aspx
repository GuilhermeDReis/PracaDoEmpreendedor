<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmailsContribuintes.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.EmailsContribuintes" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function controlaTipoAtividade(indices) {
            if (indices.indexOf(0) >= 0) {
                chkTipoAtividade.UnselectAll();
                chkTipoAtividade.SetSelectedIndex(0);
            }
            else {
                chkTipoAtividade.UnselectIndices([0]);
            }
        }
    </script>
    <style type="text/css">
        div.content {
            margin-bottom: 5px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Filtros">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <div class="content">
                    <dx:ASPxComboBox Caption="Tipo da empresa" ID="cbxTipoEmpresa" ClientInstanceName="cbxTipoEmpresa" runat="server" Theme="MetropolisBlue">
                        <ClientSideEvents Init="function(s,e){s.SetSelectedIndex(0);}" 
                            SelectedIndexChanged="function(s,e){controlaTipoAtividade([0]);}" />
                        <Items>
                            <dx:ListEditItem Text="Todas" Value="0" />
                            <dx:ListEditItem Text="MEI" Value="1" />
                        </Items>
                        <CaptionSettings Position="Top" />
                    </dx:ASPxComboBox>
                </div>
                <div class="content">
                    <dx:ASPxCheckBoxList Caption="Tipo de atividade" ID="chkTipoAtividade" ClientInstanceName="chkTipoAtividade" runat="server" Theme="MetropolisBlue">
                        <ClientSideEvents Init="function(s,e){s.SetSelectedIndex(0);}"
                            SelectedIndexChanged="function(s,e){controlaTipoAtividade(s.GetSelectedIndices());}" />
                        <Items>
                            <dx:ListEditItem Text="Todas" Value="0" />
                            <dx:ListEditItem Text="Bancos" Value="7001" />
                            <dx:ListEditItem Text="Comércio" Value="3801" />
                            <dx:ListEditItem Text="Indústria" Value="1101" />
                            <dx:ListEditItem Text="Prestadora de serviço" Value="4901" />
                            <dx:ListEditItem Text="Sociedade de profissionais" Value="9999" />
                        </Items>
                        <CaptionSettings Position="Top" />
                    </dx:ASPxCheckBoxList>
                </div>
                <div class="content">
                    <dx:ASPxButton ID="btBaixarEmails" runat="server" Text="Baixar e-mails" UseSubmitBehavior="false" AutoPostBack="False" Font-Size="Medium">
                        <ClientSideEvents Click="function(s, e) {
                                                 loadPanelBuscarEmails.Show();
                                                 callbackDownloadArquivoComEmails.PerformCallback();
                                             }" />
                        <Image IconID="export_exporttotxt_32x32gray">
                        </Image>
                    </dx:ASPxButton>
                </div>
                <dx:ASPxLoadingPanel ID="loadPanelBuscarEmails" runat="server" ClientInstanceName="loadPanelBuscarEmails" Text="Buscando e-mails de contribuintes, por favor aguarde...">
                </dx:ASPxLoadingPanel>
                <dx:ASPxCallback ID="callbackDownloadArquivoComEmails" ClientInstanceName="callbackDownloadArquivoComEmails" OnCallback="callbackDownloadArquivoComEmails_Callback" runat="server">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                            loadPanelBuscarEmails.Hide();
                                                            if (e.result == 'ok')
                                                                window.open(
                                                                    'DownloadArquivoEmail.aspx?'
                                                                    + 'tpEmpresa=' + s.cpTpEmpresa
                                                                    + '&tpAtividade=' + s.cpTpAtividade);

                                                            delete s.cpTpEmpresa;
                                                            delete s.cpTpAtividade;
                                                        }" />
                </dx:ASPxCallback>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
