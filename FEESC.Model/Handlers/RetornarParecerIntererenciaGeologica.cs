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
    public class RetornarParecerIntererenciaGeologica : ICommandHandler<CadastroParecerInterferenciaCommand>
    {
        private CaParecerInterferenciaBLL _repositorio;

        public RetornarParecerIntererenciaGeologica()
        {
            _repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
        }

        public ICommandResult Handle(CadastroParecerInterferenciaCommand command)
        {
            //montar os objetos com o command
            //CaParecerInterferenciaCDL parecerAutomatico = new CaParecerInterferenciaCDL(Command.Titulo, Command.Texto, Command.Ativo, Command.Tipo);

           var resultado = _repositorio.Todos().ToList();

            //inserir na base de dados
           return new CarregaListaParecerInterferenciaCommandResult<CaParecerInterferenciaCDL>(true, string.Empty, "Parecer cadastrado com sucesso.", resultado);
        }



    }
}