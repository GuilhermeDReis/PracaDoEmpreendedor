using FEESC.Framework;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.Utils;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Regin
{
    public class PedidoViabilidadeReginCDL : GenericCDL
    {
        public int IdProtocoloRegin { get; set; }
        public string CodigoCriacaoConsulta { get; set; }
        public string UrlCriacaoConsulta { get; set; }
        public DateTime DataCriacaoConsulta { get; set; }
        public int IdConsulta { get; set; }
        public EnumTipoEmpresa TipoEmpresa { get; set; }
        public EnumTipoPessoa TipoPessoa { get; set; }
        public string CpfCnpj { get; set; }
        public string CpfCnpjSolicitante { get; set; }
        public string NomeEmpresa { get; set; }
        public string Email { get; set; }
        public bool EhSn { get; set; }
        public EnumEnquadramentoFiscal EnquadramentoFiscal { get; set; }
        public EnumNaturezaJuridica NaturezaJuridica { get; set; }
        public EnumTipoEstabelecimento TipoEstabelecimento { get; set; }
        public decimal AreaUtilizada { get; set; }
        public string ObjetoSocial { get; set; }
        public string Erro { get; set; }

    }
    
    public enum EnumTipoEmpresa
    {
        Empresario = 10,
        SociedadeLimitada = 11,
        Autonomo = 12,
        MEI = 13,
        SociedadeAnonima = 14,
        Cooperativa = 15,
        Consorcios = 16,
        ERELI = 20
    }
  
    public class PersistentEnumTipoEmpresa : PersistentEnumType
    {
        public PersistentEnumTipoEmpresa()
            : base(typeof(EnumTipoEmpresa))
        { }
    }

    public enum EnumTipoPessoa
    {
        Exemplo = 0,
        Exemplo2 = 1,
    }
    public class PersistentEnumTipoPesssoa : PersistentEnumType
    {
        public PersistentEnumTipoPesssoa()
            : base(typeof(EnumTipoPessoa))
        { }
    }

    public enum EnumEnquadramentoFiscal
    {
        Exemplo = 0,
        Exemplo2 = 1,
    }
    public class PersistentEnumEnquadramentoFiscal : PersistentEnumType
    {
        public PersistentEnumEnquadramentoFiscal()
            : base(typeof(EnumEnquadramentoFiscal))
        { }
    }

    public enum EnumNaturezaJuridica
    {
        [StringValue("ORGANIZACAO RELIGIOSA")]
        ORGANIZACAORELIGIOSA = 3220,

        [StringValue("FUNDO PUBLICO")]
        FUNDOPUBLICO = 1201,

        [StringValue("EMPRESÁRIO (INDIVIDUAL) - MEI")]
        EMPRESÁRIOINDIVIDUAL_MEI = 2136,

        [StringValue("EMPRESA INDIVIDUAL DE RESP.LIMITADA (DE NATUREZA EMPRESARIA)")]
        EmpresaIndividualDeRespLimitadaDeNaturezaEmpresaria = 2305,

        [StringValue("SOCIEDADE UNIPESSOAL DE ADVOCACIA")]
        SociedadeUnipessoalDeAdvocacia = 2321,

        [StringValue("ÓRGÃO PÚBLICO DO PODER EXECUTIVO FEDERAL")]
        OrgaoPublicoDoPoderExecutivoFederal = 1015,

        [StringValue("ÓRGÃO PÚBLICO DO PODER EXECUTIVO ESTADUAL OU DO DISTRITO FEDERAL")]
        OrgaoPublicoDoPoderExecutivoEstadualOuDoDistritoFederal = 1023,

        [StringValue("ÓRGÃO PÚBLICO DO PODER EXECUTIVO MUNICIPAL")]
        OrgaoPublicoDoPoderExecutivoMunicipal = 1031,

        [StringValue("ÓRGÃO PÚBLICO DO PODER LEGISLATIVO FEDERAL")]
        OrgaoPublicoDoPoderLegislativoFederal = 1040,

        [StringValue("ÓRGÃO PÚBLICO DO PODER LEGISLATIVO ESTADUAL OU DO DISTRITO FEDERAL")]
        OrgaoPublicoDoPoderLegislativoEstadualOuDoDistritoFederal = 1058,

        [StringValue("ÓRGÃO PÚBLICO DO PODER LEGISLATIVO MUNICIPAL")]
        OrgaoPublicoDoPoderLegislativoMunicipal = 1066,

        [StringValue("ÓRGÃO PÚBLICO DO PODER JUDICIÁRIO FEDERAL")]
        OrgaoPublicoDoPoderJudiciarioFederal = 1074,

        [StringValue("ÓRGÃO PÚBLICO DO PODER JUDICIÁRIO ESTADUAL")]
        OrgaoPublicoDoPoderJudiciarioEstadual = 1082,

        [StringValue("AUTARQUIA FEDERAL")]
        AutarquiaFederal = 1104,

        [StringValue("AUTARQUIA ESTADUAL OU DO DISTRITO FEDERAL")]
        AutarquiaEstadualOuDoDistritoFederal = 1112,

        [StringValue("AUTARQUIA MUNICIPAL")]
        AutarquiaMunicipal = 1120,

        [StringValue("FUNDAÇÃO FEDERAL")]
        FundaçãoFederal = 1139,

        [StringValue("FUNDAÇÃO ESTADUAL OU DO DISTRITO FEDERAL")]
        FundaçãoEstadualOuDoDistritoFederal = 1147,

        [StringValue("FUNDAÇÃO MUNICIPAL")]
        FundaçãoMunicipal = 1155,

        [StringValue("ÓRGÃO PÚBLICO AUTÔNOMO FEDERAL")]
        ÓrgãoPúblicoAutônomoFederal = 1163,

        [StringValue("ÓRGÃO PÚBLICO AUTÔNOMO ESTADUAL OU DO DISTRITO FEDERAL")]
        ÓrgãoPúblicoAutônomoEstadualOuDoDistritoFederal = 1171,

        [StringValue("ÓRGÃO PÚBLICO AUTÔNOMO MUNICIPAL")]
        ÓrgãoPúblicoAutônomoMunicipal = 1180,

        [StringValue("EMPRESA PÚBLICA")]
        EmpresaPública = 2011,

        [StringValue("SOCIEDADE DE ECONOMIA MISTA")]
        SociedadeDeEconomiaMista = 2038,

        [StringValue("SOCIEDADE ANÔNIMA ABERTA")]
        SociedadeAnônimaAberta = 2046,

        [StringValue("SOCIEDADE ANÔNIMA FECHADA")]
        SociedadeAnônimaFechada = 2054,

        [StringValue("SOCIEDADE EMPRESÁRIA LIMITADA")]
        SociedadeEmpresáriaLimitada = 2062,

        [StringValue("SOCIEDADE EMPRESÁRIA EM NOME COLETIVO")]
        SociedadeEmpresáriaEmNomeColetivo = 2070,

        [StringValue("SOCIEDADE EMPRESÁRIA EM COMANDITA SIMPLES")]
        SociedadeEmpresáriaEmComanditaSimples = 2089,

        [StringValue("SOCIEDADE EMPRESÁRIA EM COMANDITA POR AÇÕES")]
        SociedadeEmpresáriaEmComanditaPorAções = 2097,

        [StringValue("SOCIEDADE EM CONTA DE PARTICIPAÇÃO")]
        SociedadeEmContaDeParticipação = 2127,

        [StringValue("EMPRESÁRIO (INDIVIDUAL)")]
        EmpresárioIndividual = 2135,

        [StringValue("COOPERATIVA")]
        Cooperativa = 2143,

        [StringValue("CONSÓRCIO DE SOCIEDADES")]
        ConsórcioDeSociedades = 2151,

        [StringValue("GRUPO DE SOCIEDADES")]
        GrupoDeSociedades = 2160,

        [StringValue("ESTABELECIMENTO, NO BRASIL, DE SOCIEDADE ESTRANGEIRA")]
        EstabelecimentoNoBrasilDeSociedadeEstrangeira = 2178,

        [StringValue("ESTABELECIMENTO, NO BRASIL, DE EMPRESA BINACIONAL ARGENTINOBRASILEIRA")]
        EstabelecimentoNoBrasilDeEmpresaBinacionalArgentinobrasileira = 2194,

        [StringValue("EMPRESA INDIVIDUAL DE RESP.LIMITADA (DE NATUREZA SIMPLES)")]
        EmpresaIndividualDeRespLimitadaDeNaturezaSimples = 2313,

        [StringValue("EMPRESA DOMICILIADA NO EXTERIOR")]
        EmpresaDomiciliadaNoExterior = 2216,

        [StringValue("CLUBE/FUNDO DE INVESTIMENTO")]
        ClubeFundoDeInvestimento = 2224,

        [StringValue("SOCIEDADE SIMPLES PURA")]
        SociedadeSimplesPura = 2232,

        [StringValue("SOCIEDADE SIMPLES LIMITADA")]
        SociedadeSimplesLimitada = 2240,

        [StringValue("SOCIEDADE SIMPLES EM NOME COLETIVO")]
        SociedadeSimplesEmNomeColetivo = 2259,

        [StringValue("SOCIEDADE SIMPLES EM COMANDITA SIMPLES")]
        SociedadeSimplesEmComanditaSimples = 2267,

        [StringValue("SERVIÇO NOTARIAL E REGISTRAL (CARTÓRIO)")]
        ServiçoNotarialERegistralCartório = 3034,

        [StringValue("ORGANIZAÇÃO SOCIAL")]
        OrganizacaooSocial = 3042,

        [StringValue("ORGANIZAÇÃO DA SOCIEDADE CIVIL DE INTERESSE PÚBLICO (OSCIP)")]
        OrganizaçãoDaSociedadeCivilDeInteressePúblicoOscip = 3050,

        [StringValue("FUNDACAO PRIVADA")]
        FundacaoPrivada = 3069,

        [StringValue("SERVIÇO SOCIAL AUTÔNOMO")]
        ServiçoSocialAutônomo = 3077,

        [StringValue("CONDOMÍNIO EDILÍCIO")]
        CondomínioEdilício = 3085,

        [StringValue("COMISSÃO DE CONCILIAÇÃO PRÉVIA")]
        ComissãoDeConciliaçãoPrévia = 3107,

        [StringValue("ENTIDADE DE MEDIAÇÃO E ARBITRAGEM")]
        EntidadeDeMediaçãoEArbitragem = 3115,

        [StringValue("PARTIDO POLÍTICO")]
        PartidoPolítico = 3123,

        [StringValue("ENTIDADE SINDICAL")]
        EntidadeSindical = 3131,

        [StringValue("ESTABELECIMENTO, NO BRASIL, DE FUNDAÇÃO OU ASSOCIAÇÃO ESTRANGEIRAS")]
        Estabelecimento, NoBrasil, DeFundaçãoOuAssociaçãoEstrangeiras = 3204,

        [StringValue("FUNDAÇÃO OU ASSOCIAÇÃO DOMICILIADA NO EXTERIOR")]
        FundaçãoOuAssociaçãoDomiciliadaNoExterior = 3212,

        [StringValue("ASSOCIAÇÃO PRIVADA")]
        AssociaçãoPrivada = 3999,

        [StringValue("EMPRESA INDIVIDUAL IMOBILIÁRIA")]
        EmpresaIndividualImobiliária = 4014,

        [StringValue("CONTRIBUINTE INDIVIDUAL")]
        ContribuinteIndividual = 4081,

        [StringValue("CANDIDATO A CARGO POLÍTICO ELETIVO")]
        CandidatoACargoPolíticoEletivo = 4090,

        [StringValue("CONSÓRCIO SIMPLES")]
        ConsórcioSimples = 2291,

        [StringValue("ORGANIZAÇÃO INTERNACIONAL")]
        OrganizaçãoInternacional = 5010,

        [StringValue("REPRESENTAÇÃO DIPLOMATICA ESTRANGEIRA")]
        RepresentaçãoDiplomaticaEstrangeira = 5029,

        [StringValue("OUTRAS INSTITUIÇÕES EXTRATERRITORIAIS")]
        OutrasInstituiçõesExtraterritoriais = 5037,

        [StringValue("COMUNIDADE INDIGENA")]
        ComunidadeIndigena = 3239,

        [StringValue("FUNDO PRIVADO")]
        FundoPrivado = 3247,

        [StringValue("COMISSÃO POLINACIONAL")]
        ComissãoPolinacional = 1198,

        [StringValue("ASSOCIAÇÃO PÚBLICA")]
        AssociaçãoPública = 1210,

        [StringValue("EMPRESA BINACIONAL")]
        EmpresaBinacional = 2275,

        [StringValue("CONSÓRCIO DE EMPREGADORES")]
        ConsorcioDeEmpregadores = 2283,
    }
    public class PersistentEnumNaturezaJuridica : PersistentEnumType
    {
        public PersistentEnumNaturezaJuridica()
            : base(typeof(EnumNaturezaJuridica))
        { }
    }

    public enum EnumTipoEstabelecimento
    {
        Matriz = 1,
        Filial = 2,
    }
    public class PersistentEnumTipoEstabelecimento : PersistentEnumType
    {
        public PersistentEnumTipoEstabelecimento()
            : base(typeof(EnumTipoEstabelecimento))
        { }
    }

}
