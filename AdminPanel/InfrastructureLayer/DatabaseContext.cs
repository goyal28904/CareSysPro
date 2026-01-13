using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;
using Insight.Database;
using Insight.Database.Providers.MsSqlClient;

namespace InfrastructrureLayer
{
    public class DatabaseContext
    {
        #region Execute Database Operations
        public static IList<T1> ExecuteSqlData<T1>(string sp_name, string[] paras, string[] values)
        {
            Insight.Database.Providers.MsSqlClient.SqlInsightDbProvider.RegisterProvider();
            using (SqlConnection connection = new SqlConnection(ConfigContext.ConnectionString))
            {
                object par = "";
                for (int a = 0; a < values.Length; a++)
                {
                    par += (!string.IsNullOrWhiteSpace(Convert.ToString(par)) ? " , " : "") + " N'" + (!String.IsNullOrEmpty(values[a]) == true ? values[a].Replace("'", "''") : null) + "'";
                }

                var data = connection.Query<T1>("exec " + sp_name + "" + par + "", new { }, CommandType.Text, commandTimeout: 0).ToList();
                return data;
            }
        }
        #endregion
    }
}
