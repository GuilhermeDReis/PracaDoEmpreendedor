<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCEncerrarAnaliseBoletim.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCEncerrarAnaliseBoletim" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx1" %>

<script type="text/javascript">

    var textIndeferido = 'Observe o parecer técnico informado para cada documento anexo.';

    var idNaturezaJuridicaSelecionadaEncAnalise = 0;

    function OnGetRowValues(value) {
        idNaturezaJuridicaSelecionadaEncAnalise = value;
    }

    function OnGetRowValuesTributacao(value) {
        EsconderFLoadingPanel();
        if (value == '9999') {
            gridLkpAtivTributacao.SetValue(null);
            MostrarAvisoPopup('A alteração da atividade para tributação para enquadrar ou desenquadrar um cadastro no regime de tributação fixa somente pode ser efetuada mediante solicitação via RE-Fixo/D-Fixo. Em caso de dúvidas, entrar em contato com o responsável pelo setor de fiscalização de tributos.');
        }
    }

</script>

<style type="text/css">
    .auto-style1 {
        height: 21px;
    }
</style>
<div>
    <dx:ASPxButton ID="btVisualizarIndeferimentosAnteriores" runat="server" Text="Visualizar indeferimentos anteriores" RenderMode="Link" AutoPostBack="false">
        <ClientSideEvents Click="function(s, e) { MostrarFLoadingPanel(); callbackVisualizarIndeferimentosAnteriores.PerformCallback(); }" />
    </dx:ASPxButton>
</div>
<div style="text-align: right; float: right;">
    <table>
        <tr>
            <td colspan="2">
                <dx:ASPxLabel ID="lblAnaliseEncerrada" runat="server" Text="* Análise já encerrada" Font-Bold="True" Font-Size="Medium" ForeColor="#0090C6" ClientVisible="False"></dx:ASPxLabel>
            </td>
        </tr>
        <tr>
            <td>
                <dx:ASPxButton ID="btVisualizarAlvara" UseSubmitBehavior="false" runat="server" Text="Alvará" ClientVisible="false" AutoPostBack="False" Height="30px" Theme="MetropolisBlue" Width="135px">
                    <ClientSideEvents Click="function(s, e) {popupVisualizarAlvara.Show();}" />
                    <Image IconID="zoom_zoom_16x16">
                    </Image>
                </dx:ASPxButton>
            </td>
            <td>
                <dx:ASPxButton AutoPostBack="false" ID="ASPxButton1" UseSubmitBehavior="false" runat="server" Text="Encerrar análise do BICIM" Height="30px" Width="250px">
                    <Image IconID="actions_apply_16x16">
                    </Image>
                    <ClientSideEvents Click="function(s, e) {cbVerifcarPodeEncerar.PerformCallback();}" />
                </dx:ASPxButton>
            </td>
        </tr>
    </table>
</div>

<dx:ASPxPopupControl ID="popupParecerFinal" ClientInstanceName="popupParecerFinal" runat="server" HeaderText="Parecer Final" Width="600px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table style="width: 100%">
                <tr>
                    <td style="width: 50px">
                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Situação">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxRadioButtonList ID="rblDeferido" ClientInstanceName="rblDeferido" runat="server" ValueType="System.Int32" ItemSpacing="30px" RepeatDirection="Horizontal">
                            <ClientSideEvents SelectedIndexChanged="" />
                            <Items>
                                <dx:ListEditItem Text="Deferido" Value="2" />
                                <dx:ListEditItem Text="Indeferido" Value="3" />
                            </Items>
                            <ValidationSettings Display="Dynamic" ValidationGroup="valParecerFinal">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxRadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Parecer">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxMemo ID="memoParecer" ClientInstanceName="memoParecer" runat="server" Rows="10" Width="100%" Theme="MetropolisBlue"></dx:ASPxMemo>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center" colspan="2">
                        <dx:ASPxButton ID="btAbrirPopupCadastramentoDeDados" UseSubmitBehavior="false" ValidationGroup="valParecerFinal" runat="server" Text="Encerrar análise" OnClick="btAbrirPopupCadastramentoDeDados_Click">
                            <ClientSideEvents Click="function(s, e) {
                                                        if (ASPxClientEdit.ValidateGroup('valParecerFinal')) {
                                                            if (rblDeferido.GetValue() == 3 && memoParecer.GetText() == '')
                                                            {
                                                                MostrarAvisoPopup('Obrigatório informar um parecer quando for indeferir um BICIM');
                                                                e.processOnServer = false;
                                                                return;
                                                            } else if (rblDeferido.GetValue() == 3 && memoParecer.GetText() != '') {
                                                                e.processOnServer = true;
                                                                loadPanelEncerrarAnalise.Show();
                                                                return;
                                                            } else if (rblDeferido.GetValue() == 2) {
                                                                e.processOnServer = false;
                                                                popupCadastrarUltimosDados.Show();
                                                            }
                                                        } else {
                                                            e.processOnServer = false;
                                                        }
                                                     }" />
                            <Image IconID="actions_apply_16x16">
                            </Image>
                        </dx:ASPxButton>
                        &nbsp;
                        &nbsp;
                        <dx:ASPxButton ID="ASPxButton3" UseSubmitBehavior="false" runat="server" Text="Cancelar" AutoPostBack="False" RenderMode="Link">
                            <ClientSideEvents Click="function(s,e){popupParecerFinal.Hide();}" />
                        </dx:ASPxButton>
                    </td>
                </tr>
            </table>

        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

