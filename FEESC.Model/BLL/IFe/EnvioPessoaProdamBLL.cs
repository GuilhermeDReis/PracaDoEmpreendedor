using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Model.BLL.IFe;
using FEESC.Model.CDL.IFe;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using NHibernate;
using NHibernate.Criterion;
using System.Collections;
using NHibernate.Mapping;

namespace FEESC.Model.BLL.IFe
{
    public class EnvioPessoaProdamBLL
    {
        // WSProdam.WS_NFSe e = new FEESC.Model.BLL.WSProdam.WS_NFSe();

        public EnvioPessoaProdamCDL CriaXML()
        {            
            IList<ViPessoaProdamCDL> lista = Singleton<ViPessoaProdamBLL>.Instance.Select();
            EnvioPessoaProdamCDL ObjXml = new EnvioPessoaProdamCDL();
            List<Contribuinte> ilistaXML = new List<Contribuinte>();
                        
            ObjXml.xmlns = new XmlSerializerNamespaces();
            ObjXml.Xmlns = "http://nfse.blumenau.sc.gov.br";
            ObjXml.Cabecalho = new Cabecalho();
            ObjXml.Cabecalho.Versao = "1";
            ObjXml.Cabecalho.Xmlns = string.Empty;

            foreach (ViPessoaProdamCDL obj in lista)
            {
                Contribuinte cont = new Contribuinte();                

                cont.Xmlns = string.Empty;
                if (obj.CodCtbuMobi != null){
                    cont.CodCtbuMobi = obj.CodCtbuMobi;
                }else {
                    cont.CodCtbuMobi = string.Empty;
                }

                if (obj.CodTipCtbuMobi != null){
                    cont.CodTipCtbuMobi = obj.CodTipCtbuMobi;
                }else {
                    cont.CodTipCtbuMobi = string.Empty;
                }
               
                if (obj.CondominioResidencial != null)
                {
                    cont.CondominioResidencial = obj.CondominioResidencial;
                }
                else { cont.CondominioResidencial = string.Empty; }

                if (obj.NomRzaoSociCtbu != null){
                    cont.NomRzaoSociCtbu = obj.NomRzaoSociCtbu;
                }else {
                    cont.NomRzaoSociCtbu = string.Empty;
                }
                
                //Tag CPFCNPJ
                cont.Cpf_Cnpj = new CpfCnpj();
                cont.Cpf_Cnpj.Xmlns = string.Empty;
                cont.Cpf_Cnpj.Cnpj = obj.CodNroCgcCpf;
                cont.Cpf_Cnpj.Xmlns = string.Empty;

                if (obj.CodNroCgcCpf != null){
                    cont.Cpf_Cnpj.Cnpj = obj.CodNroCgcCpf;
                }else {
                    cont.Cpf_Cnpj.Cnpj = string.Empty;
                }                

                cont.DataInicioAtividade = obj.DataInicioAtividade.ToString("yyyy-MM-dd");
                cont.Status = obj.Status;

                //Tag de TipoContribuinte
                cont.TipoContribuinte = obj.IndPrsdTmdr;

                //Tag Tributacao
                cont.Tributacao = new Tributacao();
                //N=normal, S=simples nacional, M=mei.
                cont.Tributacao.Xmlns = string.Empty;
                if (obj.EhMei == "S")
                {
                    if ((obj.DataMei != "") && (obj.DataMei != null))
                    {
                        if (Convert.ToDateTime(obj.DataMei) > Convert.ToDateTime("01/03/2011"))
                        {
                            cont.Tributacao.TipoTributacao = "M";
                            cont.Tributacao.DataIniTrib = Convert.ToDateTime(obj.DataMei).ToString("yyyy-MM-dd");

                            if ((obj.DataFimMei != "") && (obj.DataFimMei != null))
                            {
                                cont.Tributacao.DataFimTrib = Convert.ToDateTime(obj.DataFimMei).ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                cont.Tributacao.DataFimTrib = string.Empty;
                            }
                        }
                        else
                        {
                            cont.Tributacao.TipoTributacao = "M";
                            cont.Tributacao.DataIniTrib = string.Empty;
                            cont.Tributacao.DataFimTrib = string.Empty;
                        }
                    }
                    else
                    {
                        cont.Tributacao.TipoTributacao = "M";
                        cont.Tributacao.DataIniTrib = string.Empty;
                        cont.Tributacao.DataFimTrib = string.Empty;
                    }
                }
                else if (obj.EhSimplesNacional == "S")
                {
                    if ((obj.DataIniSn != "") && (obj.DataIniSn !=  null))
                    {
                        if (Convert.ToDateTime(obj.DataIniSn) > Convert.ToDateTime("01/03/2011"))
                        {
                            cont.Tributacao.TipoTributacao = "S";
                            cont.Tributacao.DataIniTrib = Convert.ToDateTime(obj.DataIniSn).ToString("yyyy-MM-dd");

                            if ((obj.DataFimSn != "") && (obj.DataFimSn != null))
                            {
                                cont.Tributacao.DataFimTrib = Convert.ToDateTime(obj.DataFimSn).ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                cont.Tributacao.DataFimTrib = string.Empty;
                            }
                        }
                        else
                        {
                            cont.Tributacao.TipoTributacao = "S";
                            cont.Tributacao.DataIniTrib = string.Empty;
                            cont.Tributacao.DataFimTrib = string.Empty;
                        }
                    }
                    else
                    {
                        cont.Tributacao.TipoTributacao = "S";
                        cont.Tributacao.DataIniTrib = string.Empty;
                        cont.Tributacao.DataFimTrib = string.Empty;
                    }
                }
                else
                {
                    cont.Tributacao.TipoTributacao = "N";
                    cont.Tributacao.DataIniTrib = string.Empty;
                    cont.Tributacao.DataFimTrib = string.Empty;
                }
                
                if (obj.OrgaoPublico != null)
                {
                    cont.OrgaoPublico = obj.OrgaoPublico;
                }
                else
                {
                    cont.OrgaoPublico = string.Empty;
                } 
             

                //Tag Endereco
                cont.Endereco = new Endereco();
                cont.Endereco.Xmlns = string.Empty;

                if (obj.CodTipLogCtbu != null){
                    cont.Endereco.CodTipLogCtbu = obj.CodTipLogCtbu;
                }else {
                    cont.Endereco.CodTipLogCtbu = string.Empty;
                }

                if (obj.TxtNomeLogCtbu != null){
                    cont.Endereco.TxtNomeLogCtbu = obj.TxtNomeLogCtbu;
                }else {
                    cont.Endereco.TxtNomeLogCtbu = string.Empty;
                }

                if (obj.CodNroImov != null){
                    cont.Endereco.CodNroImov = obj.CodNroImov;
                }else {
                    cont.Endereco.CodNroImov = string.Empty;
                }

                if (obj.TxtCplmEndeCtbu != null){
                    cont.Endereco.TxtCplmEndeCtbu = obj.TxtCplmEndeCtbu;
                }else{
                    cont.Endereco.TxtCplmEndeCtbu = string.Empty;
                }
                
                if(obj.NomBaiCtbu != null){
                    cont.Endereco.NomBaiCtbu = obj.NomBaiCtbu;
                }else{
                    cont.Endereco.NomBaiCtbu = string.Empty;
                }

                if (obj.CodigoMunicipio > 0)
                {
                    cont.Endereco.CodigoMunicipio = obj.CodigoMunicipio;
                }else{
                    cont.Endereco.CodigoMunicipio = 0;
                }
                
                if(obj.Uf != null){
                    cont.Endereco.Uf = obj.Uf;
                }else{
                    cont.Endereco.Uf = string.Empty;
                }

                if (obj.CodCep != null) {
                    cont.Endereco.CodCep = obj.CodCep;
                }else {
                    cont.Endereco.CodCep = string.Empty;
                }               

                                                
                List<string> listaAtividade = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaAtividadePorIdPessoa(obj.Id.ToString());

                if (listaAtividade.Count > 0)
                {
                    cont.Atividade = listaAtividade;
                }
                else
                {
                    List<string> L = new List<string>();
                    L.Add("");
                    cont.Atividade = L;                                             
                }

                List<string> listaCNAE = Singleton<AtividadeEconomicaCNAEBLL>.Instance.RetornaCNAEPorIdPessoa(obj.Id.ToString());
                

                if (listaCNAE.Count > 0)
                {
                    cont.Cnae = listaCNAE;
                }
                else
                {
                    List<string> L = new List<string>();
                    L.Add("");
                    cont.Cnae = L;
                }
                //cont.Cnae = obj.Cnae; --> Devem ser mostrados todos os CNAES relacionados com a pessoa.

                ilistaXML.Add(cont);
            }


            ObjXml.Contribuinte = ilistaXML;

            return ObjXml;
        }
    }
}
