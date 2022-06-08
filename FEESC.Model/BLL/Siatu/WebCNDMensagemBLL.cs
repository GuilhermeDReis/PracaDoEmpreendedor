using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using FEESC.Framework.List;
using FEESC.Framework;

namespace FEESC.Model.BLL.Siatu
{
    public class WebCNDMensagemBLL : GenericBLL<WebCNDMensagemCDL>
    {
        private IPersistentList<WebCNDMensagemCDL> listaMsg = null;

        public String GetMensagemFromCache(int IdMensagem) {
            if (listaMsg == null) {
                listaMsg = Singleton<WebCNDMensagemBLL>.Instance.Select("Id");
            }
            if (IdMensagem <= listaMsg.Count)
                return listaMsg[IdMensagem - 1].Descricao;
            else
                return "";
        }
    }
}