<dx:ASPxPopupControl ID="popupCadastrarUltimosDados" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" ClientInstanceName="popupCadastrarUltimosDados" runat="server" HeaderText="Informações complementares" Width="650px">
    <ClientSideEvents PopUp="function(s, e) {
                                 gridLkpAtivEconomica.SetValue(null);
                                 cbxRegimeEmpresarial.SetSelectedIndex(-1);
                                 cbxCaracteristica.SetSelectedIndex(-1);
                                 cbxTituloAlvara.SetSelectedIndex(-1);
                             }" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table style="width: 100%">
                <tr>
                    <td style="width: 120px">
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Atividade econômica"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxGridLookup ID="gridLkpAtivEconomica" ClientInstanceName="gridLkpAtivEconomica" runat="server" AutoGenerateColumns="False" DataSourceID="odsAtivEconomica" OnLoad="gridLkpAtivEconomica_Load" Width="100%" KeyFieldName="Id" MultiTextSeparator="-" TextFormatString="{0} - {1}" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains">
                            <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}" />
                            <GridViewProperties>
                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" EnableRowHotTrack="True"></SettingsBehavior>
                                <SettingsPager PageSize="6">
                                </SettingsPager>
                            </GridViewProperties>
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxGridLookup>
                    </td>
                </tr>
                <tr>
                    <td style="width: 120px">
                        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Atividade tributação"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxGridLookup ID="gridLkpAtivTributacao" ClientInstanceName="gridLkpAtivTributacao" runat="server" Width="100%"
                            AutoGenerateColumns="False" DataSourceID="odsAtivTributacao" KeyFieldName="Id" OnLoad="gridLkpAtivTributacao_Load"
                            MultiTextSeparator="-" TextFormatString="{0} - {1}" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" OnInit="gridLkpAtivTributacao_Init">
                            <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}"
                                ValueChanged="function(s, e) {
                                                  MostrarFLoadingPanel();
                                                  var grid = s.GetGridView();
                                                  grid.GetRowValues(grid.GetFocusedRowIndex(), 'Codigo', OnGetRowValuesTributacao);
                                              }" />
                            <GridViewProperties>
                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" EnableRowHotTrack="True"></SettingsBehavior>
                                <SettingsPager PageSize="6">
                                </SettingsPager>
                            </GridViewProperties>
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxGridLookup>
                    </td>
                </tr>
                <tr>
                    <td style="width: 120px">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Natureza jurídica"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxGridLookup ID="gridLkpNaturezaJuridica" runat="server" ClientInstanceName="gridLkpNaturezaJuridica" Width="100%"
                            KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsNaturezaJuridica" OnLoad="gridLkpNaturezaJuridica_Load"
                            MultiTextSeparator="-" TextFormatString="{0} - {1}" IncrementalFilteringDelay="200" IncrementalFilteringMode="Contains" OnInit="gridLkpNaturezaJuridica_Init">
                            <ClientSideEvents GotFocus="function(s, e) {s.ShowDropDown();}"
                                Init="function(s, e) {
                                                  var grid = s.GetGridView();
                                                  grid.GetRowValues(grid.GetFocusedRowIndex(), 'Id', OnGetRowValues);
                                              }"
                                ValueChanged="function(s, e) {
                                                  var grid = s.GetGridView();
                                                  grid.GetRowValues(grid.GetFocusedRowIndex(), 'Id', OnGetRowValues);
                                              }" />
                            <GridViewProperties>
                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" EnableRowHotTrack="True"></SettingsBehavior>
                                <SettingsPager PageSize="6">
                                </SettingsPager>
                            </GridViewProperties>
                            <Columns>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxGridLookup>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Regime empresarial"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxRegimeEmpresarial" ClientInstanceName="cbxRegimeEmpresarial" runat="server" ValueType="System.String" Width="100%">
                            <Items>
                                <dx:ListEditItem Text="Auto lançado / Homologado" Value="A" />
                                <dx:ListEditItem Text="Fixo / Autônomo" Value="F" />
                                <dx:ListEditItem Text="Não incide ISS" Value="N" />
                                <dx:ListEditItem Text="Estimativa por atividade" Value="M" />
                                <dx:ListEditItem Text="Estimativa por receita tributa" Value="T" />
                                <dx:ListEditItem Text="Estimativa por tributo" Value="E" />
                            </Items>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Característica"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxCaracteristica" ClientInstanceName="cbxCaracteristica" runat="server" ValueType="System.Int32" Width="100%" DataSourceID="odsCaracteristica" ValueField="Id">
                            <Columns>
                                <dx:ListBoxColumn Caption="Código" FieldName="Codigo" Width="50px" />
                                <dx:ListBoxColumn Caption="Descrição" FieldName="Descricao" />
                            </Columns>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                     <td>
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Porte da Empresa"></dx:ASPxLabel>
                    </td>
                    <td >

                        <dx:ASPxComboBox ID="cbPorteEmpresa" ClientInstanceName="cbPorteEmpresa" OnInit="cbPorteEmpresa_Init"  runat="server" ValueType="System.String" Width="100%">
                            <Items>
                                <%--<dx:ListEditItem Text="MEI" Value="MEI"  />--%>
                                <dx:ListEditItem Text="ME" Value="ME" />
                                <dx:ListEditItem Text="EPP" Value="EPP" />
                                <dx:ListEditItem Text="DEMAIS" Value="DEMAIS"  />

                            </Items>
                            <ValidationSettings Display="Dynamic" ValidationGroup="infsComplementares">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
                                                                        
                                                 if (cbPorteEmpresa.GetSelectedItem().value == 'ME') {
                                                        cbxEhME.SetChecked(true);
                                                        cbxEhMei.SetChecked(false);
                                                    }
                                                 if (cbPorteEmpresa.GetSelectedItem().value == 'MEI') {
                                                        cbxEhME.SetChecked(false);
                                                        cbxEhMei.SetChecked(true);
                                                    }
                                                 if (cbPorteEmpresa.GetSelectedItem().value != 'MEI' && cbPorteEmpresa.GetSelectedItem().value != 'ME') {
                                                        cbxEhME.SetChecked(false);
                                                        cbxEhMei.SetChecked(false);
                                                    }
                                
                                }" />
                           
                        </dx:ASPxComboBox>

                    </td>
                    </tr>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Título do alvará"></dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxTituloAlvara" ClientInstanceName="cbxTituloAlvara" runat="server" ValueType="System.Int32" Width="100%" DataSourceID="odsTituloAlvara" ValueField="Id" TextField="Descricao">
                            <ClearButton Visibility="True">
                            </ClearButton>
                        </dx:ASPxComboBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxCheckBox ID="cbxAlvaraProvisorio" ClientInstanceName="cbxAlvaraProvisorio" runat="server" Text="Alvará provisório" TextAlign="Left"></dx:ASPxCheckBox>
                    </td>
                </tr>
                
                <tr>
                    <td colspan="2">

                        <dx:ASPxCheckBox ID="cbxEhMei" ClientInstanceName="cbxEhMei" runat="server" Text="É MEI" TextAlign="Left" Width="60px" OnInit="cbxEhMei_Init" OnLoad="cbxEhMei_Init">
                            <ClientSideEvents CheckedChanged="function(s, e) {
                                                                  //cbPorteEmpresa.SetValue('MEI'); 
                                                                  if (cbxEhME.GetChecked()) {
                                                                      cbxEhME.SetChecked(false);
                                                                  }
                                                                
                                                                  if (!cbxEhMei.GetChecked()) { 
                                                                   cbPorteEmpresa.SetSelectedIndex(-1); 
                                                                }
                                console.log(cbPorteEmpresa.GetSelectedItem());
                                                              }" />
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxCheckBox ID="cbxEhME" ClientInstanceName="cbxEhME" runat="server" Text="É ME" TextAlign="Left" Width="60px">
                            <ClientSideEvents CheckedChanged="function(s, e) {
                                                                  cbPorteEmpresa.SetValue('ME'); 
                                                                  if (cbxEhMei.GetChecked()) {
                                                                      cbxEhMei.SetChecked(false);
                                                                  }
                                                                    
                                                                  if (!cbxEhME.GetChecked()) { 
                                                                   cbPorteEmpresa.SetSelectedIndex(-1); 
                                                                }
                                console.log(cbPorteEmpresa.GetSelectedItem());
                                                              }" />
                        </dx:ASPxCheckBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table style="width: 100%">
                            <tr>
                                <td>
                                    <div align="right" style="padding-right: 5px">
                                        <dx:ASPxButton ID="btPreVisualizarAlvara" UseSubmitBehavior="false" ClientInstanceName="btPreVisualizarAlvara" runat="server" Text="Visualizar alvará" Height="30px" Width="180px" AutoPostBack="false">
                                            <ClientSideEvents Click="function(s, e) {
                                                             if (ASPxClientEdit.ValidateGroup('infsComplementares')) {
                                                                 MostrarFLoadingPanel('Carregando a pré-visualização do alvará');
                                                                 var idBoletim = 0;
                                                                 //replace
                                                                 var ehMei = cbxEhMei.GetChecked() ? 1 : 0;
                                                                 window.open('PracaEmpreendedorPreVisualizarAlvara.aspx?idBoletim=' + idBoletim + '&ehMei=' + ehMei + '&idPessoaCarac=' + cbxCaracteristica.GetValue() + '&idNatJurid=' + idNaturezaJuridicaSelecionadaEncAnalise + '&idTitAlv=' + cbxTituloAlvara.GetValue());
                                                                 EsconderFLoadingPanel('Carregando a pré-visualização do alvará');
                                                             }
                                                         }" />
                                            <Image IconID="print_preview_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                </td>
                                <td>
                                    <div align="left" style="padding-left: 5px">
                                        <dx:ASPxButton ID="btEncerrarAnalise" runat="server" UseSubmitBehavior="false" Text="Encerrar análise" Height="30px" Width="180px" OnClick="btEncerrarAnalise_Click">
                                            <ClientSideEvents Click="function(s, e) {
                                                             if (ASPxClientEdit.ValidateGroup('infsComplementares')) {
                                                                 e.processOnServer = true;
                                                                 loadPanelEncerrarAnalise.Show();
                                                             } else {
                                                                 e.processOnServer = false;
                                                             }
                                                         }" />
                                            <Image IconID="actions_apply_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="odsAtivEconomica" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaAtividadeEconomicaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaAtividadesEconomicasAtivasPorTipoPessoa" TypeName="FEESC.Model.BLL.Siatu.PessoaAtividadeEconomicaBLL" UpdateMethod="Update" OnSelecting="odsAtivEconomica_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="tipoPessoa" Type="Int32"></asp:Parameter>
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsAtivTributacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaAtividadeTributacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaAtividadeTributacaoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsNivelIss" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaNivelIssCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaNivelIssBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsNaturezaJuridica" runat="server" DataObjectTypeName="FEESC.Model.CDL.SiatuWeb.PessoaNaturezaJuridicaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.SiatuWeb.PessoaNaturezaJuridicaBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsCaracteristica" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaCaracteristicaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaCaracteristicaBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <asp:ObjectDataSource ID="odsTituloAlvara" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.TituloAlvaraCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.TituloAlvaraBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxCallback ID="cbVerifcarPodeEncerar" runat="server" ClientInstanceName="cbVerifcarPodeEncerar" OnCallback="cbVerifcarPodeEncerar_Callback">
    <ClientSideEvents CallbackComplete="function(s,e){
        rblDeferido.SetSelectedIndex(-1);

        var results = e.result.split('&');

        textIndeferido = results[1];

        memoParecer.SetText('');

        if (results[0] == 'indeferido') {
            cbxAlvaraProvisorio.SetChecked(true);
            cbxAlvaraProvisorio.SetEnabled(false);
            popupParecerFinal.Show();
        } else if (results[0] == 'analise') {
            MostrarAvisoPopup('Existem documentos aguardando análise!');
        } else {
            rblDeferido.SetSelectedIndex(-1);
            rblDeferido.SetEnabled(true);
            popupParecerFinal.Show();
        }
    }" />
