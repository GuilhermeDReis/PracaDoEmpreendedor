using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia;
using FEESC.Model.CDL.Siatu;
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
    public class RetornaVIImovelHandler : ICommandHandler<ViImovelCommand>
    {
        private ViImovelBLL _repositorio;

        public RetornaVIImovelHandler()
        {
            _repositorio = Singleton<ViImovelBLL>.Instance;
        }

        public ICommandResult Handle(ViImovelCommand command)
        {
            //montar os objetos com o command
            ViImovelCDL ViImovelCDL = new ViImovelCDL();

            switch (command.AmbientePublicacao.EAmbienteDePublicacao)
            {
                case AmbienteDePublicacao.Indefinido:
                    break;
                case AmbienteDePublicacao.Orablu:
                    ViImovelCDL = _repositorio.RetornaImovelporEnderecoCartografia(command.LogradouroId, command.Numero);
                    break;
                case AmbienteDePublicacao.OraDev:
                    ViImovelCDL = _repositorio.RetornaImovelporEnderecoCartografia(command.LogradouroId, command.Numero);
                    break;
                case AmbienteDePublicacao.FeescBlu:
                    ViImovelCDL = _repositorio.RetornaImovelporEnderecoCartografia(command.LogradouroId, command.Numero);// _repositorio.RetornaViImovelFAKE(command.LogradouroId, command.Numero);
                    break;
                default:
                    break;
            }

            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Endereco enontrado com sucesso.", ViImovelCDL);
        }

        public ICommandResult HandlePorImovelLoteOuIC(ViImovelCommand command)
        {
            //montar os objetos com o command
            ViImovelCDL ViImovelCDL = new ViImovelCDL();

            switch (command.AmbientePublicacao.EAmbienteDePublicacao)
            {
                case AmbienteDePublicacao.Indefinido:
                    break;
                case AmbienteDePublicacao.Orablu:
                    ViImovelCDL = VerificaPorOndePesquisarImovelLote(command.IdImovelLote, command.InscricaoCadastral);
                    break;
                case AmbienteDePublicacao.OraDev:
                    ViImovelCDL = VerificaPorOndePesquisarImovelLote(command.IdImovelLote, command.InscricaoCadastral);
                    break;
                case AmbienteDePublicacao.FeescBlu:
                    ViImovelCDL = VerificaPorOndePesquisarImovelLote(command.IdImovelLote, command.InscricaoCadastral);
                    break;
                default:
                    break;
            }

            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Endereco enontrado com sucesso.", ViImovelCDL);
        }

        private ViImovelCDL VerificaPorOndePesquisarImovelLote(int idImovelLote, string ic)
        {
            ViImovelCDL imovelLote = new ViImovelCDL();

            if (idImovelLote > 0)
                imovelLote = RetornaImovelPorId(idImovelLote);
            else
                imovelLote = SelecionaImovelLotePorIcCartografia(ic);

            return imovelLote;
        }

        private ViImovelCDL RetornaImovelPorId(int idImovel)
        {
            return _repositorio.SelectByKey(idImovel);
        }

        private ViImovelCDL SelecionaImovelLotePorIcCartografia(string inscricaoCadastral)
        {
            return _repositorio.SelecionaImovelLotePorIcCartografia(inscricaoCadastral);
        }

    }
}
