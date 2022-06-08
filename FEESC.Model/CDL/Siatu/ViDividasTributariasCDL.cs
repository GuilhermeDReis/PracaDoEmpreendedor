namespace FEESC.Model.CDL.Siatu
{

    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;

    [Serializable]
    public class ViDividasTributariasCDL : FEESC.Framework.CDL.GenericCDL
    {
        private int _idTributo;

        public int IdTributo
        {
            get { return _idTributo; }
            set { _idTributo = value; }
        }
      
        private int _idImovel;

        public int IdImovel
        {
            get { return _idImovel; }
            set { _idImovel = value; }
        }
        private int _idPessoa;

        public int IdPessoa
        {
            get { return _idPessoa; }
            set { _idPessoa = value; }
        }
    }
}