</dx:ASPxCallback>
<dx:ASPxLoadingPanel ID="loadPanelEncerrarAnalise" Theme="MetropolisBlue" ClientInstanceName="loadPanelEncerrarAnalise" Modal="true" Text="Encerrando análise..." runat="server"></dx:ASPxLoadingPanel>
<dx:ASPxPopupControl ID="popupVisualizarAlvara" Theme="MetropolisBlue" runat="server" ClientInstanceName="popupVisualizarAlvara" HeaderText="Alvará" Width="280px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table style="width: 100%">
                <tr>
                    <td colspan="2">
                        <div align="center">
                            <dx:ASPxCheckBox ID="cbxVisAlvProv" runat="server" Theme="MetropolisBlue" CheckState="Unchecked" ClientInstanceName="cbxVisAlvProv" Height="17px" Text="Alvara provisório">
                            </dx:ASPxCheckBox>
                        </div>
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
                            <dx:ASPxButton ID="btVisAlvDownload" UseSubmitBehavior="false" Width="100" runat="server" AutoPostBack="false" Theme="MetropolisBlue" Text="Visualizar">
                                <ClientSideEvents Click="function(s, e) {
                                                             loadPanelDownloadAlvara.Show();
                                                             cbDownloadRelatorio.PerformCallback(cbxVisAlvProv.GetValue());
                                                         }" />
                                <Image IconID="mail_send_16x16">
                                </Image>
                            </dx:ASPxButton>
                        </div>
                    </td>
                    <td>
                        <div align="center">
                            <dx:ASPxButton ID="btCancelarVisAlv" UseSubmitBehavior="false" Width="100" runat="server" AutoPostBack="false" Theme="MetropolisBlue" Text="Cancelar" RenderMode="Link">
                                <ClientSideEvents Click="function(s, e) {popupVisualizarAlvara.Hide();}" />
                            </dx:ASPxButton>
                        </div>
                    </td>
                </tr>
            </table>
            <dx:ASPxCallback ID="cbDownloadRelatorio" ClientInstanceName="cbDownloadRelatorio" runat="server" OnCallback="cbDownloadRelatorio_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
                                                        loadPanelDownloadAlvara.Hide();
                                                        if (e.result.startsWith('ok')) {
                                                            window.open(e.result.split(';')[1]);
                                                        } else {
                                                            MostrarAvisoPopup(e.result);
                                                        }
                                                    }" />
            </dx:ASPxCallback>
            <dx:ASPxLoadingPanel ID="loadPanelDownloadAlvara" ClientInstanceName="loadPanelDownloadAlvara" Text="Gerando alvará, por favor aguarde..." Modal="true" runat="server"></dx:ASPxLoadingPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl ID="popupEmiteNotaBlu" ClientInstanceName="popupEmiteNotaBlu" Width="350px" CloseAction="None" ShowCloseButton="false" HeaderText="Nota BLU" Modal="true" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server">
    <ContentCollection>
        <dx:PopupControlContentControl>
            <div align="center">
                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Font-Size="Medium" Text="Essa empresa solicitou ser emissora da Nota Blu, para habilitar o acesso clique "></dx:ASPxLabel>
                <dx:ASPxButton ID="btAbrirNotaBlu" runat="server" Font-Size="Medium" Text="aqui" RenderMode="Link" AutoPostBack="false">
                    <ClientSideEvents Click="function(s, e) {
                                                 MostrarFLoadingPanel();

                                                 window.open('http://nfse.blumenau.sc.gov.br/SIGA/seguro/login.aspx');

                                                 var dominio = '';

                                                 if (window.location.href.includes('pracadoempreendedorteste'))
                                                     dominio = 'http://www.blumenau.sc.gov.br/pracadoempreendedorteste/';
                                                 else if (window.location.href.includes('pracadoempreendedor'))
                                                     dominio = 'http://www.blumenau.sc.gov.br/pracadoempreendedor/';
                                                 else 
                                                     dominio = 'http://localhost:52994/';

                                                 window.location.href = dominio + 'Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx';
                                             }" />
                </dx:ASPxButton>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

