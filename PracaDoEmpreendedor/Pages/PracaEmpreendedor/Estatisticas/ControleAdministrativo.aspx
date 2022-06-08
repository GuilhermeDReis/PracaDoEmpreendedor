<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ControleAdministrativo.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.Estatisticas.ControleAdministrativo" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc2" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .pesquisa {
            margin-top: 25px;
            margin-bottom: 15px;
        }

        .resultado {
            margin-top: 25px; 
        }
    </style>
    <script type="text/javascript" src="../../../Scripts/app.js"></script>

    <script type="text/javascript">


        $(document).ready(function ()
        {
            var jsonUsuario = hfusuario.Get('jsonUsuario');
            var jsonStatusProcesso = hfusuario.Get('jsonStatusProcesso');

            carregaComboComJson(jsonUsuario, 'optionusuario');
            carregaComboComJson(jsonStatusProcesso, 'optionsituacaoprocesso');
            
        });

        var myObj = {
            Dataini: 0,
            Datafim: 0,
            Situacao: 0,
            IdUsuario: 0
        }

        function PesquisaEstatisticas()
        {
            myObj.Dataini = $("#datainicial").find("input").val();
            myObj.Datafim = $("#datafinal").find("input").val();
            myObj.Situacao = document.getElementById("optionsituacaoprocesso").value;
            myObj.IdUsuario = document.getElementById("optionusuario").value;

            var texto = DefineStrTexto(myObj.Dataini, myObj.Datafim);

            DefinirStrStatus(myObj.Situacao);

            var res = texto.replace("{status}", DefinirStrStatus(myObj.Situacao)).replace("{datainicial}", myObj.Dataini).replace("{datafinal}", myObj.Datafim);

            document.getElementById("tituloGrid").innerHTML = res;

            gridResultado.PerformCallback(JSON.stringify(myObj));

        }

        function DefineStrTexto(dataini, datafim)
        {
            var textoPeriodo1 = "";
            var textoPeriodo2 = "";
            var textoPeriodostatus = "Estatística de processos alocados com status: {status}";

            if (dataini == "" && datafim == "") {
                textoPeriodo1 = "";
                textoPeriodo2 = "";
            } else {
                textoPeriodo1 = dataini == "" ? "" : ", no periodo de  {datainicial}";
                textoPeriodo2 = datafim == "" ? "" : " até {datafinal}";
                textoPeriodostatus = "Estatística de processos alocados com status: {status}";
            }

            var texto = textoPeriodostatus.concat(textoPeriodo1, textoPeriodo2);

            //console.log(texto);

            return texto;
        }

        function DefinirStrStatus(status)
        {
            var retorno = "";
            switch (status) {
                case '0':
                    retorno = 'Todos';
                    break;
                case '2':
                    retorno = 'Aguardando análise';
                    break;
                case '4':
                    retorno = 'Empreendimento Inscrito';
                    break;
                case '5':
                    retorno = 'Cancelado';
                    break;
                default:
                    console.log('Sorry, we are out of ' + status + '.');
            }
            return retorno;
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <dx:ASPxHiddenField ID="hfusuario" ClientInstanceName="hfusuario" runat="server"></dx:ASPxHiddenField>

    <%--HTML FOMRULARIO PESQUISA--%>

    <form>
        <div class="container pesquisa">
            <div class="row">
                <%--Data inicial--%>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label for="datainicial">Data Inicial</label>
                        <div class="input-group date" id="datainicial" data-target-input="nearest">
                            <input type="text" class="form-control datetimepicker-input" data-target="#datainicial" />
                            <div class="input-group-append" data-target="#datainicial" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                    <script type="text/javascript">
                        $(function ()
                        {
                            $('#datainicial').datetimepicker({
                                format: 'DD/MM/YYYY'
                            });
                        });
                    </script>
                </div>
                <%--Data inicial--%>

                <%--Data final--%>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label for="datafinal">Data Final</label>
                        <div class="input-group date" id="datafinal" data-target-input="nearest">
                            <input type="text" class="form-control datetimepicker-input" data-target="#datafinal" />
                            <div class="input-group-append" data-target="#datafinal" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                    <script type="text/javascript">
                        $(function ()
                        {
                            $('#datafinal').datetimepicker({
                                format: 'DD/MM/YYYY'
                            });
                        });
                    </script>
                </div>
                <%--Data final--%>
            </div>

            <div class="row">
                <%--Status Processo--%>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label for="optionsituacaoprocesso">Situação do Processo</label>
                        <select class="form-control" id="optionsituacaoprocesso">
                            <%-- <option value="0">Todos</option>
                            <option value="2">Aguardando Análise</option>
                            <option value="4">Empreendimento Inscrito</option>
                            <option value="5">Cancelado</option>--%>
                        </select>
                    </div>
                </div>
                <%--Status Processo--%>

                <%--Usuario--%>
                <div class="col-sm-6">
                    <div class="form-group">
                        <label for="optionusuario">Usuario</label>
                        <select class="form-control" id="optionusuario"></select>
                    </div>
                </div>
                <%--Usuario--%>
            </div>

            <div class="row">
                <div class="col-md-12">
                    <div class="form-group">
                        <button type="button" class="btn btn-default mb-2 mr-3" id="carregar" onclick="PesquisaEstatisticas()">Carregar</button>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <%--HTML FOMRULARIO PESQUISA--%>

    <form>
        <div>
            <h5 id="tituloGrid" class="font-weight-bold text-md-center"></h5>
        </div>
        <div class="container resultado">
            <div class="col-md-12">
                <div class="form-row">
                    <dx:ASPxCallbackPanel ID="callbackPanelFiltrar" AutoPostBack="false" OnCallback="callbackPanelFiltrar_Callback" SettingsLoadingPanel-Enabled="false" Width="100%"
                        ClientInstanceName="callbackPanelFiltrar" runat="server">
                        <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>
                        <ClientSideEvents EndCallback="function(s, e) {
                                            EsconderFLoadingPanel();
                                        }" />
                        <PanelCollection>
                            <dx:PanelContent>
                                <dx:ASPxGridView ID="gridResultado" AutoPostBack="false" ClientInstanceName="gridResultado" OnCustomCallback="gridResultado_CustomCallback" Theme="MetropolisBlue" runat="server"
                                    Width="100%" AutoGenerateColumns="False" KeyFieldName="Id">
                                    <SettingsPager Visible="False">
                                    </SettingsPager>
                                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                                    <Columns>
                                        <dx:GridViewDataTextColumn Caption="Servidor" FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="0" Width="80%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Quantidade de processos" FieldName="QuantidadeProcessos" ShowInCustomizationForm="True" VisibleIndex="1" Width="20%">
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                </dx:ASPxGridView>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                </div>
            </div>
        </div>
    </form>

    <dx:ASPxLoadingPanel ID="loadPanelEnvParaUsuario" ClientInstanceName="loadPanelEnvParaUsuario" Modal="true" Text="Carregando..." runat="server"></dx:ASPxLoadingPanel>
</asp:Content>
