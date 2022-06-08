using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Configuration;

namespace FEESC.Model.CDL.Cartografia
{
    public static class CartografiaConstantes
    {

        public enum EnumTipoCriterio
        {
            AvaliacaoIndustria = 3,
            LicencaAmbiental = 4
        }

        public enum EnumLicencaFaema
        {
            LicencaOperacao = 156,
            LicencaInstalacao = 161,
            LicencaAutorizacaoAmbiental = 227
        }

        #region ERP

        public const int ERP_CODIGO_GRUPO_CONSULTA = 1;
        public const int ERP_CODIGO_ASSUNTO_LOTEAR = 1013;
        public const int ERP_CODIGO_ASSUNTO_DESMEMBRAR = 1012;
        public const int ERP_CODIGO_ASSUNTO_ESTABELECER = 1014;
        public const int ERP_CODIGO_ASSUNTO_CONSTRUIR = 61006;

        public const int ERP_CODIGO_ASSUNTO_ESTABELECER_MEI = 61520;
        public const int SIATU_LANCAMENTO_SITUACAO_INATIVO = 2;
        public const int SIATU_LANCAMENTO_SITUACAO_MOTIVO_PAGO = 2;

        #endregion

        #region portes

        public enum EnumPorte
        {
            FaemaIndustriaP1 = 18,
            FaemaIndustriaP2 = 19,
            FaemaIndustriaM1 = 20,
            FaemaIndustriaM2 = 21,
            FaemaPequeno = 26,
            FaemaMedio = 27,
            FaemaGrande = 28,
            FaemaDispensa = 29,
            FaemaMinimo = 31,
            FaemaLocal = 32,            
            FaemaNaoLicenciavel = 37,
            FaemaUnico = 38
        }



        #endregion

        #region objetivo consulta

        public enum EnumObjetivoConsulta
        {
            InscricaoInicial = 1,
            AlteracaoDeEndereco = 2,
            AlteracaoAtividade = 3,
            AlteracaoEnderecoEAtividade = 4
        }

        #endregion

        #region Zonas de Interferência
        public enum ZonaInterferencia
        {
            MaisUmZoneamento = 39,
            RuaNaoOficial = 37,
            SAMAE = 36,
            FSNEdaRedeDeDrenagem = 34,
            GabaritoMenor8MetrosE40 = 33,
            GabaritoVariavelConformeProjeto = 32,
            DesapropriaçãoTerrenosAIA = 31,
            PatrimonioHistoricoP3 = 30,
            Tubulacao = 25,
            Rodovias = 24,
            RaiosCurvaConcordancia = 23,
            CityFigueiras = 22,
            CotaEnchente = 21,
            ViasProjetadas = 20,
            ZonaInteresseSocial = 19,
            UnidadeConservacao = 18,
            AppTopoMorro = 17,
            AreaInfluênciaAeródromo = 16,
            RiscoGeologico = 15,
            IntersecaoViaria = 13,
            CotadeInundacao = 12,
            ANEA = 10
        }

        #endregion

        #region Situação da consulta

