using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.Commands.Input;
using FEESC.Model.Commands.Output;
using FEESC.Model.Enums;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Handlers
{
    public class RetornaVIEnderecoCartografiaHandler : ICommandHandler<EndercoBaseCartografiaCommand>
    {
        private EnderecoBLL _repositorio;

        public RetornaVIEnderecoCartografiaHandler()
        {
            _repositorio = Singleton<EnderecoBLL>.Instance;
        }

        public ICommandResult Handle(EndercoBaseCartografiaCommand command)
        {
            //montar os objetos com o command
            ViEnderecoCartografia enderecoCartografia = new ViEnderecoCartografia();

            switch (command.AmbientePublicacao.EAmbienteDePublicacao)
            {
                case AmbienteDePublicacao.Indefinido:
                    break;
                case AmbienteDePublicacao.Orablu:
                    enderecoCartografia = _repositorio.RetornaEnderecoReal(command.IdViEnderecoartografia);
                    break;
                case AmbienteDePublicacao.OraDev:
                    enderecoCartografia = _repositorio.RetornaEnderecoReal(command.IdViEnderecoartografia);
                    break;
                case AmbienteDePublicacao.FeescBlu:
                    enderecoCartografia = _repositorio.RetornaEnderecoReal(command.IdViEnderecoartografia);//_repositorio.RetornaEnderecoFAKE();
                    break;
                default:
                    break;
            }

            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Endereco enontrado com sucesso.", enderecoCartografia);
        }

    }
}
