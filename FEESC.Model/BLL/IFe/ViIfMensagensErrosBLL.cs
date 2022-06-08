namespace FEESC.Model.BLL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using FEESC.Model.CDL;
    using FEESC.Model.CDL.IFe;
    using NHibernate.Criterion;
    using NHibernate;
    using System.Data;

    public class ViIfMensagensErrosBLL : GenericBLL<ViIfMensagensErrosCDL>
    {
       
        public IList<ViIfMensagensErrosCDL> RetornaMensagensErros(string Registro, string Numero, int TipoCampo)
        {
            string sql = @" SELECT VI.* " +
                          "   FROM SIATUBLU.VI_IF_MENSAGENS_ERROS VI " +
                          "  WHERE VI.REGISTRO = '" + Registro.ToString() + "'" +
                          "  AND   VI.NUMERO = " + Numero.ToString()+
                          "  AND  VI.ID_IF_CAMPO_TIPO = "+ TipoCampo.ToString();
            IQuery query = this.CurrentSession.
                CreateSQLQuery(sql.ToString()).
                AddEntity(typeof(ViIfMensagensErrosCDL));
            return query.List<ViIfMensagensErrosCDL>();

        }
    }
}

