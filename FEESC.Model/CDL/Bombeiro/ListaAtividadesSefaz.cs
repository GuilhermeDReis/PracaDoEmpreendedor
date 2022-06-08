using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;


namespace FEESC.Model.CDL.Bombeiro
{
    /// <summary>
    /// Usada para armazenar a lista de itens que existem nos bombbeiros da consulta CNAE
    /// </summary>
    public class ListaAtividadesSefaz
    {
        private int _id;

        public int Id
        {
            get { return _id + _id_atividade + _id_tipo_atividade; }
            set { _id = value; }
        }
        private int _id_atividade;

        public int Id_atividade
        {
            get { return _id_atividade; }
            set { _id_atividade = value; }
        }
        private string _descricao_atividade;

        public string Descricao_atividade
        {
            get { return _descricao_atividade; }
            set { _descricao_atividade = value; }
        }
        private int _id_tipo_atividade;

        public int Id_tipo_atividade
        {
            get { return _id_tipo_atividade; }
            set { _id_tipo_atividade = value; }
        }
        private string _descricao_tipo;

        public string Descricao_tipo
        {
            get { return _descricao_tipo; }
            set { _descricao_tipo = value; }
        }
        private string _valor;

        public string Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }



    }
}
