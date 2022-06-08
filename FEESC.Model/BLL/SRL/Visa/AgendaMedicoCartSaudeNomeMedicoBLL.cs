using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;

namespace FEESC.Model.BLL.Visa
{
    public class AgendaMedicoCartSaudeNomeMedicoBLL
    {
        public IList<AgendaMedicoCartSaudeNomeMedicoCDL> GetAgendaMedica(DateTime dataInicio, DateTime dataFim)
        {
            String textoSQL = @"select to_char(AMCS.DATA_AGENDA, 'DD/MM/YYYY') DATA_AGENDA,
                                       to_char(AMCS.HORA_INICIO, 'HH24:MI') HORA_INICIO, 
                                       AMCS.NUM_ATENDIMENTOS, VP.NOME, AMCS.ID
                                from VS_AGENDA_MEDICO_CART_SAUDE AMCS
                                inner join VS_MEDICO_CARTEIRA_SAUDE MCS_IMCS on MCS_IMCS.ID = AMCS.ID_MEDICO_CARTEIRA_SAUDE
                                inner join SIATUBLU.VI_PESSOA_TODAS VP on VP.ID_PESSOA = MCS_IMCS.ID_PF_SIATU
                                where AMCS.DATA_AGENDA between :pDataInicio and :pDataFim
                                order by AMCS.DATA_AGENDA, AMCS.HORA_INICIO, VP.NOME ";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("ID", NHibernateUtil.Int32)
                .AddScalar("DATA_AGENDA", NHibernateUtil.String)
                .AddScalar("HORA_INICIO", NHibernateUtil.String)
                .AddScalar("NUM_ATENDIMENTOS", NHibernateUtil.Int32)
                .AddScalar("NOME", NHibernateUtil.String)
                .SetDateTime("pDataInicio", dataInicio)
                .SetDateTime("pDataFim", dataFim)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            List<AgendaMedicoCartSaudeNomeMedicoCDL> lResult = new List<AgendaMedicoCartSaudeNomeMedicoCDL>();
            foreach (Hashtable reg in lista)
            {
                AgendaMedicoCartSaudeNomeMedicoCDL t = new AgendaMedicoCartSaudeNomeMedicoCDL();
                t.Id = (Int32)reg["ID"];
                t.DataAgenda = (String)reg["DATA_AGENDA"];
                t.HoraInicio = (String)reg["HORA_INICIO"];
                t.NumAtendimentos = (Int32)reg["NUM_ATENDIMENTOS"];
                t.NomeMedico = (String)reg["NOME"];
                lResult.Add(t);
            }
            return lResult;
        }

        public IList<AgendaMedicoCartSaudeNomeMedicoCDL> GetAgendaMedicaSemana()
        {
            DateTime dataInicio = DateTime.Today;
            DateTime dataFim = DateTime.Today.AddDays(7);
            return GetAgendaMedica(dataInicio, dataFim);
        }
    } 
}