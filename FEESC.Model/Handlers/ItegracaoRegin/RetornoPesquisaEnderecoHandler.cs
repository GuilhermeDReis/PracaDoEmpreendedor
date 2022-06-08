using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Geologia;
using FEESC.Model.CDL.Cartografia.Geologia;
using FEESC.Model.Commands.Input;
using FEESC.Model.Commands.Input.IntegracaoRegin;
using FEESC.Model.Commands.Output;
using FEESC.Model.Interfaces.Commands;
using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Erp;
using System.Web.UI;
using System.Web;
using FEESC.Model.BLL.Visa;
//using FEESC.Model.Handlers.ItegracaoRegin;
using FEESC.Model.BLL.Regin;
using FEESC.Model.Utils;
using FEESC.Model.CDL.Regin;
using FEESC.Model.Commands.Input.EnderecoBaseCartografia;
using FEESC.Model.CDL.Cartografia;
using System.Collections;
using FEESC.Model.Handlers.Fake;
using FEESC.Model.Commands.Output.Fake;

namespace FEESC.Model.Handlers
{
    public class RetornoPesquisaEnderecoHandler : ICommandHandler<PesquisaEnderecoCommand>
    {
        //Criar varios repositorios que serao alimentados  ex: sefaz, seplan, geologia
        public EnderecoBLL _repositorio;

        public RetornoPesquisaEnderecoHandler()
        {
            _repositorio = Singleton<EnderecoBLL>.Instance;
        }

        public ICommandResult Handle(PesquisaEnderecoCommand command)
        {
            var listaLogradourosPesquisa = new List<string>();
            var avisos = string.Empty;
            var tipoLogradouro = "";
            var logradouro = "";
            var numero = "";
            var IC = "";

            if (command != null)
            {
                if (string.IsNullOrEmpty(command.CodigoPedidoViabilidade))
                {
                    tipoLogradouro = command.TipoLogradouro.ToUpper();
                    logradouro = command.Logradouro.ToUpper();
                    numero = command.Numero.ToUpper();
                    IC = command.InscricaoCadastral;
                }
                else
                {
                    var endereco = Singleton<PedidoViabilidadeEnderecoBLL>.Instance.RetornaPorCodigo(command.CodigoPedidoViabilidade);
                    tipoLogradouro = endereco["TIPO_LOGRADOURO"] == null ? string.Empty : endereco["TIPO_LOGRADOURO"].ToString();
                    logradouro = endereco["LOGRADOURO"] == null ? string.Empty : endereco["LOGRADOURO"].ToString();
                    numero = endereco["NUMERO"].ToString();
                }

                //########## primeiro verifica se tem IC para pesquisar e pesquisa, depois faz os processamentos para pesquisar por endereço:
                //PESQUISA POR IC:
                var enderecoIC = command.InscricaoCadastral != null && command.InscricaoCadastral.Length > 10 ? PesquisaPORIC(command.InscricaoCadastral) : null;
                if (enderecoIC != null)
                {
                    var retorno = Validar(enderecoIC);

                    avisos = retorno.Notifications.Count > 0 ? string.Empty : avisos;

                    return new PesquisaEnderecoReginCommandResult(retorno.Valido, retorno.MensagemUsuarioToString(retorno.Notifications), avisos, enderecoIC);
                }

                //LOGRADOURO > com numero por extenso > TITULO PESSOA (abreviado e por extenso)
                listaLogradourosPesquisa.Add(logradouro.NumeroPorExtensoNastring().TituloPessoaNoLogradouro(true));
                listaLogradourosPesquisa.Add(logradouro.NumeroPorExtensoNastring().TituloPessoaNoLogradouro(false));

                //LOGRADOURO > com numero > TITULO PESSOA (abreviado e por extenso)
                listaLogradourosPesquisa.Add(logradouro.TransformaExtensoemNumeroNastring().TituloPessoaNoLogradouro(true));
                listaLogradourosPesquisa.Add(logradouro.TransformaExtensoemNumeroNastring().TituloPessoaNoLogradouro(false));

                foreach (var l in listaLogradourosPesquisa)
                {
                    command.AdicionaFiltro(MontaEndereco(tipoLogradouro, l, numero).RetiraEspacosSobrando().RetiraPontoNumeracaoDepoisDaVirgula().RemoverAcentuacao());
                    command.AdicionaFiltro(MontaEndereco(string.Empty, l, numero).RetiraEspacosSobrando().RetiraPontoNumeracaoDepoisDaVirgula().RemoverAcentuacao());
                }

                //PRIMEIRA PESQUISA ENDEREÇO:
                var listaEnderecos = PesquisaViEndereco(command.Filtros);

                //SEGUNDA PESQUISA SEM NUMERO:
                if (listaEnderecos.Count == 0)
                {
                    avisos = "Segunda tentativa - Tente encontrar seu endereço nesta lista, ou verificar a digitação correta na orígem.";
                    command.LimparFiltro();
                    foreach (var l in listaLogradourosPesquisa)
                    {
                        command.AdicionaFiltro(MontaEndereco(tipoLogradouro, l, string.Empty)
                            .RetiraEspacosSobrando()
                            .RetiraPontoNumeracaoDepoisDaVirgula()
                            .RemoverAcentuacao()
                            .Replace(",", ""));

                        command.AdicionaFiltro(MontaEndereco(string.Empty, l, string.Empty)
                            .RetiraEspacosSobrando()
                            .RetiraPontoNumeracaoDepoisDaVirgula()
                            .RemoverAcentuacao()
                            .Replace(",", ""));
                    }

                    listaEnderecos = PesquisaViEndereco(command.Filtros);
                }

                //TERCEIRA PESQUISA POR PALAVRAS:
                if (listaEnderecos.Count == 0)
                {
                    avisos = "Terceira tentativa - Tente encontrar seu endereço nesta lista, ou verificar a digitação correta na orígem.";

                    command.LimparFiltro();
                    var logradouroPalavras = logradouro.SeparaPorPalavras();

                    foreach (var l in logradouroPalavras)
                    {
                        var p = MontaEndereco(string.Empty, l, string.Empty);
                        command.AdicionaFiltro(p.RetiraEspacosSobrando().RetiraPontoNumeracaoDepoisDaVirgula().RemoverAcentuacao().Replace(",", ""));
                    }

                    listaEnderecos = PesquisaViEndereco(command.Filtros);
                }

                var retornoUsuario = Validar(listaEnderecos);

                avisos = retornoUsuario.Notifications.Count > 0 ? string.Empty : avisos;

                return new PesquisaEnderecoReginCommandResult(retornoUsuario.Valido, retornoUsuario.MensagemUsuarioToString(retornoUsuario.Notifications), avisos, listaEnderecos);
            }

            return new PesquisaEnderecoReginCommandResult(false, "Consulta nao passou pelo regin", string.Empty, null);
        }

