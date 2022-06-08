<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCAtividadesEconomicas.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.PracaEmpreendedorBaixa.UserControlsAnalisarBaixa.UCAtividadesEconomicas" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="True" Width="100%" HeaderText="Atividades Econômicas (CNAE's)" AllowCollapsingByHeaderClick="True" Collapsed="True">
    <HeaderStyle>
        <Paddings PaddingBottom="0px" />
    </HeaderStyle>
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxGridView ID="gvCnaes" runat="server" KeyFieldName="Id" Width="100%" AutoGenerateColumns="False" DataSourceID="odsAtivCnae">
                <Columns>
                    <dx:GridViewDataCheckColumn FieldName="CnaePrincipal" ShowInCustomizationForm="True" VisibleIndex="2" Width="70px">
                        <PropertiesCheckEdit DisplayTextChecked="Sim" DisplayTextUnchecked="Não" UseDisplayImages="False">
                        </PropertiesCheckEdit>
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Código" FieldName="Cnae.Codigo" ShowInCustomizationForm="True" VisibleIndex="0" Width="70px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Cnae.Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="False" />
                <SettingsText Title="Atividades Econômicas (CNAE's)" />
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsAtivCnae" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcBoletimInformacaoCnaeCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornarCNAEsBoletimInformacao" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcBoletimInformacaoCnaeBLL" UpdateMethod="Update" OnSelecting="odsAtivCnae_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="idBoletimInformacao" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
