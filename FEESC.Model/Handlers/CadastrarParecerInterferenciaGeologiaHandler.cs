using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Geologia;
using FEESC.Model.CDL.Cartografia.Geologia;
using FEESC.Model.Commands.Input;
using FEESC.Model.Commands.Output;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.Handlers
{
    public class CadastrarParecerInterferenciaGeologiaHandler : ICommandHandler<CadastroParecerInterferenciaCommand>
    {
        private CaParecerInterferenciaBLL _repositorio;

        public CadastrarParecerInterferenciaGeologiaHandler()
        {
            _repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
        }

        public ICommandResult Handle(CadastroParecerInterferenciaCommand Command)
        {
            //montar os objetos com o command
            CaParecerInterferenciaCDL parecerAutomatico = new CaParecerInterferenciaCDL(Command.Titulo,Command.Texto, Command.Ativo, Command.Situacao);
           
            _repositorio.Insert(parecerAutomatico);

            //inserir na base de dados
            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Parecer cadastrado com sucesso.", parecerAutomatico);
        }
    }
}