        /// <summary>
        /// Indica a situação em que uma consulta se encontra
        /// </summary>
        public enum SituacaoConsulta
        {
            /// <summary>
            /// Indica que a Consulta foi enviada para análise
            /// </summary>
            AnaliseSEFAZ = 1,
            /// <summary>
            /// Indica que a Consulta CNAE foi aprovada pela Prefeitura Municipal de Blumenau.
            /// </summary>
            AprovadaPMB = 2,
            /// <summary>
            /// Indica que a Consulta CNAE foi enviada para análise do sistema REGIN.
            /// </summary>
            AnaliseRegin = 3,
            /// <summary>
            /// Indica que a Consulta CNAE foi aprovada pelo REGIN.
            /// </summary>
            AprovadaRegin = 4,
            /// <summary>
            /// Indica que a Consulta CNAE foi reprovada pela PMB ou pelo REGIN e está para correção dos dados pelo usuário.
            /// </summary>
            CorrecaoUsuario = 5,
            /// <summary>
            /// Indica que a Consulta CNAE foi aprovada pela PMB e pelo REGIN.
            /// </summary>
            AprovadaConsultaCnae = 6,
            /// <summary>
            /// Indica que a Consulta Estabelecer  está adequada.
            /// </summary>
            Adequada = 7,
            /// <summary>
            /// Indica que a Consulta Estabelecer está inadequada.
            /// </summary>
            Inadequada = 8,
            /// <summary>
            /// Indica que a Consulta Estabelecer está suspensa aguardando análise.
            /// </summary>
            EmAnalise = 9,
            /// <summary>
            /// Indica que uma Consulta Estabelecer é expeculativa.
            /// </summary>
            ConsultaEstabelecerInformativa = 10,
            /// <summary>
            /// Indica que é uma alteração de nome na consulta CNAE (Inclui alteração de quadro societário).
            /// </summary>
            AlteracaoNome = 11,
            /// <summary>
            /// Indica que é uma alteração de endereço na Consulta CNAE.
            /// </summary>
            AlteracaoEndereco = 12,
            /// <summary>
            /// Indica que uma alteração de endereço e nome na Consulta CNAE.
            /// </summary>
            AlteracaoNomeEndereco = 13,
            EmAnaliseGeologia = 14,
            /// <summary>
            /// Indica que foi enviado para o SEPLAN fazer uma análise do endereço de uma consulta viabilidade, criada a partit de uma consulta CNAE, caso em que não existe desenho na cartografia.
            /// </summary>
            EmAnaliseSeplan_DesenhoNaoProduzido = 15,
            /// <summary>
            /// Indica que foi enviado para o SEPLAN fazer uma análise do endereço de uma consulta expeculativa, caso em que não existe desenho na cartografia.
            /// </summary>
            EmAnaliseSeplan_ExpeculativaDesenhoNaoProduzido = 16,
            /// <summary>
            /// Indica que o SEPLAN aprovou o zonemanento do endereço informado na Consulta CNAE, caso em que não existe desenho na cartografia.
            /// </summary>
            AprovadoZoneamentoSeplan = 17,
            /// <summary>
            /// Indica que o SEPLAN reprovou o zoneamento do endereço informado na Consulta CNAE, caso em que não existe desenho na cartografia
            /// </summary>
            ReprovadoZoneamentoSeplan = 18,

            EmAnaliseSeplanCota10 = 19,

            EmAnaliseFaemaApp = 20,

            /// <summary>
            /// Somente usado para avaliação da área do SEFAZ da prefeitura de Blumenau não sendo usado pelo REGIn
            /// </summary>
            NaoEnviaDadosRegin = 21,

            EmAnaliseDPV = 22,

            ConsultaEspeculativa = 23,

            EmAnaliseSesur = 24,

            EmAnalisePatrimonioCultural = 25,

            EmAndamento = 26,

            AguardandoEnvioCroqui = 27,

            AguardandoAnaliseCroqui = 28,

            ConsultaViabilidadeAprovadaREGIN = 29,

            EmAnaliseSAMAE = 30,

            EmAnaliseMaisUmZoneamento = 31,

            EmAnaliseUnidadeConservacao = 33,

            CorrigidoPeloCidadao = 34,

            //Situação criada devido a mudança de regra de negócio. Cidadão recebe todas as respostas de avaliação sem necessidade de pagar pela consulta.            
            AdequadoAguardandoPagamento = 35
        }

        #endregion


        public enum EnumLoteamentosCartografia
        {
            CityFigueiras = 363,
            SantaPaula = 667,
            AlfabluXV = 684,
            ResPershun = 556,
            ResidPershunII = 576,
            Elisa = 566
        }

        //Documentos
        public enum DocumentoCartografia
        {
            Croqui = 460
        }

        #region Constantes do sistema

        //Geral do Site
        public const string CaminhoImgBtHelp = "~/Images/help 1.png";
        public const int HeightImagemHelp = 17;
        public const int WidthImagemHelp = 17;

        //Padrões 
        public const string NomeRecurso = "FeescResource";
        public const string NomeRecursoCamadaGrafica = "Selecao";
        public const string ColunaGeometria = "SHAPE";
        public const string ColunaObjectID = "OBJECTID";

        //Layers da cartografia
        public const string LayerLote = "Cadastro de Lotes";
        public const string LayerZonas = "Zonas";
        public const string LyerRuas = "Nome das Ruas";
        public const string LayerRiscoGeologico = "Áreas de Risco Geológico";
        public const string LayerCotaEnchente = "Cota Enchente 10 e 12 m";
        public const string LayerBairros = "Divisão de Bairros";
        public const string LayerQuadras = "Quadras";
        public const string LayerEdificacoes = "Edificações";
        public const string LayerCondominio = "Condomínios";
        public const string LayerAreaRural = "Área Rural";
        public const string LayerClipLotes = "CARTOGRAFIA.ClipLotes";
        public const string LayerTestadaLotes = "Testada de Lotes";
        public const string LayerPatrimonioHistorico = "Patrimônio Histórico";//construir 
        public const string LayerAneas = "Aneas - Curso D''''Água"; //construir        
        public const string LayerAneasArcGIS = "Aneas - Curso D'Água"; //construir                
        public const string LayerZIA = "AIA - Área Influência de Aeródromo"; //construir
        public const string LayerCota5m = "Curvas Nível 5m"; //construir        
        public const string LayerAppMorro = "APP - Topo Morro";
        public const string LayerZEIS = "ZEIS";
        public const string LayerUnidadeConservacao = "Unidades de Conservação";


