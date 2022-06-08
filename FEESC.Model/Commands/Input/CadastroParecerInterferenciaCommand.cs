
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Commands.Input
{
    public class CadastroParecerInterferenciaCommand : ICommand
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public int Ativo { get; set; }
        public int Situacao { get; set; }
        //propriedades de validacao
        public string MensagemRetornoValidacao { get; private set; }
        public bool EhValido { get; private set; }

        public CadastroParecerInterferenciaCommand()
        {

        }

        public CadastroParecerInterferenciaCommand(string titulo, string texto, int ativo, int situacao)
        {
            Titulo = titulo;
            Texto = texto;
            Ativo = ativo;
            Situacao = situacao;

            Valido();

        }

        public bool Valido()
        {
            //criar validações caso necessário
            //utilizar algum pacote de validação para ficar mais limpo
            EhValido = true;

            // verificar se é valido e criar a mensagem de acordo.
            DefineMensagemValidacao("Objeto inválido");

            return EhValido;
        }

        public string DefineMensagemValidacao(string mensagem)
        {
            MensagemRetornoValidacao = mensagem;
            return mensagem;
        }
               
    }
}
