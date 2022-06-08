<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AnaliseDetalhes.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.Visa.AnaliseDetalhes" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        table.dxrpControl_MetropolisBlue {
            border-bottom-style: none;
            border-top-style: none;
        }

        .hyperLinkDownload:hover {
            text-decoration: underline;
        }
    </style>

    <script type="text/javascript">

        function DownloadArquivo(value) {
            cbDownloadArq.PerformCallback(value);
        }

        function DownloadArquivoNovo(value) {
            if (value)
                window.open('DownloadArquivoVisa.aspx?idArquivoVisa=' + value);
            else
                MostrarAvisoPopup('Não existe arquivo para ser exibido.');

            EsconderFLoadingPanel();
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <dx:ASPxCallbackPanel ID="cbpDadosProcesso" runat="server" Theme="Office2010Blue" Width="100%" ClientInstanceName="cbpDadosProcesso" OnLoad="cbpDadosProcesso_Load">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="rdpProcesso" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Processo" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                    <GroupBoxHeaderStyle>
                        <Border BorderStyle="None" />
                    </GroupBoxHeaderStyle>
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="lbRequerente" runat="server" ClientInstanceName="lbRequerente" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbEndereco" runat="server" ClientInstanceName="lbEndereco" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbDataPeticao" runat="server" ClientInstanceName="lbDataPeticao" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbContatoReq" runat="server" ClientInstanceName="lbContatoReq" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbContatoContador" runat="server" ClientInstanceName="lbContatoContador" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                            <br />
                        </dx:PanelContent>
                    </PanelCollection>
                    <Border BorderStyle="None" />
                    <BorderTop BorderStyle="None" />
                    <BorderBottom BorderStyle="None" />
                </dx:ASPxRoundPanel>

            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>

    <dx:ASPxRoundPanel ID="rdpDocumentos" runat="server" HeaderText="Documentos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxCallbackPanel ID="cbpComandosGrid" runat="server" Width="100%" ClientInstanceName="cbpComandosGrid" ClientVisible="False" ForeColor="#f9edbe">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div align="Center" style="background-color: #f9edbe; padding: 5px">
                                <dx:ASPxButton ID="btnSalvar" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnSalvar" Font-Bold="True" ForeColor="Black" RenderMode="Link">
                                    <ClientSideEvents Click="function(s, e) {
cbAcaoGrid.PerformCallback('Salvar');
}" />
                                </dx:ASPxButton>
                                <dx:ASPxHyperLink Cursor="pointer" ID="hlCancela" runat="server" Style="margin-left: 5px" Text="Cancelar" ClientInstanceName="hlCancela" Font-Bold="False" ForeColor="#0066CC" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {
	cbAcaoGrid.PerformCallback('Cancelar');
}" />
                                </dx:ASPxHyperLink>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                    <Border BorderColor="#F0C36D" BorderWidth="1px" />
                </dx:ASPxCallbackPanel>
                <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvDocumentos" KeyFieldName="IdDocumentoProcesso" EnablePagingGestures="False" OnCustomCallback="gvDocumentos_CustomCallback" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData" OnCustomButtonInitialize="gvDocumentos_CustomButtonInitialize">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
    if (e.buttonID == 'btnDownloadArq') {
        MostrarFLoadingPanel();
        gvDocumentos.GetRowValues(e.visibleIndex,'IdArquivo',DownloadArquivoNovo);
    } else if(e.buttonID == 'btnAddObs') {
        cbpObsDocSetor.PerformCallback(gvDocumentos.GetRowKey(e.visibleIndex));	
        popupObsDoc.Show();	
    } else if(e.buttonID == 'btnVerTodos') {
        cbpListaArquivosDoc.PerformCallback(gvDocumentos.GetRowKey(e.visibleIndex));	
        popupArquivosDocProc.Show();	
    }
}" />
                    <SettingsPager Mode="ShowAllRecords" Visible="False">
                    </SettingsPager>
                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" VisibleIndex="0" Width="130px">
                            <DataItemTemplate>
                                <dx:ASPxRadioButtonList ID="rblSituacao" runat="server" ClientInstanceName="rblSituacao" EnableTheming="True" OnInit="rblSituacao_Init" RepeatDirection="Horizontal" Theme="MetropolisBlue" ValueType="System.Int32">
                                    <ClientSideEvents ValueChanged="function(s, e) {
	cbpComandosGrid.SetVisible(true);
}" />
                                    <Items>
                                        <dx:ListEditItem Text="Deferido" Value="1" />
                                        <dx:ListEditItem Text="Indeferido" Value="2" />
                                        <dx:ListEditItem Text="Aguardando análise" Value="0" />
                                    </Items>
                                    <Border BorderStyle="None" />
                                </dx:ASPxRadioButtonList>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdDocumentoProcesso" VisibleIndex="1" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdProcesso" VisibleIndex="2" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Documento" FieldName="NomeDocumento" VisibleIndex="4">
                            <DataItemTemplate>
                                <dx:ASPxLabel ID="txtNomeDocumento" runat="server" ClientInstanceName="txtNomeDocumento" EnableTheming="True" OnInit="txtNomeDocumento_Init" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="IdArquivo" FieldName="IdArquivo" Visible="false" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="8" Width="200px">
                            <DataItemTemplate>
                                <dx:ASPxLabel ID="txtObservacao" runat="server" ClientInstanceName="txtObservacao" EnableTheming="True" OnInit="txtObservacao_Init" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DataEnvio" VisibleIndex="5" Width="80px">
                            <PropertiesTextEdit DisplayFormatString="d">
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="9" Width="60px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnDownloadArq">
                                    <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                    </Image>
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnAddObs">
                                    <Image IconID="miscellaneous_comment_16x16office2013" ToolTip="Editar observação">
                                    </Image>
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnVerTodos">
                                    <Image IconID="alignment_contentarrangeinrows_16x16office2013" ToolTip="Listar todos os arquivos">
                                    </Image>
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="IdArquivoCMSDK" FieldName="IdArquivoCMSDK" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div>
                                <dx:ASPxHyperLink ID="hlHistoricoIndeferimentos" runat="server" Cursor="pointer" Text="Visualizar histórico de indeferimentos" Theme="MetropolisBlue" Font-Bold="True" ClientInstanceName="hlHistoricoIndeferimentos">
                                    <ClientSideEvents Click="function(s, e) {
	popupVisualizarHistoricoIndeferimentos.Show();
}" />
                                </dx:ASPxHyperLink>
                            </div>
                            <div>
                                <dx:ASPxHyperLink ID="hlConcAnalise" runat="server" Cursor="pointer" Text="Concluir análise de documentação" Theme="MetropolisBlue" Font-Bold="True" OnLoad="hlConcAnalise_Load" ClientInstanceName="hlConcAnalise">
                                    <ClientSideEvents Click="function(s, e) {
	cbpConcAnalise.PerformCallback();
	popupConcluir.Show();
}" />
                                </dx:ASPxHyperLink>
                            </div>
                            <div>
                                <dx:ASPxHyperLink CssClass="hyperLinkDownload" ID="ASPxHyperLink2" runat="server" Text="Fazer download dos documentos (zip)" Theme="MetropolisBlue" Font-Bold="True" Cursor="pointer">
                                    <ClientSideEvents Click="function(s, e) {
	MostrarFLoadingPanel('Carregando...'); 
	cbDownloadTodosArq.PerformCallback('0');
}" />
                                </dx:ASPxHyperLink>
                                <br />
                                <dx:ASPxHyperLink CssClass="hyperLinkDownload" ID="ASPxHyperLink1" runat="server" Text="Fazer download dos documentos" Theme="MetropolisBlue" Font-Bold="True" Cursor="pointer">
                                    <ClientSideEvents Click="function(s, e) {
	MostrarFLoadingPanel('Carregando...'); 
	cbDownloadTodosArq.PerformCallback('1');
}" />
                                </dx:ASPxHyperLink>
                                <dx:ASPxCallback ID="cbDownloadArq" runat="server" ClientInstanceName="cbDownloadArq" OnCallback="cbDownloadArq_Callback">
                                </dx:ASPxCallback>
                                <dx:ASPxCallback ID="cbDownloadTodosArq" runat="server" ClientInstanceName="cbDownloadTodosArq" OnCallback="cbDownloadTodosArq_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
	}"
                                        EndCallback="function(s, e) {
	EsconderFLoadingPanel(); 
}" />
                                </dx:ASPxCallback>
                                <dx:ASPxCallback ID="cbAcaoGrid" runat="server" ClientInstanceName="cbAcaoGrid" OnCallback="cbAcaoGrid_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
	cbpComandosGrid.SetVisible(false);
    gvDocumentos.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');
	
	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                                </dx:ASPxCallback>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxRoundPanel ID="rdpAtosPrinc" runat="server" HeaderText="Atos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxGridView runat="server" ClientInstanceName="gvAtos" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" AutoGenerateColumns="False" EnableRowsCache="False" Width="100%" ID="gvAtos" OnCustomCallback="gvAtos_CustomCallback" KeyFieldName="Id" Theme="MetropolisBlue">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Codigo" VisibleIndex="0" Caption="Código" Width="80px"></dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="1" Caption="Descrição"></dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Quantidade" VisibleIndex="2" Width="80px" Caption="Quantidade"></dx:GridViewDataTextColumn>
                    </Columns>

                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanelOnStatusBar>

                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                    </Images>

                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                    </ImagesFilterControl>

                    <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
                        <Header SortingImageSpacing="5px" ImageSpacing="5px"></Header>

                        <LoadingPanel ImageSpacing="5px"></LoadingPanel>
                    </Styles>

                    <StylesPager>
                        <PageNumber ForeColor="#3E4846"></PageNumber>

                        <Summary ForeColor="#1E395B"></Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px"></ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxPanel ID="pAtosInseridos" runat="server" Width="100%" ClientInstanceName="pAtosInseridos" OnInit="pAtosInseridos_Init">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="rdpAtosInc" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Atos inseridos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxGridView ID="gvAtosInseridos" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvAtosInseridos" EnableTheming="True" OnCustomCallback="gvAtosInseridos_CustomCallback">
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="1"
                                        Width="65px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Quantidade" ShowInCustomizationForm="True" VisibleIndex="5" Width="75px">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                            </dx:ASPxGridView>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxPanel>
    <dx:ASPxCallbackPanel ID="cbpRespTecs" runat="server" ClientInstanceName="cbpRespTecs" Width="100%" OnLoad="cbpRespTecs_Load">
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxRoundPanel ID="rdpRespTecs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxGridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvTecnicos" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" EnableRowsCache="False" KeyFieldName="Id" OnCustomCallback="gvTecnicos_CustomCallback" Theme="MetropolisBlue" Width="100%">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="nome" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="numeroConselho" VisibleIndex="2" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanelOnStatusBar>
                                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanel>
                                </Images>
                                <ImagesFilterControl>
                                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                    </LoadingPanel>
                                </ImagesFilterControl>
                                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                    </Header>
                                    <LoadingPanel ImageSpacing="5px">
                                    </LoadingPanel>
                                </Styles>
                                <StylesPager>
                                    <PageNumber ForeColor="#3E4846">
                                    </PageNumber>
                                    <Summary ForeColor="#1E395B">
                                    </Summary>
                                </StylesPager>
                                <StylesEditors ButtonEditCellSpacing="0">
                                    <ProgressBar Height="21px">
                                    </ProgressBar>
                                </StylesEditors>
                            </dx:ASPxGridView>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxPanel ID="pInclusos" runat="server" ClientInstanceName="pInclusos" OnLoad="pInclusos_Load" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="rdpRespIncs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos sendo incluidos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxGridView ID="gvInclusos" runat="server" AutoGenerateColumns="False" OnCustomCallback="gvInclusos_CustomCallback" Theme="MetropolisBlue" Width="100%">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="nome" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="numeroConselho" VisibleIndex="2" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                            </dx:ASPxGridView>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxPanel>
    <dx:ASPxPanel ID="pRetirados" runat="server" ClientInstanceName="pRetirados" OnLoad="pRetirados_Load" Width="100%">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos sendo retirados" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxGridView ID="gvRetirados" runat="server" AutoGenerateColumns="False" OnCustomCallback="gvRetirados_CustomCallback" Theme="MetropolisBlue" Width="100%">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="nome" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="numeroConselho" VisibleIndex="2" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                            </dx:ASPxGridView>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxPanel>


    <dx:ASPxPopupControl ID="popupConcluir" runat="server" HeaderText="Concluir análise" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="650px" ClientInstanceName="popupConcluir" Modal="True">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpConcAnalise" runat="server" Width="100%" ClientInstanceName="cbpConcAnalise" OnCallback="cbpConcAnalise_Callback" Theme="MetropolisBlue">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Estado: " Theme="MetropolisBlue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ID="cbxAnaliseStats" runat="server" ClientInstanceName="cbxAnaliseStats" SelectedIndex="0" Theme="MetropolisBlue" ValueType="System.Int32">
                                            <Items>
                                                <dx:ListEditItem Selected="True" Text="Deferido" Value="0" />
                                                <dx:ListEditItem Text="Indeferido" Value="1" />
                                            </Items>
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxPanel ID="pObs" runat="server" ClientInstanceName="pObs" Width="100%">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <dx:ASPxMemo ID="memoObsConcAnalise" runat="server" ClientInstanceName="memoObsConcAnalise" Height="71px" Theme="MetropolisBlue" Width="100%" Caption="Observação" MaxLength="1000">
                                            <CaptionSettings Position="Top" />
                                            <ValidationSettings Display="Dynamic" ValidationGroup="groupAnalise">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxMemo>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Concluir" HorizontalAlign="Center" EnableTheming="True" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {
	MostrarFLoadingPanel('Carregando...'); 
	cbConcluir.PerformCallback();
}" />
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="cbConcluir" runat="server" ClientInstanceName="cbConcluir" OnCallback="cbConcluir_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
                   popupConcluir.Hide();
	if(s.cpMensagemErro != null)
{
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
}
else if(s.cpMensagem != null)
{
ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');
        hlConcAnalise.SetVisible(false);
     gvDocumentos.PerformCallback();
}
	s.cpMensagem = null;
	s.cpMensagemErro = null;

