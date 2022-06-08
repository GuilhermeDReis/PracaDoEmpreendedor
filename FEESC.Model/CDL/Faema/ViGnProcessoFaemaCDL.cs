using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Faema
{
    public class ViGnProcessoFaemaCDL : GenericCDL
    {
        private GnProcessoCDL _gnProcesso;
        public GnProcessoCDL GnProcesso {
            get { return _gnProcesso; }
            set { _gnProcesso = value; }
        }
        private String _requerente;
        public String Requerente{
            get { return _requerente; }
            set { _requerente = value; }
        }
        private ProcessoCDL _processo;
        public ProcessoCDL Processo{
            get { return _processo; }
            set { _processo = value; }
        }
        private String _nomeAssunto;
        public String NomeAssunto {
            get { return _nomeAssunto; }
            set { _nomeAssunto = value; }
        }
        private DateTime _dataConclusao;
        public DateTime DataConclusao {
            get { return _dataConclusao; }
            set { _dataConclusao = value; }
        }
        private String _equivaleLP;
        public String EquivaleLP {
            get { return _equivaleLP; }
            set { _equivaleLP = value; }
        }
        private String _equivaleLI;
        public String EquivaleLI {
            get { return _equivaleLI; }
            set { _equivaleLI = value; }
        }
    }
}
