<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="PracaEmpreendedorConsultaBaixaDA.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.PracaEmpreendedorConsultaBaixaDA" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .UpperCaseStyle {
            text-transform: uppercase;
        }
    </style>
    <script type="text/javascript">
        function CancelarBoletim(values) {
            hfIdBoletimCancelar.Set('idBoletim', values[0]);
            lblCancelamentoBicim.SetText('Deseja realmente cancelar o BICIM para <b>' + values[1] + '</b>?');
        }

        function SalvarIdAssumirAnalise(id) {
            hfIdAssumirAnalise.Set('idAnalise', id);
        }

        function gravarParecer(idAnaliseDocumentacao) {
            hfRowIndex.Set('idAnalise', idAnaliseDocumentacao);
            popupParecerDA.Show();
        }

        function FinalizarProcesso(idBoletim) {
            debugger;
            hfRowIndex.Set('idBoletim', idBoletim);
            callbackFinalizarProcesso.PerformCallback();
        }

        function SalvarIdEnviarParaUsuario(id) {
            hfIdEnviarParaUsuario.Set('idBoletim', id);
            callbackEnviarParaEF.PerformCallback();
        }

        function AplicarMascaraCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascaraCnpj()', 1)
        }

        function execmascaraCnpj() {
            v_obj.SetText(cnpj(v_obj.GetText()));
        }

        function cnpj(v) {
            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            //Coloca ponto entre o segundo e o terceiro dígitos
            v = v.replace(/^(\d{2})(\d)/, "$1.$2")

            //Coloca ponto entre o quinto e o sexto dígitos
            v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

            //Coloca uma barra entre o oitavo e o nono dígitos
            v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

            //Coloca um hífen depois do bloco de quatro dígitos
            v = v.replace(/(\d{4})(\d)/, "$1-$2")

            return v
        }

        function cnpjEhValido(cnpj) {
            cnpj = cnpj.replace(/[^\d]+/g, '');

            if (cnpj == '') return false;

            if (cnpj.length != 14)
                return false;

            // Elimina CNPJs invalidos conhecidos
            if (cnpj == "00000000000000" ||
                cnpj == "11111111111111" ||
                cnpj == "22222222222222" ||
                cnpj == "33333333333333" ||
                cnpj == "44444444444444" ||
                cnpj == "55555555555555" ||
                cnpj == "66666666666666" ||
                cnpj == "77777777777777" ||
                cnpj == "88888888888888" ||
                cnpj == "99999999999999")
                return false;

            // Valida DVs
            tamanho = cnpj.length - 2
            numeros = cnpj.substring(0, tamanho);
            digitos = cnpj.substring(tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(0))
                return false;

            tamanho = tamanho + 1;
            numeros = cnpj.substring(0, tamanho);
            soma = 0;
            pos = tamanho - 7;
            for (i = tamanho; i >= 1; i--) {
                soma += numeros.charAt(tamanho - i) * pos--;
                if (pos < 2)
                    pos = 9;
            }
            resultado = soma % 11 < 2 ? 0 : 11 - soma % 11;
            if (resultado != digitos.charAt(1))
                return false;

            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Praça do Empreendedor - Consulta de BICIM Divida Ativa">
        <HeaderStyle Font-Size="20pt" />
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" HeaderText="Filtro" Width="100%">
                    <HeaderStyle>
                        <Paddings PaddingBottom="0px" />
                    </HeaderStyle>
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btFiltrar">
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Situação"></dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxRadioButtonList ID="rblFiltroNovosCmgConcl" runat="server" ValueType="System.String" RepeatDirection="Horizontal" Width="430px" SelectedIndex="0">
                                                        <Items>
                                                            <dx:ListEditItem Text="Novos/Alocados comigo" Value="novos_alocados_cmg_DA" Selected="True" />
                                                            <dx:ListEditItem Text="Concluídos" Value="concluidos" />
                                                            <dx:ListEditItem Text="Todos" Value="todos" />
                                                            <dx:ListEditItem Text="Cancelados" Value="cancelados" />
                                                        </Items>
                                                    </dx:ASPxRadioButtonList>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Processo/Exercicio"></dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxTextBox ID="tbxProcesso" NullText="001/2018" ClientInstanceName="tbxProcesso" runat="server" Width="170px" MaxLength="18">
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CNPJ"></dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxTextBox ID="tbxCnpj" ClientInstanceName="tbxCnpj" runat="server" Width="170px" MaxLength="18">
                                                        <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCnpj(s);}" />
                                                    </dx:ASPxTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CMC"></dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxSpinEdit ID="spinCmc" runat="server" AllowMouseWheel="False" HorizontalAlign="Right" MaxLength="7" MaxValue="9999999" NumberType="Integer">
                                                        <SpinButtons ClientVisible="False">
                                                        </SpinButtons>
                                                    </dx:ASPxSpinEdit>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <div align="right">
                                                        <dx:ASPxButton ID="btFiltrar" runat="server" Text="Filtrar" Height="20px" Width="100px" AutoPostBack="False">
                                                            <ClientSideEvents Click="function(s, e) {
    if (tbxCnpj.GetText() != '' && !cnpjEhValido(tbxCnpj.GetText()))
        MostrarAvisoPopupBarra('CNPJ inválido', '#ff2800', 'white', 2000);
    else
    	gridBoletinsBaixa.PerformCallback();
}" />
                                                            <Image IconID="zoom_zoom_16x16">
                                                            </Image>
                                                        </dx:ASPxButton>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
                <br />
                <dx:ASPxGridView ID="gridBoletinsBaixa" runat="server" Width="100%" KeyFieldName="ID" ClientInstanceName="gridBoletinsBaixa" OnCustomCallback="gridBoletinsBaixa_CustomCallback"
                    AutoGenerateColumns="False" DataSourceID="fSqlAnaliseBaixaDA" OnCustomColumnDisplayText="gridBoletinsBaixa_CustomColumnDisplayText"
                    OnCustomButtonInitialize="gridBoletinsBaixa_CustomButtonInitialize" OnCustomUnboundColumnData="gridBoletinsBaixa_CustomUnboundColumnData" OnHtmlRowPrepared="gridBoletinsBaixa_HtmlRowPrepared">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
                                                             if (e.buttonID == 'assumir') {
                                                                 e.processOnServer = false;
                                                                 popupConfirmacaoAssumirAnalise.Show();
                                                                 s.GetRowValues(e.visibleIndex, 'BOLETIM_INFORMACAO_ID', SalvarIdAssumirAnalise);
                                                             } else if (e.buttonID == 'enviar_para_usuario') {
                                                                 e.processOnServer = false;
                                                                 //popupEnviarParaUsuario.Show();
                                                                 loadEnviandoParaEF.Show();
                                                                 s.GetRowValues(e.visibleIndex, 'BOLETIM_INFORMACAO_ID', SalvarIdEnviarParaUsuario);
                                                             } else if (e.buttonID == 'finalizar') {
                                                                e.processOnServer = false;
                                                                //popupEnviarParaUsuario.Show();
                                                                loadFinalizar.Show();
                                                                s.GetRowValues(e.visibleIndex, 'BOLETIM_INFORMACAO_ID', FinalizarProcesso);
                                                             } else if (e.buttonID == 'cancelar') {
                                                                 e.processOnServer = false;
                                                                 popupCancelarBicim.Show();
                                                                 s.GetRowValues(e.visibleIndex, 'BOLETIM_INFORMACAO_ID;BOLETIM_INFORMACAO_RAZ_SOCIAL', CancelarBoletim);
                                                             } else if (e.buttonID == 'visualizar_motivo_cancelamento') {
                                                                 e.processOnServer = false;
                                                                 popupVisualizarMotivCanc.Show();
                                                                 callbackVisualizarMotivoCancBicim.PerformCallback(e.visibleIndex);
                                                             } else if (e.buttonID == 'parecer') {
                                                                 e.processOnServer = false;
                                                                 loadCarregando.Show();
                                                                 s.GetRowValues(e.visibleIndex, 'ID', gravarParecer);
                                                             } else {
                                                                 e.processOnServer = false;
                                                             }
                                                         }" />
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Boletins de baixa" />
                    <Columns>
                        <dx:GridViewDataDateColumn Caption="Processo" FieldName="PROCESSO" ShowInCustomizationForm="True" VisibleIndex="7" Width="60px">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn Caption="Data de solicit." FieldName="DATA_SOLICITACAO" ShowInCustomizationForm="True" VisibleIndex="7" Width="70px">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="BOLETIM_INFORMACAO_ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="BOLETIM_INFORMACAO_ID_RESP_ANL" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Situação" ShowInCustomizationForm="True" VisibleIndex="1" FieldName="BOLETIM_INFORMACAO_STATUS" Width="135px">
                            <PropertiesComboBox>
                                <Items>
                                    <dx:ListEditItem Text="Aguard. envio de docs" Value="1" />
                                    <dx:ListEditItem Text="Análise de Documentos" Value="2" />
                                    <dx:ListEditItem Text="Retificação de Documentos" Value="3" />
                                    <dx:ListEditItem Text="Empreendimento inscrito" Value="4" />
                                    <dx:ListEditItem Text="Cancelado" Value="5" />
                                    <dx:ListEditItem Text="Salvo como rascunho" Value="6" />
                                    <dx:ListEditItem Text="Aguard. Análise (baixa)" Value="7" />
                                    <dx:ListEditItem Text="Empreendimento baixado" Value="8" />
                                    <dx:ListEditItem Text="Aguardando Parecer DA" Value="9" />
                                    <dx:ListEditItem Text="Aguardando Parecer EF" Value="10" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataTextColumn Caption="CMC" FieldName="BOLETIM_INFORMACAO_CMC" ShowInCustomizationForm="True" VisibleIndex="2" Width="40px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" FieldName="BOLETIM_INFORMACAO_RAZ_SOCIAL" ShowInCustomizationForm="True" VisibleIndex="3">
                            <Settings AutoFilterCondition="Contains" />
                            <PropertiesTextEdit Style-CssClass="UpperCaseStyle">
                                <Style CssClass="UpperCaseStyle"></Style>
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CNPJ" FieldName="BOLETIM_INFORMACAO_CNPJ" ShowInCustomizationForm="True" VisibleIndex="4" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Contador" FieldName="BOLETIM_INFORMACAO_NOME_CONT" ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Parecer" UnboundType="String" FieldName="PARECER_TEXTO" ShowInCustomizationForm="True" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Responsável" UnboundType="String" FieldName="RESPONSAVEL_NOME" ShowInCustomizationForm="True" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Serviço" FieldName="BOLETIM_INFORMACAO_TIPO_SERV" ShowInCustomizationForm="True" VisibleIndex="6" Width="80px">
                            <PropertiesComboBox>
                                <Items>
                                    <dx:ListEditItem Text="Baixa normal" Value="7" />
                                    <dx:ListEditItem Text="Baixa retroativa" Value="8" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="0" Width="75px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="parecer" Text="Parecer">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewCommandColumn Caption="#" ShowInCustomizationForm="True" VisibleIndex="11" Width="260px">
                            <CustomButtons>
                               <%-- <dx:GridViewCommandColumnCustomButton ID="assumir" Text="Assumir análise">
                                </dx:GridViewCommandColumnCustomButton>--%>
                                <dx:GridViewCommandColumnCustomButton ID="enviar_para_usuario" Text="Execução Fiscal">
                                </dx:GridViewCommandColumnCustomButton>
                                 <dx:GridViewCommandColumnCustomButton ID="finalizar" Text="Finalizar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="cancelar" Text="Cancelar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="visualizar_motivo_cancelamento" Text="Informações sobre o cancelamento">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>                        
                    </Columns>
                                         
                </dx:ASPxGridView>
                <cc1:FSqlDataSource ID="fSqlAnaliseBaixaDA" runat="server"></cc1:FSqlDataSource>

                    <dx:ASPxPanel ID="ASPxPanel2" runat="server" Width="100%" Height="30px">
                    <Paddings Padding="5px" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <div align="right">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxPanel ID="ASPxPanel5" runat="server" Height="15px" Width="30px" BackColor="#FFDEAD">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel6" runat="server" Text="Aguardando Parecer Dívida Ativa">
                                            </dx:ASPxLabel>
                                        </td>

                                        <td>
                                            <dx:ASPxPanel ID="ASPxPanel7" runat="server" Height="15px" Width="30px" BackColor="#D8BFD8">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel15" runat="server" Text="Aguardando Parecer Execução Fiscal">
                                            </dx:ASPxLabel>
                                        </td>

                                        <td>
                                            <dx:ASPxPanel ID="ASPxPanel6" runat="server" Height="15px" Width="30px" BackColor="LightGreen">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel13" runat="server" Text="Aguardando análise de documentos">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxPanel ID="ASPxPanel3" runat="server" Height="15px" Width="30px" BackColor="#b3e5fc">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel8" runat="server" Text="Aguardando envio documentos">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxPanel ID="ASPxPanel4" runat="server" Height="15px" Width="30px" BackColor="#fff59d">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel16" runat="server" Text="Aguardando retificação documentos">
                                            </dx:ASPxLabel>
                                        </td>

                                         <td>
                                            <dx:ASPxPanel ID="ASPxPanel8" runat="server" Height="15px" Width="30px" BackColor="#FF6347">
                                                <PanelCollection>
                                                    <dx:PanelContent runat="server">
                                                    </dx:PanelContent>
                                                </PanelCollection>
                                                <Border BorderColor="Black" BorderWidth="1px" />
                                            </dx:ASPxPanel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel Theme="MetropolisBlue" ID="ASPxLabel18" runat="server" Text="Empreendimento Baixado">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                    <Border BorderColor="Black" />
                </dx:ASPxPanel>
                <br />

            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <dx:ASPxHiddenField ID="hfIdEnviarParaUsuario" ClientInstanceName="hfIdEnviarParaUsuario" runat="server"></dx:ASPxHiddenField>

 <%--   <dx:ASPxPopupControl ID="popupEnviarParaUsuario" ClientInstanceName="popupEnviarParaUsuario" runat="server" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" HeaderText="Enviar para usuário" Width="500px">
        <ClientSideEvents PopUp="function(s, e) { cbxUsuario.SetValue(null); }" />
        <ContentStyle>
            <Paddings PaddingTop="0px" />
        </ContentStyle>
        <HeaderStyle Font-Size="20pt" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Usuário"></dx:ASPxLabel>
                        </td>
                        <td style="width: 100%">
                            <dx:ASPxComboBox ID="cbxUsuario" ClientInstanceName="cbxUsuario" ValueField="Id" TextField="Nome" ValueType="System.Int32" runat="server" Width="100%">
                                <ValidationSettings Display="Dynamic" ValidationGroup="envParaUsuario">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div align="center">
                                <table>
                                    <tr>
                                        <td style="width: 100px">
                                            <dx:ASPxButton ID="btConfirmarUsuario" AutoPostBack="false" runat="server" Text="Confirmar" ValidationGroup="envParaUsuario">
                                                <ClientSideEvents Click="function(s, e) {
                                                                                         if (ASPxClientEdit.ValidateGroup('envParaUsuario'))
                                                                                            callbackEnviarParaUsuario.PerformCallback(hfIdEnviarParaUsuario.Get('idBoletim'));
                                                                                     }" />
                                                <Image IconID="actions_apply_16x16">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>
                                        <td style="width: 100px">
                                            <dx:ASPxButton ID="btCancelarPopupUsuario" AutoPostBack="false" runat="server" Text="Cancelar" RenderMode="Link">
                                                <ClientSideEvents Click="function(s, e) {
                                                                                         popupEnviarParaUsuario.Hide();
                                                                                         hfIdEnviarParaUsuario.Clear();
                                                                                     }" />
                                            </dx:ASPxButton>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCallback ID="callbackEnviarParaUsuario" ClientInstanceName="callbackEnviarParaUsuario" runat="server" OnCallback="callbackEnviarParaUsuario_Callback">
                    <ClientSideEvents BeginCallback="function(s, e) {loadPanelEnvParaUsuario.Show();}"
                        EndCallback="function(s, e) {
                                                                     gridBoletinsBaixa.Refresh();
                                                                     popupEnviarParaUsuario.Hide();
                                                                     loadPanelEnvParaUsuario.Hide();
                                                                     hfIdEnviarParaUsuario.Clear();
                                                                 }"
                        CallbackComplete="function(s, e) {
                                                          if (e.result.contains('erro')) {
                                                              MostrarAvisoPopup('Ocorreu um erro ao tentar enviar a análise para outro usuário. Token: ' + e.result.split('|')[1]);
                                                          } else {
                                                              MostrarAvisoPopup(e.result);
                                                          }
                                                      }" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadPanelEnvParaUsuario" ClientInstanceName="loadPanelEnvParaUsuario" Modal="true" Text="Carregando..." runat="server"></dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>--%>

 <%--   <dx:ASPxPopupControl ID="popupConfirmacaoAssumirAnalise" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server" ClientInstanceName="popupConfirmacaoAssumirAnalise" ShowHeader="False" Width="400px">
        <ClientSideEvents Closing="function(s, e) {
                                                   hfIdAssumirAnalise.Clear();
                                               }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <div align="center">
                    <table>
                        <tr>
                            <td colspan="2">
                                <dx:ASPxLabel ID="ASPxLabel1" Font-Size="Medium" runat="server" Text="Deseja assumir esta análise de documentação?">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btConfirmar" runat="server" Text="Confirmar" AutoPostBack="false" Width="100px">
                                        <ClientSideEvents Click="function(s, e) {
                                                                                 callbackAssumirAnaliseDocumentacao.PerformCallback(hfIdAssumirAnalise.Get('idAnalise'));
                                                                             }" />
                                        <Image IconID="actions_apply_16x16">
                                        </Image>
                                    </dx:ASPxButton>
                                </div>
                            </td>
                            <td>
                                <div align="center">
                                    <dx:ASPxButton ID="btCancelar" RenderMode="Link" runat="server" Text="Cancelar" AutoPostBack="false" Width="100px">
                                        <ClientSideEvents Click="function(s, e) {popupConfirmacaoAssumirAnalise.Hide();}" />
                                    </dx:ASPxButton>
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>--%>

 <%-- <dx:ASPxCallback ID="callbackAssumirAnaliseDocumentacao" ClientInstanceName="callbackAssumirAnaliseDocumentacao" runat="server" OnCallback="callbackAssumirAnaliseDocumentacao_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
                                                         loadAssumindoAnalise.Show();
                                                     }"
            CallbackComplete="function(s, e) {
                                              popupConfirmacaoAssumirAnalise.Hide();
                                              loadAssumindoAnalise.Hide();
                                              MostrarAvisoPopup(e.result);
                                          }"
            EndCallback="function(s, e) {
                                            gridBoletinsBaixa.Refresh();
                                        }" />
    </dx:ASPxCallback>--%>

    <dx:ASPxCallback ID="callbackEnviarParaEF" ClientInstanceName="callbackEnviarParaEF" runat="server" OnCallback="callbackEnviarParaEF_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {                                                        
                                                     }"
            CallbackComplete="function(s, e) {                                              
                                              //loadAssumindoAnalise.Hide();
                                              loadEnviandoParaEF.Hide();
                                              MostrarAvisoPopup(e.result);
                                          }"
            EndCallback="function(s, e) {
                                           
                                            gridBoletinsBaixa.Refresh();
                                        }" />
    </dx:ASPxCallback>

    <dx:ASPxLoadingPanel ID="loadEnviandoParaEF" ClientInstanceName="loadEnviandoParaEF" Modal="true" Text="Enviando para Execução Fiscal." runat="server"></dx:ASPxLoadingPanel>
    <%--<dx:ASPxLoadingPanel ID="loadAssumindoAnalise" ClientInstanceName="loadAssumindoAnalise" Modal="true" Text="Assumindo análise de documentação" runat="server"></dx:ASPxLoadingPanel>--%>

    <dx:ASPxHiddenField ID="hfIdAssumirAnalise" ClientInstanceName="hfIdAssumirAnalise" runat="server"></dx:ASPxHiddenField>

    <dx:ASPxPopupControl ID="popupCancelarBicim" ClientInstanceName="popupCancelarBicim" Theme="MetropolisBlue" Width="500px" HeaderText="Cancelar BICIM" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" Modal="true" runat="server">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <table style="width: 100%">
                    <tr>
                        <td colspan="2">
                            <%--O texto desta label é atribuido por JavaScript no momento do click do link no grid de boletins--%>
                            <dx:ASPxLabel ID="lblCancelamentoBicim" runat="server" Theme="MetropolisBlue" ClientInstanceName="lblCancelamentoBicim" Font-Bold="False" Font-Size="Medium" EncodeHtml="False"></dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Motivo do cancelamento" Theme="MetropolisBlue" Font-Bold="True" Font-Size="Medium"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxMemo ID="memoMotivoCancelamento" ClientInstanceName="memoMotivoCancelamento" runat="server" Height="71px" Theme="MetropolisBlue" Width="495px"></dx:ASPxMemo>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="* Esta mensagem aparecerá para as contabilidades" Theme="MetropolisBlue" ForeColor="Aqua" Font-Bold="true" Font-Size="Medium"></dx:ASPxLabel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btConfirmarCancelamento" runat="server" Text="Confirmar" Theme="MetropolisBlue" Width="120px" AutoPostBack="False" Height="25px">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 if (memoMotivoCancelamento.GetText() != '') {
                                                                     loadPanelCancelarBicim.Show();
                                                                     callbackCancelarBicim.PerformCallback(hfIdBoletimCancelar.Get('idBoletim'));
                                                                 } else {
                                                                     MostrarAvisoPopup('É necessário escrever um motivo para o cancelamento do BICIM.');
                                                                 }
                                                             }" />
                                    <Image IconID="content_checkbox_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                        <td>
                            <div align="center">
                                <dx:ASPxButton ID="btCancelarCancelamento" runat="server" Text="Cancelar" Theme="MetropolisBlue" Width="120px" AutoPostBack="False" Height="25px">
                                    <ClientSideEvents Click="function(s, e) {popupCancelarBicim.Hide();}" />
                                    <Image IconID="actions_close_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <dx:ASPxHiddenField ID="hfIdBoletimCancelar" ClientInstanceName="hfIdBoletimCancelar" runat="server"></dx:ASPxHiddenField>
              
                  <dx:ASPxCallback ID="callbackCancelarBicim" ClientInstanceName="callbackCancelarBicim" runat="server" OnCallback="callbackCancelarBicim_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
                                                            gridBoletinsBaixa.Refresh();
                                                            loadPanelCancelarBicim.Hide();
                                                            MostrarAvisoPopup(e.result);
                                                            popupCancelarBicim.Hide();
                                                        }" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadPanelCancelarBicim" ClientInstanceName="loadPanelCancelarBicim" Modal="true" Text="Cancelando BICIM, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="popupVisualizarMotivCanc" Width="500px" Height="100px" ClientInstanceName="popupVisualizarMotivCanc" Modal="true" PopupVerticalAlign="WindowCenter" PopupHorizontalAlign="WindowCenter" runat="server" HeaderText="Sobre o cancelamento">
        <HeaderStyle>
            <Paddings PaddingBottom="0px" PaddingTop="0px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxCallbackPanel ID="callbackVisualizarMotivoCancBicim" ClientInstanceName="callbackVisualizarMotivoCancBicim" LoadingPanelText="Carregando..." runat="server" Width="100%" OnCallback="callbackVisualizarMotivoCancBicim_Callback">
                    <ClientSideEvents EndCallback="function(s, e) { popupVisualizarMotivCanc.UpdatePosition(); }" />
                    <PanelCollection>
                        <dx:PanelContent>
                            <div align="left">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 160px">
                                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Font-Size="Small" Text="Usuário de cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblUsuarioCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel12" Font-Size="Small" runat="server" Text="Data do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lblDataCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <dx:ASPxLabel ID="ASPxLabel14" Font-Size="Small" runat="server" Text="Motivo do cancelamento" Font-Bold="true"></dx:ASPxLabel>
                                            <br />
                                            <dx:ASPxLabel ID="lblMotivoCancelamento" Font-Size="Small" runat="server" Text=""></dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxLoadingPanel ID="loadPanelCarregandopopupParecer" ClientInstanceName="loadPanelCarregandopopupParecer" Modal="true" Text="carregando..." runat="server"></dx:ASPxLoadingPanel>

    <dx:ASPxPopupControl ID="popupParecerDA" ClientInstanceName="popupParecerDA" runat="server" HeaderText="Parecer Divida Ativa" Width="600px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ClientSideEvents Shown="function(s,e){ loadCarregando.Hide(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table style="width: 100%">
                    <tr style="font-weight: 700">
                        <td valign="top">
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Parecer">
                            </dx:ASPxLabel>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxMemo ID="memoParecer" ClientInstanceName="memoParecer" runat="server" Height="71px" Theme="MetropolisBlue" Width="495px"></dx:ASPxMemo>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align: center" colspan="2">
                            <dx:ASPxButton ID="btGravarParecer" UseSubmitBehavior="false" AutoPostBack="false" ValidationGroup="valParecerFinal" runat="server" Text="Gravar Parecer">
                                <ClientSideEvents Click="function(s, e) { 
                                                             console.log(memoParecer.GetText());
                                                            if (memoParecer.GetText() != '') {
                                                                loadGravarParecer.Show()           
	                                                            CallbackGravarParecer.PerformCallback(memoParecer.GetText() + '|' + hfRowIndex.Get('idAnalise'));
	                                                            } else {
	                                                            MostrarAvisoPopup('É necessário escrever um motivo para o cancelamento do BICIM.');
                                                            }
                                                     
                                                     }" />
                                <Image IconID="actions_apply_16x16">
                                </Image>
                            </dx:ASPxButton>
                            &nbsp;
                        &nbsp;
                        <dx:ASPxButton ID="ASPxButton3" UseSubmitBehavior="false" runat="server" Text="Cancelar" AutoPostBack="False" RenderMode="Link">
                            <ClientSideEvents Click="function(s,e){popupParecerDA.Hide();}" />
                        </dx:ASPxButton>
                        </td>
                    </tr>
                </table>

            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxCallback ID="CallbackGravarParecer" ClientInstanceName="CallbackGravarParecer" runat="server" OnCallback="CallbackGravarParecer_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
                                                            popupParecerDA.Hide();
                                                            loadGravarParecer.Hide();
                                                            MostrarAvisoPopup(e.result, '#4682B4', 'white', 5000);
                                                        }" 
            EndCallback="function(s, e) {
                                            gridBoletinsBaixa.Refresh();
                                        }"/>
    </dx:ASPxCallback>

     <dx:ASPxCallback ID="callbackFinalizarProcesso" ClientInstanceName="callbackFinalizarProcesso" runat="server" OnCallback="CallbackFinalizarProcesso_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
                                                            loadFinalizar.Hide();
                                                            MostrarAvisoPopup(e.result, '#4682B4', 'white', 5000);
                                                        }" 
            EndCallback="function(s, e) {
                                            gridBoletinsBaixa.Refresh();
                                        }"/>
    </dx:ASPxCallback>

    

    <dx:ASPxLoadingPanel ID="loadGravarParecer" ClientInstanceName="loadGravarParecer" Modal="true" Text="Gravando Parecer..." runat="server"></dx:ASPxLoadingPanel>

    <dx:ASPxHiddenField ID="hfRowIndex" ClientInstanceName="hfRowIndex" runat="server"></dx:ASPxHiddenField>

    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" ClientInstanceName="loadCarregando" Modal="true" Text="Carregando..." runat="server"></dx:ASPxLoadingPanel>

    <dx:ASPxLoadingPanel ID="loadFinalizar" ClientInstanceName="loadFinalizar" Modal="true" Text="Finalziando Processo..." runat="server"></dx:ASPxLoadingPanel>

    
</asp:Content>
