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
    public class UsuarioQuantidadeBLL
    {
        public IList<UsuarioQuantidadeCDL> GetProdutividadeFiscais(DateTime dataInicio, DateTime dataFim)
        {
            String textoSQL = @"
                        SELECT USUA.ID_USUARIO, USUA.LOGIN, USUA.NOME, COUNT(*) AS QUANTIDADE
                        FROM VS_FISCALIZACAO VSFISZ, VS_FISCALIZACAO_OCORRENCIA VSFIOC, 
                             VS_FISCALIZACAO_FISCAL VSFIFI, SIATUBLU.USUARIO USUA
                        WHERE VSFISZ.ID = VSFIOC.ID_FISCALIZACAO
                          AND VSFIOC.ID = VSFIFI.ID_FISCALIZACAO_OCORRENCIA
                          AND VSFIFI.ID_USUARIO = USUA.ID_USUARIO
                          AND VSFIOC.DATA_FISCALIZACAO BETWEEN :pDataInicio AND :pDataFim
                        GROUP BY USUA.ID_USUARIO, USUA.LOGIN, USUA.NOME
                        ORDER BY USUA.NOME";

            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("LOGIN", NHibernateUtil.String)
                .AddScalar("NOME", NHibernateUtil.String)
                .AddScalar("ID_USUARIO", NHibernateUtil.Int32)
                .AddScalar("QUANTIDADE", NHibernateUtil.Int32)
                .SetDateTime("pDataInicio", dataInicio)
                .SetDateTime("pDataFim", dataFim)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            List<UsuarioQuantidadeCDL> lResult = new List<UsuarioQuantidadeCDL>();
            foreach (Hashtable reg in lista)
            {
                UsuarioQuantidadeCDL t = new UsuarioQuantidadeCDL();
                t.Login = (String)reg["LOGIN"];
                t.Nome = (String)reg["NOME"];
                t.IdUsuario = (Int32)reg["ID_USUARIO"];
                t.Quantidade = (Int32)reg["QUANTIDADE"];

                lResult.Add(t);
            }
            return lResult;
        }

    } 
}