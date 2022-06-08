<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PracaDoEmpreendedor.Default" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        #rodape {
            position: fixed;
            bottom: -5px;
            margin: 0;
            left: 0px;
            width: 100%;
            background-image: url('Imagens/rodape.png');
            border-top: 2px solid #d20a11;
            background-repeat: no-repeat;
            background-color: #eaeaea;
        }

        #sobre-rodape {
            margin-left: auto;
            margin-right: auto;
            width: 100%;
        }

        #f_paginalogin_tudo {
            width: 700px;
            margin: 0 auto;
            text-align: left;
            background-color: white;
            border-bottom: 2px solid #C9C9C9;
            border-right: 1px solid #C9C9C9;
            box-shadow: 0px 2px 5px #DDD;
            text-align: center;
            margin-top: 10%;
            padding: 5px;
        }

        #table_dashboard {
            border-spacing: 0 20px;
        }

        .hyper_link {
            color: #4D4D4B;
            text-decoration: none;
        }

        .hyper_link:hover {
            color: #696969;
            text-decoration: underline;
        }

        body{
            background-color: #f9f9f9;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="f_paginalogin_tudo">
        <table id="table_dashboard" style="width: 100%">
            <tr>
                <td>
                    <dx:ASPxLabel ID="lblNomePessoaLogada" runat="server" Text="" Font-Bold="true" Font-Size="X-Large" ForeColor="#4D4D4B"></dx:ASPxLabel>
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxHyperLink ID="hlNovosBoletinsAnalise" runat="server" CssClass="hyper_link" Text="" Font-Bold="true" Font-Size="X-Large" NavigateUrl="~/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx"></dx:ASPxHyperLink>
                </td>
            </tr>
            <tr>
                <td>
                    <dx:ASPxHyperLink ID="hlBoletinsParaAnalise" runat="server" CssClass="hyper_link" Text="" Font-Bold="true" Font-Size="X-Large" NavigateUrl="~/Pages/PracaEmpreendedor/PracaEmpreendedorConsulta.aspx"></dx:ASPxHyperLink>
                </td>
            </tr>
        </table>
    </div>
    <div id="rodape">
        <table id="sobre-rodape">
            <tr>
                <td align="center">
                    <dx:ASPxImage ID="ASPxImage3" Width="250px" Border-BorderWidth="0px" runat="server" IsPng="true" ImageUrl="~/Imagens/logo_praca.png" ShowLoadingImage="true">
                    </dx:ASPxImage>
                </td>
                <td align="center">
                    <dx:ASPxImage ID="ASPxImage4" Width="185px" Border-BorderWidth="0px" runat="server" IsPng="true" ImageUrl="~/Imagens/bandeira_blumenau.png" ShowLoadingImage="true">
                    </dx:ASPxImage>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
