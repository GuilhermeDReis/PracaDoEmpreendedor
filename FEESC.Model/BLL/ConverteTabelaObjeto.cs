using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Reflection;
using System.ComponentModel;
using FEESC.Framework.DAL.NHibernateType;

namespace FEESC.Model
{
    public class ConverteTabelaObjeto<T>
    {
        private bool ValidaCampos(DataTable tb)
        {
            Type tipo = typeof(T);
            bool valida = false;
            if (tb != null)
            {
                for (int i = 0; i <= tb.Columns.Count - 1; i++)
                {
                    foreach (var propriedade in tipo.GetProperties())
                    {
                        if (propriedade.Name.Trim().ToLower() == tb.Columns[i].ColumnName.Trim().ToLower())
                            valida = true;
                    }
                    if (!valida)
                        return false;
                }
            }
            return true;
        }

        public IList<T> ConvertParaObjeto(DataTable tb)
        {
            Type tipo = typeof(T);
            IList<T> retorno = new List<T>();
            if (ValidaCampos(tb))
            {
                foreach (DataRow r in tb.Rows)
                {
                    T obj = (T)Activator.CreateInstance(tipo);
                    foreach (var p in tipo.GetProperties())
                    {
                        PropertyInfo property = tipo.GetProperty(p.Name);
                        if (r.Table.Columns.Contains(p.Name))
                        {
                            object o = r[p.Name];
                            if ((property.PropertyType == typeof(Boolean)))
                                property.SetValue(obj, (r[p.Name].ToString() == "1" ? true : false), null);
                            else
                                if (!(o is DBNull))
                                    property.SetValue(obj, Convert.ChangeType(r[p.Name], property.PropertyType), null);
                        }
                    }
                    retorno.Add(obj);
                }
            }
            return retorno;
        }
    }
}