EsconderFLoadingPanel();
}" />
                                </dx:ASPxCallback>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>

            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupObsDoc" runat="server" ClientInstanceName="popupObsDoc" HeaderText="Observação" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpObsDocSetor" runat="server" ClientInstanceName="cbpObsDocSetor" OnCallback="cbpObsDocSetor_Callback" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxMemo ID="memoObservacaoDoc" runat="server" ClientInstanceName="memoObservacaoDoc" Height="71px" Width="100%">
                                <ClientSideEvents KeyPress="function(s, e) {
	btnSalvarObsDoc.SetVisible(true);
}" />
                            </dx:ASPxMemo>
                            <div align="center">
                                <br />
                                <dx:ASPxButton ID="btnSalvarObsDoc" runat="server" AutoPostBack="False" ClientInstanceName="btnSalvarObsDoc" ClientVisible="False" Text="Salvar" Theme="MetropolisBlue">
                                </dx:ASPxButton>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="popupArquivosDocProc" runat="server" ClientInstanceName="popupArquivosDocProc" HeaderText="Arquivos" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="800px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpListaArquivosDoc" runat="server" ClientInstanceName="cbpListaArquivosDoc" OnCallback="cbpListaArquivosDoc_Callback" Theme="MetropolisBlue" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxGridView ID="gvArquivosDocumentoProcesso" ClientInstanceName="gvArquivosDocumentoProcesso" KeyFieldName="IdArquivo" runat="server">
                                <ClientSideEvents CustomButtonClick="function(s, e){DownloadArquivoNovo(gvArquivosDocumentoProcesso.GetRowKey(e.visibleIndex));}" />
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Usuário Upload" FieldName="NomeUsuarioUpload" Width="140px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DataEnvio" Width="120px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="DescricaoDeferimento" Width="220px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Usuário Observação" FieldName="NomeUsuarioDeferimento" Width="140px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de Observação" FieldName="DataDeferimento" Width="120px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="9" Width="60px">
                                        <CustomButtons>
                                            <dx:GridViewCommandColumnCustomButton ID="btnDownloadArqDocProc">
                                                <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                                </Image>
                                            </dx:GridViewCommandColumnCustomButton>
                                        </CustomButtons>
                                    </dx:GridViewCommandColumn>
                                </Columns>
                            </dx:ASPxGridView>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupVisualizarHistoricoIndeferimentos" ClientInstanceName="popupVisualizarHistoricoIndeferimentos" HeaderText="Histórico de indeferimentos" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="800px" runat="server">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxGridView ID="gridHistoricoIndeferimentos" ClientInstanceName="gridHistoricoIndeferimentos" Width="100%" runat="server" KeyFieldName="Id" DataSourceID="odsHistoricoIndeferimentos">
                    <SettingsText Title="Históricos de indeferimentos" />
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Data de solicitação" FieldName="DataSolicitacao" Width="100px"></dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de conclusão" FieldName="DataConclusao" Width="100px"></dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="Aprovado" Width="50px"></dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" Width=""></dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsHistoricoIndeferimentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocumentacaoCDL" OnSelecting="odsHistoricoIndeferimentos_Selecting" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaHistoricoIndeferimentosPorIdProcesso" TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocumentacaoBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idProcesso" Type="Int32"></asp:Parameter>
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
</asp:Content>


