using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using NHibernate;
using System.Collections;
using NHibernate.Mapping;
using FEESC.Framework.CDL;
using FEESC.Framework.DAL;
using System.Linq;

namespace FEESC.Model.BLL.Visa
{
    public class LancamentoVisaBLL
    {
        public List<AlvaraVencido> GetlistaParamLicencaTransporteVisa(LicencaTransporteCDL ultimaLicenca,
                                                                  DateTime ValidadeLicencaInicial)
        {

            List<AlvaraVencido> lista = new List<AlvaraVencido>();
            DateTime dataBase;
            if (ultimaLicenca != null)
            {
                dataBase = ultimaLicenca.DataValidade.Value;
                LicencaTransporteCDL al = Singleton<LicencaTransporteBLL>.Instance.GetUltimaLicencaTransportesAto(ultimaLicenca.Pessoa.Id, ultimaLicenca.Placa.ToString());
                dataBase = ultimaLicenca.DataValidade.Value;
                if (dataBase.Date > DateTime.Now.Date) //alvara nao ta vencido
                {
                    AlvaraVencido listaAlvara = new AlvaraVencido();
                    dataBase = DateTime.Now.Date.AddDays(30);
                    listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                    listaAlvara.Exercicio = dataBase.Date.Year;
                    listaAlvara.DataLancamento = DateTime.Now.Date;
                    lista.Add(listaAlvara);
                }
                else
                    if (dataBase.Date == DateTime.Now.Date)
                    {
                        AlvaraVencido listaAlvara = new AlvaraVencido();
                        if (al.DataPeticao < ultimaLicenca.DataValidade)
                        {
                            dataBase = DateTime.Now.Date.AddDays(30);
                            listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                            listaAlvara.Exercicio = dataBase.Date.Year;
                            listaAlvara.DataLancamento = DateTime.Now.Date;
                            lista.Add(listaAlvara);
                        }
                        else
                        {
                            listaAlvara.DataVencto = dataBase;
                            listaAlvara.Exercicio = dataBase.Date.Year;
                            listaAlvara.DataLancamento = listaAlvara.DataVencto;
                            lista.Add(listaAlvara);
                            dataBase = DateTime.Now.Date;
                        }
                    }
                    else
                    {
                        while (dataBase.Date < DateTime.Now.Date)
                        {
                            if (ExercicioValido(dataBase.Date))
                            {
                                if (dataBase.Date.AddYears(1) < DateTime.Now) //alvara vencido a mais de um ano
                                {
                                    AlvaraVencido listaAlvara = new AlvaraVencido();
                                    listaAlvara.DataVencto = dataBase.Date;
                                    listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                    listaAlvara.Exercicio = dataBase.Date.Year;
                                    lista.Add(listaAlvara);
                                    dataBase = dataBase.Date.AddYears(1);
                                }

                                else
                                {
                                    AlvaraVencido listaAlvara = new AlvaraVencido();
                                    if (al.DataPeticao < ultimaLicenca.DataValidade)
                                    {
                                        dataBase = DateTime.Now.Date.AddDays(30);
                                        listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = DateTime.Now.Date;
                                        lista.Add(listaAlvara);
                                    }
                                    else
                                    {
                                        listaAlvara.DataVencto = dataBase;
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                        lista.Add(listaAlvara);
                                        dataBase = DateTime.Now.Date;
                                    }
                                }
                            }
                            else
                                dataBase = dataBase.AddYears(1);
                        }

                        if (dataBase.Date > DateTime.Now.Date)
                        {//alvara nao ta vencido                    
                            AlvaraVencido listaAlvara = new AlvaraVencido();
                            dataBase = DateTime.Now.Date.AddDays(30);
                            listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                            listaAlvara.Exercicio = dataBase.Date.Year;
                            listaAlvara.DataLancamento = DateTime.Now.Date;
                            lista.Add(listaAlvara);
                        }
                        else
                            if (dataBase.Date == DateTime.Now.Date)
                            {
                                AlvaraVencido listaAlvara = new AlvaraVencido();
                                if (al.DataPeticao < ultimaLicenca.DataValidade)
                                {
                                    dataBase = DateTime.Now.Date.AddDays(30);
                                    listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                    listaAlvara.Exercicio = dataBase.Date.Year;
                                    listaAlvara.DataLancamento = DateTime.Now.Date;
                                    lista.Add(listaAlvara);
                                }
                                else
                                {
                                    if (dataBase.Date.Year != DateTime.Now.Year)
                                    {
                                        listaAlvara.DataVencto = dataBase;
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                        lista.Add(listaAlvara);
                                        dataBase = DateTime.Now.Date;
                                    }
                                }
                            }
                    }
            }
            else
            {
                AlvaraVencido listaAlvara = new AlvaraVencido();
                dataBase = DateTime.Now.Date.AddDays(30);
                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                listaAlvara.Exercicio = dataBase.Date.Year;
                listaAlvara.DataLancamento = DateTime.Now.Date;
                lista.Add(listaAlvara);
            }
            return lista;
        }


        //Foi comentado pois estava dando erro, havia sido alterado para se comportar igual o alvará sanitário
        //porem não estava criando lançamento para os atos, então foi comentado e desativado e ativado o antigo
        //28/05/2015
        //public List<AlvaraVencido> GetlistaParamLicencaTransportePortal(LicencaTransporteCDL ultimaLicenca,
        //                                                       DateTime ValidadeLicencaInicial)
        //{

        //    List<AlvaraVencido> lista = new List<AlvaraVencido>();
        //    LicencaTransporteCDL al = Singleton<LicencaTransporteBLL>.Instance.GetUltimaLicencaTransportes(ultimaLicenca.Pessoa.Id,ultimaLicenca.Placa);
        //    DateTime dataBase;
        //    if (ultimaLicenca != null)
        //    {
        //        dataBase = ultimaLicenca.DataValidade.Value;
        //        if (dataBase.Date.AddDays(60) > DateTime.Now.Date)
        //        {
        //            AlvaraVencido listaAlvara = new AlvaraVencido();
        //            dataBase = DateTime.Now.Date.AddDays(30);
        //            listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
        //            listaAlvara.Exercicio = dataBase.Date.Year;
        //            listaAlvara.DataLancamento = DateTime.Now.Date;
        //            lista.Add(listaAlvara);
        //        }
        //        else
        //            if (dataBase.Date.AddDays(60) == DateTime.Now.Date)
        //            {
        //                AlvaraVencido listaAlvara = new AlvaraVencido();
        //                listaAlvara.DataVencto = dataBase;
        //                listaAlvara.Exercicio = dataBase.Date.Year;
        //                listaAlvara.DataLancamento = listaAlvara.DataVencto;
        //                lista.Add(listaAlvara);
        //            }
        //            else
        //            {
        //                while ((dataBase.Date < DateTime.Now.Date || DateTime.Now.AddDays(60) > dataBase.Date))
        //                {
        //                    if (ExercicioValido(dataBase.Date))
        //                    {
        //                        if (dataBase.Date.AddDays(60) < DateTime.Now.Date) //alvara vencido a mais de um ano
        //                        {
        //                            AlvaraVencido listaAlvara = new AlvaraVencido();
        //                            listaAlvara.DataVencto = dataBase.Date;
        //                            listaAlvara.Exercicio = dataBase.Date.Year;
        //                            listaAlvara.DataLancamento = listaAlvara.DataVencto;
        //                            lista.Add(listaAlvara);
        //                            dataBase = dataBase.Date.AddYears(1);
        //                        }
        //                        else
        //                        {
        //                            AlvaraVencido listaAlvara = new AlvaraVencido();
        //                            if (al.DataPeticao < ultimaLicenca.DataValidade)
        //                            {
        //                                dataBase = DateTime.Now.Date.AddDays(30);
        //                                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
        //                                listaAlvara.Exercicio = dataBase.Date.Year;
        //                                listaAlvara.DataLancamento = DateTime.Now.Date;
        //                                lista.Add(listaAlvara);
        //                            }
        //                            else
        //                            {
        //                                listaAlvara.DataVencto = dataBase;
        //                                listaAlvara.Exercicio = dataBase.Date.Year;
        //                                listaAlvara.DataLancamento = listaAlvara.DataVencto;
        //                                lista.Add(listaAlvara);
        //                                dataBase = DateTime.Now.Date;
        //                            }
        //                        }
        //                    }
        //                    else
        //                        dataBase = dataBase.Date.AddYears(1);
        //                }
        //            }
        //    }
        //    else
        //    {
        //        AlvaraVencido listaAlvara = new AlvaraVencido();
        //        dataBase = DateTime.Now.Date.AddDays(30);
        //        listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
        //        listaAlvara.Exercicio = dataBase.Date.Year;
        //        listaAlvara.DataLancamento = DateTime.Now.Date;
        //        lista.Add(listaAlvara);
        //    }
        //    return lista;
        //}

