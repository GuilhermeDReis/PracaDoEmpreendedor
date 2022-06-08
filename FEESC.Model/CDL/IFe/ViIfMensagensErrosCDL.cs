namespace FEESC.Model.CDL.IFe
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using System.Collections;

    public class ViIfMensagensErrosCDL : GenericCDL
    {
        private Int32 _idIfErrosAlertasSolucoes;
        private Int32 _idIfTipoMensagem;
        private Int32 _idIfCampo;
        private Int32 _numero;
        private Int32 _idIfCampotipo;
        private string _codigo;
        private string _registro;
        private string _mensagem;
        private string _motivo;
        private string _campo;  
        

        public Int32 IdIfErrosAlertasSolucoes
        {
            get { return _idIfErrosAlertasSolucoes; }
            set { _idIfErrosAlertasSolucoes = value; }
        }

        public Int32 IdIfTipoMensagem
        {
            get { return _idIfTipoMensagem; }
            set { _idIfTipoMensagem = value; }
        }

        public Int32 IdIfCampo
        {
            get { return _idIfCampo; }
            set { _idIfCampo = value; }
        }

        public Int32 Numero
        {
            get { return _numero; }
            set { _numero = value; }
        }

        public Int32 IdIfCampotipo
        {
            get { return _idIfCampotipo; }
            set { _idIfCampotipo = value; }
        }

        public string Codigo
        {
            get { return _codigo; }
            set { _codigo = value; }
        }

        public string Registro
        {
            get { return _registro; }
            set { _registro = value; }
        }

        public string Mensagem
        {
            get { return _mensagem; }
            set { _mensagem = value; }
        }

        public string Motivo
        {
            get { return _motivo; }
            set { _motivo = value; }
        }

        public string Campo
        {
            get { return _campo; }
            set { _campo = value; }
        }

    }
}