        public string MontaEndereco(string tipoLogradouro, string logradouro, string numero)
        {
            var retorno = string.Format("{0} {1}, {2}", tipoLogradouro, logradouro, numero);
            return retorno;
        }

        private IList<ViEnderecoCartografia> PesquisaViEndereco(List<string> filtro)
        {
            foreach (var item in filtro)
            {
                if (item.Equals(",") || item.Equals(""))
                {
                    return new List<ViEnderecoCartografia>();
                }
            }

            if (filtro.Count == 0)
                return new List<ViEnderecoCartografia>();

            IList<ViEnderecoCartografia> listaEnderecos =
              Singleton<EnderecoBLL>.Instance.RetornaDadosViEnderecoViewMaterializadaComboBox(filtro);
            return listaEnderecos;
        }

        private IList<ViEnderecoCartografia> PesquisaPORIC(string inscricaoCadastral)
        {
            IList<ViEnderecoCartografia> listaEnderecos = new List<ViEnderecoCartografia>();
            var dados = Singleton<ViImovelBLL>.Instance.SelecionaImovelPorIcCartografia_Pesquisa(inscricaoCadastral);


            ViEnderecoCartografia viImovelCartografia = new ViEnderecoCartografia();
            viImovelCartografia.LogradouroID = dados.IdLogradouro;// Convert.ToInt32(dados["id_logradouro"].ToString());
            viImovelCartografia.Logradouro = dados.EnderecoLogradouroBairro;// Convert.ToString(dados["endereco"].ToString());
            viImovelCartografia.BairroID = dados.IdBairro; //Convert.ToInt32(dados["id_bairro"].ToString());
            viImovelCartografia.Bairro = dados.BairroImovel; //Convert.ToString(dados["bairro"].ToString());
            viImovelCartografia.Numero = dados.NumeroImovel; //Convert.ToString(dados["numero"].ToString());
            viImovelCartografia.TipoLogradouro = dados.DescricaoLogradouroTipo; //dados["tipo_logradouro"].ToString();
            viImovelCartografia.Id = dados.Id; //Convert.ToInt32(dados["id"].ToString());
            listaEnderecos.Add(viImovelCartografia);


            return listaEnderecos;
        }

        private RetornoUsuario Validar<T>(IList<T> listaEnderecos)
        {
            var retornoUsuario = new RetornoUsuario();

            ValidarEndereco<T>(retornoUsuario, listaEnderecos);

            return retornoUsuario;
        }

        private RetornoUsuario ValidarEndereco<T>(RetornoUsuario retorno, IList<T> listaEnderecos)
        {
            if (listaEnderecos.Count == 0)
            {
                retorno.AdicionaNotificacoes(new Notification(EMensagemValidacao.EnderecoNaoEncontrado.GetStringValue()));
            }

            return retorno;
        }

        public enum EMensagemValidacao
        {
            [FEESC.Model.Utils.StringValue("O endereço nao foi encontrado.")]
            EnderecoNaoEncontrado = 1,
            [FEESC.Model.Utils.StringValue("Não encontramos o endereço pelo número, favor pesquisar entre estes encontrados. Ou verifique a digitação correta do endereço no REGIN.")]
            NumeroNaoEncontrado = 2,
        }

    }

}
