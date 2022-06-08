using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.ConPub;
using FEESC.Model.BLL.ConPub;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using NHibernate;
using NHibernate.Criterion;

namespace FEESC.Model.BLL.ConPub
{

    public class ConcursoPublicoBLL : GenericBLL<ConcursoPublicoCDL>
    {

        //Criado para integração com a SENIOR
        public ConcursoPublicoCDL VerificaConcurso(string protocolo, Int32 ano, Int32 concurso, Int32 idpessoa)
        {

            string sql = @" SELECT copu.* " +
                           "   FROM siatublu.concurso_publico copu " +
                           "  WHERE copu.protocolo = '" + protocolo + "'" +
                           "    AND copu.ano = " + ano +
                           "    AND copu.concurso = " + concurso +                           
                           "    AND copu.id_pessoa = " + idpessoa;

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ConcursoPublicoCDL));
            return query.UniqueResult<ConcursoPublicoCDL>();

        }
        
        public IList<ConcursoPublicoCDL> BuscaDadosConcurso(string protocolo, Int32 ano, Int32 concurso)
        {
           try
            {
            string sql = @"SELECT copu.* " +
                          "  FROM siatublu.concurso_publico copu " +
                          " WHERE copu.protocolo LIKE '%" + protocolo + "%' " +
                          "   AND copu.ano = " + ano +
                          "   AND copu.concurso = " + concurso +
                          "   AND copu.data_pagamento is not null " +
                          "   AND copu.valor_pago > 0 ";

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ConcursoPublicoCDL));
            return query.List<ConcursoPublicoCDL>();
            }
           catch (Exception)
           {              
               return new List<ConcursoPublicoCDL>();
           }
        }


        public ViPessoaTodasCDL RetornaObjViPessoaTodas(int idPessoa)
        {
            string sql = @"SELECT VI.* " +
                          "  FROM SIATUBLU.VI_PESSOA_TODAS VI " +
                          " WHERE VI.ID_PESSOA = " + idPessoa.ToString();

            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ViPessoaTodasCDL));
            return (ViPessoaTodasCDL)query.UniqueResult();
        }



    }
}