        public const string LayerAIA = "AIA - Área Influência do Aeródromo";//FEESC         
        public const string LayerDesapropriacaoAIA = "Desapropriação Terrenos - AIA";
        public const string LayerBufferPatriHist = "P3";
        public const string LayerEixoCS = "Eixo Corredor Serviço";
        public const string LayerBufferCS = "Buffer Corredores de Serviço (layer de trabalho)";

        public const string LayerOutrasRestricoes = "Outras Restrições";

        #region SESUR
        public const string LayerSesurFsne = "FSNE da Rede de Drenagem";
        public const string LayerSESURPrioridadeDesenho = "Áreas de Análise Drenagem Pluvial";
        #endregion

        #region Layers DPV

        public const string LayerViasProj = "Vias Projetadas (Eixo)";

        public const string LayerInsersecao = "Previsão de Interseção";
        public const string LayerBufferViaProjetada = "Áreas atingidas por Vias Projetadas";
        public const string LayerRaioRua = "Buffer raios curva de concordância (layer trabalho)";
        public const string LayerRodovia = "Buffer rodovias (layer de trabalho)";

        #endregion


        public const string LayerAiaAreaHorizontalInterna = "ÁREA ORIZONTAL INTERNA";
        public const string LayerAiaAreaDeAproximacao = "ÁREA DE APOXIMAÇÃO";
        public const string LayerAiaCurvaDeNivelRuido = "CURVA DE NÍVEL DE RUÍDO";
        public const string LayerAiaAreaDeTransicao = "ÁREA DE TRANSIÇÃO";


        //Situação outras restrições
        public const string OutrasRestricoesCityFigueiras = "City Figueiras";
        public const string OutrasRestricoesMandadoSeguranca = "Mandado de Segurança - 008.09.021411-8";
        public const string OutrasRestricoesOficioFaema = "Ofício FAEMA nº 113/2010 - Laudo Vistoria 406/2010";


        //Situações Geologia
        public const string GeologiaInterditada = "ÁREA INTERDITADA";
        public const string GeologiaEstudo = "ÁREA DE ESTUDO";
        public const string GeologiaLiberada = "ÁREA LIBERADA";
        public const string GeologiaRestricao = "ÁREA COM RESTRIÇÃO";


        #endregion


        #region Sessões HTTP

        //Sessoes de Navegação
        public const string SessaoNavegacaoMultiView = "NavegacaoMultiViewConsulta";
        public const string SessaoNavegacaoTipoConsulta = "NavegacaoTipoConsulta";
        public const string SessaoNavegacaoPaginaConsultaEstabelecer = "NavegacaoPaginaConsultaEstabelecer";
        public const string SessaoNavegacaoControles = "NavegacaoControles";

        //Sessões para controle de Login
        public const string SessaoLoginTipoUsuarioLogado = "loginUsuLogado";
        public const string SessaoLoginAdministrador = "loginAdm";
        public const string SessaoLoginContribuinte = "loginContribuinte";
        public const string SessaoSisUsuarioLogado = "SisUsuarioLogado";


        //Sessões da aplicação - usadas somente na constula ta estabelecer do SEPLAN/SEFAZ
        public const string SessaoConsulta = "consultaEstabelecer";
        public const string SessaoConsultaCNAE = "consultaCNAE";
        public const string SessaoListaZonas = "zonas";
        public const string SessaoImovelUnidade = "tmpImovUnidade";
        public const string SessaoLoteUltimaConsulta = "loteUltimaConsulta";
        public const string SessaoListaAtividadesAvaliadas = "atividadesAvaliadas";
        public const string SessaoConsultaIdPessoa = "consultaIdPessoa";
        public const string SessaoConsultaId = "consultaId";
        public const string SessaoListaConsemasIndustriaAvaliados = "consemasAvaliadosIndustria";
        public const string SessaoListaTodosConsemasAvaliados = "consemasAvaliadosTodos";
        public const string SessaoListaConsemasCarregados = "consemasCarregados";

