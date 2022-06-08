using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using NHibernate;
using FEESC.Framework.DAL;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;

namespace FEESC.Model.BLL.Visa
{
    public class ProcessoVigilanciaSanitariaBLL
    {
        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosEmFiscalizacao()
        {
            String textoSQL = @"
                SELECT * from VI_VS_PROCESSOSEMFISCALIZACAO";

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }

        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosEmFiscalizacaoProcesso(string num_processo, string exercicio)
        {
            String textoSQL = "";

            if ((num_processo != "") && (exercicio != ""))
            {
                textoSQL = @"
                SELECT * from VI_VS_PROCESSOSEMFISCALIZACAO
               where numero = " + num_processo + " and exercicio = " + exercicio;

            }
            else if (num_processo != "")
            {
                textoSQL = @"
                SELECT * from VI_VS_PROCESSOSEMFISCALIZACAO
               where numero = " + num_processo;

            }
            else if (exercicio != "")
            {
                textoSQL = @"
                SELECT * from VI_VS_PROCESSOSEMFISCALIZACAO
               where exercicio = " + exercicio;
            }

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }

        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosAguardandoRetorno()
        {
            String textoSQL = @"
                SELECT * FROM VI_VS_PROCAGUARDANDORETORNO";

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }

        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosConfirmacaoDocumentacao(string idusuario)
        {
            IList<SwFiscSetorCDL> listasetor = Singleton<SwFiscSetorBLL>.Instance.ListaSetorFiscalizacao(idusuario);
            string s = "0";
            int count = 0;
            foreach (SwFiscSetorCDL setor in listasetor)
            {
                if (count == 0)
                    s = setor.CodigoERP.ToString();
                else
                    s = s + "," + setor.CodigoERP.ToString();
                count++;
            }
            
            String textoSQL = @"
                SELECT * FROM VI_VS_PROCCONFIRMACAODOC where codigo_departamento IN (" + s + ") ";

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }

        private List<ProcessoVigilanciaSanitariaCDL> GetListaProcessoVigilanciaSanitaria(string textoSQL)
        {
            IList lista = ConnectionFactory.Instance().Session.GetCurrentSession().CreateSQLQuery(textoSQL)
                .AddScalar("TIPO_FISC", NHibernateUtil.String)
                .AddScalar("ID_PROCESSO", NHibernateUtil.Int32)
                .AddScalar("ID_PESSOA", NHibernateUtil.Int32)
                .AddScalar("ID_IMOVEL_UNIDADE", NHibernateUtil.Int32)
                .AddScalar("NUM_PROCESSO", NHibernateUtil.String)
                .AddScalar("NUMERO", NHibernateUtil.Int32)
                .AddScalar("EXERCICIO", NHibernateUtil.Int32)
                .AddScalar("TIPO_PROCESSO", NHibernateUtil.String)
                .AddScalar("CPF_CNPJ", NHibernateUtil.String)
                .AddScalar("NOME", NHibernateUtil.String)
                .AddScalar("NOME_FANTASIA", NHibernateUtil.String)
                .AddScalar("ID_ALVARA_SANITARIO", NHibernateUtil.Int32)
                .AddScalar("ID_LICENCA_TRANSPORTE", NHibernateUtil.Int32)
                .AddScalar("DATA_PETICAO", NHibernateUtil.DateTime)
                .AddScalar("ENDERECO", NHibernateUtil.String)
                .AddScalar("CEP", NHibernateUtil.String)
                .AddScalar("DATA_RETORNO", NHibernateUtil.DateTime)
                .AddScalar("ID_FISCALIZACAO", NHibernateUtil.Int32)
                .SetResultTransformer(NHibernate.Transform.Transformers.AliasToEntityMap)
                .List();

            List<ProcessoVigilanciaSanitariaCDL> lResult = new List<ProcessoVigilanciaSanitariaCDL>();
            foreach (Hashtable reg in lista)
            {
                ProcessoVigilanciaSanitariaCDL t = new ProcessoVigilanciaSanitariaCDL();
                t.TipoFiscalizacao = (String)reg["TIPO"];
                t.IdProcesso = (Int32)reg["ID_PROCESSO"];
                t.IdPessoa = (Int32)reg["ID_PESSOA"];
                if (reg["ID_IMOVEL_UNIDADE"] != null)
                    t.IdImovelUnidade = (Int32)reg["ID_IMOVEL_UNIDADE"];
                t.NumProcesso = (String)reg["NUM_PROCESSO"];
                t.Numero = (Int32)reg["NUMERO"];
                t.Exercicio = (Int32)reg["EXERCICIO"];
                t.TipoProcesso = (String)reg["TIPO_PROCESSO"];
                t.CpfCnpj = (String)reg["CPF_CNPJ"];
                t.RazaoSocial = (String)reg["NOME"];
                t.NomeFantasia = (String)reg["NOME_FANTASIA"];
                if (reg["ID_ALVARA_SANITARIO"] != null)
                    t.IdAlvaraSanitario = (Int32)reg["ID_ALVARA_SANITARIO"];
                if (reg["ID_LICENCA_TRANSPORTE"] != null)
                    t.IdLicencaTransporte = (Int32)reg["ID_LICENCA_TRANSPORTE"];
                t.Endereco = (String)reg["ENDERECO"];
                t.CEP = (String)reg["CEP"];
                if (reg["DATA_RETORNO"] != null)
                    t.DataRetorno = (DateTime)reg["DATA_RETORNO"];
                if (reg["ID_FISCALIZACAO"] != null)
                    t.IdFiscalizacao = (Int32)reg["ID_FISCALIZACAO"];
                lResult.Add(t);
            }
            return lResult;
        }

        public bool ConfirmaDocumentacaoProcesso(int idProcesso)
        {
            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(idProcesso);

            IList<AlvaraSanitarioCDL> listaAlvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(proc);
            IList<LicencaTransporteCDL> listaLicenca = Singleton<LicencaTransporteBLL>.Instance.SelectByProcesso(proc);

            if (listaAlvara.Count > 0)
            {
                listaAlvara[0].DocumentacaoEntregue = true;
                Singleton<AlvaraSanitarioBLL>.Instance.Update(listaAlvara[0]);
                return true;
            }
            else if (listaLicenca.Count > 0)
            {
                listaLicenca[0].DocumentacaoEntregue = true;
                Singleton<LicencaTransporteBLL>.Instance.Update(listaLicenca[0]);
                return true;
            }

            throw new Exception("Nenhum Alvará Sanitário/Licença de Transporte encontrado para esse Processo");
        }

        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosComplementacao()
        {
            SisUsuarioCDL usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            String textoSQL = @"select * from vi_vs_processoscomplementacao
                              where id_fiscal = " + Convert.ToString(usuario.IdUsuarioSiatu) + " ORDER BY cep ";

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }

        public IList<ProcessoVigilanciaSanitariaCDL> GetProcessosDeferimento()
        {
            String textoSQL = @"
                SELECT * FROM VI_VS_PROCESSOSDEFERIMENTO";

            return GetListaProcessoVigilanciaSanitaria(textoSQL);
        }
    }
}