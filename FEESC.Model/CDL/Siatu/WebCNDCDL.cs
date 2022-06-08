using System;
using System.Data;
using System.Configuration;
using System.Web;

namespace FEESC.Model.CDL.Siatu
{
    public class WebCNDCDL: FEESC.Framework.CDL.GenericCDL {
               
        private int? _IdPessoa;
        private int? _IdImovel;
        private int? _IdRequerente;
        private DateTime _DataEmissao;
        private DateTime _DataValidade;
        private String _NumeroCND;
        private String _AssinaturaDigital;
        private String _TextoCND;
        private String _Especial;
        private TipoWebCNDCDL _TipoWebCND;
        private WebCNDFinalidadeCDL _WebCNDFinalidade;

        public int? IdPessoa
        {
          get { return _IdPessoa; }
          set { _IdPessoa = value; }
        }

        public int? IdImovel
        {
          get { return _IdImovel; }
          set { _IdImovel = value; }
        }

        public int? IdRequerente {
            get { return _IdRequerente; }
            set { _IdRequerente = value; }
        }

        public DateTime DataEmissao
        {
          get { return _DataEmissao; }
          set { _DataEmissao = value; }
        }

        public DateTime DataValidade
        {
          get { return _DataValidade; }
          set { _DataValidade = value; }
        }

        public String NumeroCND
        {
          get { return _NumeroCND; }
          set { _NumeroCND = value; }
        }

        public String AssinaturaDigital
        {
            get { return _AssinaturaDigital; }
            set { _AssinaturaDigital = value; }
        }

        public String TextoCND
        {
            get { return _TextoCND; }
            set { _TextoCND = value; }
        }

        public String Especial {
            get { return _Especial; }
            set { _Especial = value; }
        }

        public TipoWebCNDCDL TipoWebCND {
            get { return _TipoWebCND; }
            set { _TipoWebCND = value; }
        }

        public WebCNDFinalidadeCDL WebCNDFinalidade {
            get { return _WebCNDFinalidade; }
            set { _WebCNDFinalidade = value; }
        }
    }
}
