using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;

namespace FEESC.Model.BLL.Siatu
{
    public class ViLoteBLL : GenericBLL<ViLoteCDL>
    {

        public ViLoteCDL RetornaLotePorIC(string ic)
        {
            string sql = @"SELECT unique lote.*
                             FROM siatublu.VI_LOTE lote INNER JOIN siatublu.vi_imovel imov
                               ON (imov.id_lote = lote.id_lote)
                            where imov.trdsiq like :pIc and imov.ativo = 'SIM'";
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ViLoteCDL));
            query.SetString("pIc", ic);
            try
            {
                IList<ViLoteCDL> lote = query.List<ViLoteCDL>();
                if (lote.Count > 0)
                    return lote[0];
                else
                    throw new Exception("Nenhum lote encontrado com a inscrição cadastral informada");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }

}
