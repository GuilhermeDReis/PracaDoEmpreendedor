using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.Erp
{

    public class ProtocoloConsultaERPCDL : GenericCDL
    {
        private int _numero;

        public int Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }
        private int  _exercicio;

        public int Exercicio
        {
            get { return _exercicio; }
            set { _exercicio = value; }
        }
        private int _tipoProtocolo;

        public int TipoProtocolo
        {
            get { return _tipoProtocolo; }
            set { _tipoProtocolo = value; }
        }
        private int ultimaSequencia;

        public int UltimaSequencia
        {
            get { return ultimaSequencia; }
            set { ultimaSequencia = value; }
        }
        private int _codigoGrupo;

        public int CodigoGrupo
        {
            get { return _codigoGrupo; }
            set { _codigoGrupo = value; }
        }
        private string _grupo;

        public string Grupo
        {
            get { return _grupo; }
            set { _grupo = value; }
        }
        private int _codigoAssunto;

        public int CodigoAssunto
        {
            get { return _codigoAssunto; }
            set { _codigoAssunto = value; }
        }
        private string _nomeAssunto;

        public string NomeAssunto
        {
            get { return _nomeAssunto; }
            set { _nomeAssunto = value; }
        }
        private string _sintese;

        public string Sintese
        {
            get { return _sintese; }
            set { _sintese = value; }
        }

    }
}
