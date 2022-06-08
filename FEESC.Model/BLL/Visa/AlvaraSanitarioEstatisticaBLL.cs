using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;

namespace FEESC.Model.BLL.Visa
{
    public class AlvaraSanitarioEstatisticaBLL : GenericBLL<AlvaraSanitarioEstatisticaCDL>
    {
        public string SqlRetornaAlvarasPesquisaEstatistica(DateTime? dtPeticaoInicio, DateTime? dtPeticaoFim,
            DateTime? dtValidadeInicio, DateTime? dtValidadeFim, DateTime? dtEmissaoInicio, DateTime? dtEmissaoFim,
            bool cbDtEmissaoNull, bool cbVencidosSemRenov, int idBairro, int idTipoProcesso, List<int> idAtos, List<int> idPessoas)
        {
            var sql = @"
                    select  a.numero_alvara || '/' || a.exercicio numero_exercicio,
                            p.cpf_cnpj,
                            p.cmc,
                            p.nome,
                            pro.numero || '/' || pro.exercicio processo,
                            tp.nome tipo_processo
                    from    vs_alvara_sanitario a
                    inner join siatublu.pessoa p on a.id_pessoa = p.id_pessoa
                    inner join siatublu.processo pro on a.id_processo = pro.id_processo
                    inner join vs_tipo_processo tp on a.id_tipo_processo = tp.id
                    where   a.ativo = 'S' ";
            var sqlWhere = "";
            if (dtPeticaoInicio != null && dtPeticaoFim != null)
            {
                sqlWhere += " and a.data_peticao between to_date('" + dtPeticaoInicio.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy') and to_date('" + dtPeticaoFim.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy') ";
            }
            if (dtValidadeInicio != null && dtValidadeFim != null)
            {
                sqlWhere += " and a.data_validade between to_date('" + dtValidadeInicio.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy') and to_date('" + dtValidadeFim.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy')";
            }
            if (dtEmissaoInicio != null && dtEmissaoFim != null)
            {
                sqlWhere += " and a.data_emissao between to_date('" + dtEmissaoInicio.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy') and to_date('" + dtEmissaoFim.Value.ToString("dd/MM/yyyy") + "', 'dd/mm/yyyy')";
            }
            if (cbDtEmissaoNull)
            {
                sqlWhere += " and a.data_emissao is null";
            }
            if (idBairro > 0)
            {
                sqlWhere += " and a.id_bairro = " + idBairro;
            }
            if (idTipoProcesso > 0)
            {
                sqlWhere += " and a.id_tipo_processo = " + idTipoProcesso;
            }
            if (idAtos != null)
            {
                sqlWhere += @"
                        and     exists (
                                  select  1
                                  from    vs_alvara_sanitario_ato x
                                  where   x.id_alvara_sanitario = a.id
                                  and     x.id_ato in (" + string.Join(",", idAtos.Select(item => item.ToString()).ToArray<string>()) + "))";
            }
            if (idPessoas != null)
            {
                sqlWhere += " and id_pessoa in (" + string.Join(",", idPessoas.Select(item => item.ToString()).ToArray<string>()) + ") ";
            }
            if (cbVencidosSemRenov)
            {
                sqlWhere += @"
                            and     not exists (
                                      select  1
                                      from    vs_alvara_sanitario x
                                      where   x.id_pessoa = a.id_pessoa
                                      and     trunc(x.data_validade) > trunc(sysdate)
                                      and     x.data_emissao is not null
                            ) ";
            }

            if (string.IsNullOrEmpty(sqlWhere))
            {
                sqlWhere = " and 1 = 2";
            }

            sql += sqlWhere + " order by id desc ";

            //return ExecutaSqlQuery(sql);
            return sql;
        }
    }
}
