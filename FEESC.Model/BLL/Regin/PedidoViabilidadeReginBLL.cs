using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.CDL.Regin;
using FEESC.Model.Utils;
using Newtonsoft.Json;
using NHibernate;
using NHibernate.Type;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Regin
{
    public class PedidoViabilidadeReginBLL : GenericBLL<PedidoViabilidadeReginCDL>
    {
        public PedidoViabilidadeReginCDL RetornaPorCodigo(string codigo, ISession session = null)
        {
            try
            {
                if (session == null)
                    session = CurrentSession;

                string sql = string.Format(@"SELECT * FROM FEESC.Pedido_Viabilidade_Regin pr 
                                             WHERE pr.codigo_criacao_consulta = '{0}'", codigo);

                IQuery query = session.CreateSQLQuery(sql).AddEntity(typeof(PedidoViabilidadeReginCDL));
                IList<PedidoViabilidadeReginCDL> lista = query.List<PedidoViabilidadeReginCDL>();

                if (lista.Count <= 0) return null;

                return lista[0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public PedidoViabilidadeReginCDL RetornaPorIdConsulta(int idConsulta)
        {
            try
            {
                string sql = string.Format(@"SELECT * FROM FEESC.Pedido_Viabilidade_Regin pr 
                                             WHERE  pr.id_consulta  = {0}", idConsulta);

                IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(PedidoViabilidadeReginCDL));
                IList<PedidoViabilidadeReginCDL> lista = query.List<PedidoViabilidadeReginCDL>();

                if (lista.Count <= 0) return null;

                return lista[0];
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ForcarUpdate(PedidoViabilidadeReginCDL pedido, ISession session = null)
        {
            //utilizado somente nos testes para forcar update com o erro
            if (session == null)
                session = CurrentSession;

            ITransaction trans = session.Transaction;
            bool abriuTransacao = false;
            if (!trans.IsActive)
            {
                abriuTransacao = true;
                trans = session.BeginTransaction();
            }
            try
            {
                Update(pedido);
            }
            catch (Exception ex)
            {
                var token = FEESC.Componentes.Log.FeescLog.Instance.Log(ex);
                trans.Rollback();
            }
            finally
            {
                if (abriuTransacao)
                    trans.Commit();
            }
        }
        
        public IList<Hashtable> RetornaLinkPorNumeroProtocolo(string url, string numeroProtocolo)
        {
            var listaLinks = new List<Hashtable>();

            var sql = string.Format(@"SELECT r.codigo_criacao_consulta as link
                                      FROM pedido_viabilidade_regin r
                                     INNER join protocolo_regin p
                                        ON p.id = r.id_protocolo_regin
                                     WHERE
                                    --r.id_consulta IS NULL AND
                                     p.numero = '{0}'
                                     ORDER BY 1 DESC", numeroProtocolo);
            IQuery query = Singleton<PedidoViabilidadeReginBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();


            foreach (var item in lista)
            {
                var cod = item["LINK"];

                var hash = new Hashtable();
                hash.Add("codigo", cod);
                hash.Add("link", LinkFactory(url, cod.ToString()));

                listaLinks.Add(hash);
            }
            
            return listaLinks;
        }


        public IList<Hashtable> RetornaTodosOsLinksParaLista(string url)
        {
            var listaLinks = new List<Hashtable>();

            //var obj = ArquivosJson.RetornarObjetoDeJson<VerificaTesteJson>(EJsons.EhTeste.GetStringValue());

            //if (obj[0].EHTESTE == 1)
            //{
            //    var l = BuscaArquivos();

            //    foreach (var item in l)
            //    {
            //        var cod = item;

            //        var hash = new Hashtable();
            //        hash.Add("codigo", cod);
            //        hash.Add("link", LinkFactory(url, cod.ToString()));

            //        listaLinks.Add(hash);
            //    }

            //}
            //else
            //{

            var sql = string.Format(@"SELECT r.codigo_criacao_consulta as link FROM pedido_viabilidade_regin r 
                                         WHERE r.cpf_cnpj_solicitante IS NOT NULL
                                         AND r.id_consulta IS NULL
                                         AND r.erro is null
                                         ORDER BY 1 DESC");
            IQuery query = Singleton<PedidoViabilidadeReginBLL>.Instance.CurrentSession.CreateSQLQuery(sql);
            var lista = query.SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap).List<Hashtable>();


            foreach (var item in lista)
            {
                var cod = item["LINK"];

                var hash = new Hashtable();
                hash.Add("codigo", cod);
                hash.Add("link", LinkFactory(url, cod.ToString()));

                listaLinks.Add(hash);
            }

            //}

            return listaLinks;
        }

        private IList<string> BuscaArquivos()
        {
            string path = System.AppDomain.CurrentDomain.BaseDirectory.ToString();

            string path2 = path.Remove(path.LastIndexOf("\\"));

            DirectoryInfo dirInfo = new DirectoryInfo(string.Format("{0}\\jsons\\fake\\", path2));

            var lista = new List<string>();

            foreach (FileInfo file in dirInfo.GetFiles())
            {
                // aqui no caso estou guardando o nome completo do arquivo em em controle ListBox
                // voce faz como quiser
                lista.Add(file.Name.Replace(".json", ""));
            }

            return lista;
        }


        public string LinkFactory(string url, string codigo)
        {
            // verificar oradev/orablu/local
            //var publicacao = new AmbientePublicacao();
            var link = string.Empty;
            var localhost = false;

            //verificar se esta em localhost para arrumar endereço
            if (url.Contains("localhost"))
            {
                localhost = true;
            }

            // pegar o link e substituir valores 
            switch (AmbientePublicacao.EAmbienteDePublicacao)
            {
                case FEESC.Model.Enums.AmbienteDePublicacao.Indefinido:
                    link = string.Empty;
                    break;
                case FEESC.Model.Enums.AmbienteDePublicacao.Orablu:
                    link = string.Format(ELinks.Orablu.GetStringValue(), url, codigo);
                    link = localhost ? link.Replace("/pedidoviabilidade", "") : link;
                    break;
                case FEESC.Model.Enums.AmbienteDePublicacao.OraDev:
                    link = string.Format(ELinks.Oradev.GetStringValue(), url, codigo);
                    link = localhost ? link.Replace("/viabilidadeteste", "") : link;
                    break;
                case FEESC.Model.Enums.AmbienteDePublicacao.FeescBlu:
                    link = string.Format(ELinks.Local.GetStringValue(), url, codigo);
                    break;
                default:
                    break;
            }

            //retornar link
            return link;
        }

    }


    public enum ELinks
    {
        [StringValue("{0}/ConsultaEstabelecer.aspx?codigo={1}")]
        Local = 0,
        [StringValue("{0}/viabilidadeteste/ConsultaEstabelecer.aspx?codigo={1}")]
        Oradev = 1,
        [StringValue("{0}/pedidoviabilidade/ConsultaEstabelecer.aspx?codigo={1}")]
        Orablu = 2,
    }

}