        public const string SessaoListaConsultaCNAENovas = "SessaoListaConsultaCNAENovas";
        public const string SessaoListaConsultaCNAEJaAvaliadas = "SessaoListaConsultaCNAEJaAvaliadas";
        public const string SessaoTotalAreaImovel = "SessaoTotalAreaImovel";
        public const string SessaoGrupoPotencialSonoro = "SessaoGrupoPotencialSonoro";
        public const string SessaoListaRepostaCnaeSefaz = "SessaoListaRepostaCnaeSefaz";
        public const string SessaoListaInformacoesAdicionais = "SessaoListaInformacoesAdicionais";

        //View State
        public const string ViewStateInstrucaoInicialEstabelecer = "InstrucaoInicialEstabelecer";
        public const string ViewStateExistePessoaDuplicada = "ExistePessoaDuplicada";

        /// <summary>
        /// Possui uma lista de Cnaes/Visa 
        /// </summary>
        public const string SessaoListaCnaesVisaAvaliados = "listaCnaesVisaAvaliados";
        public const string SessaoListaAtosAvaliados = "listaAtosAvaliados";
        public const string SessaoListaCnaesSemAto = "listaCnaeSemAto";
        public const string SessaoListaCnaesComAto = "listaCnaesComAto";

        /// <summary>        
        /// Armazena uma lista de Cnaes únicos , relacionados aos consemas da segunda etapa da consulta da FAEMA
        /// </summary>
        public const string SessaoListaCNAEConsemas = "cnaeConsemas";

        /// <summary>
        /// Armazena uma lista de Cnaes únicos, relacionados aos atos da VISA
        /// </summary>
        public const string SessaoListaCnaesUnicosVisa = "cnaeUnicosVisa";

        //Sessões da página Minhas Consultas
        public const string SessaoEmpresasDoContador = "empresasdocontador";

        //---------------- Parâmetros FAEMA ----------------------------------

        public const string SessaoTransportePerigoso = "TransportePerigoso";

        #endregion

        /// <summary>
        /// Comércio atacadista de tecidos. Pode ser qualquer CNAE que, ao ser convertivo para uma atividade SEPLAN, 
        /// resulta em CS (Comércio e Serviço). Quando uma empresa for estabelecer em algum endereço, porém somente 
        /// atividades de escritório, será considerado CS, conforme Fedato, Ewerton e Tarcísio
        /// </summary>
        public const string ConstanteCNAEsomenteEscritorio = "74001587";

        //---------------- Paramêtros  da aplicação ---------------------------

        //Consulta para construir
        public const int ParametroConsemaGalpaoIndustrial = 105;

        //Relatório
        public const int ParametroCabecalho_1_Relatorio = 1;
        public const int ParametroCabecalho_2_Relatorio = 2;
        public const int ParametroCabecalho_3_Relatorio = 3;
        public const int ParametroInformacoesGeraisRelatorio = 4;
        public const int ParametroParecerRelatorioEstabelecer = 5;
        public const int ParametroTextoGeologiaLiberadaComRestricao = 96;
        public const int ParametroAtividadeNaoDefinida = 112;
        public const int ParametroAtividadeNaoSeEnquadra = 113;

        //Genéricos
        public const int ParametroFaleConosco = 6;
        public const int ParametroSefazComplemento = 42;

        //Dicas Estabelecer
        public const int ParametroDicaEnderecoConsultaEstabelecer = 8;
        public const int ParametroDicaImoveisConsultaEstabelecer = 10;
        public const int ParametroDicaSefazConsultaEstabelecer = 9;
        public const int ParametroDicaSeplanConsultaEstabelecer = 7;
        public const int ParametroDicaSefazComplementoEstabelecer = 43;
        public const int ParametroDicaFaemaIndustriaEstabelecer = 12;
        public const int ParametroDicaFaemaTodosConsemasEstabelecer = 13;
        public const int ParametroDicaVisaCnaesEstabelecer = 23;
        public const int ParametroDicaVisaAtosEstabelecer = 36;
        public const int ParametroDicaSimAtosEstabelecer = 68;
        public const int ParametroDicaSimCnaeEstabelecer = 69;
        public const int ParametroConclusaoEstabelecer = 11;

