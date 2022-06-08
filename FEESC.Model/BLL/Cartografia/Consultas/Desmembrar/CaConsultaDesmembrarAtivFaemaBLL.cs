using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas.Desmembrar;
using FEESC.Framework.BLL;
using NHibernate;

namespace FEESC.Model.BLL.Cartografia.Consultas.Desmembrar
{
    public class CaConsultaDesmembrarAtivFaemaBLL : GenericBLL<CaConsultaDesmembrarAtivFaemaCDL>
    {
        public void excluiAtividadesFaemaConsulta(int idConsulta)
        {
            IList<CaConsultaDesmembrarAtivFaemaCDL> lista = retornaAtividadesFaemaConsulta(idConsulta);
            if (lista != null)
                foreach (var a in lista)
                    Delete(a);
        }

        public IList<CaConsultaDesmembrarAtivFaemaCDL> retornaAtividadesFaemaConsulta(int idConsulta)
        {
            string sql = @"select * from ca_consulta_ativ_faema
                            where id_consulta = " + idConsulta;

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaDesmembrarAtivFaemaCDL));
            IList<CaConsultaDesmembrarAtivFaemaCDL> lista = query.List<CaConsultaDesmembrarAtivFaemaCDL>();
            if (lista.Count > 0)
                return lista;
            else
                return null;
        }

        public void excluiTodasAtividadesFaemaConsulta(int idConsulta, ITransaction trans)
        {
            string sql = @"delete from ca_consulta_ativ_faema
                            where id_consulta = " + idConsulta;

            this.ExecutaNaoQuery(sql, trans);
        }
        public bool ExisteAtividadeIndustria(CaConsultaDesmembrarCDL pConsulta)
        {
            if (pConsulta.AtividadesFaema != null)
                if (pConsulta.AtividadesFaema.Count > 0)
                    if (pConsulta.AtividadesFaema[0].Consema == null)
                        return true;
                    else
                    {
                        foreach (var obj in pConsulta.AtividadesFaema)
                        {
                            if (obj.Consema == null)
                                return true;
                        }
                    }
            return false;
        }

        public CaConsultaDesmembrarAtivFaemaCDL RetornaAtividadeIndustria(CaConsultaDesmembrarCDL pConsulta)
        {
            if (pConsulta.AtividadesFaema != null)
                if (pConsulta.AtividadesFaema.Count > 0)
                    if (pConsulta.AtividadesFaema[0].Consema == null)
                        return pConsulta.AtividadesFaema[0];
                    else
                    {
                        foreach (var obj in pConsulta.AtividadesFaema)
                            if (obj.Consema == null)
                                return obj;
                    }
            return null;
        }

        public void RemoveAtividadeIndustria(CaConsultaDesmembrarCDL pConsulta)
        {
            if (pConsulta.AtividadesFaema != null)
                if (pConsulta.AtividadesFaema.Count > 0)
                    if (pConsulta.AtividadesFaema[0].Consema == null)
                        pConsulta.AtividadesFaema.RemoveAt(0);
                    else
                    {
                        foreach (var obj in pConsulta.AtividadesFaema)
                        {
                            if (obj.Consema == null)
                            {
                                pConsulta.AtividadesFaema.Remove(obj);
                                break;
                            }
                        }
                    }
        }
    }
}
