using FEESC.Model.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FEESC.Model.Utils
{
    public class RetornoUsuario
    {
        public bool Valido { get; set; }

        public IList<Notification> Notifications { get; private set; }

        public RetornoUsuario()
        {
            Notifications = new List<Notification>();
            Valido = true;
        }

        public void AdicionaNotificacoes(Notification notification)
        {
            if (!Notifications.Any(x => x.Mensagem == notification.Mensagem))
            {
                this.Notifications.Add(notification);
                this.Valido = false;
            }
        }

        public string MensagemUsuarioToString(IEnumerable<Notification> mensagemRetorno)
        {
            return Notification.NotificationsToString(mensagemRetorno.ToList());
        }
    }

    public sealed class Notification
    {
        public string NomePropriedade { get; private set; }
        public string Mensagem { get; private set; }

        public Notification(string mensagem, string propriedade = "")
        {
            NomePropriedade = propriedade;
            Mensagem = mensagem;
        }

        public static string NotificationsToString(IList<Notification> NotificationsList)
        {
            var retorno = string.Empty;

            foreach (var msg in NotificationsList)
            {
                retorno += string.Format("{0} <br />", msg.Mensagem);
            }

            return retorno;
        }

        public static Notification Parcelamento_Vencido_nao_pago { get { return new Notification(EnumMensagemRetorno.ParcelamentoVencidoNaoPago.GetStringValue(), "Parcela"); } }
        public static Notification Debito_Alvara_vencido { get { return new Notification(EnumMensagemRetorno.Debito_vencido.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Alvara_Enviado_Protesto { get { return new Notification(EnumMensagemRetorno.Debito_Enviado_Protesto.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Protestado { get { return new Notification(EnumMensagemRetorno.Debito_Protestado.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Emitido_CDA { get { return new Notification(EnumMensagemRetorno.Debito_Emitido_CDA.GetStringValue(), "Alvará"); } }
        public static Notification Debito_Ajuizado { get { return new Notification(EnumMensagemRetorno.Debito_Ajuizado.GetStringValue(), "Alvará"); } }

    }

    public enum EnumMensagemRetorno
    {
        [StringValue("Existem tributos parcelados que não estão em dia, favor providenciar a quitação destes para fazer uma baixa normal.")]
        ParcelamentoVencidoNaoPago = 1,

        [StringValue("Existe(m) débito(s) vencido(s). Para baixa normal, é necessário quitar estes débitos.")]
        Debito_vencido = 2,

        [StringValue("Existe(m) débito(s) de alvará enviado(s) para protesto.")]
        Debito_Enviado_Protesto = 3,

        [StringValue("Existe(m) débito(s) Protestado(s).")]
        Debito_Protestado = 4,

        [StringValue("Emitido CDA (Certidão de Dívida Ativa).")]
        Debito_Emitido_CDA = 5,

        [StringValue("Existe(m) Débito(s) Ajuizado(s)")]
        Debito_Ajuizado = 6,

    }

}
