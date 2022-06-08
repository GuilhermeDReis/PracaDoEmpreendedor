using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEESC.Model;
using FEESC.Model.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.PracaEmpreendedor;

namespace FEESC.Model.BLL.PracaEmpreendedor
{
   public class jsonTableFeescBLL : GenericBLL<JsonTableFeescCDL>
    { 
        public string Dadosjson(string idjson)
        {
            String sql = @"select * from json_table_feesc
                           where id = "+idjson+"";
            return sql;
        }
    }
}
