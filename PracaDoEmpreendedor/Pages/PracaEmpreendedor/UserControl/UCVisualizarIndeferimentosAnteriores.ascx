<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCVisualizarIndeferimentosAnteriores.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCVisualizarIndeferimentosAnteriores" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxCallbackPanel ID="callbackVisualizarIndeferimentosAnteriores" ClientInstanceName="callbackVisualizarIndeferimentosAnteriores" SettingsLoadingPanel-Enabled="false" runat="server" Width="100%" OnCallback="callbackVisualizarIndeferimentosAnteriores_Callback">
    <ClientSideEvents EndCallback="function(s, e) { popupVisualizarIndeferimentosAnteriores.Show(); EsconderFLoadingPanel(); }" />
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxPopupControl ID="popupVisualizarIndeferimentosAnteriores" ClientInstanceName="popupVisualizarIndeferimentosAnteriores" HeaderText="Indeferimentos anteriores" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" runat="server" Width="900px">
                <ContentCollection>
                    <dx:PopupControlContentControl>
                        <dx:ASPxGridView ID="gridIndeferimentosAnteriores" ClientInstanceName="gridIndeferimentosAnteriores" runat="server" Width="100%" KeyFieldName="Id">
                            <Columns>
                                <dx:GridViewDataDateColumn Caption="Data do indeferimento" FieldName="DataConclusao" Width="100px"></dx:GridViewDataDateColumn>
                                <dx:GridViewDataTextColumn Caption="Parecer" FieldName="Parecer"></dx:GridViewDataTextColumn>
                            </Columns>
                            <SettingsBehavior AllowSort="false" />
                        </dx:ASPxGridView>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxPopupControl>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>
