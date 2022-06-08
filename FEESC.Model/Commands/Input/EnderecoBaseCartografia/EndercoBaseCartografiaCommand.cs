
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Input
{
    public class EndercoBaseCartografiaCommand : ICommand
    {
        public int IdViEnderecoartografia { get; set; }
        public int LogradouroID { get; set; }
        public int BairroID { get; set; }
        public int Id { get; set; }
        public string Bairro { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string Cep { get; set; }
        public string TipoLogradouro { get; set; }

        //propriedades de validacao
        public AmbientePublicacao AmbientePublicacao { get; private set; }
        public string MensagemRetornoValidacao { get; private set; }
        public bool EhValido { get; private set; }

        public EndercoBaseCartografiaCommand(int idViEnderecoartografia)
        {
            IdViEnderecoartografia = idViEnderecoartografia;
            AmbientePublicacao = new AmbientePublicacao();
        }

        //public EndercoBaseCartografiaCommand(string titulo, string texto, int ativo, int tipo)
        //{
        //    Titulo = titulo;
        //    Texto = texto;
        //    Ativo = ativo;
        //    Tipo = tipo;

        //    Valido();

        //}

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
