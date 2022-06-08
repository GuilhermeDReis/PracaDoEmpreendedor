using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class AgendaMedicoCartSaudeNomeMedicoCDL
    {
        private int _id;
        private string _dataAgenda;
        private string _horaInicio;
        private int _numAtendimentos;
        private string _nomeMedico;

        public virtual int Id
        {
            get {
                return this._id;
            }
            set {
                this._id = value;
            }
        }

        public virtual string DataAgenda {
            get {
                return this._dataAgenda;
            }
            set {
                this._dataAgenda = value;
            }
        }
        
        public virtual string HoraInicio {
            get {
                return this._horaInicio;
            }
            set {
                this._horaInicio = value;
            }
        }
        
        public virtual int NumAtendimentos {
            get {
                return this._numAtendimentos;
            }
            set {
                this._numAtendimentos = value;
            }
        }

        public virtual string NomeMedico
        {
            get
            {
                return this._nomeMedico;
            }
            set
            {
                this._nomeMedico = value;
            }
        }
    }
}
