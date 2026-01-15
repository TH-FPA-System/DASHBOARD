using DASHBOARD.Models;
using DASHBOARD.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using static DASHBOARD.SqlManagers.sqlProductManagers;
using System.Security.Policy;
using System.Data.Common;
using System.Web.UI.HtmlControls;
using System.Collections;

namespace DASHBOARD.SqlManagers
{
    public class sqlDDQueueDoorManagers
    {
        private Database database;
        
        public sqlDDQueueDoorManagers()
        {
            database = new Database(Database.SourceREDBOW.REDBOW, Database.CatalogREDBOW.Thailis);
        }

        public List<queue_door_data> GetDataQueueDoor()
        {
            DataTable tmpTable = new DataTable();
            List<queue_door_data> result = new List<queue_door_data>();
            string queryStr = @"SELECT    q.ID_Queue
                                          ,q.CA
	                                      ,REPLACE(p.description,'DISHDRAWER ', '') as description
	                                      ,REPLACE(pd.property_value,' DD', '') +' ' + REPLACE(pd3.property_value,'-','') + ' ' +REPLACE(pd4.property_value,'-','') as product_type
	                                      ,pd2.property_value as model
                                          ,q.QTY as req_qty
                                          ,q.QTY_Mat as mat_qty
	                                      ,ISNULL(q.QTY,0) - ISNULL(q.QTY_Mat,0) as remain_qty
	                                      ,CONVERT(VARCHAR(10),created_date,103) + ' ' + LEFT(CONVERT(VARCHAR(10),created_date,108),5) as issue_date
	                                      ,CONVERT(VARCHAR(10),last_maint_update,103) + ' ' + LEFT(CONVERT(VARCHAR(10),last_maint_update,108),5) as update_time
                                      FROM dbo.DDQueueTracking q
                                      JOIN dbo.part p on q.CA = p.part
                                      JOIN dbo.part_property_data pd on pd.part = p.part
                                      JOIN dbo.part_property_data pd2 on pd.part = pd2.part
	                                  JOIN dbo.part_property_data pd3 on pd.part = pd3.part
	                                  JOIN dbo.part_property_data pd4 on pd.part = pd4.part
                                     WHERE isnull(Flag_WIP,0) <> 1
                                     AND pd.property IN ('BOM COORD ONLY2')
                                     AND pd2.property IN ('COLOUR CODE')
                                     AND pd3.property IN ('DOOR')
                                     AND pd4.property IN ('HANDLE')
                                     ORDER BY last_maint_update ASC";

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {             
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new queue_door_data
                    {        
                        ID = row["ID_Queue"].ToTypeInteger(),
                        CA  = row["CA"].ToTypeString(),
                        description = row["description"].ToTypeString(),
                        product_type = row["product_type"].ToTypeString(),
                        model = row["model"].ToTypeString(),
                        req_qty = row["req_qty"].ToTypeInteger(),
                        mat_qty = row["mat_qty"].ToTypeInteger(),
                        remain_qty = row["remain_qty"].ToTypeInteger(),
                        issue_date = row["issue_date"].ToTypeString(),
                        update_date = row["update_time"].ToTypeString()

                    });
                }
            }

            return result;
        }

        public List<item_queue_door> GetItemQueueDoor(int id_queue)
        {
            DataTable tmpTable = new DataTable();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            List<item_queue_door> result = new List<item_queue_door>();
            string queryStr = @"SELECT    q.ID_Queue
                                          ,q.CA	       
                                          ,q.QTY as req_qty
                                          ,q.QTY_WIP as WIP_qty
                                      FROM dbo.DDQueueTracking q
                                      JOIN dbo.part p on q.CA = p.part
                                      JOIN dbo.part_property_data pd on pd.part = p.part
                                      JOIN dbo.part_property_data pd2 on pd.part = pd2.part
	                                  JOIN dbo.part_property_data pd3 on pd.part = pd3.part
	                                  JOIN dbo.part_property_data pd4 on pd.part = pd4.part
                                     WHERE  pd.property IN ('BOM COORD ONLY2')
                                     AND pd2.property IN ('COLOUR CODE')
                                     AND pd3.property IN ('DOOR')
                                     AND pd4.property IN ('HANDLE')
                                     AND q.ID_Queue = @id_queue
                                     ORDER BY last_maint_update ASC";

            queryParms.Add(new SqlParameter("@id_queue", id_queue));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {           
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new item_queue_door
                    {
                        ID = row["ID_Queue"].ToTypeInteger(),
                        CA = row["CA"].ToTypeString(),
                        req_qty = row["req_qty"].ToTypeInteger(),
                        WIP_qty = row["WIP_qty"].ToTypeInteger(),
                        //description = row["description"].ToTypeString(),
                        //product_type = row["product_type"].ToTypeString(),
                        //model = row["model"].ToTypeString(),
                        //trim_qty = row["trim_qty"].ToTypeInteger(),
                        //mat_qty = row["mat_qty"].ToTypeInteger(),
                        //remain_qty = row["remain_qty"].ToTypeInteger(),
                        //issue_date = row["issue_date"].ToTypeString(),
                        //update_date = row["update_time"].ToTypeString()

                    });
                }
            }

            return result;
        }

        public Boolean update_door_pack(int id_queue)
        {
            var result = false;
            DataTable tmpTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter();
            List<SqlParameter> queryParms = new List<SqlParameter>();

            string queryStr = @"UPDATE dbo.DDQueueTracking
                                   SET QTY_WIP = QTY
                                      ,Flag_WIP = 1
                                 WHERE ID_Queue = @id_queue";
            queryParms.Add(new SqlParameter("@id_queue", id_queue));

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.CommandType = CommandType.Text;

                dataAdapter.SelectCommand = cmd;
                dataAdapter.Fill(tmpTable);               
                              
                result = true;
            }

            return result;
        }
    }
}