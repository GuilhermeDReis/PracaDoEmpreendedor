using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Cartografia.ClasseBase;

namespace FEESC.Model.BLL.Cartografia.ClasseBase
{
    public interface IBaseCampo
    {
        BaseCampo ToBaseCampo(String pDescricao, BaseTipoCampo pTipoDado, bool pObrigatorio, Type pClasseOrigem, int pIdRegistroOrigem);

        IList<BaseCampo> ToBaseCampo( string pCampoDescricao, string pCampoObrigatorio, string pCampoIdOrigem, string pCampoTipoDado);
    }
}