        public List<AlvaraVencido> GetlistaParamLicencaTransportePortal(LicencaTransporteCDL ultimaLicenca,
                                                               DateTime ValidadeLicencaInicial)
        {

            List<AlvaraVencido> lista = new List<AlvaraVencido>();
            DateTime dataBase;
            if (ultimaLicenca != null)
            {
                dataBase = ultimaLicenca.DataValidade.Value;
                if (dataBase.Date > DateTime.Now.Date) //alvara nao ta vencido
                {
                    AlvaraVencido listaAlvara = new AlvaraVencido();
                    dataBase = DateTime.Now.Date.AddDays(30);
                    listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                    listaAlvara.Exercicio = dataBase.Date.Year;
                    listaAlvara.DataLancamento = DateTime.Now.Date;
                    lista.Add(listaAlvara);
                }
                else
                    if (dataBase.Date == DateTime.Now.Date)
                    {
                        AlvaraVencido listaAlvara = new AlvaraVencido();
                        listaAlvara.DataVencto = dataBase;
                        listaAlvara.Exercicio = dataBase.Date.Year;
                        listaAlvara.DataLancamento = listaAlvara.DataVencto;
                        lista.Add(listaAlvara);
                    }
                    else
                    {
                        while (dataBase.Date < DateTime.Now.Date)
                        {
                            if (ExercicioValido(dataBase.Date))
                            {
                                if (dataBase.Date.AddYears(1) < DateTime.Now) //alvara vencido a mais de um ano
                                {
                                    AlvaraVencido listaAlvara = new AlvaraVencido();
                                    listaAlvara.DataVencto = dataBase.Date;
                                    listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                    listaAlvara.Exercicio = dataBase.Date.Year;
                                    lista.Add(listaAlvara);
                                    dataBase = dataBase.Date.AddYears(1);
                                }
                                else
                                {
                                    AlvaraVencido listaAlvara = new AlvaraVencido();
                                    listaAlvara.DataVencto = dataBase;
                                    listaAlvara.Exercicio = dataBase.Date.Year;
                                    listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                    lista.Add(listaAlvara);
                                    dataBase = DateTime.Now.Date;
                                }
                            }
                            else
                                dataBase = dataBase.AddYears(1);
                        }
                    }
            }
            else
            {
                AlvaraVencido listaAlvara = new AlvaraVencido();
                dataBase = DateTime.Now.Date.AddDays(30);
                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                listaAlvara.Exercicio = dataBase.Date.Year;
                listaAlvara.DataLancamento = DateTime.Now.Date;
                lista.Add(listaAlvara);
            }
            return lista;
        }

        public List<AlvaraVencido> GetlistaParamAlvaraLancamentoPortal(AlvaraSanitarioCDL ultimoAlvara,
                                                                 AlvaraSanitarioCDL alvara,
                                                                 bool alvaraInicialValidade,
                                                                 DateTime ValidadeAlvInicial,
                                                                 out int pMesesAlvara)
        {
            List<AlvaraVencido> lista = new List<AlvaraVencido>();
            DateTime dataBase;
            int mesesAlvara = 12;
            ///para alvara inicial com data de validade inicial para o ato            
            if (alvaraInicialValidade)
            {
                AlvaraVencido listaAlvara = new AlvaraVencido();
                DateTime dataNew;
                TimeSpan dif;
                if (DateTime.Now.Month < ValidadeAlvInicial.Date.Month)
                    dataNew = new DateTime(DateTime.Now.Year, ValidadeAlvInicial.Date.Month, ValidadeAlvInicial.Date.Day);
                else
                    dataNew = new DateTime(DateTime.Now.AddYears(1).Year, ValidadeAlvInicial.Date.Month, ValidadeAlvInicial.Date.Day);

                dif = dataNew.Subtract(DateTime.Now.Date);
                // mesesAlvara = dif.Days / 30;
                dataBase = DateTime.Now.Date.AddDays(30);
                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                listaAlvara.Exercicio = dataBase.Year;
                listaAlvara.DataLancamento = DateTime.Now.Date;
                lista.Add(listaAlvara);
            }
            else
            {
                if (alvara.TipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao)
                {
                    dataBase = ultimoAlvara.DataValidade.Value;
                    AlvaraSanitarioCDL al = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaPortal(ultimoAlvara.Pessoa.Id);
                    if (dataBase.Date.AddDays(60) > DateTime.Now.Date)
                    {//alvara nao ta vencido                    
                        AlvaraVencido listaAlvara = new AlvaraVencido();
                        dataBase = DateTime.Now.Date.AddDays(30);
                        listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                        listaAlvara.Exercicio = dataBase.Date.Year;
                        listaAlvara.DataLancamento = DateTime.Now.Date;
                        lista.Add(listaAlvara);
                    }
                    else
                        if (dataBase.Date.AddDays(60) == DateTime.Now.Date)
                        {
                            AlvaraVencido listaAlvara = new AlvaraVencido();
                            if (al.DataPeticao < ultimoAlvara.DataValidade)
                            {
                                dataBase = DateTime.Now.Date.AddDays(30);
                                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                listaAlvara.Exercicio = dataBase.Date.Year;
                                listaAlvara.DataLancamento = DateTime.Now.Date;
                                lista.Add(listaAlvara);
                            }
                            else
                            {
                                listaAlvara.DataVencto = dataBase;
                                listaAlvara.Exercicio = dataBase.Date.Year;
                                listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                lista.Add(listaAlvara);
                                dataBase = DateTime.Now.Date;
                            }
                        }
                        else
                        {
                            while ((dataBase.Date < DateTime.Now.Date || DateTime.Now.AddDays(60) > dataBase.Date))
                            {
                                if (ExercicioValido(dataBase.Date))
                                {
                                    if (dataBase.Date.AddDays(60) < DateTime.Now.Date) //alvara vencido a mais de um ano
                                    {
                                        AlvaraVencido listaAlvara = new AlvaraVencido();
                                        listaAlvara.DataVencto = dataBase.Date;
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                        lista.Add(listaAlvara);
                                        dataBase = dataBase.Date.AddYears(1);
                                    }
                                    else
                                    {
                                        AlvaraVencido listaAlvara = new AlvaraVencido();
                                        if (al.DataPeticao > ultimoAlvara.DataValidade)
                                        {
                                            dataBase = DateTime.Now.Date.AddDays(30);
                                            listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                            listaAlvara.Exercicio = dataBase.Date.Year;
                                            listaAlvara.DataLancamento = DateTime.Now.Date;
                                            lista.Add(listaAlvara);
                                            break;
                                        }
                                        else
                                        {
                                            listaAlvara.DataVencto = dataBase;
                                            listaAlvara.Exercicio = dataBase.Date.Year;
                                            listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                            lista.Add(listaAlvara);
                                            dataBase = DateTime.Now.Date;
                                            break;
                                        }
                                    }
                                }
                                else
                                    dataBase = dataBase.Date.AddYears(1);
                            }
                        }
                }
                else
                {
                    AlvaraVencido listaAlvara = new AlvaraVencido();
                    dataBase = DateTime.Now.Date.AddDays(30);
                    listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                    listaAlvara.Exercicio = dataBase.Date.Year;
                    listaAlvara.DataLancamento = DateTime.Now.Date;
                    lista.Add(listaAlvara);
                }
            }
            pMesesAlvara = mesesAlvara;
            return lista;
        }

