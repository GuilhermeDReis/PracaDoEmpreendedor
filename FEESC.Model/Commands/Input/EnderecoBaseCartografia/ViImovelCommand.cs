
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Input
{
    public class ViImovelCommand : ICommand
    {
        public int LogradouroId { get; set; }
        public string Numero { get; set; }
        public string InscricaoCadastral { get; set; }
        public int IdImovelLote { get; set; }
        //public int IdViEnderecoartografia { get; set; }
        //public int BairroID { get; set; }
        //public int Id { get; set; }
        //public string Bairro { get; set; }
        //public string Logradouro { get; set; }
        //public string Cep { get; set; }
        //public string TipoLogradouro { get; set; }

        //propriedades de validacao
        public AmbientePublicacao AmbientePublicacao { get; private set; }
        public string MensagemRetornoValidacao { get; private set; }
        public bool EhValido { get; private set; }

        public ViImovelCommand(int logradouro, string numero)
        {
            LogradouroId = logradouro;
            Numero = numero;

            //IdViEnderecoartografia = idViEnderecoartografia;
            AmbientePublicacao = new AmbientePublicacao();
        }

        public ViImovelCommand(int idImovelLote, string ic, int logradouro, string numero)
        {
            IdImovelLote = idImovelLote;
            InscricaoCadastral = ic;
            AmbientePublicacao = new AmbientePublicacao();
        }

        public ViImovelCommand(string ic)
        {
            AmbientePublicacao = new AmbientePublicacao();
        }

     
        public bool Valido()
        {
            ////criar validações caso necessário
            ////utilizar algum pacote de validação para ficar mais limpo
            //EhValido = true;

            //// verificar se é valido e criar a mensagem de acordo.
            //DefineMensagemValidacao("Objeto inválido");

            return EhValido;
        }

        public string DefineMensagemValidacao(string mensagem)
        {
            MensagemRetornoValidacao = mensagem;
            return mensagem;
        }

    }
}
