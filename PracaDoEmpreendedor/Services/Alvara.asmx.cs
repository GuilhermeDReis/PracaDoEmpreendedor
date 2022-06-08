using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Siatu.Alvara;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace FEESC.Web.App.Services
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class Alvara : System.Web.Services.WebService
    {
        [WebMethod]
        public byte[] EmitirAlvaraProvisorioPorPessoaEExercicio(int idPessoa, int? idSisUsuario, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, int exercicio)
        {
            var alvara = new AlvaraLocalizFuncNovo(exercicio);
            alvara.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            alvara.CriarComoAlvaraProvisorio();
            alvara.CreateDocument();

            var memoryStream = new MemoryStream();
            alvara.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();
            memoryStream.Flush();
            memoryStream.Close();

            GravarLogEmissaoAlvara(alvara.Pessoa, idSisUsuario, idPessoaEmissao, idUsuarioSiatuEmissao, idCorpAplicacao, alvaraPDF);

            return alvaraPDF;
        }

        [WebMethod]
        public byte[] EmitirAlvaraPorPessoaEExercicio(int idPessoa, int? idSisUsuario, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, int exercicio)
        {
            var alvara = new AlvaraLocalizFuncNovo(exercicio);
            alvara.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);

            alvara.CreateDocument();

            var memoryStream = new MemoryStream();
            alvara.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();
            memoryStream.Flush();
            memoryStream.Close();

            GravarLogEmissaoAlvara(alvara.Pessoa, idSisUsuario, idPessoaEmissao, idUsuarioSiatuEmissao, idCorpAplicacao, alvaraPDF);

            return alvaraPDF;
        }

        [WebMethod]
        public byte[] EmitirAlvaraPorBoletim(int idPessoa, int? idSisUsuario, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, int idLancamento, bool emitirComoProvisorio, int idBcBoletim)
        {
            var bcBoletimInf = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(idBcBoletim);

            AlvaraLocalizFuncNovo alvara = null;

            if (bcBoletimInf.TipoServico == BcBoletimTipoServico.Inclusao || DateTime.Now.Month > 4)
                alvara = new AlvaraLocalizFuncNovo(DateTime.Now.Year, bcBoletimInf);
            else
                alvara = new AlvaraLocalizFuncNovo(DateTime.Now.Year - 1, bcBoletimInf);

            alvara.IdLancamento = idLancamento;
            alvara.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);

            if (emitirComoProvisorio)
                alvara.CriarComoAlvaraProvisorio();

            alvara.CreateDocument();

            var memoryStream = new MemoryStream();
            alvara.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();

            memoryStream.Flush();
            memoryStream.Close();

            GravarLogEmissaoAlvara(alvara.Pessoa, idSisUsuario, idPessoaEmissao, idUsuarioSiatuEmissao, idCorpAplicacao, alvaraPDF);

            return alvaraPDF;
        }

        [WebMethod]
        public byte[] EmitirAlvara(int idPessoa, int? idSisUsuario, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, int idLancamento)
        {
            var alvara = new AlvaraLocalizFuncNovo();
            alvara.IdLancamento = idLancamento;
            alvara.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);

            alvara.CreateDocument();

            var memoryStream = new MemoryStream();
            alvara.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();
            memoryStream.Flush();
            memoryStream.Close();

            GravarLogEmissaoAlvara(alvara.Pessoa, idSisUsuario, idPessoaEmissao, idUsuarioSiatuEmissao, idCorpAplicacao, alvaraPDF);

            return alvaraPDF;
        }

        [WebMethod]
        public byte[] EmitirAlvaraProvisorio(int idPessoa, int? idSisUsuario, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, int idLancamento)
        {
            var alvara = new AlvaraLocalizFuncNovo();            
            alvara.IdLancamento = idLancamento;
            alvara.Pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
            alvara.CriarComoAlvaraProvisorio();

            alvara.CreateDocument();

            var memoryStream = new MemoryStream();
            alvara.ExportToPdf(memoryStream);

            byte[] alvaraPDF = memoryStream.ToArray();
            memoryStream.Flush();
            memoryStream.Close();

            GravarLogEmissaoAlvara(alvara.Pessoa, idSisUsuario, idPessoaEmissao, idUsuarioSiatuEmissao, idCorpAplicacao, alvaraPDF);

            return alvaraPDF;
        }

        private void GravarLogEmissaoAlvara(ViPessoaPfPjSiatuCDL pessoa, int? idSisUsuarioEmissao, int? idPessoaEmissao, int? idUsuarioSiatuEmissao, int idCorpAplicacao, byte[] arquivoEmBytes)
        {
            var trans = Singleton<HistoricoEmissaoAlvaraBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var arquivo = new ArquivoCDL();
                arquivo.DataInclusao = DateTime.Now;
                arquivo.Arquivo = arquivoEmBytes;
                arquivo.Formato = "PDF";
                arquivo.Descricao = "Alvará emitido";

                Singleton<ArquivoBLL>.Instance.Insert(arquivo);
                
                var log = new HistoricoEmissaoAlvaraCDL();
                log.IdArquivo = arquivo.Id;
                log.Cmc = Convert.ToInt32(pessoa.Cmc);
                log.DataDeEmissao = DateTime.Now;
                log.IdAplicacao = idCorpAplicacao;
                log.IdPessoaAlvara = pessoa.Id;

                //Não modificar, está certo assim devido a chamada no siatu desktop delphi
                if (!idSisUsuarioEmissao.HasValue || idSisUsuarioEmissao.Value == 0)
                    log.IdSisUsuarioEmissao = null;
                else
                    log.IdSisUsuarioEmissao = idSisUsuarioEmissao;

                //Não modificar, está certo assim devido a chamada no siatu desktop delphi
                if (!idPessoaEmissao.HasValue || idPessoaEmissao.Value == 0)
                    log.IdPessoaEmissao = null;
                else
                    log.IdPessoaEmissao = idPessoaEmissao;

                //Não modificar, está certo assim devido a chamada no siatu desktop delphi
                if (!idUsuarioSiatuEmissao.HasValue || idUsuarioSiatuEmissao.Value == 0)
                    log.IdUsuarioSiatuEmissao = null;
                else
                    log.IdUsuarioSiatuEmissao = idUsuarioSiatuEmissao;

                Singleton<HistoricoEmissaoAlvaraBLL>.Instance.Insert(log);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
            }

        }
    }
}