        public List<AlvaraVencido> GetlistaParamAlvaraLancamentoVisa(AlvaraSanitarioCDL ultimoAlvara,
                                                                 bool alvaraInicialValidade,
                                                                 DateTime ValidadeAlvInicial,
                                                                 out int pMesesAlvara)
        {
            List<AlvaraVencido> lista = new List<AlvaraVencido>();
            DateTime dataBase;
            int mesesAlvara = 12;
            ///para alvara inicial com data de validade inicial para o ato  
            ///
            if (alvaraInicialValidade)
            {
                AlvaraVencido listaAlvara = new AlvaraVencido();
                DateTime dataNew;
                TimeSpan dif;
                if (DateTime.Now.Month < ValidadeAlvInicial.Date.Month)
                    dataNew = new DateTime(DateTime.Now.Year, ValidadeAlvInicial.Date.Month, ValidadeAlvInicial.Date.Day);
                else
                    dataNew = new DateTime(DateTime.Now.AddYears(1).Year, ValidadeAlvInicial.Date.Month, ValidadeAlvInicial.Date.Day);

                dif = dataNew.Subtract(DateTime.Now.Date);
                //mesesAlvara = dif.Days / 30;
                dataBase = DateTime.Now.Date.AddDays(30);
                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                listaAlvara.Exercicio = dataBase.Year;
                listaAlvara.DataLancamento = DateTime.Now.Date;
                lista.Add(listaAlvara);
            }
            else
            {
                if (ultimoAlvara != null)
                {
                    dataBase = ultimoAlvara.DataValidade.Value;
                    AlvaraSanitarioCDL al = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisa(ultimoAlvara.Pessoa.Id);
                    if (dataBase.Date > DateTime.Now.Date)
                    {//alvara nao ta vencido                    
                        AlvaraVencido listaAlvara = new AlvaraVencido();
                        dataBase = DateTime.Now.Date.AddDays(30);
                        listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                        listaAlvara.Exercicio = dataBase.Date.Year;
                        listaAlvara.DataLancamento = DateTime.Now.Date;
                        lista.Add(listaAlvara);
                    }
                    else
                        if (dataBase.Date == DateTime.Now.Date)
                        {
                            AlvaraVencido listaAlvara = new AlvaraVencido();
                            if (al.DataPeticao < ultimoAlvara.DataValidade)
                            {
                                dataBase = DateTime.Now.Date.AddDays(30);
                                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                listaAlvara.Exercicio = dataBase.Date.Year;
                                listaAlvara.DataLancamento = DateTime.Now.Date;
                                lista.Add(listaAlvara);
                            }
                            else
                            {
                                listaAlvara.DataVencto = dataBase;
                                listaAlvara.Exercicio = dataBase.Date.Year;
                                listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                lista.Add(listaAlvara);
                                dataBase = DateTime.Now.Date;
                            }
                        }
                        else
                        {
                            while (dataBase.Date < DateTime.Now.Date)
                            {
                                if (ExercicioValido(dataBase.Date))
                                {
                                    if (dataBase.Date.AddYears(1) < DateTime.Now.Date) //alvara vencido a mais de um ano
                                    {
                                        AlvaraVencido listaAlvara = new AlvaraVencido();
                                        listaAlvara.DataVencto = dataBase.Date;
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                        lista.Add(listaAlvara);
                                        dataBase = dataBase.Date.AddYears(1);
                                    }
                                    else
                                    {
                                        AlvaraVencido listaAlvara = new AlvaraVencido();
                                        if (al.DataPeticao < ultimoAlvara.DataValidade)
                                        {
                                            dataBase = DateTime.Now.Date.AddDays(30);
                                            listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                            listaAlvara.Exercicio = dataBase.Date.Year;
                                            listaAlvara.DataLancamento = DateTime.Now.Date;
                                            lista.Add(listaAlvara);
                                        }
                                        else
                                        {
                                            listaAlvara.DataVencto = dataBase;
                                            listaAlvara.Exercicio = dataBase.Date.Year;
                                            listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                            lista.Add(listaAlvara);
                                            dataBase = DateTime.Now.Date;
                                        }
                                    }
                                }
                                else
                                    dataBase = dataBase.Date.AddYears(1);
                            }
                            if (dataBase.Date > DateTime.Now.Date)
                            {//alvara nao ta vencido                    
                                AlvaraVencido listaAlvara = new AlvaraVencido();
                                dataBase = DateTime.Now.Date.AddDays(30);
                                listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                listaAlvara.Exercicio = dataBase.Date.Year;
                                listaAlvara.DataLancamento = DateTime.Now.Date;
                                lista.Add(listaAlvara);
                            }
                            else
                                if (dataBase.Date == DateTime.Now.Date)
                                {
                                    AlvaraVencido listaAlvara = new AlvaraVencido();
                                    if (al.DataPeticao < ultimoAlvara.DataValidade)
                                    {
                                        dataBase = DateTime.Now.Date.AddDays(30);
                                        listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                                        listaAlvara.Exercicio = dataBase.Date.Year;
                                        listaAlvara.DataLancamento = DateTime.Now.Date;
                                        lista.Add(listaAlvara);
                                    }
                                    else
                                    {
                                        bool ok = true;
                                        foreach (AlvaraVencido alvara in lista)
                                        {

                                            if (alvara.Exercicio == DateTime.Now.Year)
                                            {
                                                ok = false;
                                                break;
                                            }
                                        }
                                        if (ok)
                                        {
                                            listaAlvara.DataVencto = dataBase;
                                            listaAlvara.Exercicio = dataBase.Date.Year;
                                            listaAlvara.DataLancamento = listaAlvara.DataVencto;
                                            lista.Add(listaAlvara);
                                            dataBase = DateTime.Now.Date;
                                        }
                                    }
                                }
                        }
                }
                else
                {
                    AlvaraVencido listaAlvara = new AlvaraVencido();
                    dataBase = DateTime.Now.Date.AddDays(30);
                    listaAlvara.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                    listaAlvara.Exercicio = dataBase.Date.Year;
                    listaAlvara.DataLancamento = DateTime.Now.Date;
                    lista.Add(listaAlvara);
                }
            }
            pMesesAlvara = mesesAlvara;
            return lista;
        }

        public bool ExercicioValido(DateTime database)
        {
            int anoBase = database.Date.Year;
            int anoExercicio = DateTime.Now.Date.Year + 1;
            if ((anoExercicio - anoBase) > 5)
                return false;
            else
                return true;
        }

