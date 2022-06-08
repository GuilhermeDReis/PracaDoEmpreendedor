using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Siatu;
using NHibernate;
using NHibernate.Criterion;
using FEESC.Framework;
using System.Collections;

namespace FEESC.Model.BLL.Siatu {
    public class ImovelProprietarioBLL : GenericBLL<ImovelProprietarioCDL> {

        public IList<ImovelProprietarioCDL> SelectProprietarios(int IdImovel) {
            ViImovelCDL ViImovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(IdImovel.ToString());

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Imovel", ViImovel));
            criteria.AddOrder(Order.Desc("Principal"));
            criteria.AddOrder(Order.Asc("Percentual"));
            return criteria.List<ImovelProprietarioCDL>();
        }

        public Boolean EhProprietario(int IdPessoa, int IdImovel) {
            ViPessoaTodasCDL ViPessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(IdPessoa);
            ViImovelCDL ViImovel = Singleton<ViImovelBLL>.Instance.SelectImvByIdImovel(IdImovel.ToString());

            ICriteria criteria = this.CreateCriteria();
            criteria.Add(Expression.Eq("Pessoa", ViPessoa));
            criteria.Add(Expression.Eq("Imovel", ViImovel));
            IList<ImovelProprietarioCDL> lista = criteria.List<ImovelProprietarioCDL>();
            return (lista.Count > 0);
        }

    }
}