        //Instruções
        public const int ParametroInstrucoesEstabelecer = 14;
        public const int ParametroInstrucoesConstruir = 15;
        public const int ParametroInstrucoesRemembrar = 16;
        public const int ParametroInstrucoesDesmembrar = 17;
        public const int ParametroInstrucoesLotear = 18;
        public const int ParametroPreencherTodasAtividadesEstabelecerSeplan = 20;
        public const int ParametroInstrucaoConsultaOficial = 100;
        public const int ParametroInstrucaoFinalConstruir = 106;

        public const int ParametroTituloFinalConsulta = 34;
        public const int ParametroInstrucaoFinalConsulta = 37;
        public const int ParametroInstrucaoPagamento = 38;

        public const int ParametroMargemToleranciaInterseccao = 107;

        //Mensagem de inadequação
        public const int ParametroMensagemInadequacaoSeplan = 21;
        public const int ParametroMensagemInadequacaoFaemaTodoConsemas = 22;
        public const int ParametroMensagemInadequacaoFaemaIndustria = 39;
        public const int ParametroMensagemPadraoAdequacaoConsultaSEPLAN = 102;

        //Patrimônio cultural
        public const int ParametroRelatorioPatrimonioCulturalMsgPadrao = 108;
        public const int ParametroRelatorioPatrimonioCulturalMsgPadraoMesmoLote = 109;
        public const int ParametroRelatorioPatrimonioCulturalMsgPadraoAmbosLotes = 111;




        /// <summary>
        /// Indica se existe no cadastro do Siatu pessoa Cpf/Cnpj em duplicidade
        /// </summary>
        public const int ParametroExistePessoaDuplicada = 101;

        //Mensagens de notificação        
        public const int DicaConclusaoConsultaCnae = 47;

        //Mensagens de corpo de e-mail
        public const int EmailInstrucaoCnaeCorpo = 44;
        public const int EmailInstrucaoCnaeAssunto = 45;
        public const int EmailCodigoAprovacaoConsultaCnaeCorpo = 46;
        public const int EmailCodigoAprovacaoConsultaCnaeAssunto = 48;
        public const int EmailFinalConsultaSemCnaeAprovadoAssunto = 50;
        public const int EmailFinalConsultaSemCnaeAprovadoCorpo = 51;
        //EMAIL análise geologia
        public const int EmailGeologiaAssunto = 97;
        public const int EmailGeologiaCorpoAdequado = 98;
        public const int EmailGeologiaCorpoInadequado = 99;

        //Configurações envio e-mail
        public const int ConfigEmailRemetente = 60;
        public const int ConfigEmailHost = 61;
        public const int ConfigEmailUsuario = 62;
        public const int ConfigEmailSenha = 63;

        //Mensagens de erro do sistema
        public const int MsgErroLoteNaoEncontradoCartografia = 64;


        //Constantes para os IDs secretarias
        public const int SecSefaz = 8;
        public const int SecSeplan = 1;
        public const int SecFaema = 5;
        public const int SecVisa = 4;
        public const int SecFaemaRisco = 9;
        public const int SecVisaRisco = 10;
        public const int SecPracaCidadao = 11;
        public const int SecSedec = 12;
        public const int SecBombeiro = 13;
        public const int SecSim = 14;
        public const int SecDpv = 19;
        public const int SecSesur = 18;


        //Constantes para os IDs do tipo da consulta
        public const int ConsultaAtividadeEconomica = 99;
        public const int ConsultaConstruir = 1;
        public const int ConsultaEstabelecer = 2;
        public const int ConsultaLotear = 3;
        public const int ConsultaDesmembrar = 4;

        //Título Janelas Consulta
        public const int TituloEstabelecerEndereco = 24;
        public const int TituloEstabelecerImoveis = 25;
        public const int TituloEstabelecerSefaz = 26;
        public const int TituloEstabelecerSefazComplemento = 27;
        public const int TituloEstabelecerSeplan = 28;
        public const int TituloEstabelecerFaemaIndustria = 29;
        public const int TituloEstabelecerFaemaTodosConsemas = 30;
        public const int TituloEstabelecerVisaCnaes = 31;
        public const int TituloEstabelecerFinalizarConsulta = 32;
        public const int TituloGravarConsulta = 33;
        public const int TituloEstabelecerVisaAtos = 35;
        public const int TituloEstabelecerSim = 67;

        //Notificações
        public const int NotificacaoCnae = 49;

        //Contadores
        public const int IdCnaeContador = 74001890;

        //Tipo da empresa
        public const int TipoEmpresaMei = 4;



