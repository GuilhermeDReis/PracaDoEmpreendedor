namespace FEESC.Model.CDL.Siatu
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

   [Serializable]
    public class ViCarneLinhaBCDL : FEESC.Framework.CDL.GenericCDL
    {
       private string _linhaB;
       private int _idimovel;
       private int _exercicio;
       private string _tipologia;
       private string _tipouso;
       private string _areaconstruida;
       private string _estrutura;
       private string _materialpredominante;
       private string _valorvenalpredialunidade;
       private string _aliquota;
       private float _unidadeavaliacao;

       public string linhaB
       {
           get { return _linhaB; }
           set { _linhaB = value; }
       }
       public int idimovel
       {
           get { return _idimovel; }
           set { _idimovel = value; }
       }
       public int exercicio
       {
           get { return _exercicio; }
           set { _exercicio = value; }
       }
       public string tipologia
       {
           get { return _tipologia; }
           set { _tipologia = value; }
       }
       public string tipouso
       {
           get { return _tipouso; }
           set { _tipouso = value; }
       }
       public string areaconstruida
       {
           get { return _areaconstruida; }
           set { _areaconstruida = value; }
       }
       public string estrutura
       {
           get { return _estrutura; }
           set { _estrutura = value; }
       }
       public string materialpredominante
       {
           get { return _materialpredominante; }
           set { _materialpredominante = value; }
       }
       public string valorvenalpredialunidade
       {
           get { return _valorvenalpredialunidade; }
           set { _valorvenalpredialunidade = value; }
       }
       public string aliquota
       {
           get { return _aliquota; }
           set { _aliquota = value; }
       }
       public float unidadeavaliacao
       {
           get { return _unidadeavaliacao; }
           set { _unidadeavaliacao = value; }
       }
    }
}
