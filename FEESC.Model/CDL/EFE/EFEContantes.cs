using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.CDL.EFE
{
    public class EFEConstantes
    {
        //Geral do Site        
        public const int TipoSituacaoAtivo = 1;
        public const int TipoSituacaoCancelado = 2;
        public const int TipoSituacaoExcluida = 3;
        public const int TipoSituacaoSubstituida = 4;

        // Tipos de Petição        
        public const int TipoPeticaoPedidoSuspensaoProcesso = 1;
        public const int TipoPeticaoPedidoExtincaoProcesso = 2;
        public const int TipoPeticaoAlteracaoDadosPartes = 3;
        public const int TipoPeticaoSubstituicaoCDA = 4;
        public const int TipoPeticaoPedidoExclusaoCDAs = 5;
        public const int TipoPeticaoProsseguimentoDoFeito = 6;
        public const int TipoPeticaoDiversa = 7;
        public const int TipoPeticaoDefesaIncidenteRecurso = 8;
        public const int TipoPeticaoPenhora = 9;        
    }
    public enum TipoSituacao
    {
        Ativo = 1,
        Cancelado = 2,
        Excluida = 3,
        Substituida = 4
    }
}