        //Mensagens de navegação Estabelecer
        public const int MsgNavegacaoEnderecoEstabelecer = 50;
        public const int MsgNavegacaoImovelEstabelecer = 51;
        public const int MsgNavegacaoSefazEstabelecer = 52;
        public const int MsgNavegacaoSefazComplementoEstabelecer = 53;
        public const int MsgNavegacaoSeplanEstabelecer = 54;
        public const int MsgNavegacaoFaemaIndustriaComplementoEstabelecer = 55;
        public const int MsgNavegacaoFaemaTodosConsemasEstabelecer = 56;
        public const int MsgNavegacaoVisaCnaeEstabelecer = 57;
        public const int MsgNavegacaoVisaAtoEstabelecer = 58;

        public const int MsgLoteNaoDesenhado = 103;
        public const int MsgLoteNaoDesenhadoConsultaEspeculativa = 104;

        //Constantes que representam os IDs da tabela de porte
        public const Int32 IdPorteDispensaFaema = 29;

        //Mensagens do sistema
        public const int MsgNaoExisteImovelNesseLote = 59;

        //Caches da aplicação
        public const string CacheListaCNAE = "cnae";
        public const string CacheListaViEnderecoCartografia = "listaViEndereco";




        //Siatuações da consulta para estabelecer

        /*
        public const Int32 SituacaoConsultaEstabelecerAdequada = 7;
        public const Int32 SituacaoConsultaEstabelecerInadequada = 8;
        public const Int32 SituacaoConsultaEstabelecerEmAnalise = 9;
        
        public const Int32 SituacaoConsultaEstabelecerEmAnaliseGeologia = 14;
        public const Int32 SituacaoAnaliseSeplanSemDesenho = 15;
        public const Int32 SituacaoAnaliseSeplanCota10 = 19;
        public const Int32 SituacaoAnaliseFaemaApp = 20;
        
        //Constante Consulta CNAE
        public const Int32 SituacaoConsultaCNAEAdequada = 6;
        public const Int32 SituacaoConsultaCNAEParaConsultaEspeculativa = 10;

        */

        public const int InstrucaoGeralConsultaCnae = 65;
        public const int InstrucaoPopUpGeralConsultaCNAE = 66;

        public const int InstrucaoTipoMaquinaSefaz = 70;
        public const int InstrucaoTipoVeiculos = 71;
        public const int InstrucaoDescricaoAtividade = 72;
        public const int InstrucaoObjetoSocial = 73;
        public const int InstrucaoQuantidadeMaquinas = 74;
        public const int InstrucaoQuantidadeVeiculos = 75;
        public const int InstrucaoNumeroFuncionarios = 76;
        public const int InstrucaoDiasTrabalhadosMes = 77;

        public const int InstrucaoHELPEnderecoCep = 78;
        public const int InstrucaoHELPEnderecoIPTU = 79;
        public const int InstrucaoHELPEnderecoComplemento = 80;
        public const int InstrucaoHELPPontoReferencia = 81;

        public const int InstrucaoHelpReginRequerente = 83;
        public const int InstrucaoHelpReginContador = 84;
        public const int InstrucaoHelpREginTipoEmpresa = 85;
        public const int InstrucaoHelpREginTipoInscricao = 86;
        public const int InstrucaoHelpReginAreaUtilizada = 87;
        public const int InstrucaoHelpReginEstrangeiro = 88;
        public const int InstrucaoHelpReginCNPJ = 89;
        public const int InstrucaoHelpNomeSocio = 90;
        public const int InstrucaoHelpPercentualSocio = 91;
        public const int InstrucaoHelpNomeMae = 92;

        public const int InstrucaoPortalCidadaoRequerente = 93;
        public const int InstrucaoPortalCidadaoConstador = 94;

        public const int InstrucaoHelpPorteSonoro = 95;


        public enum TipoDadosCaTipoDado
        {
            Booleano = 5,
            Itens = 6
        }

        public enum TipoObservacao
        {
            TipoObsExigencias = 1,

            TipoObsOrientacoesGerais = 2,
            TipoObsObservacoesGeraisConsultaConstruir = 4,
            TipoObsObservacaoGeralVISA = 6,
            TipoObsObservacoesGeraisLotear = 7,
            TipoObsObservacoesGeraisDesmembrar = 8,
            TipoObsCondicionanteAmbiental = 9
        }

        #region Parcelamento terra (Desmembrar e Lotear)

        public const int CONSEMA_PARCELAMENTO_SOLO = 114;

        #endregion

    }
}
