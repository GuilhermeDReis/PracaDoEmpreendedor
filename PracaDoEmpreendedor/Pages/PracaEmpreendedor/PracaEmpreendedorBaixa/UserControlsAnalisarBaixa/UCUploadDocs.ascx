<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCUploadDocs.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCUploadDocs" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!-- CSS -->
<style rel="stylesheet" type="text/css">
    .tudo {
        display: table;
        width: 100%;
        background-color: transparent;
        /*background-color: #808080;*/
    }

    .rpEsquerda {
        float: left;
        width: 200px;
        /*margin-right:30px;*/
        background-color: transparent;
        /*background-color: #b6ff00;*/
    }

    .rpDireita {
        width: 80%;
        margin-left: 0px;
        float: left;
        background-color: transparent;
        /*background-color: #00ffff;*/
    }

    .btDireita {
        float: right;
        /*background-color: #00ffff;*/
    }
</style>

<script type="text/javascript">
    function onFileUploadComplete(s, e) {
        if (e.callbackData) {
            var fileData = e.callbackData.split('|');
            var fileName = fileData[0],
                fileUrl = fileData[1],
                fileSize = fileData[2];
        }
        callbackPanelDocumentos.PerformCallback();
    }
</script>


<dx:ASPxUploadControl ID="UploadControl" runat="server" ClientInstanceName="UploadControl" Width="35%"
    NullText="Arraste seu documento aqui..." UploadMode="Standard" ShowUploadButton="True" ShowProgressPanel="True"
    OnFileUploadComplete="uploadControlDocumentos_FileUploadComplete">
    <%--<AdvancedModeSettings EnableMultiSelect="True" EnableDragAndDrop="True" />--%>
   <%-- <ValidationSettings MaxFileSize="4194304" AllowedFileExtensions=".pdf">
    </ValidationSettings>--%>
    <ClientSideEvents FilesUploadStart="function(s, e) {}"
        FileUploadComplete="onFileUploadComplete" />

    <UploadButton Text="Enviar Arquivo(s)"></UploadButton>
    <RemoveButton Text="Remover"></RemoveButton>
</dx:ASPxUploadControl>

<%--<dx:ASPxButton ID="btEnviarDocumentos" runat="server" Text="Enviar documentos" Theme="MetropolisBlue" Height="25px" Width="150px" AutoPostBack="false">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 if (uploadControlDocumentos.GetText() != '') {
                                                                     loadPanelCarregAnalise.Show();
                                                                     uploadControlDocumentos.Upload();
                                                                 } else {
                                                                     MostrarAvisoPopupBarra('Selecione pelo menos um arquivo para enviar', '#2660FF', 'white', 2300)
                                                                 }
                                                             }" />
                                    <Image IconID="actions_apply_16x16">
                                    </Image>
                                </dx:ASPxButton>--%>

<dx:ASPxPopupControl ID="popupObservacoesDocumentos" ClientInstanceName="popupObservacoesDocumentos" runat="server" HeaderText="Documentos" Theme="MetropolisBlue"
    Width="700px" Height="400px" PopupHorizontalOffset="10" PopupVerticalOffset="10" AllowDragging="true"
    PopupHorizontalAlign="WindowCenter" howMaximizeButton="True" ShowCollapseButton="True" ScrollBars="Vertical" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="True">
    <ClientSideEvents Closing="function(s, e) { callbackLimparDocumentos.PerformCallback(); }" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Favor escrever uma observação para cada documento. &lt;b&gt;(Não obrigatório)&lt;/b&gt;" EncodeHtml="False" Font-Size="11pt" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxCallbackPanel ID="callbackPanelDocumentos" Theme="MetropolisBlue" ClientInstanceName="callbackPanelDocumentos" runat="server" Width="100%" OnCallback="callbackPanelDocumentos_Callback">
                            <ClientSideEvents EndCallback="function(s, e) { popupObservacoesDocumentos.Show(); loadPanelCarregAnalise.Hide(); }" />
                            <PanelCollection>
                                <dx:PanelContent>
                                    <dx:ASPxHiddenField ID="hiddenFieldMemoObservacoes" ClientInstanceName="hiddenFieldMemoObservacoes" runat="server"></dx:ASPxHiddenField>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btCancelar" runat="server" Text="Cancelar" Theme="MetropolisBlue" Height="25px" Width="100px" AutoPostBack="false">
                                            <ClientSideEvents Click="function(s, e) { popupObservacoesDocumentos.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="btnEnviarParaAnalise" ClientInstanceName="btnEnviarParaAnalise" runat="server" Text="Enviar para análise" AutoPostBack="false" ValidationGroup="docUpload" Theme="MetropolisBlue" Height="25px" Width="150px">
                                            <ClientSideEvents Click="function(s, e) {
                                                                             var idsAspxMemo = hiddenFieldMemoObservacoes.Get('ids').split('|');
                                                                             var textosAspxMemo = '';

                                                                             for (idAspxMemo of idsAspxMemo) {
                                                                                 textosAspxMemo += idAspxMemo + ',' + eval(idAspxMemo + '.GetText()') + '|';
                                                                             }

                                                                             loadPanelCarregAnalise.Show();
                                                                             callbackEnviarParaAnalise.PerformCallback(textosAspxMemo);
                                                                         }" />
                                            <Image IconID="actions_apply_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
            </table>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

<dx:ASPxLoadingPanel ID="loadPanelCarregAnalise" Theme="MetropolisBlue" ClientInstanceName="loadPanelCarregAnalise" Modal="true" Text="Carregando, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>

<dx:ASPxCallback ID="callbackEnviarParaAnalise" ClientInstanceName="callbackEnviarParaAnalise" runat="server" OnCallback="callbackEnviarParaAnalise_Callback">
    <ClientSideEvents CallbackComplete="function(s, e) {
                                                if (e.result != null && e.result != '') {
                                                   
                                                    ApresentarMensagemPopup(e.result, 'Erro', 500, 'erro');
                                                } 
                                                    gvDocumentos.Refresh();                                                    
                                                    popupObservacoesDocumentos.Hide();
                                                    loadPanelCarregAnalise.Hide();

                                            }" />
</dx:ASPxCallback>


<dx:ASPxCallback ID="callbackLimparDocumentos" ClientInstanceName="callbackLimparDocumentos" runat="server" OnCallback="callbackLimparDocumentos_Callback">
    <ClientSideEvents BeginCallback="function(s, e) { loadPanelCarregAnalise.Show(); }" EndCallback="function(s, e) { loadPanelCarregAnalise.Hide(); }" />
</dx:ASPxCallback>
