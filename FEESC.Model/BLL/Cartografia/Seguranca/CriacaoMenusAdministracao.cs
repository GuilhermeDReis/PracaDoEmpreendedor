using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NHibernate;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;

namespace FEESC.Model.BLL.Cartografia.Seguranca
{
    public class CriacaoMenusAdministracao
    {
        public IList<SisEstruturaCDL> retornaEstruturasPermitidasUsuario(int pIdUsuario) {
            string sql = string.Format(@"select e.* from sis_estrutura e 
                                                left join sis_estrutura_grupo_usuario eg on ( e.id = eg.id_estrutura )
                                                left join sis_grupo_usuario gu on ( gu.id = eg.id_grupo_usuario)
                                                left join sis_usuario_grupo_usuario ug on ( ug.id_grupo_usuario = gu.id)
                                                left join sis_usuario u on ( u.id = ug.id_usuario )
                                                left join sis_aplicacao_grupo ap on ( ap.id_grupo_usuario = gu.id )
                                                  where u.id = {0} and
                                                     ap.id_aplicacao = {1}", pIdUsuario, AppSettings.Aplicacao.ToString());
            IQuery query = Singleton<SisEstruturaBLL>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisEstruturaCDL));
            return query.List<SisEstruturaCDL>();
        }

        public static bool MenujaExiste(string nomeMenu)
        {
            string sql = "SELECT * FROM SIS_ESTRUTURA WHERE TITULO LIKE '%" + nomeMenu + "%'";
            IQuery query = Singleton<GenericBLL<SisEstruturaCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisEstruturaCDL));
            IList<SisEstruturaCDL> lista = query.List<SisEstruturaCDL>();
            if (lista.Count > 0)
                return false;
            else
                return true;
        }

        public static SisEstruturaCDL RetornaEstrutura(string nomeMenu)
        {
            string sql = "SELECT * FROM SIS_ESTRUTURA WHERE TITULO LIKE '%" + nomeMenu + "%'";
            IQuery query = Singleton<GenericBLL<SisEstruturaCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisEstruturaCDL));
            IList<SisEstruturaCDL> lista = query.List<SisEstruturaCDL>();
            if (lista.Count == 1)
                return lista[0];
            else
                throw new Exception("Existe mais de uma estrutura cadastrada com o mesmo nome. Favor corrigir.");
        }

        public static bool VerificaPermissaoEstrutura(SisEstruturaCDL estrutura, SisUsuarioCDL usuarioLogado) {

            StringBuilder sb = new StringBuilder();
            Singleton<GenericBLL<SisGrupoUsuarioCDL>>.Instance.CurrentSession.Refresh(usuarioLogado);
            foreach (SisGrupoUsuarioCDL grupo in usuarioLogado.Grupos) {
                sb.Append(grupo.Id.ToString() + ", ");
            }
            sb = sb.Remove(sb.ToString().LastIndexOf(", "), 2);

            string sql = @"SELECT est.*
                              FROM sis_grupo_usuario gru INNER JOIN sis_grupo_usu_secretaria gus
                                   ON (gru.ID = gus.id_grupo_usuario)
                                   INNER JOIN sis_estrutura_grupo_usuario egu
                                   ON (gru.ID = egu.id_grupo_usuario)
                                   INNER JOIN sis_estrutura est ON (est.ID = egu.id_estrutura)
                                   INNER JOIN sis_aplicacao_grupo sag ON (sag.id_grupo_usuario = gru.ID)
                             WHERE sag.id_aplicacao = " + AppSettings.Aplicacao.ToString() +
                                   " AND EST.ID = " + estrutura.Id.ToString() +
                                   " and GRU.ID IN (" + sb.ToString() + ")";
            IQuery query = Singleton<GenericBLL<SisEstruturaCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisEstruturaCDL));

            IList<SisEstruturaCDL> lista = query.List<SisEstruturaCDL>();
            if (lista.Count > 0)
            {
                return true;
            }
            else
                return false;

        }

        public static SisGrupoUsuarioCDL RetornaGrupoAdministradorCartografia()
        {            
            string sql = " SELECT * FROM SIS_GRUPO_USUARIO WHERE NOME LIKE 'Administrador Geral Cartografia'";
            IQuery query = Singleton<GenericBLL<SisGrupoUsuarioCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisGrupoUsuarioCDL));
            IList<SisGrupoUsuarioCDL> lista = query.List<SisGrupoUsuarioCDL>();
            SisGrupoUsuarioCDL administrador = lista[0];
            return administrador;
            
        }

        public static SisGrupoUsuarioCDL RetornaGrupoDesenvolvedorCartografia()
        {
            string sql = " SELECT * FROM SIS_GRUPO_USUARIO WHERE NOME LIKE 'Desenvolvedor Cartografia'";
            IQuery query = Singleton<GenericBLL<SisGrupoUsuarioCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisGrupoUsuarioCDL));
            IList<SisGrupoUsuarioCDL> lista = query.List<SisGrupoUsuarioCDL>();
            SisGrupoUsuarioCDL administrador = lista[0];
            return administrador;

        }

        public static SisGrupoUsuarioCDL VerificaEstruturaDeDesenvolvedor(string nomeEstrutura)
        {
            string sql = " SELECT * FROM SIS_GRUPO_USUARIO WHERE NOME LIKE 'Desenvolvedor Cartografia'";
            IQuery query = Singleton<GenericBLL<SisGrupoUsuarioCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisGrupoUsuarioCDL));
            IList<SisGrupoUsuarioCDL> lista = query.List<SisGrupoUsuarioCDL>();
            SisGrupoUsuarioCDL administrador = lista[0];
            return administrador;

        }

        public static bool ControleDoDesenvolvedor(string nomeEstrutura) {
            string sql = @"SELECT sis.*
                              FROM sis_estrutura_grupo_usuario sgu INNER JOIN sis_estrutura sis
                                   ON (sis.ID = sgu.id_estrutura)
                                   INNER JOIN sis_grupo_usuario gru ON (gru.ID = sgu.id_grupo_usuario)
                             WHERE gru.nome LIKE 'Desenvolvedor Cartografia'
                               AND sis.titulo LIKE '%" + nomeEstrutura + "%'";
            IQuery query = Singleton<GenericBLL<SisEstruturaCDL>>.Instance.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(SisEstruturaCDL));
            IList<SisEstruturaCDL> lista = query.List<SisEstruturaCDL>();
            if (lista.Count > 0)
                return true;
            else
                return false;

        }

    }
}
