<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="RespostaManual.aspx.cs" Inherits="PracaDoEmpreendedor.Pages.Regin.Protocolos.RespostaManual" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .sucesso {
            background-color: #28a745aa;
            color: #ffffff;
            padding: 1rem;
            margin: 1rem 0;
        }

        .erro {
            background-color: #dc3545aa;
            color: #ffffff;
            padding: 1rem;
            margin: 1rem 0;
        }

        h1 {
            font-size: 1.5rem;
        }

        p {
            max-width: 800px;
            color: #161616;
            font-style: italic;
        }

        section {
            margin: auto;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section>
        <h1>Resposta manual à protocolos do REGIN</h1>
        <p>Esta funcionalidade deve ser utilizada apenas para aprovação de protocolos do REGIN que correspondem à consultas analisadas e aprovadas antes da implantação das consultas de viabilidade integradas ao REGIN. <b>Uma vez respondido o protocolo ao REGIN, a operação não poderá ser desfeita</b>.</p>
        <div id="protocoloRegin">
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número do protocolo do REGIN"></dx:ASPxLabel>
            <dx:ASPxTextBox ID="protocoloRegin__numero" runat="server" Width="170px"></dx:ASPxTextBox>
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Justificativa"></dx:ASPxLabel>
            <dx:ASPxMemo ID="protocoloRegin__justificativa" runat="server" Height="71px" Width="470px"></dx:ASPxMemo>
            <br />
            <dx:ASPxButton ID="protocoloRegin__enviarResposta" runat="server" AutoPostBack="false" Text="Enviar justificativa">
                <ClientSideEvents Click="function(s,e){
                    protocoloRegin__callback.PerformCallback();
                }" />
            </dx:ASPxButton>
            <br />
            <div id="protocoloRegin__mensagem"></div>

            <dx:ASPxCallback ID="protocoloRegin__callback" ClientInstanceName="protocoloRegin__callback" runat="server" OnCallback="protocoloRegin__callback_Callback">
                <ClientSideEvents 
                    BeginCallback="function(s,e){
                        protocoloRegin__loading.Show();
                    }"

                    EndCallback="function(s,e){
                        protocoloRegin__loading.Hide();
                    }"

                    CallbackComplete="function(s,e){

                    let retorno = JSON.parse(e.result);
                let blocoMensagem = document.querySelector('#protocoloRegin__mensagem');
                blocoMensagem.innerText = retorno.mensagem;

                if(retorno.sucesso){
                    blocoMensagem.classList.remove('erro');
                    blocoMensagem.classList.add('sucesso');
                }
                else{
                    blocoMensagem.classList.remove('sucesso');
                    blocoMensagem.classList.add('erro');
                }

                }" />
            </dx:ASPxCallback>
            <dx:ASPxLoadingPanel ID="protocoloRegin__loading" Text="Registrando resposta ao protocolo..." Modal="true" ClientInstanceName="protocoloRegin__loading" runat="server"></dx:ASPxLoadingPanel>
        </div>
    </section>
</asp:Content>
