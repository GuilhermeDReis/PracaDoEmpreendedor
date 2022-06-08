using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using FEESC.Model.CDL.Cartografia.Consultas.Construir.Relatorio;
using System.Configuration;

namespace FEESC.Model.BLL.Cartografia.Consultas.Construir.Relatorio
{
    public class TrechoLogradouroBLL
    {
        public IList<Eixos> RetornaEixos(int idLogradouro)
        {
            string sql = @"SELECT unique e.largura_vi, e.passeio_es, e.passeio_di, e.pista_roda,
                               e.largura_i, e.largura_p
                          FROM eixos e inner join siatublu.logradouro l on ( l.CODIGO = e.COD_LOG )
                          where l.ID_LOGRADOURO = " + idLogradouro.ToString();
            BancoDados bs = new BancoDados(ConfigurationManager.ConnectionStrings["Cartografia"].ToString());
            DataTable tb = bs.GetDataTable(sql);
            ConverteTabelaObjeto<Eixos> teste = new ConverteTabelaObjeto<Eixos>();
            IList<Eixos> lista = (IList<Eixos>)teste.ConvertParaObjeto(tb);
            return lista;
        }

        
    }
}
