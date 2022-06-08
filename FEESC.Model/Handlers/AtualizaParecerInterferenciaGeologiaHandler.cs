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
    public class AtualizaParecerInterferenciaGeologiaHandler : ICommandHandler<CadastroParecerInterferenciaCommand>
    {
        private CaParecerInterferenciaBLL _repositorio;

        public AtualizaParecerInterferenciaGeologiaHandler()
        {
            _repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
        }

        public ICommandResult Handle(CadastroParecerInterferenciaCommand Command)
        {
            //montar os objetos  partir do command
            CaParecerInterferenciaCDL parecerAutomatico = _repositorio.SelectByKey(Command.Id);// new CaParecerInterferenciaCDL(Command.Titulo,Command.Texto, Command.Ativo, Command.Tipo);
            parecerAutomatico.Ativo = Command.Ativo;
            parecerAutomatico.Texto = Command.Texto;
            parecerAutomatico.Situacao = Command.Situacao;
            parecerAutomatico.Titulo = Command.Titulo;

            _repositorio.Update(parecerAutomatico);

            //inserir na base de dados
            return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Parecer Atualizado com sucesso.", parecerAutomatico);
        }
    }
}
 