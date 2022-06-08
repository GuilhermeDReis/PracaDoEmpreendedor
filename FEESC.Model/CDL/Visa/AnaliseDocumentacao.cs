using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Visa
{
    public class AnaliseDocumentacao
    {
        public int IdAnaliseDocumentacao { get; set; }
        public string Processo { get; set; }
        public DateTime DataSolicitacao { get; set; }
        public DateTime DataConclusao { get; set; }
        public bool Aprovado { get; set; }
        public string Setor { get; set; }
        public string Fiscal { get; set; }
        public string Observacao { get; set; }
        public string DataEnvioFiscal { get; set; }
    }
}