        /// <summary>
        /// gera lancamento de licenca de transporte
        /// </summary>
        /// <param name="tipoProcesso"></param>
        /// <param name="idProcesso"></param>
        /// <param name="atos"></param>
        /// <param name="idPessoa"></param>
        /// <param name="licenca"></param>
        /// <param name="ultimaLicenca"></param>
        /// <param name="transc"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public int GeraLancamentoLicencaTranspVisa(TipoProcessoCDL tipoProcesso, int idProcesso,
              IList<AtoCDL> atos, int idPessoa, LicencaTransporteCDL licenca,
              LicencaTransporteCDL ultimaLicenca, ITransaction transc, out string msg, bool EhVisa)
        {
            int idLancamento = 0;
            double valorTotal = 0;
            msg = "";
            try
            {
                foreach (AtoCDL ato in atos)
                    valorTotal += ato.Valor;

                TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);
                if (!EhVisa)
                    if (tipoProcesso.EmiteTaxasDiversas)
                    {
                        GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                             null, licenca, transc, out msg);
                    }
                if (valorTotal > 0)
                {
                    foreach (AlvaraVencido alvaraVenc in this.GetlistaParamLicencaTransporteVisa(
                                                                  ultimaLicenca,
                                                                  DateTime.Now))
                    {
                        if ((tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_baixa) && (alvaraVenc.Exercicio != DateTime.Now.Date.Year))
                        {
                            //insere lancamento siatu
                            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                alvaraVenc.DataLancamento,
                                alvaraVenc.Exercicio,
                                valorTotal,
                                idPessoa,
                                idProcesso,
                                89,//tributo VIGILANCIA SANITÁRIA
                                transc);

                            if (licenca != null)
                            {
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                asl.LicencaTransporte = licenca;
                                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                            }
                            //insere lancamento componente siatu
                            double percentual;
                            foreach (AtoCDL ato in atos)
                            {
                                percentual = ((ato.Valor * 100) / valorTotal);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    ato.Valor,
                                    percentual,
                                    ato.Descricao,
                                    classifContabil.ContaReceitaPrincipal.Id, //RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA                            
                                    transc);
                            }
                            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                        Convert.ToString(idLancamento),
                                                        alvaraVenc.DataVencto,
                                                        alvaraVenc.DataVencto,
                                                        tipoProcesso.Nome,
                                                        0,
                                                        0,
                                                        valorTotal,
                                                        0,
                                                        0,
                                                        0,
                                                        0,
                                                        valorTotal,
                                                        0,
                                                        idLancamento,
                                                        transc);
                        }
                        else if (tipoProcesso.Id != TipoProcessoCDL.proc_licenca_transporte_baixa)
                        {
                            //insere lancamento siatu
                            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                alvaraVenc.DataLancamento,
                                alvaraVenc.Exercicio,
                                valorTotal,
                                idPessoa,
                                idProcesso,
                                89,//tributo VIGILANCIA SANITÁRIA
                                transc);

                            if (licenca != null)
                            {
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                asl.LicencaTransporte = licenca;
                                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                            }
                            //insere lancamento componente siatu
                            double percentual;
                            foreach (AtoCDL ato in atos)
                            {
                                percentual = ((ato.Valor * 100) / valorTotal);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    ato.Valor,
                                    percentual,
                                    ato.Descricao,
                                    classifContabil.ContaReceitaPrincipal.Id, //RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA                            
                                    transc);
                            }
                            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                        Convert.ToString(idLancamento),
                                                        alvaraVenc.DataVencto,
                                                        alvaraVenc.DataVencto,
                                                        tipoProcesso.Nome,
                                                        0,
                                                        0,
                                                        valorTotal,
                                                        0,
                                                        0,
                                                        0,
                                                        0,
                                                        valorTotal,
                                                        0,
                                                        idLancamento,
                                                        transc);
                        }
                    }
                    return idLancamento;
                }
                return idLancamento;
            }

            catch (Exception e)
            {
                msg = "Erro ao gerar o lançamento " + e.Message.ToString();
                return 0;
            }
        }

        public int GeraLancamentoLicencaTranspPortal(TipoProcessoCDL tipoProcesso, int idProcesso,
             IList<AtoCDL> atos, int idPessoa, LicencaTransporteCDL licenca,
             LicencaTransporteCDL ultimaLicenca, ITransaction transc, out string msg, bool EhVisa, bool solicitouUsoSaldo)
        {
            int idLancamento = 0;
            double valorTotal = 0;
            msg = "";
            try
            {
                foreach (AtoCDL ato in atos)
                    valorTotal += ato.Valor;

                TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);
                if (!EhVisa)
                    if (tipoProcesso.EmiteTaxasDiversas)
                    {
                        GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                             null, licenca, transc, out msg);
                    }
                if (solicitouUsoSaldo)
                {
                    Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.solicitarUsoSaldo(0, licenca.Id);
                }
                else
                {
                    if (valorTotal > 0)
                    {
                        foreach (AlvaraVencido alvaraVenc in this.GetlistaParamLicencaTransportePortal(
                                                                      ultimaLicenca,
                                                                      DateTime.Now))
                        {
                            if ((tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_baixa) && (alvaraVenc.Exercicio != DateTime.Now.Date.Year))
                            {
                                //insere lancamento siatu
                                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                    alvaraVenc.DataLancamento,
                                    alvaraVenc.Exercicio,
                                    valorTotal,
                                    idPessoa,
                                    idProcesso,
                                    89,//tributo VIGILANCIA SANITÁRIA
                                    transc);

                                if (licenca != null)
                                {
                                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                    asl.LicencaTransporte = licenca;
                                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                                }
                                //insere lancamento componente siatu
                                double percentual;
                                foreach (AtoCDL ato in atos)
                                {
                                    percentual = ((ato.Valor * 100) / valorTotal);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        ato.Valor,
                                        percentual,
                                        ato.Descricao,
                                        classifContabil.ContaReceitaPrincipal.Id, //RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA                            
                                        transc);
                                }
                                Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                            Convert.ToString(idLancamento),
                                                            alvaraVenc.DataVencto,
                                                            alvaraVenc.DataVencto,
                                                            tipoProcesso.Nome,
                                                            0,
                                                            0,
                                                            valorTotal,
                                                            0,
                                                            0,
                                                            0,
                                                            0,
                                                            valorTotal,
                                                            0,
                                                            idLancamento,
                                                            transc);
                            }
                            else if (tipoProcesso.Id != TipoProcessoCDL.proc_licenca_transporte_baixa)
                            {
                                //insere lancamento siatu
                                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                    alvaraVenc.DataLancamento,
                                    alvaraVenc.Exercicio,
                                    valorTotal,
                                    idPessoa,
                                    idProcesso,
                                    89,//tributo VIGILANCIA SANITÁRIA
                                    transc);

                                //Vincula lançamento ao novo processo
                                if (tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_seg_via)
                                {
                                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);
                                }
                                else if (licenca != null)
                                {
                                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                    asl.LicencaTransporte = licenca;
                                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                                }
                                //insere lancamento componente siatu
                                double percentual;
                                foreach (AtoCDL ato in atos)
                                {
                                    percentual = ((ato.Valor * 100) / valorTotal);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        ato.Valor,
                                        percentual,
                                        ato.Descricao,
                                        classifContabil.ContaReceitaPrincipal.Id, //RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA                            
                                        transc);
                                }
                                Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                            Convert.ToString(idLancamento),
                                                            alvaraVenc.DataVencto,
                                                            alvaraVenc.DataVencto,
                                                            tipoProcesso.Nome,
                                                            0,
                                                            0,
                                                            valorTotal,
                                                            0,
                                                            0,
                                                            0,
                                                            0,
                                                            valorTotal,
                                                            0,
                                                            idLancamento,
                                                            transc);
                            }
                        }
                        return idLancamento;
                    }
                }
                return idLancamento;
            }

            catch (Exception e)
            {
                msg = "Erro ao gerar o lançamento " + e.Message.ToString();
                return 0;
            }
        }
        public int GeraLancamentoLicencaTranspVisaAto(TipoProcessoCDL tipoProcesso, int idProcesso,
              AtoCDL ato, int idPessoa, LicencaTransporteCDL licenca,
              LicencaTransporteCDL ultimaLicenca, ITransaction transc, out string msg, bool EhVisa)
        {
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA

            double valorTotal = 0;
            DateTime ValidadeAlvInicial = DateTime.Now;
            try
            {
                valorTotal = ato.Valor;
                int qtdeato = 1;

                mesesAlvara = 12;
                DateTime dataBase;

                AlvaraVencido alvaraVenc = new AlvaraVencido();
                dataBase = DateTime.Now.Date.AddDays(30);
                alvaraVenc.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
                alvaraVenc.Exercicio = dataBase.Date.Year;
                alvaraVenc.DataLancamento = DateTime.Now.Date;
                //insere lancamento siatu
                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                    alvaraVenc.DataLancamento,
                    alvaraVenc.Exercicio,
                    (valorTotal / 12) * mesesAlvara,
                    idPessoa,
                    idProcesso,
                    89,//tributo VIGILANCIA SANITÁRIA
                    transc);

                //insere lancamento componente siatu
                double percentual;

                if (ato.RequerQtdade)
                {
                    percentual = ((((ato.Valor * qtdeato) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                        idLancamento,
                        (((ato.Valor * qtdeato) / 12) * mesesAlvara),
                        percentual,
                        string.Concat(ato.Descricao, " - ", qtdeato.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                        transc);
                }
                else
                {
                    percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                        idLancamento,
                        ((ato.Valor / 12) * mesesAlvara),
                        percentual,
                        ato.Descricao,
                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                        transc);
                }
                Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                            Convert.ToString(idLancamento),
                                            alvaraVenc.DataVencto,
                                            alvaraVenc.DataVencto,
                                            tipoProcesso.Nome,
                                            0,
                                            0,
                                            ((valorTotal / 12) * mesesAlvara),
                                            0,
                                            0,
                                            0,
                                            0,
                                            ((valorTotal / 12) * mesesAlvara),
                                            0,
                                            idLancamento,
                                            transc);
                if (licenca != null)
                {
                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    asl.LicencaTransporte = licenca;
                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                }
                return idLancamento;
            }
            catch (Exception e)
            {
                msg = "Erro ao gerar o lançamento " + e.Message.ToString();
                return 0;
            }
        }

        public static TributoClassContabilCDL GetClassificacaoContabilExercicio(int idTributo)
        {
            TributoCDL tributo = Singleton<TributoBLL>.Instance.SelectByKey(idTributo);
            TributoClassContabilCDL classifContabil =
                  Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(DateTime.Now.Date.Year, tributo);
            if (classifContabil == null)
                throw new Exception("Tributo sem classificação contábil para o exercício.");
            return classifContabil;
        }

        /// <summary>
        /// gera lancamento de taxas diversas
        /// </summary>
        /// <param name="tipoProcesso"></param>
        /// <param name="idProcesso"></param>
        /// <param name="idPessoa"></param>
        /// <param name="alvara"></param>
        /// <param name="licenca"></param>
        /// <param name="transacao"></param>
        /// <param name="msg"></param>
        public void GeraLancamentoTaxaDiversas(TipoProcessoCDL tipoProcesso,
                                              int idProcesso,
                                              int idPessoa,
                                              AlvaraSanitarioCDL alvara,
                                              LicencaTransporteCDL licenca,
                                              ITransaction transacao,
                                              out string msg)
        {
            try
            {
                double valorTaxaDiversas = Math.Round(Singleton<TributoTaxaDiversaBLL>.Instance.GetValorTaxaDiversa(21, 11), 4);
                TributoTaxaDiversaCDL tributoTaxaDiversa = Singleton<TributoTaxaDiversaBLL>.Instance.SelectByKey(11); //taxa expediente
                TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(21);

                DateTime dateVenc;
                if (DateTime.Now.Date.Day > 25)
                {
                    dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 10);
                    dateVenc.AddMonths(1);
                }
                else
                {
                    if (DateTime.Now.Date.Month == 2)
                        dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Date.Month, 28);
                    else
                        dateVenc = new DateTime(DateTime.Now.Year, DateTime.Now.Date.Month, 30);
                }

                int idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                        DateTime.Now.Date,
                        DateTime.Now.Date.Year,
                        valorTaxaDiversas,
                        idPessoa,
                        idProcesso,
                        21,//tributo TAXAS DIVERSAS
                        transacao);

                if(tipoProcesso.Id == (int)enumTipoProcessoVisa.AlvaraSanitarioInclusaoAtividade)
                {
                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);
                }
                else if (alvara != null
                    && tipoProcesso.Id != TipoProcessoCDL.proc_alvara_segunda_via
                    && tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa
                    && tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao)
                {
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.Clear();
                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    asl.AlvaraSanitario = alvara;
                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                }
                else if (licenca != null
                    && tipoProcesso.Id != TipoProcessoCDL.proc_alvara_segunda_via
                    && tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa
                    && tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao)
                {
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.Clear();
                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    asl.LicencaTransporte = licenca;
                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                }
                else if (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_segunda_via &&
                     tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_baixa &&
                     tipoProcesso.Id != TipoProcessoCDL.proc_resp_tecnico_inclusao &&
                     tipoProcesso.Id != TipoProcessoCDL.proc_licenca_transporte_seg_via)
                {
                    //Vincula lançamento ao novo processo
                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);
                }
                else
                {
                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);
                }

                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                idLancamento,
                                valorTaxaDiversas,
                                100,
                                tributoTaxaDiversa.Descricao.ToString(),
                                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                transacao);

                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                                                    Convert.ToString(idLancamento),
                                                    dateVenc,
                                                    dateVenc,
                                                    tipoProcesso.Nome,
                                                    0,
                                                    0,
                                                    valorTaxaDiversas,
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    valorTaxaDiversas,
                                                    0,
                                                    idLancamento,
                                                    transacao);

                msg = "";
            }
            catch (Exception e)
            {
                throw new Exception("Erro ao gerar o lançamento de Taxas Diversas" + e.Message.ToString());
            }

        }

        /// <summary>
        /// gera lancamento para processos de alvará
        /// </summary>
        /// <param name="tipoProcesso"></param>
        /// <param name="idProcesso"></param>
        /// <param name="atos"></param>
        /// <param name="idPessoa"></param>
        /// <param name="alvara"></param>
        /// <param name="ultimoAlvara"></param>
        /// <param name="transc"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public int GeraLancamentoVisaVisa(TipoProcessoCDL tipoProcesso, int idProcesso,
               IList<AtoCDL> atos, int idPessoa, AlvaraSanitarioCDL alvara,
               AlvaraSanitarioCDL ultimoAlvara, ITransaction transc, out string msg, int QtdadAtos, bool EhVisa)
        {
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA

            if (!EhVisa)
                if (tipoProcesso.EmiteTaxasDiversas)
                {
                    GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                    alvara, null, transc, out msg);
                }

            if (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial ||
                tipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao ||
                tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial ||
                tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao ||
                tipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
            {
                double valorTotal = 0;
                bool atoValidadeAlvInicial = false;
                DateTime ValidadeAlvInicial = DateTime.Now;
                foreach (AtoCDL ato in atos)
                {
                    if (!ato.ValidadeAlvaraInicial.Equals(DateTime.Parse("01/01/0001")))
                    {
                        atoValidadeAlvInicial = true;
                        ValidadeAlvInicial = ato.ValidadeAlvaraInicial;
                        break;
                    }
                }
                foreach (AtoCDL ato in atos)
                {
                    if (ato.RequerQtdade)
                    {
                        if (QtdadAtos == 0)
                            throw new Exception(string.Concat("O Ato: ", ato.Descricao, " requer a uma quantidade de quartos maior que ZERO."));
                        else
                        {
                            //busca a quantidade informada para o ato
                            AlvaraSanitarioAtoCDL atoAlvara = Singleton<AlvaraSanitarioAtoBLL>.Instance.retornaAlvaraSanitarioAto(alvara.Id, ato.Id);

                            if (atoAlvara != null)
                            {
                                valorTotal += ato.Valor * atoAlvara.Qtde;
                            }
                            else
                                throw new Exception("Ocorreu um problema ao gerar o lançamento.");
                        }
                    }
                    else
                        valorTotal += ato.Valor;
                }

                if ((ultimoAlvara != null) && (ultimoAlvara.DataValidade != null))
                    if (ultimoAlvara.DataValidade.Value.Year >= DateTime.Now.Date.Year)
                        if (alvara.DataPeticao < ultimoAlvara.DataValidade)
                            ultimoAlvara = null;

                /*  DateTime data;
                  int exercicio = 0;
                  if (ultimoAlvara != null)
                  {
                      if (ultimoAlvara.DataValidade == null)
                          exercicio = DateTime.Now.Year;
                  }
                  else
                      exercicio = DateTime.Now.Year;

                  if (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial)
                  {
                      data = new DateTime(exercicio + 1, DateTime.Now.Month, DateTime.Now.Day);
                      ultimoAlvara.DataValidade = data;
                  }*/

                if (valorTotal == 0)
                    throw new Exception(string.Concat("Não existe valor declarado para os Atos selecionados, ou não existe Ato(s) relacionado(s) ao processo.", "<br/>", "Favor contate a Vigilância Sanitária."));

                foreach (AlvaraVencido alvaraVenc in this.GetlistaParamAlvaraLancamentoVisa(
                                                           ultimoAlvara,
                                                           ((tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial) && atoValidadeAlvInicial),
                                                           ValidadeAlvInicial,
                                                           out mesesAlvara))
                {
                    if ((tipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa) && (alvaraVenc.Exercicio != DateTime.Now.Date.Year))
                    {
                        //insere lancamento siatu
                        idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                            alvaraVenc.DataLancamento,
                            alvaraVenc.Exercicio,
                            (valorTotal / 12) * mesesAlvara,
                            idPessoa,
                            idProcesso,
                            89,//tributo VIGILANCIA SANITÁRIA
                            transc);

                        //insere lancamento componente siatu
                        double percentual;
                        foreach (AtoCDL ato in atos)
                        {
                            if (ato.RequerQtdade)
                            {
                                percentual = ((((ato.Valor * QtdadAtos) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    (((ato.Valor * QtdadAtos) / 12) * mesesAlvara),
                                    percentual,
                                    string.Concat(ato.Descricao, " - ", QtdadAtos.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                    transc);
                            }
                            else
                            {
                                percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    ((ato.Valor / 12) * mesesAlvara),
                                    percentual,
                                    ato.Descricao,
                                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                    transc);
                            }
                        }
                        Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                    Convert.ToString(idLancamento),
                                                    alvaraVenc.DataVencto,
                                                    alvaraVenc.DataVencto,
                                                    tipoProcesso.Nome,
                                                    0,
                                                    0,
                                                    ((valorTotal / 12) * mesesAlvara),
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    ((valorTotal / 12) * mesesAlvara),
                                                    0,
                                                    idLancamento,
                                                    transc);
                        if (alvara != null)
                        {
                            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                            AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                            asl.AlvaraSanitario = alvara;
                            asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                        }
                    }
                    else if (tipoProcesso.Id != TipoProcessoCDL.proc_alvara_baixa)
                    {

                        //insere lancamento siatu
                        idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                            alvaraVenc.DataLancamento,
                            alvaraVenc.Exercicio,
                            (valorTotal / 12) * mesesAlvara,
                            idPessoa,
                            idProcesso,
                            89,//tributo VIGILANCIA SANITÁRIA
                            transc);

                        //insere lancamento componente siatu
                        double percentual;
                        foreach (AtoCDL ato in atos)
                        {
                            if (ato.RequerQtdade)
                            {
                                percentual = ((((ato.Valor * QtdadAtos) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    (((ato.Valor * QtdadAtos) / 12) * mesesAlvara),
                                    percentual,
                                    string.Concat(ato.Descricao, " - ", QtdadAtos.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                    transc);
                            }
                            else
                            {
                                percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                    idLancamento,
                                    ((ato.Valor / 12) * mesesAlvara),
                                    percentual,
                                    ato.Descricao,
                                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                    transc);
                            }
                        }
                        Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                    Convert.ToString(idLancamento),
                                                    alvaraVenc.DataVencto,
                                                    alvaraVenc.DataVencto,
                                                    tipoProcesso.Nome,
                                                    0,
                                                    0,
                                                    ((valorTotal / 12) * mesesAlvara),
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    ((valorTotal / 12) * mesesAlvara),
                                                    0,
                                                    idLancamento,
                                                    transc);
                        if (alvara != null)
                        {
                            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                            AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                            asl.AlvaraSanitario = alvara;
                            asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                        }
                    }
                }
            }
            else if (tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao ||
                           tipoProcesso.Id == TipoProcessoCDL.proc_alvara_segunda_via)
            {

                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);

                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                    DateTime.Now.Date,
                    DateTime.Now.Year,
                    config.ValorSegundaVia,
                    idPessoa,
                    idProcesso,
                    89,//tributo VIGILANCIA SANITÁRIA
                    transc);
                if (alvara != null)
                {
                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    asl.AlvaraSanitario = alvara;
                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                }
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                    idLancamento,
                    config.ValorSegundaVia,
                    100,
                    tipoProcesso.Nome, //"Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                    classifContabil.ContaReceitaPrincipal.Id,
                    transc);
                Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                                                Convert.ToString(idLancamento),
                                                DocArrecadacaoBLL.NextDiaUtil(pDataVenc),
                                                pDataVenc,
                                                tipoProcesso.Nome,
                                                0,
                                                0,
                                                config.ValorSegundaVia,
                                                0,
                                                0,
                                                0,
                                                0,
                                                config.ValorSegundaVia,
                                                0,
                                                idLancamento,
                                                transc);

            }
            else if (tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
            {

                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();

                DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);
                idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                    DateTime.Now.Date,
                    DateTime.Now.Date.Year,
                    config.ValorBaixaReponsavel,
                    idPessoa,
                    idProcesso,
                    89,//tributo VIGILANCIA SANITÁRIA
                    transc);
                if (alvara != null)
                {
                    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    asl.AlvaraSanitario = alvara;
                    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                }
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                    idLancamento,
                    config.ValorBaixaReponsavel,
                    100,
                    tipoProcesso.Nome,// "Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                    classifContabil.ContaReceitaPrincipal.Id,
                    transc);

                Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                Convert.ToString(idLancamento),
                                                DocArrecadacaoBLL.NextDiaUtil(pDataVenc),
                                                pDataVenc,
                                                tipoProcesso.Nome,
                                                0,
                                                0,
                                                config.ValorBaixaReponsavel,
                                                0,
                                                0,
                                                0,
                                                0,
                                                config.ValorBaixaReponsavel,
                                                0,
                                                idLancamento,
                                                transc);
            }
            else
                if (tipoProcesso.Id == TipoProcessoCDL.proc_Inclusao_ato)
                {
                    double valor = 0;
                    if (ultimoAlvara != null)
                    {
                        foreach (AtoCDL Ato in atos)
                            foreach (AtoCDL AtoU in ultimoAlvara.Atos)
                                if (!Ato.Equals(AtoU))
                                    valor += Ato.Valor;
                    }
                    DateTime data;
                    if (valor == 0)
                    {
                        msg = "Você não adicionou nenhuma nova Atividade";

                    }
                    else
                    {
                        TimeSpan dif;
                        DateTime data1 = Convert.ToDateTime(ultimoAlvara.DataValidade);

                        //Data de vencimento do alvará
                        data = new DateTime(data1.Date.Year, data1.Date.Month, data1.Date.Day);

                        //Testa a data de vencimento do alvará
                        if (data.Date >= DateTime.Now.Date)
                            dif = data.Subtract(DateTime.Now.Date);
                        else //Caso alvará esteja vencido
                            dif = DateTime.Now.Date.Subtract(data.Date);

                        mesesAlvara = 12;//dif.Days / 30;
                        valor = (valor / 12) * mesesAlvara;

                        DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);
                        idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                            DateTime.Now.Date,
                            pDataVenc.Date.Year,
                            valor,
                            idPessoa,
                            idProcesso,
                            89,//tributo VIGILANCIA SANITÁRIA
                            transc);
                        if (alvara != null)
                        {
                            AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                            asl.AlvaraSanitario = alvara;
                            asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                        }
                        Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                            idLancamento,
                            valor,
                            100,
                            tipoProcesso.Nome,// "Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                            classifContabil.ContaReceitaPrincipal.Id,
                            transc);

                        Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                        Convert.ToString(idLancamento),
                                                        DocArrecadacaoBLL.NextDiaUtil(pDataVenc),
                                                        pDataVenc,
                                                        tipoProcesso.Nome,
                                                        0,
                                                        0,
                                                        valor,
                                                        0,
                                                        0,
                                                        0,
                                                        0,
                                                        valor,
                                                        0,
                                                        idLancamento,
                                                        transc);
                    }
                }
            return idLancamento;
        }

        public int GeraLancamentoVisaPortal(TipoProcessoCDL tipoProcesso, int idProcesso,
               IList<AtoCDL> atos, int idPessoa, AlvaraSanitarioCDL alvara,
               AlvaraSanitarioCDL ultimoAlvara, ITransaction transc, out string msg, int QtdadAtos, bool TaxaGerada, bool solicitouUsoSaldo)
        {
            return GeraLancamentoVisaPortal(tipoProcesso, idProcesso, atos, idPessoa, alvara, ultimoAlvara, transc, out msg, QtdadAtos, TaxaGerada, solicitouUsoSaldo, null);
        }

        /// <summary>
        /// gera lancamento para processos de alvará
        /// </summary>
        /// <param name="tipoProcesso"></param>
        /// <param name="idProcesso"></param>
        /// <param name="atos"></param>
        /// <param name="idPessoa"></param>
        /// <param name="alvara"></param>
        /// <param name="ultimoAlvara"></param>
        /// <param name="transc"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private int GeraLancamentoVisaPortal(TipoProcessoCDL tipoProcesso, int idProcesso,
               IList<AtoCDL> atos, int idPessoa, AlvaraSanitarioCDL alvara,
               AlvaraSanitarioCDL ultimoAlvara, ITransaction transc, out string msg, int QtdadAtos, bool TaxaGerada, bool solicitouUsoSaldo, IList<AlvaraSanitarioAtoCDL> atosAlvara)
        {
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA

            if (!TaxaGerada)
                if (tipoProcesso.EmiteTaxasDiversas)
                {
                    PessoaPfContribuinteCDL pfc = Singleton<PessoaPfContribuinteBLL>.Instance.SelectByKey(idPessoa);
                    PessoaPjContribuinteCDL pjc = Singleton<PessoaPjContribuinteBLL>.Instance.SelectByKey(idPessoa);
                    if (pfc != null)
                    {
                        if (pfc.EhMei == "S")
                        {
                            if (tipoProcesso.Id != TipoProcessoCDL.proc_alvara_inicial)
                                GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                                alvara, null, transc, out msg);
                        }
                        else
                        {
                            GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                            alvara, null, transc, out msg);
                        }
                    }
                    else if (pjc != null)
                    {
                        if ((pjc.EhMei == "S") && ((pjc.DataFimMei > DateTime.Now.Date)))
                        {
                            if (tipoProcesso.Id != TipoProcessoCDL.proc_alvara_inicial)
                                GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                                alvara, null, transc, out msg);
                        }
                        else
                        {
                            GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                            alvara, null, transc, out msg);
                        }
                    }
                    else
                        GeraLancamentoTaxaDiversas(tipoProcesso, idProcesso, idPessoa,
                           alvara, null, transc, out msg);
                }

            if (solicitouUsoSaldo)
            {
                Singleton<VsSolicitacaoUsoSaldoBLL>.Instance.solicitarUsoSaldo(alvara.Id, 0);
            }
            else
            {
                if (tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial ||
                    tipoProcesso.Id == TipoProcessoCDL.proc_alvara_revalidacao ||
                    tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial ||
                    tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_revalidacao ||
                    tipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa)
                {
                    double valorTotal = 0;
                    bool atoValidadeAlvInicial = false;
                    DateTime ValidadeAlvInicial = DateTime.Now;
                    foreach (AtoCDL ato in atos)
                    {
                        if (!ato.ValidadeAlvaraInicial.Equals(DateTime.Parse("01/01/0001")))
                        {
                            atoValidadeAlvInicial = true;
                            ValidadeAlvInicial = ato.ValidadeAlvaraInicial;
                            break;
                        }
                    }
                    if (atosAlvara != null)
                    {
                        foreach (var atoAlvara in atosAlvara)
                        {
                            if (atoAlvara.Ato.RequerQtdade)
                            {
                                if (atoAlvara.Qtde == 0)
                                    throw new Exception(string.Concat("O Ato: ", atoAlvara.Ato.Descricao, " requer uma quantidade maior que ZERO."));
                                else
                                    valorTotal += atoAlvara.Ato.Valor * atoAlvara.Qtde;
                            }
                            else
                                valorTotal += atoAlvara.Ato.Valor;
                        }
                    }
                    else
                    {
                        foreach (AtoCDL ato in atos)
                        {
                            if (ato.RequerQtdade)
                            {
                                if (QtdadAtos == 0)
                                    throw new Exception(string.Concat("O Ato: ", ato.Descricao, " requer uma quantidade maior que ZERO."));
                                else
                                    valorTotal += ato.Valor * QtdadAtos;
                            }
                            else
                                valorTotal += ato.Valor;
                        }
                    }
                    if (tipoProcesso.Id != TipoProcessoCDL.proc_alvara_baixa)
                        if (valorTotal == 0)
                            throw new Exception(string.Concat("Não existe valor declarado para os Atos selecionados, ou não existe Ato(s) relacionado(s) ao processo.", "<br/>", "Favor contate a Vigilância Sanitária."));

                    if ((tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial) || tipoProcesso.Id == TipoProcessoCDL.proc_licenca_transporte_inicial)
                        ultimoAlvara = alvara;
                    foreach (AlvaraVencido alvaraVenc in this.GetlistaParamAlvaraLancamentoPortal(
                                                               ultimoAlvara,
                                                               alvara,
                                                               ((tipoProcesso.Id == TipoProcessoCDL.proc_alvara_inicial) && atoValidadeAlvInicial),
                                                               ValidadeAlvInicial,
                                                               out mesesAlvara))
                    {
                        if ((tipoProcesso.Id == TipoProcessoCDL.proc_alvara_baixa) && (alvaraVenc.Exercicio != DateTime.Now.Date.Year))
                        {
                            //insere lancamento siatu
                            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                alvaraVenc.DataLancamento,
                                alvaraVenc.Exercicio,
                                (valorTotal / 12) * mesesAlvara,
                                idPessoa,
                                idProcesso,
                                89,//tributo VIGILANCIA SANITÁRIA
                                transc);

                            //insere lancamento componente siatu
                            double percentual;
                            foreach (AtoCDL ato in atos)
                            {
                                if (ato.RequerQtdade)
                                {
                                    var qtd = QtdadAtos;
                                    if (atosAlvara != null)
                                    {
                                        var atoAlvaraSelec = atosAlvara.FirstOrDefault(item => item.Ato == ato);
                                        if (atoAlvaraSelec != null)
                                            qtd = atoAlvaraSelec.Qtde;
                                    }
                                    percentual = ((((ato.Valor * qtd) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        (((ato.Valor * QtdadAtos) / 12) * mesesAlvara),
                                        percentual,
                                        string.Concat(ato.Descricao, " - ", QtdadAtos.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                        transc);
                                }
                                else
                                {
                                    percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        ((ato.Valor / 12) * mesesAlvara),
                                        percentual,
                                        ato.Descricao,
                                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                        transc);
                                }
                            }
                            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                        Convert.ToString(idLancamento),
                                                        alvaraVenc.DataVencto,
                                                        alvaraVenc.DataVencto,
                                                        tipoProcesso.Nome,
                                                        0,
                                                        0,
                                                        ((valorTotal / 12) * mesesAlvara),
                                                        0,
                                                        0,
                                                        0,
                                                        0,
                                                        ((valorTotal / 12) * mesesAlvara),
                                                        0,
                                                        idLancamento,
                                                        transc);
                            if (alvara != null)
                            {
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                asl.AlvaraSanitario = alvara;
                                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                            }
                        }
                        else if (tipoProcesso.Id != TipoProcessoCDL.proc_alvara_baixa)
                        {
                            //insere lancamento siatu
                            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                alvaraVenc.DataLancamento,
                                alvaraVenc.Exercicio,
                                (valorTotal / 12) * mesesAlvara,
                                idPessoa,
                                idProcesso,
                                89,//tributo VIGILANCIA SANITÁRIA
                                transc);

                            //insere lancamento componente siatu
                            double percentual;
                            foreach (AtoCDL ato in atos)
                            {
                                if (ato.RequerQtdade)
                                {
                                    var qtd = QtdadAtos;
                                    if (atosAlvara != null)
                                    {
                                        var atoAlvaraSelec = atosAlvara.FirstOrDefault(item => item.Ato == ato);
                                        if (atoAlvaraSelec != null)
                                            qtd = atoAlvaraSelec.Qtde;
                                    }

                                    percentual = ((((ato.Valor * qtd) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        (((ato.Valor * QtdadAtos) / 12) * mesesAlvara),
                                        percentual,
                                        string.Concat(ato.Descricao, " - ", QtdadAtos.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                        transc);
                                }
                                else
                                {
                                    percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                        idLancamento,
                                        ((ato.Valor / 12) * mesesAlvara),
                                        percentual,
                                        ato.Descricao,
                                        classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                                        transc);
                                }
                            }
                            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                        Convert.ToString(idLancamento),
                                                        alvaraVenc.DataVencto,
                                                        alvaraVenc.DataVencto,
                                                        tipoProcesso.Nome,
                                                        0,
                                                        0,
                                                        ((valorTotal / 12) * mesesAlvara),
                                                        0,
                                                        0,
                                                        0,
                                                        0,
                                                        ((valorTotal / 12) * mesesAlvara),
                                                        0,
                                                        idLancamento,
                                                        transc);
                            if (alvara != null)
                            {
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                                asl.AlvaraSanitario = alvara;
                                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                            }
                        }
                    }
                }
                else if (tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_inclusao ||
                               tipoProcesso.Id == TipoProcessoCDL.proc_alvara_segunda_via)
                {
                    ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();
                    DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);

                    idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                        DateTime.Now.Date,
                        DateTime.Now.Year,
                        config.ValorSegundaVia,
                        idPessoa,
                        idProcesso,
                        89,//tributo VIGILANCIA SANITÁRIA
                        transc);

                    //Obsoleto.
                    //if (alvara != null)
                    //{
                    //    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                    //    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    //    asl.AlvaraSanitario = alvara;
                    //    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    //    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                    //}

                    //Vincula lançamento ao novo processo
                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);

                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                        idLancamento,
                        config.ValorSegundaVia,
                        100,
                        tipoProcesso.Nome, //"Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                        classifContabil.ContaReceitaPrincipal.Id,
                        transc);
                    Singleton<DocArrecadacaoBLL>.Instance.InseriGuiaAndGuiaLancamento(
                                                    Convert.ToString(idLancamento),
                                                    pDataVenc,
                                                    pDataVenc,
                                                    tipoProcesso.Nome,
                                                    0,
                                                    0,
                                                    config.ValorSegundaVia,
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    config.ValorSegundaVia,
                                                    0,
                                                    idLancamento,
                                                    transc);

                }
                else if (tipoProcesso.Id == TipoProcessoCDL.proc_resp_tecnico_baixa)
                {

                    ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();

                    DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);
                    idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                        DateTime.Now.Date,
                        DateTime.Now.Date.Year,
                        config.ValorBaixaReponsavel,
                        idPessoa,
                        idProcesso,
                        89,//tributo VIGILANCIA SANITÁRIA
                        transc);

                    //Obsoleto
                    //if (alvara != null)
                    //{
                    //    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                    //    AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                    //    asl.AlvaraSanitario = alvara;
                    //    asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    //    Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
                    //}

                    //Vincula lançamento ao novo processo
                    VsProcessoLancamentoCDL procLan = new VsProcessoLancamentoCDL();
                    procLan.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                    procLan.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                    Singleton<VsProcessoLancamentoBLL>.Instance.Insert(procLan);

                    Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                        idLancamento,
                        config.ValorBaixaReponsavel,
                        100,
                        tipoProcesso.Nome,// "Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                        classifContabil.ContaReceitaPrincipal.Id,
                        transc);

                    Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                    Convert.ToString(idLancamento),
                                                    pDataVenc,
                                                    pDataVenc,
                                                    tipoProcesso.Nome,
                                                    0,
                                                    0,
                                                    config.ValorBaixaReponsavel,
                                                    0,
                                                    0,
                                                    0,
                                                    0,
                                                    config.ValorBaixaReponsavel,
                                                    0,
                                                    idLancamento,
                                                    transc);
                }
                else
                    if (tipoProcesso.Id == TipoProcessoCDL.proc_Inclusao_ato)
                    {
                        double valor = 0;
                        var inclusaoAtiv = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.RetornaInclusaoPorProcesso(idProcesso);
                        var listAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(inclusaoAtiv.Id);
                        if (inclusaoAtiv != null && listAtos.Count > 0)
                        { 
                            foreach(var ato in listAtos)
                            {
                                valor += ato.Ato.Valor * ato.Quantidade;
                            }
                        }
                        //if (ultimoAlvara != null)
                        //{
                        //    foreach (AtoCDL Ato in atos)
                        //        foreach (AtoCDL AtoU in ultimoAlvara.Atos)
                        //            if (!Ato.Equals(AtoU))
                        //                valor += Ato.Valor;
                        //}
                        //DateTime data;
                        if (valor == 0)
                        {
                            msg = "Você não adicionou nenhuma nova Atividade";

                        }
                        else
                        {
                            //TimeSpan dif;
                            //DateTime data1 = Convert.ToDateTime(ultimoAlvara.DataValidade);

                            ////Data de vencimento do alvará
                            //data = new DateTime(data1.Date.Year, data1.Date.Month, data1.Date.Day);

                            ////Testa a data de vencimento do alvará
                            //if (data.Date >= DateTime.Now.Date)
                            //    dif = data.Subtract(DateTime.Now.Date);
                            //else //Caso alvará esteja vencido
                            //    dif = DateTime.Now.Date.Subtract(data.Date);

                            //mesesAlvara = 12;// dif.Days / 30;
                            //valor = (valor / 12) * mesesAlvara;

                            DateTime pDataVenc = DocArrecadacaoBLL.NextDiaUtil(System.DateTime.Now.Date.AddDays(30).Date);
                            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                                DateTime.Now.Date,
                                pDataVenc.Date.Year,
                                valor,
                                idPessoa,
                                idProcesso,
                                89,//tributo VIGILANCIA SANITÁRIA
                                transc);
                            if (idProcesso > 0)
                            {
                                var asl = new VsProcessoLancamentoCDL();
                                asl.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);
                                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                                Singleton<VsProcessoLancamentoBLL>.Instance.Insert(asl);
                            }
                            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                                idLancamento,
                                valor,
                                100,
                                tipoProcesso.Nome,// "Alteração de Responsável Técnico é cobrado como segunda via de alvará",
                                classifContabil.ContaReceitaPrincipal.Id,
                                transc);

                            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                                            Convert.ToString(idLancamento),
                                                            pDataVenc,
                                                            pDataVenc,
                                                            tipoProcesso.Nome,
                                                            0,
                                                            0,
                                                            valor,
                                                            0,
                                                            0,
                                                            0,
                                                            0,
                                                            valor,
                                                            0,
                                                            idLancamento,
                                                            transc);
                        }
                    }
            }
            return idLancamento;
        }

        public int GeraLancamentoAtoVisa(TipoProcessoCDL tipoProcesso, int idProcesso,
               AtoCDL ato, int idPessoa, AlvaraSanitarioCDL alvara, ITransaction transc, out string msg, int QtdadAtos)
        {
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA


            double valorTotal = 0;
            bool atoValidadeAlvInicial = false;
            DateTime ValidadeAlvInicial = DateTime.Now;
            if (!ato.ValidadeAlvaraInicial.Equals(DateTime.Parse("01/01/0001")))
            {
                atoValidadeAlvInicial = true;
                ValidadeAlvInicial = ato.ValidadeAlvaraInicial;
            }
            if (ato.RequerQtdade)
            {
                if (QtdadAtos == 0)
                    throw new Exception(string.Concat("O Ato: ", ato.Descricao, " requer a uma quantidade de quartos maior que ZERO."));
                else
                    valorTotal += ato.Valor * QtdadAtos;
            }
            else
                valorTotal += ato.Valor;

            if (valorTotal == 0)
                throw new Exception(string.Concat("Não existe valor declarado para os Atos selecionados, ou não existe Ato(s) relacionado(s) ao processo.", "<br/>", "Favor contate a Vigilância Sanitária."));


            mesesAlvara = 12;
            DateTime dataBase;

            AlvaraVencido alvaraVenc = new AlvaraVencido();
            dataBase = DateTime.Now.Date.AddDays(30);
            alvaraVenc.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
            alvaraVenc.Exercicio = dataBase.Date.Year;
            alvaraVenc.DataLancamento = DateTime.Now.Date;
            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                alvaraVenc.DataLancamento,
                alvaraVenc.Exercicio,
                (valorTotal / 12) * mesesAlvara,
                idPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            if (ato.RequerQtdade)
            {
                percentual = ((((ato.Valor * QtdadAtos) / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                    idLancamento,
                    (((ato.Valor * QtdadAtos) / 12) * mesesAlvara),
                    percentual,
                    string.Concat(ato.Descricao, " - ", QtdadAtos.ToString(), " atos.", " R$ indiv. em UFIR:", ato.Valor.ToString("0.00")),
                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                    transc);
            }
            else
            {
                percentual = (((ato.Valor / 12) * mesesAlvara) * 100) / ((valorTotal / 12) * mesesAlvara);
                Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                    idLancamento,
                    ((ato.Valor / 12) * mesesAlvara),
                    percentual,
                    ato.Descricao,
                    classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                    transc);
            }
            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        alvaraVenc.DataVencto,
                                        alvaraVenc.DataVencto,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        0,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        idLancamento,
                                        transc);
            if (alvara != null)
            {
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                asl.AlvaraSanitario = alvara;
                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
            }
            return idLancamento;
        }

        public int GeraLancamentoComplementarVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
               int idPessoa, AlvaraSanitarioCDL alvara, ITransaction transc, out string msg)
        {
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            

            mesesAlvara = 12;
            DateTime dataBase;

            AlvaraVencido alvaraVenc = new AlvaraVencido();
            dataBase = DateTime.Now.Date.AddDays(30);
            alvaraVenc.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
            alvaraVenc.Exercicio = dataBase.Date.Year;
            alvaraVenc.DataLancamento = DateTime.Now.Date;
            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                alvaraVenc.DataLancamento,
                alvaraVenc.Exercicio,
                (valorTotal / 12) * mesesAlvara,
                idPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                "Valor complementar resultante da diferença entre Atos incluídos pelo requerente e Atos incluídos pelo Fiscal.",
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        alvaraVenc.DataVencto,
                                        alvaraVenc.DataVencto,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        0,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        idLancamento,
                                        transc);
            if (alvara != null)
            {
                //Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                asl.AlvaraSanitario = alvara;
                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
            }
            return idLancamento;
        }

        public int GeraLancamentoComplementarLicencaTransporteVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
              int idPessoa, LicencaTransporteCDL licenca, ITransaction transc, out string msg)
        {
            int idLancamento = 0;
            int mesesAlvara;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            

            mesesAlvara = 12;
            DateTime dataBase;

            AlvaraVencido alvaraVenc = new AlvaraVencido();
            dataBase = DateTime.Now.Date.AddDays(30);
            alvaraVenc.DataVencto = DocArrecadacaoBLL.NextDiaUtil(dataBase);
            alvaraVenc.Exercicio = dataBase.Date.Year;
            alvaraVenc.DataLancamento = DateTime.Now.Date;
            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                alvaraVenc.DataLancamento,
                alvaraVenc.Exercicio,
                (valorTotal / 12) * mesesAlvara,
                idPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                "Valor complementar resultante da diferença entre Atos incluídos pelo requerente e Atos incluídos pelo Fiscal.",
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        alvaraVenc.DataVencto,
                                        alvaraVenc.DataVencto,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        0,
                                        0,
                                        0,
                                        ((valorTotal / 12) * mesesAlvara),
                                        0,
                                        idLancamento,
                                        transc);
            if (licenca != null)
            {
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.CurrentSession.Clear();
                AlvaraSanitarioLancamentoCDL asl = new AlvaraSanitarioLancamentoCDL();
                asl.LicencaTransporte = licenca;
                asl.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
                Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(asl);
            }
            return idLancamento;
        }

        #region Novos

        public int GeraLancamentoProcessoVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
            DateTime dataVencimento, string descricao, ITransaction transc, out string msg)
        {
            int idLancamento = 0;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                DateTime.Now.Date,
                processo.Exercicio,
                valorTotal,
                processo.IdPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                descricao,
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        dataVencimento,
                                        DateTime.Now.Date,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        0,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        idLancamento,
                                        transc);
            return idLancamento;
        }

        public int GeraLancamentoLicencaTransProcessoVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
            DateTime dataVencimento, string descricao, ITransaction transc, LicencaTransporteCDL licenca, out string msg)
        {
            int idLancamento = 0;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                DateTime.Now.Date,
                processo.Exercicio,
                valorTotal,
                processo.IdPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                descricao,
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        dataVencimento,
                                        DateTime.Now.Date,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        0,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        idLancamento,
                                        transc);

            AlvaraSanitarioLancamentoCDL alvLanc = new AlvaraSanitarioLancamentoCDL();
            alvLanc.LicencaTransporte = licenca;
            alvLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(alvLanc);

            return idLancamento;
        }

        public int GeraLancamentoAlvaraProcessoVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
            DateTime dataVencimento, string descricao, ITransaction transc, AlvaraSanitarioCDL alvara, out string msg)
        {
            int idLancamento = 0;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                DateTime.Now.Date,
                processo.Exercicio,
                valorTotal,
                processo.IdPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                descricao,
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        dataVencimento,
                                        DateTime.Now.Date,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        0,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        idLancamento,
                                        transc);

            AlvaraSanitarioLancamentoCDL alvLanc = new AlvaraSanitarioLancamentoCDL();
            alvLanc.AlvaraSanitario = alvara;
            alvLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(alvLanc);

            return idLancamento;
        }

        public int GerLancamentoProcessoAdm(double valorTotal, int idProcesso, string descricao, ITransaction transc, int exercicioLanc)
        {
            int idLancamento = 0;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(247);//VISA            
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                DateTime.Now.Date,
                exercicioLanc,
                valorTotal,
                processo.IdPessoa,
                idProcesso,
                247,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                descricao,
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            return idLancamento;
        }
        public int GeraLancamentoAlvaraProcessoVisa(double valorTotal, TipoProcessoCDL tipoProcesso, int idProcesso,
            DateTime dataVencimento, string descricao, ITransaction transc, AlvaraSanitarioCDL alvara,int exercicioLanc, out string msg)
        {
            int idLancamento = 0;
            msg = string.Empty;

            TributoClassContabilCDL classifContabil = GetClassificacaoContabilExercicio(89);//VISA            
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            //insere lancamento siatu
            idLancamento = Singleton<LancamentoBLL>.Instance.GeraLancamentoSiatu(
                DateTime.Now.Date,
                exercicioLanc,
                valorTotal,
                processo.IdPessoa,
                idProcesso,
                89,//tributo VIGILANCIA SANITÁRIA
                transc);

            //insere lancamento componente siatu
            double percentual;

            percentual = 100;
            Singleton<LancamentoBLL>.Instance.GeraLancamentoComponenteVisa(
                idLancamento,
                valorTotal,
                percentual,
                descricao,
                classifContabil.ContaReceitaPrincipal.Id,//RECEITA CONTA - TRIBUTO VIGILANCIA SANITARIA
                transc);

            Singleton<DocArrecadacaoBLL>.Instance.InserirCarneAndCarneLancamento(
                                        Convert.ToString(idLancamento),
                                        dataVencimento,
                                        DateTime.Now.Date,
                                        tipoProcesso.Nome,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        0,
                                        0,
                                        0,
                                        valorTotal,
                                        0,
                                        idLancamento,
                                        transc);

            AlvaraSanitarioLancamentoCDL alvLanc = new AlvaraSanitarioLancamentoCDL();
            alvLanc.AlvaraSanitario = alvara;
            alvLanc.Lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(idLancamento);
            Singleton<AlvaraSanitarioLancamentoBLL>.Instance.Insert(alvLanc);

            return idLancamento;
        }

        public int GeraLancamentoVisaPortal(TipoProcessoCDL tipoProcesso, int idProcesso,
               IList<AtoCDL> atos, int idPessoa, AlvaraSanitarioCDL alvara,
               AlvaraSanitarioCDL ultimoAlvara, ITransaction transc, out string msg, IList<AlvaraSanitarioAtoCDL> atosAlvara, bool TaxaGerada, bool solicitouUsoSaldo)
        {
            return GeraLancamentoVisaPortal(tipoProcesso, idProcesso, atos, idPessoa, alvara, ultimoAlvara, transc, out msg, 0, TaxaGerada, solicitouUsoSaldo, atosAlvara);
        }

        #endregion
    }
}
