<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCInfoBoletim.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCInfoBoletim" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<style type="text/css">
    .auto-style1 {
        width: 110px;
        height: 23px;
    }

    .auto-style2 {
        height: 23px;
    }
</style>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Informações do BICIM">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td colspan="7">
                        <dx:ASPxPanel ID="panelEmpresaInscritaEmOficio" runat="server" Width="100%" ClientVisible="false">
                            <PanelCollection>
                                <dx:PanelContent>
                                    <table>
                                        <tr>
                                            <td>
                                                <dx:ASPxLabel ID="lblEmpresaInscritaEmOficio" runat="server" Text="Aviso, a empresa |EMPRESA| está inscrita em ofício! Favor verificar." ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                    </td>
                </tr>
                <tr>
                    <td colspan="7">
                        <dx:ASPxPanel ID="panelConsultaLiberadaManualmente" runat="server" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent>
                                    <table>
                                        <tr>
                                            <td style="width: 140px">
                                                <dx:ASPxLabel Style="border-left: 6px" ID="ASPxLabel20" runat="server" Text="Atenção!" ForeColor="Red" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <table cellpadding="0" padding="0" border="0" cellspacing="0">
                                                    <tr>
                                                        <td>
                                                            <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="A consulta deste boletim foi liberada manualmente pelo Portal do Cidadão," ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                                        </td>
                                                        <td>&nbsp
                                                            <dx:ASPxButton ID="btDownloadArquivoLiberacaoConsulta" UseSubmitBehavior="false" runat="server" Text="clique aqui" RenderMode="Link" AutoPostBack="False" Font-Bold="True" Font-Size="Small"></dx:ASPxButton>
                                                            &nbsp
                                                        </td>
                                                        <td>
                                                            <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="para visualizar o arquivo que foi anexado para liberar a consulta." ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 140px">
                                                <dx:ASPxLabel Style="border-left: 6px" ID="ASPxLabel23" runat="server" Text="Usuário de liberação:" ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="lblUsuarioLiberacao" runat="server" Text="" ForeColor="#3A72C6" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 140px">
                                                <dx:ASPxLabel Style="border-left: 6px" ID="ASPxLabel22" runat="server" Text="Motivo da liberação:" ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="lblMotivoLiberacao" runat="server" Text="" ForeColor="#3A72C6" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 140px">
                                                <dx:ASPxLabel Style="border-left: 6px" ID="ASPxLabel21" runat="server" Text="Data da liberação:" ForeColor="#3A72C6" Font-Bold="True" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                            <td>
                                                <dx:ASPxLabel ID="lblDataLiberacao" runat="server" Text="" ForeColor="#3A72C6" Font-Size="Small"></dx:ASPxLabel>
                                            </td>
                                        </tr>
                                    </table>
                                    <br />
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                    </td>
                </tr>
                <tr>
                    <td style="width: 130px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Nrº consulta viabilidade"></dx:ASPxLabel>
                    </td>
                    <td style="width: 150px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxNrConsulta" runat="server" Width="150px"></dx:ASPxTextBox>
                    </td>
                    <td>
                        <dx:ASPxButton ID="btDownloadRelatorioConsulta" UseSubmitBehavior="false" runat="server" Text="" AutoPostBack="false">
                            <Image IconID="zoom_zoom_16x16">
                            </Image>
                            <Border BorderStyle="None" />
                        </dx:ASPxButton>
                    </td>
                    <td style="width: 85px">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Tipo de serviço"></dx:ASPxLabel>
                    </td>
                    <td style="width: 180px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxTipoServico" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 100px">
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Data de cadastro"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxDtCadastro" runat="server" Width="150px"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td style="width: 130px;">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Razão social"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxRazaoSocial" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Nome fantasia"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxNomeFantasia" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Razão social anterior"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxRazaoSocialAnt" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td style="width: 130px">
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="CNPJ/CPF" Width="100%"></dx:ASPxLabel>
                    </td>
                    <td style="width: 133px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxCnpjCpf" runat="server" Width="132px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 92px">
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Data de abertura"></dx:ASPxLabel>
                    </td>
                    <td style="width: 73px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxDtAbertura" ClientInstanceName="tbxDtAbertura" runat="server" Width="70px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 31px">
                        <dx:ASPxButton ID="btEditarDtAbertura" UseSubmitBehavior="false" runat="server" Text="" AutoPostBack="false">
                            <ClientSideEvents Click="function(s, e) {
                                                         var text = tbxDtAbertura.GetText();
                                                         var dia = text.substring(0, text.indexOf('/'));
                                                         var mes = text.substring(text.indexOf('/') + 1, text.length).substring(0, text.indexOf('/')) - 1;
                                                         var ano = text.substring(text.indexOf('/') + 1, text.length).substring(text.indexOf('/') + 1);
                                                         dtEditDataDeAberturaNova.SetDate(new Date(ano, mes, dia));
                                                         popupEditarDataDeAbertura.Show();
                                                     }" />
                            <Image IconID="actions_clear_16x16">
                            </Image>
                        </dx:ASPxButton>
                    </td>
                    <td style="width: 122px">
                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Data de encerramento"></dx:ASPxLabel>
                    </td>
                    <td style="width: 73px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxDtEncerramento" runat="server" Width="70px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 92px">
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Tipo de empresa"></dx:ASPxLabel>
                    </td>
                    <td style="width: 83px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxTipoEmpresa" runat="server" Width="80px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 32px">
                        <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="CMC"></dx:ASPxLabel>
                    </td>
                    <td style="width: 43px">
                        <dx:ASPxTextBox ID="tbxCmc" ReadOnly="true" runat="server" Width="45px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 82px">
                        <dx:ASPxLabel ID="ASPxLabel25" runat="server" Text="Nat. jurídica"></dx:ASPxLabel>
                    </td>
                    <td style="width: 200px">
                        <dx:ASPxTextBox ID="txtNaturezaJuridica" ReadOnly="true" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td style="width: 130px">
                        <dx:ASPxLabel ID="ASPxLabel" runat="server" Text="Telefone comercial"></dx:ASPxLabel>
                    </td>
                    <td style="width: 173px">
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxTelComercial" runat="server" Width="170px"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 42px">
                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="E-mail" Width="40px"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxEmail" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                    <td style="width: 50px">
                        <dx:ASPxCheckBox ID="cbxEhMei" ClientInstanceName="cbxEhMei" Text="É MEI" ReadOnly="true" runat="server"></dx:ASPxCheckBox>
                    </td>
                    <td style="width: 50px">
                        <dx:ASPxCheckBox ID="cbxEhMe" ClientInstanceName="cbxEhMe" Text="É ME" ReadOnly="true" runat="server"></dx:ASPxCheckBox>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td style="width: 130px;">
                        <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Nº de sócios"></dx:ASPxLabel>
                    </td>
                    <td style="width: 63px;">
                        <dx:ASPxTextBox ReadOnly="true" Enabled="false" ID="tbxSocios" runat="server" Width="60px">
                        </dx:ASPxTextBox>
                    </td>
                    <td style="width: 102px;">
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Nº de empregados"></dx:ASPxLabel>
                    </td>
                    <td style="width: 63px;">
                        <dx:ASPxTextBox ReadOnly="true" Enabled="false" ID="tbxEmpregados" runat="server" Width="60px">
                        </dx:ASPxTextBox>
                    </td>
                    <td style="width: 162px;">
                        <dx:ASPxLabel ID="ASPxLabel24" runat="server" Text="Nº total de pessoas envolvidas"></dx:ASPxLabel>
                    </td>
                    <td style="width: 63px;">
                        <dx:ASPxTextBox ReadOnly="true" Enabled="false" ID="tbxTotalPessoasEnvolvidas" runat="server" Width="60px">
                        </dx:ASPxTextBox>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td valign="top" style="width: 130px">
                        <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Observações"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxMemo ReadOnly="true" ID="memoObservacoes" runat="server" Rows="4" Width="100%"></dx:ASPxMemo>
                    </td>
                </tr>
            </table>
            <table style="width: 100%">
                <tr>
                    <td style="width: 120px">
                        <dx:ASPxCheckBox ID="cbxEmiteNotaBlu" ClientInstanceName="cbxEmiteNotaBlu" Text="Emite Nota Blu" ReadOnly="true" runat="server"></dx:ASPxCheckBox>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<dx:ASPxRoundPanel ID="ASPxRoundPanel2" HeaderText="Endereço" runat="server" Width="100%">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <table style="width: 100%">
                <tr>
                    <td valign="top" class="auto-style1">
                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Endereço completo"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxEndereco" runat="server" Width="100%"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" style="width: 110px">
                        <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Área utilizada"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxTextBox ReadOnly="true" ID="tbxAreaUtilizada" runat="server" Width="80px" HorizontalAlign="Right"></dx:ASPxTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxButton ID="btVisualizarEnderecosDaConsulta" runat="server" AutoPostBack="false" Text="Visualizar endereços da consulta" RenderMode="Link">
                            <ClientSideEvents Click="function(s, e) { popupEnderecosDaConsulta.Show(); }" />
                        </dx:ASPxButton>
                    </td>
                </tr>
            </table>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<dx:ASPxPopupControl ID="popupEditarDataDeAbertura" ClientInstanceName="popupEditarDataDeAbertura" HeaderText="Editar" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="300px" runat="server">
    <ContentCollection>
        <dx:PopupControlContentControl>
            <table style="width: 100%">
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel26" runat="server" Text="Data de abertura"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxDateEdit ID="dtEditDataDeAberturaNova" ClientInstanceName="dtEditDataDeAberturaNova" UseMaskBehavior="true" AllowNull="false" runat="server" Width="100%"></dx:ASPxDateEdit>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div align="right">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btAtualizarDataAbertura" UseSubmitBehavior="false" runat="server" AutoPostBack="false" Text="Atualizar" RenderMode="Link">
                                            <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel('Carregando, por favor aguarde...'); callbackAtualizarDataAbertura.PerformCallback('$replace$'); }" />
                                        </dx:ASPxButton>
                                    </td>
                                    <td style="padding-left: 5px">
                                        <dx:ASPxButton ID="btCancelarEditDataAbertura" UseSubmitBehavior="false" runat="server" AutoPostBack="false" Text="Cancelar" RenderMode="Link">
                                            <ClientSideEvents Click="function(s, e) { popupEditarDataDeAbertura.Hide(); }" />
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
<dx:ASPxCallback ID="callbackAtualizarDataAbertura" ClientInstanceName="callbackAtualizarDataAbertura" OnCallback="callbackAtualizarDataAbertura_Callback" runat="server">
    <ClientSideEvents CallbackComplete="function(s, e) { tbxDtAbertura.SetText(dtEditDataDeAberturaNova.GetText()); popupEditarDataDeAbertura.Hide(); EsconderFLoadingPanel(); }" />
</dx:ASPxCallback>
<dx:ASPxPopupControl ID="popupEnderecosDaConsulta" ClientInstanceName="popupEnderecosDaConsulta" runat="server" HeaderText="Endereços da consulta" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" Width="700px">
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxGridView ID="gvEnderecos" ClientInstanceName="gvEnderecos" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Rua" FieldName="Logradouro.Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="70px" Caption="Nrº" FieldName="Numero" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Bairro" FieldName="Bairro.Descricao" ShowInCustomizationForm="True" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Complemento" FieldName="Complemento" ShowInCustomizationForm="True" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="70px" Caption="CEP" FieldName="Cep" ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Logradouro.Id" FieldName="Logradouro.Id" Visible="false">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Bairro.Id" FieldName="Bairro.Id" Visible="false">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" AllowSort="false" />
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Endereços da Consulta" />
                </dx:ASPxGridView>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
