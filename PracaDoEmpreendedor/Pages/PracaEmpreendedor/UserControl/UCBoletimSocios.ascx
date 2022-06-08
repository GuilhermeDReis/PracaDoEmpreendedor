<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UCBoletimSocios.ascx.cs" Inherits="PracaDoEmpreendedor.Pages.PracaEmpreendedor.UserControl.UCBoletimSocios" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Sócios">

    <HeaderStyle Font-Size="Large" />
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvSocios" runat="server" AutoGenerateColumns="False" DataSourceID="odsSocios" Width="100%" OnCustomUnboundColumnData="gvSocios_CustomUnboundColumnData">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="0" Caption="Nome">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="CpfFormatado" ShowInCustomizationForm="True" VisibleIndex="1" Caption="CPF" Width="120px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="24" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Participação" FieldName="PARTICIPACAO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="19" Width="90px">
                        <PropertiesTextEdit>
                            <Style HorizontalAlign="Right">
                            </Style>
                        </PropertiesTextEdit>
                        <CellStyle HorizontalAlign="Right">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn Caption="Administrador" FieldName="SocioAdministrador" ShowInCustomizationForm="True" VisibleIndex="21" Width="100px">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Participacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="25">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn Caption="Apenas Adm." FieldName="ApenasAdministrador" ShowInCustomizationForm="True" VisibleIndex="23" Width="90px">
                    </dx:GridViewDataCheckColumn>
                </Columns>
                <SettingsBehavior ColumnResizeMode="NextColumn" />
                <SettingsPager Mode="ShowAllRecords">
                </SettingsPager>
                <Settings ShowTitlePanel="False" />
                <SettingsText Title="Sócios" />
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsSocios" runat="server" DataObjectTypeName="FEESC.Model.CDL.PracaEmpreendedor.BcSocioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornarSociosBoletim" TypeName="FEESC.Model.BLL.PracaEmpreendedor.BcSocioBLL" UpdateMethod="Update" OnSelecting="odsSocios_Selecting">
                <SelectParameters>
                    <asp:Parameter Name="idBoletimInformacao" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>

</dx:ASPxRoundPanel>
