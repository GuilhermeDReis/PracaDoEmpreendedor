using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.BLL.PracaEmpreendedor
{
    public class ObjetoFiltro
    {
        public string FiltroData { get; private set; }
        public string FiltroSituacaoProcesso { get; private set; }
        public string FiltroUsuario { get; private set; }

        public ObjetoFiltro(string dataini, string datafim, string situacao, string idUsuario)
        {
            SetaFiltroData(dataini, datafim);
            SetaFiltroSituacaoProcesso(situacao);
            SetaFiltroUsuario(idUsuario);
        }

        public void SetaFiltroData(string dataini, string datafim)
        {
            var strini = string.IsNullOrEmpty(dataini) ? "01/01/1900" : dataini;
            var strfim = string.IsNullOrEmpty(datafim) ? DateTime.Now.ToShortDateString() : datafim;

            FiltroData = string.Format(@"ad.data_conclusao BETWEEN
                                to_date('{0} 00:00:00', 'DD/MM/YYYY HH24:MI:SS') AND
                                to_date('{1} 23:59:59', 'DD/MM/YYYY HH24:MI:SS')", strini, strfim);
        }

        public void SetaFiltroSituacaoProcesso(string situacao)
        {
            FiltroSituacaoProcesso = string.IsNullOrEmpty(situacao) || situacao == "0" ? "" : string.Format("AND bc.status = {0}", situacao);
        }

        public void SetaFiltroUsuario(string idUsuario)
        {
            FiltroUsuario = string.IsNullOrEmpty(idUsuario) || idUsuario == "0" ? "" : string.Format("AND u.id = {0}", idUsuario);
        }
    }
    public class BcBoletimInformacaoBLL : GenericBLL<BcBoletimInformacaoCDL>
    {
        public IList<Hashtable> RetornaEstatisticasPorUsuario(string inicio, string fim, string situacao, string idUsuario)
        {
            var filtro = new ObjetoFiltro(inicio, fim, situacao, idUsuario);

            String sql = string.Format(@" SELECT DISTINCT  u.id as ID_USUARIO, count(bc.id_responsavel_analise) as Q, u.nome as N
                            FROM BC_BOLETIM_INFORMACAO bc
                            INNER JOIN BC_ANALISE_DOCUMENTACAO ad
                            ON ad.id_boletim_informacao = bc.id
                            INNER JOIN sis_usuario u
                            ON u.id = bc.id_responsavel_analise
                            WHERE u.ativo = 1 
                            AND {0}
                            {1}
                            {2}
                            GROUP BY bc.id_responsavel_analise, u.nome, u.id
                            ORDER BY u.nome", filtro.FiltroData, filtro.FiltroSituacaoProcesso, filtro.FiltroUsuario);
            IQuery query = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            return lista;
        }

        public Hashtable EnviaDadosjson(string IdBoletim)
        {
            String sql = @"select TIPO,
                           ID_PESSOA_CADASTRO,
                         
                           razao_social,
                           razao_social_anterior,
                           nome_fantasia,
                           cpf_cnpj,
                           cmc,
                           data_abertura,
                           data_encerramento,
                           observacao,
                           numero_empregados,
                           telefone,
                           fax,
                           BCIM.email,
                           cpf_cnpj_contador,
                           telefone_contador,
                           nome_contador,
                           email_contador,
                           BAIRRO.descricao,
                           LOGRA.DESCRICAO       AS LOGRADOURO,
                           numero,
                           complemento,
                           BCIM.CEP,
                           status,
                           data_cadastro,
                           area_utilizada,
                           LOGRA_CORR.DESCRICAO  AS LOGRADOURO_CORRESPONDENCIA,
                           BAIRRO_CORR.DESCRICAO AS BAIRRO_CORRESPONDENCIA,
                           numero_correspondencia,
                           complemento_correspondencia,
                           cep_correspondencia,
                           MUNICIPIO.DESCRICAO AS MUNICIPIO_CORRESPONDENCIA,
                           ESTADO.DESCRICAO AS ESTADO_CORRESPONDENCIA,
                           TOTAL_PESSOAS,
                           PJ.DESCRICAO AS NATUREZA_JURIDICA,
                           EH_MEI
                      from bc_boletim_informacao BCIM
                     inner join siatublu.bairro BAIRRO
                        on (BCIM.ID_BAIRRO = BAIRRO.ID_BAIRRO)
                     inner join siatublu.logradouro LOGRA
                        ON (BCIM.ID_LOGRADOURO = LOGRA.ID_LOGRADOURO)
                     inner join SIATUBLU.LOGRADOURO LOGRA_CORR
                        on (BCIM.ID_LOGRADOURO_CORRESPONDENCIA = LOGRA_CORR.ID_LOGRADOURO)
                     inner join siatublu.bairro BAIRRO_CORR
                        on (BCIM.ID_BAIRRO_CORRESPONDENCIA = BAIRRO_CORR.ID_BAIRRO)
                        inner join siatublu.municipio MUNICIPIO
                        on(BCIM.ID_MUNICIPIO_CORRESPONDENCIA = MUNICIPIO.ID_MUNICIPIO)
                        inner join siatublu.estado ESTADO 
                        ON(BCIM.ID_ESTADO_CORRESPONDENCIA = ESTADO.ID_ESTADO)
                        INNER JOIN SIATUBLU.PESSOA_NATUREZA_JURIDICA PJ
                        ON(BCIM.ID_NATUREZA_JURIDICA = PJ.ID_PESSOA_NATUREZA_JURIDICA)
                       
                      where bcim.id = ( " + IdBoletim + ")";
            IQuery query = Singleton<BcBoletimInformacaoBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            if (lista.Count == 0)
            {
                return new Hashtable();
            }
            return lista[0];
        }
        public IList<Hashtable> EnviaAtosjson(string IdBoletim)
        {
            String sql = @"SELECT ato.codigo, 
                      ato.descricao
                        FROM BC_BOLETIM_INFORMACAO BCIM
                       inner join ca_consulta_ativ_visa CVISA
                        ON (BCIM.ID_CONSULTA = CVISA.ID_CONSULTA)
                        INNER JOIN vs_ato ATO on(cvisa.id_ato = ato.id)
                        where bcim.id = ( " + IdBoletim + ")";
            IQuery query = Singleton<CaConsultaAtivVisaBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            return lista;
        }
        public IList<Hashtable> DocumentosBcim(string IdBoletim)
        {
            String sql = @"select * from bc_boletim_documento BCIMDOCUMENTO
                           INNER JOIN VS_DOCUMENTO DOC
                           ON (BCIMDOCUMENTO.ID_DOCUMENTO = DOC.ID)
                           inner join bc_boletim_documento_upload BCIMUPLOAD
                            ON(BCIMDOCUMENTO.ID= BCIMUPLOAD.ID_BOLETIM_DOCUMENTO)
                            inner join siatublu.arquivo ARQUIVO on(BCIMUPLOAD.ID_ARQUIVO = ARQUIVO.Id_Arquivo)
                             WHERE BCIMDOCUMENTO.ID_BOLETIM_INFORMACAO = " + IdBoletim + "";
            IQuery query = Singleton<DocumentoBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();
            return lista;
        }

        public bool VerificaSeAtivTributacaoDaPessoaDoBoletimEh9999(int idBoletim)
        {
            var sql = @"select id_pessoa_atividade_tributacao
                          from siatublu.pessoa_pj_contribuinte
                         where cmc = (select cmc from bc_boletim_informacao where id = " + idBoletim + ")";

            var idAtivTrib = Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));

            return idAtivTrib == 9999;
        }

        public int RetornaQuantidadeDeBoletinsAguardandoAnalisePorUsuario(int idUsuarioAnalise)
        {
            //var sql = @"select count(*) from bc_boletim_informacao where status = 2 and tipo_servico not in (7, 8) and id_responsavel_analise = " + idUsuarioAnalise;
            var sql = string.Format(@"select count(*)
                              from bc_analise_documentacao anldoc
                             inner join bc_boletim_informacao bcinf
                                on anldoc.id_boletim_informacao = bcinf.id  
                             where  bcinf.id_responsavel_analise = {0}
                               and bcinf.status = 2
                               and anldoc.data_conclusao is null
                               and bcinf.tipo_servico not in (7, 8)
                               and bcinf.deletado is null
                                or bcinf.deletado = '0'", idUsuarioAnalise);
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>Retorna o número de boletins que estão aguardando documentação e ainda estão sem nenhum responsável para análise.</returns>
        public int RetornaQuantidadeDeBoletinsAguardAnaliseESemResponsavel()
        {
            //var sql = @"select count(*) from bc_boletim_informacao where status = 2 and tipo_servico not in (7, 8) and id_responsavel_analise is null";
            var sql = @"select count(*)
                              from bc_analise_documentacao anldoc
                             inner join bc_boletim_informacao bcinf
                                on anldoc.id_boletim_informacao = bcinf.id  
                             where  bcinf.id_responsavel_analise is null
                               and bcinf.status = 2
                               and anldoc.data_conclusao is null
                               and bcinf.tipo_servico not in (7, 8)
                               and bcinf.deletado is null
                                or bcinf.deletado = '0'";
            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(sql));
        }

        public string RetornaStringContribuintesParaMapaGoogle(List<BcBoletimTipoServico> listTipoServico, bool ehMe, bool ehMei, DateTime dataInicio, DateTime dataFim)
        {
            var sql = @"select pepjco.nome,
                               ('R. ' || vien.endereco || ', ' || vien.numero || ' - ' ||
                               vien.bairro || ', ' || vien.municipio || ' - ' || vien.estado || ', ' ||
                               vien.cep) endereco
                          from bc_boletim_informacao bcboin
                         inner join bc_analise_documentacao bcando
                            on bcando.id_boletim_informacao = bcboin.id
                         inner join siatublu.pessoa_pj_contribuinte pepjco
                            on bcboin.cpf_cnpj = pepjco.cpf_cnpj
                         inner join siatublu.pessoa pe
                            on pe.id_pessoa = pepjco.id_pessoa_pj_contribuinte
                          left join siatublu.vi_endereco vien
                            on vien.id_endereco = pe.id_endereco_fisico
                         where bcando.data_conclusao is not null";

            if (listTipoServico != null && listTipoServico.Count > 0)
                sql += @" and bcboin.tipo_servico in (" + String.Join(", ", listTipoServico.Cast<int>()) + ")";

            if (ehMe)
                sql += @" and pepjco.eh_me = 'S'";

            if (ehMei)
                sql += @" and pepjco.eh_mei = 'S'";

            if (dataInicio != null && dataFim != null)
                sql += @" and bcboin.data_cadastro between '" + dataInicio.ToString(@"dd/MM/yyyy") + "' and '" + dataFim.AddDays(1).ToString(@"dd/MM/yyyy") + "'";
            else if (dataInicio != null)
                sql += @" and bcboin.data_cadastro >= " + dataInicio.ToString(@"dd/MM/yyyy");

            var listResultados = ExecutaSqlQueryAsHashtable(sql);

            var str = new StringBuilder();

            if (listResultados != null && listResultados.Count > 0)
            {
                for (int i = 0; i < listResultados.Count; i++)
                {
                    if (i != 0 && !String.IsNullOrEmpty(str.ToString()))
                        str.Append("|");

                    if (listResultados[i]["NOME"] != null && listResultados[i]["ENDERECO"] != null)
                    {
                        var nome = listResultados[i]["NOME"].ToString().Replace(";", "").Replace("|", "");
                        var endereco = listResultados[i]["ENDERECO"].ToString().Replace(";", "").Replace("|", "");
                        str.Append(nome + ";" + endereco);
                    }
                }
            }

            return str.ToString();
        }

        public void AtualizarDataDeAberturaEmpresaBoletim(int idBoletim, DateTime novaData, ITransaction trans)
        {
            var sql = @"update bc_boletim_informacao set data_abertura = to_date('" + novaData.ToString(@"dd/MM/yyyy") + "', 'dd/mm/yyyy') where id = " + idBoletim;

            ExecutaNaoQuery(sql, trans);
        }

        public string RetornaEnderecoCompletoDoBoletim(BcBoletimInformacaoCDL boletim)
        {
            var endereco = new StringBuilder();

            LogradouroCDL logradouro = null;

            if (boletim.IdLogradouro.HasValue)
            {
                logradouro = Singleton<LogradouroBLL>.Instance.SelectByKey(boletim.IdLogradouro.Value);

                if (logradouro != null)
                {
                    endereco.Append(logradouro.LogradouroTipo.Descricao);
                    endereco.Append(" ");
                    endereco.Append(logradouro.Descricao);

                    if (!String.IsNullOrEmpty(boletim.Numero))
                    {
                        endereco.Append(", ");
                        endereco.Append(boletim.Numero);
                    }

                    if (!String.IsNullOrEmpty(boletim.Complemento))
                    {
                        endereco.Append(" - ");
                        endereco.Append(boletim.Complemento);
                    }
                }
            }

            BairroCDL bairro = null;

            if (boletim.IdBairro.HasValue)
            {
                bairro = Singleton<BairroBLL>.Instance.SelectByKey(boletim.IdBairro.Value);

                if (bairro != null)
                {
                    if (logradouro != null)
                        endereco.Append(" - ");

                    endereco.Append(bairro.Descricao);
                }
            }

            if (logradouro != null || bairro != null)
                endereco.Append(" - ");

            endereco.Append("BLUMENAU/SC");

            return endereco.ToString();
        }

        public void DeletarBoletim(int idBoletim, ITransaction trans)
        {
            var sql = @"delete from bc_socio where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_informacao_cnae where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_documento where id_boletim_informacao = " + idBoletim;

            ExecutaNaoQuery(sql, trans);

            sql = @"delete from bc_boletim_informacao where id = " + idBoletim;

            ExecutaNaoQuery(sql, trans);
        }

        public int RetornaQuantBoletinsDeRascunhoPorIdPessoaCadastro(int idPessoa)
        {
            var sql = @"select count(*)
                          from bc_boletim_informacao
                         where id_pessoa_cadastro = {0}
                           and status = 6";

            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(String.Format(sql, idPessoa)));
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsSalvosComoRascunhoPorIdPessoaCadastro(int idPessoa)
        {
            var sql = @"select *
                          from bc_boletim_informacao
                         where id_pessoa_cadastro = {0}
                           and status = 6";

            return ExecutaSqlQuery(String.Format(sql, idPessoa));
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsConcluidosPorFiltros(string cnpj, int cmc, string razaoSocial, string numeroConsulta)
        {
            var sql = @"select *
                          from bc_boletim_informacao b
                         where b.status = 4";

            if (!cnpj.Equals(""))
                sql += " and b.cpf_cnpj = '" + cnpj.Replace(".", "").Replace("/", "").Replace("-", "") + "'";

            if (cmc != 0)
                sql += " and b.cmc = '" + cmc + "'";

            if (!razaoSocial.Equals(""))
                sql += " and upper(b.razao_social) like '%" + razaoSocial.ToUpper() + "%'";

            if (!numeroConsulta.Equals(""))
                sql += " and b.id_consulta = (select csn.id from ca_consulta csn where csn.numero_consulta = '" + numeroConsulta + "')";

            return ExecutaSqlQuery(sql);
        }

        public IList<BcBoletimInformacaoCDL> RetornaBoletinsNaoConcluidosPorIdPessoaCadastro(int idPessoa)
        {
            var sql = string.Format(@"select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 3 --aguard retifica documentacao
                                      order by id)
        
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 1 --aguard envio de documentos
                                      order by id)
                                      
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status not in (1, 3, 4, 8, 5)
                                      order by id)
                                      
                                      union all
                                      
                                      select * from (select * from bc_boletim_informacao
                                      where id_pessoa_cadastro = {0} and status = 5
                                      order by id) ", idPessoa);

            return ExecutaSqlQuery(sql);
        }

        public IList<BcBoletimInformacaoCDL> RetornarBoletins()
        {
            var sql = @"
                    select  *
                    from    bc_boletim_informacao
                    order by id desc";
            return ExecutaSqlQuery(sql);
        }

        public BcBoletimInformacaoCDL RetornaBoletimPorAnaliseDocumentacao(int idBoletim)
        {

            var sql = string.Format("Select * from bc_boletim_informacao bcim where bcim.id = {0}", idBoletim);

            //            var sql = string.Format(@" Select *
            //                                            from bc_boletim_informacao bcim
            //                                            inner join bc_analise_documentacao andoc
            //                                            on andoc.id_boletim_informacao = bcim.id
            //                                        where andoc.id = {0}", idAnaliseDoc);

            IQuery query = ConnectionFactory.Instance().
                    Session.
                    GetCurrentSession().
                    CreateSQLQuery(sql)
                        .AddEntity(typeof(BcBoletimInformacaoCDL));

            return query.UniqueResult<BcBoletimInformacaoCDL>();
        }

        public int RetornaUltimoIdBoletimPorCMC(string cmc)
        {
            var sql = string.Format(@"select max(bc.id) from bc_boletim_informacao bc where bc.cmc = {0}", cmc);

            return Convert.ToInt32(ExecutaSqlQueryUniqueResult(String.Format(sql)));

        }

        /// <summary>
        /// Este método grava um boletim de informação recebido da página da praça do empreendedor.
        /// As consistências estão na página.
        /// Insere primeiro o boletim, depois os cnaes, em seguida os sócios e por fim gera os documentos necessários.
        /// </summary>
        /// <param name="boletimParam"></param>
        public int GravarBoletim(GravarBoletimParam boletimParam, ITransaction transaction, bool gravarComoRascunho)
        {
            var boletim = new BcBoletimInformacaoCDL();
            boletim.Consulta = Singleton<CaConsultaBLL>.Instance.RetornarConsultaComRestricoes(boletimParam.NumeroConsulta);

            if (gravarComoRascunho)
                boletim.Status = EnumBcBoletimStatus.SalvoComoRascunho;
            else if (boletimParam.TipoServico == 7)//Se o tipo de serviço for 7 (baixa normal), o status vai para aguard. análise, por que neste caso não precisa enviar documentos
                boletim.Status = EnumBcBoletimStatus.AguardandoAnalise;
            else
                boletim.Status = EnumBcBoletimStatus.AguardandoEnvioDocumentos;

            boletim.TipoServico = boletimParam.EnumTipoServico;
            boletim.RazaoSocial = boletimParam.NomeRazaoSocial;
            boletim.NomeFantasia = boletimParam.NomeFantasia;
            boletim.RazaoSocialAnterior = boletimParam.NomeRazaoSocialAnterior;
            boletim.CpfCnpj = boletimParam.CpfCnpj;
            boletim.DataAbertura = boletimParam.DataAbertura;

            if (boletimParam.DataEncerramento.HasValue)
                boletim.DataEncerramento = boletimParam.DataEncerramento.Value;

            boletim.Tipo = boletimParam.EnumTipoEmpresa;
            boletim.Observacao = boletimParam.Observacao;
            boletim.NumeroEmpregados = boletimParam.NrEmpregado;
            boletim.Telefone = boletimParam.TelefoneComercial;
            boletim.Email = boletimParam.Email;
            boletim.DataCadastro = DateTime.Now;
            boletim.Cmc = boletimParam.Cmc;
            boletim.IdPessoaCadastro = boletimParam.IdPessoaCadastro;
            boletim.AreaUtilizada = boletimParam.AreaUtilizada;
            boletim.TotalPessoasEnvolvidas = boletimParam.TotalPessoasEnvolvidas;

            if (boletimParam.IdLogradouro.HasValue)
                boletim.IdLogradouro = boletimParam.IdLogradouro.Value;

            if (boletimParam.IdBairro.HasValue)
                boletim.IdBairro = boletimParam.IdBairro.Value;

            boletim.Numero = boletimParam.Numero;
            boletim.Complemento = boletimParam.Complemento;
            boletim.Cep = boletimParam.Cep;

            if (boletimParam.EnderecoCorrespondencia != null)
            {
                boletim.CepCorrespondencia = boletimParam.EnderecoCorrespondencia.Cep;
                boletim.ComplementoCorrespondencia = boletimParam.EnderecoCorrespondencia.Complemento;
                boletim.NumeroCorrespondencia = boletimParam.EnderecoCorrespondencia.Numero;
                boletim.IdBairroCorrespondencia = boletimParam.EnderecoCorrespondencia.IdBairro;
                boletim.IdLogradouroCorrespondencia = boletimParam.EnderecoCorrespondencia.IdLogradouro;
                boletim.LogradouroCorrespondencia = boletimParam.EnderecoCorrespondencia.Logradouro;
                boletim.BairroCorrespondencia = boletimParam.EnderecoCorrespondencia.Bairro;
                boletim.IdEstadoCorrespondencia = boletimParam.EnderecoCorrespondencia.IdEstado;
                boletim.IdMunicipioCorrespondencia = boletimParam.EnderecoCorrespondencia.IdMunicipio;
            }

            if (boletimParam.Contador != null)
            {
                boletim.NomeContador = boletimParam.Contador.Nome;
                boletim.EmailContador = boletimParam.Contador.Email;
                boletim.TelefoneContador = boletimParam.Contador.Telefones;
                boletim.CpfCnpjContador = boletimParam.Contador.CnpjCpf;
                if (boletimParam.Contador.IdContadorPessoa.HasValue)
                    boletim.IdPessoaContador = boletimParam.Contador.IdContadorPessoa.Value;
            }

            Insert(boletim);

            if (boletimParam.CNAEs != null)
            {
                foreach (var cdlCnae in boletimParam.CNAEs.Select(cnae => new BcBoletimInformacaoCnaeCDL
                {
                    BoletimInformacao = boletim,
                    Cnae = cnae.CNAE,
                    CnaePrincipal = cnae.Principal
                }))
                {
                    Singleton<BcBoletimInformacaoCnaeBLL>.Instance.Insert(cdlCnae);
                }
            }

            if (boletimParam.Socios != null)
            {
                foreach (var cdlSocio in boletimParam.Socios.Select(socio => new BcSocioCDL
                {
                    BoletimInformacao = boletim,
                    Nome = socio.Nome,
                    NomeMae = socio.NomeMae,
                    DataNascimento = socio.DataNascimento,
                    Cpf = socio.CPF,
                    Rg = socio.RG,
                    OrgaoExpedidor = socio.Expedidor,
                    Telefone = socio.TelResidencial,
                    IdLogradouro = socio.IdLogradouro,
                    IdBairro = socio.IdBairro,
                    IdMunicipio = socio.IdMunicipio,
                    IdEstado = socio.IdEstado,
                    DescBairro = socio.DescBairro,
                    DescLogradouro = socio.DescLogradouro,
                    Numero = socio.Numero,
                    Complemento = socio.Complemento,
                    Cep = socio.CEP,
                    Participacao = socio.Participacao,
                    SocioAdministrador = socio.SocioAdministrador,
                    Email = socio.Email,
                    IdQualificacao = socio.IdPessoaQualificacao,
                    ApenasAdministrador = socio.ApenasAdministrador
                }))
                {
                    Singleton<BcSocioBLL>.Instance.Insert(cdlSocio);
                }
            }

            if (boletimParam.TipoServico != 7 && boletimParam.TipoServico != 8)
                GravarDocumentosBoletimInformacao(boletim, transaction);
            else if (boletimParam.TipoServico == 8)
                GravaDocumentoParaBoletimDeBaixa(boletim);

            return boletim.Id;
        }

        private void GravaDocumentoParaBoletimDeBaixa(BcBoletimInformacaoCDL boletim)
        {
            Singleton<BcBoletimDocumentoBLL>.Instance.GravaDocumentosParaBoletimDeBaixa(boletim);
        }

        private void GravarDocumentosBoletimInformacao(BcBoletimInformacaoCDL boletim, ITransaction transaction)
        {
            Singleton<BcBoletimDocumentoBLL>.Instance.GravarDocumentosBoletim(boletim, transaction);
        }

        public class GravarBoletimParam
        {
            public int TipoServico { get; set; }
            public string NumeroConsulta { get; set; }
            public string NomeRazaoSocial { get; set; }
            public string NomeFantasia { get; set; }
            public string NomeRazaoSocialAnterior { get; set; }
            public string CpfCnpj { get; set; }
            public DateTime DataAbertura { get; set; }
            public DateTime? DataEncerramento { get; set; }
            public int? TipoEmpresa { get; set; }
            public string Observacao { get; set; }
            public int? NrEmpregado { get; set; }
            public string TelefoneComercial { get; set; }
            public string Email { get; set; }
            public int? IdLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Cep { get; set; }
            public string Cmc { get; set; }
            public int? IdPessoaCadastro { get; set; }
            public double AreaUtilizada { get; set; }
            public int? TotalPessoasEnvolvidas { get; set; }

            public EnderecoCorrespondenciaGravarBoletim EnderecoCorrespondencia { get; set; }
            public ContadorGravarBoletim Contador { get; set; }
            public List<CnaesGravarBoletim> CNAEs { get; set; }
            public List<SocioGravarBoletim> Socios { get; set; }

            public BcBoletimTipoEmpresa EnumTipoEmpresa
            {
                get
                {
                    switch (TipoEmpresa)
                    {
                        case 1: return BcBoletimTipoEmpresa.Matriz;
                        case 2: return BcBoletimTipoEmpresa.Filial;
                        case 3: return BcBoletimTipoEmpresa.UnidadeAuxiliar;
                    }
                    return BcBoletimTipoEmpresa.Matriz;
                }
            }

            public BcBoletimTipoServico EnumTipoServico
            {
                get
                {
                    switch (TipoServico)
                    {
                        case 1: return BcBoletimTipoServico.Inclusao;
                        case 2: return BcBoletimTipoServico.Alteracao;
                        case 3: return BcBoletimTipoServico.Exclusao;
                        case 4: return BcBoletimTipoServico.AlterEnderecoEAtividade;
                        case 5: return BcBoletimTipoServico.AlterRazaoSocialESocio;
                        case 6: return BcBoletimTipoServico.Reativacao;
                        case 7: return BcBoletimTipoServico.BaixaNormal;
                        case 8: return BcBoletimTipoServico.BaixaRetroativa;
                    }
                    return BcBoletimTipoServico.Inclusao;
                }
            }
        }

        public class EnderecoCorrespondenciaGravarBoletim
        {
            public int? IdLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public string Cep { get; set; }
            public string Logradouro { get; set; }
            public string Bairro { get; set; }
            public int? IdMunicipio { get; set; }
            public int? IdEstado { get; set; }
        }

        public class ContadorGravarBoletim
        {
            public string Nome { get; set; }
            public string CnpjCpf { get; set; }
            public string Email { get; set; }
            public string Telefones { get; set; }
            public int? IdContadorPessoa { get; set; }
        }

        public class CnaesGravarBoletim
        {
            public AtividadeEconomicaCNAECDL CNAE { get; set; }
            public bool Principal { get; set; }
        }

        public class SocioGravarBoletim
        {
            public string Nome { get; set; }
            public string NomeMae { get; set; }
            public DateTime DataNascimento { get; set; }
            public string CPF { get; set; }
            public string RG { get; set; }
            public string Expedidor { get; set; }
            public string Email { get; set; }
            public string TelResidencial { get; set; }
            public string Celular { get; set; }
            public double Participacao { get; set; }
            public bool SocioAdministrador { get; set; }
            public int? IdPessoaQualificacao { get; set; }
            public bool ApenasAdministrador { get; set; }

            public int? IdLogradouro { get; set; }
            public string DescLogradouro { get; set; }
            public int? IdBairro { get; set; }
            public string DescBairro { get; set; }
            public string Numero { get; set; }
            public string Complemento { get; set; }
            public int? IdMunicipio { get; set; }
            public int? IdEstado { get; set; }
            public string CEP { get; set; }
        }
    }
}
