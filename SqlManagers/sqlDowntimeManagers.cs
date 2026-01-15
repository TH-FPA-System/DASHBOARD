using DASHBOARD.Models;
using DASHBOARD.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using static DASHBOARD.SqlManagers.sqlProductManagers;

namespace DASHBOARD.SqlManagers
{
    public class sqlDowntimeManagers
    {
        private Database database;
        
        public sqlDowntimeManagers()
        {
            database = new Database(Database.SourceGREENBOW.GREENBOW, Database.CatalogGREENBOW.ThaiODS);
        }

        public List<downtimeM2D_data> GetDataM2DDowntime(String para_product)
        {
            DataTable tmpTable = new DataTable();
            List<downtimeM2D_data> result = new List<downtimeM2D_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT prod_id
                                      ,product
                                      ,area
                                      ,lost_time
                                      ,lost_cab
                                  FROM qms.DashboardOparetionM2D
                                 WHERE REPLACE(product,' ','') = REPLACE(@product,' ','')
                                 ORDER BY lost_time desc";
            queryParms.Add(new SqlParameter("@product", para_product));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new downtimeM2D_data
                    {
                        prod_id = row["prod_id"].ToTypeInteger(),
                        product = row["product"].ToTypeString(),
                        area = row["area"].ToTypeString(),
                        lost_time = row["lost_time"].ToTypeInteger(),
                        lost_cab = row["lost_cab"].ToTypeInteger()

                    });
                }
            }

            return result;
        }
    }
}