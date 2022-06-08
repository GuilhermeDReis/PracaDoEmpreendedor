<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PracaDoEmpreendedor.Login" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Praça do Empreendedor</title>
    <link rel="icon" href="Imagens/icone.png" />
    <style type="text/css">
        #f_paginalogin_tudo {
            width: 410px;
            margin: 0 auto;
            text-align: left;
            text-align: center;
        }

        #f_paginalogin_conteudo {
            padding: 5px;
            background-color: white;
            border: 3px rgb(210, 10, 13) solid;
            border-radius: 0px 2px 0px 2px;
        }

        .login_button {
            background-color: #D6D5D3;
        }

        #titulo {
            background-color: rgb(210, 10, 13);
            border: 2px solid rgb(210, 10, 13);
            margin-top: 65%;
            border-radius: 6px 6px 0px 0px;
        }

        .login_button:hover {
            background-color: #b1afab;
            cursor: pointer;
        }

        table.dxrpControl_MetropolisBlue, .dxdvContent_MetropolisBlue {
            border-bottom-style: none;
            border-top-style: none;
        }

        body {
            background-image: url("Imagens/background_login.jpg");
            background-repeat: no-repeat;
            background-size: 100% 100%;
        }

        html {
            height: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="f_paginalogin_tudo">
            <div align="center" id="titulo">
                <dx:ASPxLabel ID="lbTitulo" runat="server" Text="Login" Font-Bold="true" Font-Size="Large" ForeColor="White">
                </dx:ASPxLabel>
            </div>
            <div id="f_paginalogin_conteudo">
                <asp:Login ID="Login1" runat="server" Width="370px" BackColor="White" BorderColor="White" BorderPadding="4" BorderWidth="1px" Font-Names="Segoe UI,Helvetica,Droid Sans,Tahoma,Geneva,sans-serif" FailureText="Usuário / Senha inválidos" Font-Size="Small" ForeColor="#333333" Height="120px" LoginButtonText="Entrar" OnLoggedIn="Login1_LoggedIn" PasswordLabelText="Senha:" PasswordRequiredErrorMessage="Informe a senha" RememberMeText="Permanecer conectado" TitleText="" UserNameLabelText="Usuário:" UserNameRequiredErrorMessage="Informe o usuário">
                    <CheckBoxStyle HorizontalAlign="Center" />
                    <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
                    <LabelStyle Width="110px" />
                    <LoginButtonStyle BorderColor="#CCCCCC" CssClass="login_button" BorderStyle="Solid" BorderWidth="1px" Font-Names="Segoe UI,Helvetica,Droid Sans,Tahoma,Geneva,sans-serif" Font-Size="10pt" ForeColor="Black" Height="25px" Width="70px" />
                    <TextBoxStyle Font-Names="Segoe UI,Helvetica,Droid Sans,Tahoma,Geneva,sans-serif" Font-Size="10pt" Width="200px" />
                </asp:Login>
            </div>
        </div>
    </form>
</body>
</html>
