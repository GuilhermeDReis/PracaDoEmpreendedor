<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCAtividadesEconomicas.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCAtividadesEconomicas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register TagPrefix="cc1" Namespace="FEESC.Componentes" Assembly="FEESC.Componentes" %>


<dx:ASPxRoundPanel ID="ASPxRoundPanel4" HeaderText="Atividades Econômicas (CNAE's)" runat="server" Width="100%">
    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvCnaes" runat="server" KeyFieldName="Id" Width="100%" AutoGenerateColumns="False" DataSourceID="fdsCnaeBCIM">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Código" FieldName="CODIGO" ShowInCustomizationForm="True" VisibleIndex="1" Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="DESCRICAO" ShowInCustomizationForm="True" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn FieldName="CNAE_PRINCIPAL" Caption="Principal" ShowInCustomizationForm="True" VisibleIndex="3" Width="70px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="CNAE_SOMENTE_ESCRITORIO" Caption="Somente escritório"
                        ShowInCustomizationForm="True" VisibleIndex="4" Width="70px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataCheckColumn FieldName="EXECUTA_ATIVIDADE_LOCAL" Caption="Realiza no cliente"
                        ShowInCustomizationForm="True" VisibleIndex="5" Width="70px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" DisplayTextGrayed="Não informado" UseDisplayImages="False" ValueType="System.Int32">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="ATIVIDADE_AUXILIAR" Caption="Atividade auxiliar" ShowInCustomizationForm="True" VisibleIndex="6" Width="100px">
                        <PropertiesTextEdit NullDisplayText="Não informado"/>
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="False" />
                <SettingsText Title="Atividades Econômicas (CNAE's)" />
            </dx:ASPxGridView>
            <cc1:FSqlDataSource ID="fdsCnaeBCIM" runat="server" />
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
