<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConsultaMapaAberturaEmpresas.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.ConsultaMapaAberturaEmpresas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title></title>
    <script type="text/javascript">
        function AtualizarCheckBoxList(s, e, qntItens) {
            if (e.index == 0) {
                if (e.isSelected) {
                    s.SelectAll();
                } else {
                    s.UnselectAll();
                }
            } else {
                if (!e.isSelected) {
                    s.UnselectIndices([0]);
                } else {
                    var todosEstaoSelecionados = true;
                    var indicesSelecionados = s.GetSelectedIndices();
                    for (i = 0; i < qntItens; i++) {
                        if (i + 1 != indicesSelecionados[i]) {
                            todosEstaoSelecionados = false;
                            break;
                        }
                    }

                    if (todosEstaoSelecionados) {
                        s.SelectIndices([0]);
                    } else {
                        s.UnselectIndices([0]);
                    }
                }
            }
        }
    </script>
    <script src="http://maps.googleapis.com/maps/api/js?key=AIzaSyBk0dVdJ4vgkc00Flo6wEhZwvM4JpXGAFY"></script>
    <script type="text/javascript">
        var map = undefined;
        var geocoder = new google.maps.Geocoder();

        var listaContribuintes = undefined;
        var algumContribNaoEncontrado = false;
        var delay = 1000;

        var mapOptions = {
            center: { lat: -26.8751844, lng: -49.0981593 },
            zoom: 12,
            mapTypeId: google.maps.MapTypeId.ROADMAP,
            minZoom: 12,
            streetViewControl: false
        };

        function initialize() {
            var divMapa = document.getElementById("map");
            map = new google.maps.Map(divMapa, mapOptions);
            divMapa.style.height = (window.innerHeight - 110) + 'px';
        }

        function AjustarTamanhoMapa() {
            var divMapa = document.getElementById("map");
            divMapa.style.height = (window.innerHeight - 110) + 'px';
        }

        google.maps.event.addDomListener(window, 'load', initialize);

        function geocodeAddress(contribuinte) {
            if (contribuinte == undefined)
                return;

            var detalhes = contribuinte.split(';');
            var razaoSocial = detalhes[0];
            var address = detalhes[1];

            geocoder.geocode({ address: address }, function (results, status) {
                if (status == google.maps.GeocoderStatus.OK) {
                    var loc = results[0].geometry.location;
                    createMarker(razaoSocial, loc.lat(), loc.lng());
                    ProximoContribuinte();
                } else {
                    if (status == 'OVER_QUERY_LIMIT') {
                        if (delay < 2000) {
                            delay += 500;
                        }
                        setTimeout(function () { geocodeAddress(listaContribuintes[0]) }, delay);
                    } else {
                        if (status == 'ZERO_RESULTS') {
                            algumContribNaoEncontrado = true;
                            lblContribs.SetText(lblContribs.GetText() + razaoSocial + ' - ' + address + '<br/>');
                        }

                        ProximoContribuinte();
                    }
                }
            });
        }

        function ProximoContribuinte() {
            listaContribuintes.shift();

            if (listaContribuintes.length > 0) {
                setTimeout(function () { geocodeAddress(listaContribuintes[0]) }, delay);
            } else {
                loadPanel.Hide();
                if (algumContribNaoEncontrado) {
                    popupContribsNaoEncontrados.Show();
                }
            }
        }

        function createMarker(contentString, lat, lng) {
            var infowindow = new google.maps.InfoWindow();

            if (!map) {
                map = new google.maps.Map(document.getElementById("map"), mapOptions);
            }

            var marker = new google.maps.Marker({
                position: new google.maps.LatLng(lat, lng),
                map: map,
                animation: google.maps.Animation.DROP
            });

            google.maps.event.addListener(marker, 'click', function () {
                infowindow.setContent(contentString);
                infowindow.open(map, marker);
            });
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table style="width: 100%">
        <tr>
            <td style="width: 60px; vertical-align: top;">
                <dx:ASPxCallbackPanel runat="server" ID="callbackPanelMapa" ClientInstanceName="callbackPanelMapa" Collapsible="true" SettingsLoadingPanel-Enabled="false" OnCallback="callbackPanelMapa_Callback">
                    <ClientSideEvents EndCallback="function(s, e) {
                                                        map = new google.maps.Map(document.getElementById('map'), mapOptions);
                                                               
                                                        lblContribs.SetText('');
                                                               
                                                        if (hfListaContribuintes.Get('lista')) {
                                                            listaContribuintes = hfListaContribuintes.Get('lista').split('|');
                                                            geocodeAddress(listaContribuintes[0]);
                                                        } else {
                                                            loadPanel.Hide();
                                                        }

                                                    }" />
                    <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>
                    <SettingsCollapsing ExpandEffect="PopupToRight" ExpandOnPageLoad="False">
                        <ExpandButton GlyphType="Strips" />
                    </SettingsCollapsing>
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="false" Width="240px" HeaderText="Filtros">
                                <HeaderStyle>
                                    <Paddings PaddingBottom="0px" />
                                </HeaderStyle>
                                <PanelCollection>
                                    <dx:PanelContent>
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="lblTipoServ" runat="server" Text="Tipos de serviço" Width="95px" Font-Bold="true"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxCheckBoxList ID="rdbListTipoServico" runat="server" ValueType="System.Int32" Width="210px">
                                                        <ClientSideEvents SelectedIndexChanged="function(s, e) { AtualizarCheckBoxList(s, e, 4); }" />
                                                        <Items>
                                                            <dx:ListEditItem Text="Todos" Value="0" />
                                                            <dx:ListEditItem Text="Inclusão" Value="1" />
                                                            <dx:ListEditItem Text="Alter. de Endereço/Atividade" Value="4" />
                                                            <dx:ListEditItem Text="Alter. de Razão Social/Sócios" Value="5" />
                                                            <dx:ListEditItem Text="Reativação" Value="6" />
                                                        </Items>
                                                    </dx:ASPxCheckBoxList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Tipos de empresa" Font-Bold="true"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxCheckBoxList ID="rdbListTipoEmpresa" runat="server" ValueType="System.Int32" Width="210px">
                                                        <ClientSideEvents SelectedIndexChanged="function(s, e) { AtualizarCheckBoxList(s, e, 2); }" />
                                                        <Items>
                                                            <dx:ListEditItem Text="Todas" Value="0" Selected="true" />
                                                            <dx:ListEditItem Text="MEI" Value="1" Selected="true" />
                                                            <dx:ListEditItem Text="ME" Value="2" Selected="true" />
                                                        </Items>
                                                    </dx:ASPxCheckBoxList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Período" Font-Bold="true"></dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="De"></dx:ASPxLabel>
                                                            </td>
                                                            <td>
                                                                <dx:ASPxDateEdit ID="dateEditInicio" ClientInstanceName="dateEditInicio" runat="server" AllowNull="False" DisplayFormatString="dd/MM/yyyy" EditFormat="Custom" OnInit="dateEditInicio_Init" UseMaskBehavior="True" Width="83px"></dx:ASPxDateEdit>
                                                            </td>
                                                            <td>
                                                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="até"></dx:ASPxLabel>
                                                            </td>
                                                            <td>
                                                                <dx:ASPxDateEdit ID="dateEditFim" ClientInstanceName="dateEditFim" runat="server" AllowNull="False" DisplayFormatString="dd/MM/yyyy" OnInit="dateEditFim_Init" UseMaskBehavior="True" Width="83px">
                                                                    <ClientSideEvents DateChanged="function(s, e) {
                                                                                                        if (dateEditInicio.GetDate() > s.GetDate()) {
                                                                                                            dateEditInicio.SetDate(s.GetDate());
                                                                                                        }

                                                                                                        dateEditInicio.SetMaxDate(s.GetDate());
                                                                                                    }" />
                                                                </dx:ASPxDateEdit>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="right">
                                                        <dx:ASPxButton ID="btFiltrar" AutoPostBack="false" runat="server" Text="Filtrar" Width="80px">
                                                            <ClientSideEvents Click="function(s, e) { loadPanel.Show(); callbackPanelMapa.Toggle(); callbackPanelMapa.PerformCallback(); }" />
                                                            <Image IconID="find_find_16x16gray">
                                                            </Image>
                                                        </dx:ASPxButton>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxRoundPanel>
                            <dx:ASPxHiddenField ID="hfListaContribuintes" ClientInstanceName="hfListaContribuintes" runat="server"></dx:ASPxHiddenField>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </td>
            <td>
                <div id="map" style="width: 100%; border: 3px solid black">
                </div>
            </td>
        </tr>
    </table>
    <dx:ASPxPopupControl ID="popupContribsNaoEncontrados" HeaderText="Alguns contribuintes não foram encontrados" ClientInstanceName="popupContribsNaoEncontrados" Modal="true" Width="800px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" runat="server">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxLabel ID="lblContribs" ClientInstanceName="lblContribs" runat="server" Text=""></dx:ASPxLabel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxLoadingPanel ID="loadPanel" ClientInstanceName="loadPanel" Modal="true" Text="Carregando, por favor aguarde..." runat="server"></dx:ASPxLoadingPanel>
</asp:Content>
