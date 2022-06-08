using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Model.CDL.Faema;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;

namespace FEESC.Model.BLL.Cartografia.Consultas
{
    public class CaPortePotSonoroBLL : GenericBLL<CaPortePotSonoroCDL>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPorte">Porte em que a industria se enquadrou durante a avaliação</param>
        /// <param name="gruposSelecionadosPotSonoro">Grupo de equipamentos</param>
        /// <param name="msgPotSonoro">Mensagem de saída </param>
        /// <returns>true = adequado / false = inadequado</returns>
        public bool AvaliaPotencialSonoro(int idPorte, IList<FmGrupoPotencialSonoroCDL> gruposSelecionadosPotSonoro, out string msgPotSonoro, CaConsultaAtivFaemaCDL pAtivIndustria)
        {
            msgPotSonoro = string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (FmGrupoPotencialSonoroCDL gps in gruposSelecionadosPotSonoro)
            {
                sb.Append(gps.PotencialSonoro.Id + ", ");
            }
            sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

            if ((idPorte == (int)CartografiaConstantes.EnumPorte.FaemaIndustriaP1) || (idPorte == (int)CartografiaConstantes.EnumPorte.FaemaIndustriaP2)) {
                if (Singleton<FmGrupoPotencialSonoroBLL>.Instance.verificaGrupoPotencialSonoroAlto(gruposSelecionadosPotSonoro)) {
                    idPorte = (int)CartografiaConstantes.EnumPorte.FaemaIndustriaM1;
                    pAtivIndustria.Porte = Singleton<CaPorteBLL>.Instance.SelectByKey((int)CartografiaConstantes.EnumPorte.FaemaIndustriaM1);

                    //nova avaliação necessária devido a mudança do porte da avaliação industrial. 
                    pAtivIndustria.ObjAdequacao = Singleton<CaAdequacaoAtivZonaBLL>.Instance.RetornaAdequacaoFaemaIndustria(pAtivIndustria.Porte.Id, pAtivIndustria.ObjAdequacao.Zona.Id);
                    pAtivIndustria.Adequacao = pAtivIndustria.ObjAdequacao.Situacao == "A";
                }
            }

            string sql = "SELECT * FROM CA_PORTE_POT_SONORO WHERE id_porte = " + idPorte.ToString() + " AND id_potencial_sonoro in (" + sb.ToString() + ")";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaPortePotSonoroCDL));
            IList<CaPortePotSonoroCDL> lista = query.List<CaPortePotSonoroCDL>();

            if (lista.Count > 0)
            {
                foreach (CaPortePotSonoroCDL pp in lista) {
                    msgPotSonoro = pp.PotencialSonoro.Descricao;
                    if (!pp.Adequacao)                                            
                        return false;                    
                }                
                return true;
            }
            else
            {
                throw new Exception("Não existe resultado cadastrado para o porte/potencial sonoro informado");
            }
        }


        public IList<CaPortePotSonoroCDL> RetornaPotencialSonoro(int idPorte, IList<FmGrupoPotencialSonoroCDL> gruposSelecionadosPotSonoro, out string msgPotSonoro)
        {
            msgPotSonoro = string.Empty;
            StringBuilder sb = new StringBuilder();
            foreach (FmGrupoPotencialSonoroCDL gps in gruposSelecionadosPotSonoro)
            {
                sb.Append(gps.PotencialSonoro.Id + ", ");
            }
            sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

            string sql = "SELECT PPS.*, PORTE.PESO FROM CA_PORTE_POT_SONORO PPS INNER JOIN CA_PORTE PORTE ON (PORTE.ID = pps.ID_PORTE ) WHERE id_porte = " + idPorte.ToString() + " AND PPS.id_potencial_sonoro in (" + sb.ToString() + ") ORDER BY PORTE.PESO DESC";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaPortePotSonoroCDL));
            IList<CaPortePotSonoroCDL> lista = query.List<CaPortePotSonoroCDL>();


            if (lista.Count > 0)
            {
                IList<CaPortePotSonoroCDL> listaRetorno = new List<CaPortePotSonoroCDL>();
                listaRetorno.Add(lista[0]); //Retorna a adequação de maior porte de acordo com os equipamentos selecionados
                return listaRetorno;
            }
            else
            {
                throw new Exception("Não existe resultado cadastrado para o porte/potencial sonoro informado");
            }
        }

        public IList<CaPortePotSonoroCDL> RetornaPorteSonoroPorId(IList<int> pIdPotSonoro) {
            StringBuilder sb = new StringBuilder();
            foreach (var id in pIdPotSonoro) {
                sb.Append(id.ToString() + ", ");
            }
            sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

            string sql = "SELECT * FROM CA_PORTE_POT_SONORO WHERE ID IN(" + sb.ToString() + ")";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaPortePotSonoroCDL));

            return query.List<CaPortePotSonoroCDL>();
        }

        public IList<CaPortePotSonoroCDL> RetornaPortePotSonoroDaConsulta(int pIdConsulta) { 
            string sql = @"SELECT porte.*
                              FROM ca_consulta_faema_adequacao adeq INNER JOIN ca_porte_pot_sonoro porte
                                   ON (porte.ID = adeq.id_porte_pot_sonoro)
                                   INNER JOIN ca_consulta_ativ_faema consema
                                   ON (consema.ID = adeq.id_consulta_ativ_faema)
                                   INNER JOIN ca_consulta construir on ( construir.id = consema.id_consulta )
                             where construir.id = " + pIdConsulta.ToString();

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaPortePotSonoroCDL));
            return query.List<CaPortePotSonoroCDL>();
        }
    }
}
