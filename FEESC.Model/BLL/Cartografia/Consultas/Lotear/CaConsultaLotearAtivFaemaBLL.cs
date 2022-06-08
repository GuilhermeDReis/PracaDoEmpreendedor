using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.Consultas.Construir;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Model.CDL.Cartografia.ClasseBase;
using FEESC.Model.CDL.Cartografia.Consultas.Lotear;

namespace FEESC.Model.BLL.Cartografia.Consultas.Lotear
{
    public class CaConsultaLotearAtivFaemaBLL : GenericBLL<CaConsultaLotearAtivFaemaCDL>
    {
        public void excluiAtividadesFaemaConsulta(int idConsulta)
        {
            IList<CaConsultaLotearAtivFaemaCDL> lista = retornaAtividadesFaemaConsulta(idConsulta);
            if (lista != null)
                foreach (var a in lista)
                    Delete(a);
        }

        public IList<CaConsultaLotearAtivFaemaCDL> retornaAtividadesFaemaConsulta(int idConsulta)
        {
            string sql = @"select * from ca_consulta_ativ_faema
                            where id_consulta = " + idConsulta;

            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(CaConsultaLotearAtivFaemaCDL));
            IList<CaConsultaLotearAtivFaemaCDL> lista = query.List<CaConsultaLotearAtivFaemaCDL>();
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
        public bool ExisteAtividadeIndustria(CaConsultaConstruirCDL pConsulta)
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

        public CaConsultaConstruirAtivFaemaCDL RetornaAtividadeIndustria(CaConsultaConstruirCDL pConsulta)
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

        public void RemoveAtividadeIndustria(CaConsultaConstruirCDL pConsulta)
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
