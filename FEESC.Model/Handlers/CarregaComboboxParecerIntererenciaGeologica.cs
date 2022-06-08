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
    public class CarregaComboboxParecerIntererenciaGeologica : ICommandHandler<ComboBoxParecerInterferenciaCommand>
    {
        private CaParecerInterferenciaBLL _repositorio;

        public CarregaComboboxParecerIntererenciaGeologica()
        {
            _repositorio = Singleton<CaParecerInterferenciaBLL>.Instance;
        }

        public ICommandResult Handle(ComboBoxParecerInterferenciaCommand command)
        {
            //montar os objetos com o command

           var resultado = _repositorio.CarregaComboBoxPareceresTitulo();

            //inserir na base de dados
           return new CadastroParecerInterferenciaCommandResult(true, string.Empty, "Parecer cadastrado com sucesso.", resultado);
        }

    }
}