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
    public class DeletaParecerInterferenciaGeologiaHandler : ICommandHandler<ComboBoxParecerInterferenciaCommand>
    {
        private CaParecerInterferenciaBLL _repositorio;

        public DeletaParecerInterferenciaGeologiaHandler()
        {
            _repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
        }

        public ICommandResult Handle(ComboBoxParecerInterferenciaCommand command)
        {
            //montar os objetos  partir do command
            CaParecerInterferenciaCDL parecerAutomatico = _repositorio.SelectByKey(command.Id);

            _repositorio.Delete(parecerAutomatico);

            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Parecer Deletado com sucesso.", parecerAutomatico);
        }
              
    }
}
