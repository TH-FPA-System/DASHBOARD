using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DASHBOARD.Utility;
using DASHBOARD.Models;
using System.Data.SqlTypes;
using System.Data;
using System.Data.SqlClient;

namespace DASHBOARD.SqlManagers
{
    public class sqlProductManagers
    {
        private Database database;

        public enum Productivity_Shift
        {
            Day,
            Night
        }

        public sqlProductManagers()
        {
            database = new Database(Database.SourceREDBOW.REDBOW, Database.CatalogREDBOW.Thailis);
        }

        public DateTime GetCurrentWorkDateStart()
        {
            DateTime result = DateTime.Now;
            string queryStr = "SELECT dbo.fnGetWorkDateTimeStart(GETDATE()) AS workdateStart";
            DataTable query = database.DoQuery(queryStr);
            if (query.Rows.Count == 1)
            {
                result = query.Rows[0][0].ToTypeDateTIme();
            }
            return result;
        }

        public DateTime GetCurrentWorkDateEnd()
        {
            DateTime result = DateTime.Now;
            string queryStr = "SELECT dbo.fnGetWorkDateTimeEnd(GETDATE()) AS workdateEnd";
            DataTable query = database.DoQuery(queryStr);
            if (query.Rows.Count == 1)
            {
                result = query.Rows[0][0].ToTypeDateTIme();
            }
            return result;
        }

        public Productivity_Shift GetCurrentWorkShift()
        {
            Productivity_Shift result;
            string currentShiftString = "";
            string queryStr = "SELECT dbo.fnGetCurrentWorkShift(GETDATE(), DEFAULT)";
            DataTable query = database.DoQuery(queryStr);
            if (query.Rows.Count == 1)
            {
                currentShiftString = query.Rows[0][0].ToString();
            }
            else
            {
                TimeSpan currentTime = DateTime.Now.TimeOfDay;
                currentShiftString = ((currentTime >= new TimeSpan(8, 0, 0) && currentTime < new TimeSpan(20, 0, 0)) ? "Day" : "Night");
            }
            result = (Productivity_Shift)Enum.Parse(typeof(Productivity_Shift), currentShiftString);
            return result;
        }

        public List<product_data> GetData(Productivity_Shift shift, String para_product)       
        {
            DataTable tmpTable = new DataTable();
            List<product_data> result = new List<product_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT prod_id
                                      ,product
                                      ,target_pcs_all
                                      ,takt_time
                                      ,target_actual
                                      ,packed      
                                      ,work_shift
	                                  ,id_work_time
                                      ,CONVERT(varchar(5),start_time,108) + ' - ' +CONVERT(varchar(5),end_time,108)  as cetegory
                                  FROM dbo.DashboardProductLive
                                WHERE work_shift = @shift AND product = @product";
            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));
            //queryParms.Add(new SqlParameter("@shift", "D"));
            //queryParms.Add(new SqlParameter("@product", "REFRIGERATOR"));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new product_data
                    {
                        prod_id = row["prod_id"].ToTypeInteger(),
                        product = row["product"].ToTypeString(),
                        target_pcs_all = row["target_pcs_all"].ToTypeInteger(),
                        takt_time = row["takt_time"].ToTypeDouble(),
                        target_actual = row["target_actual"].ToTypeInteger(),
                        packed = row["packed"].ToTypeInteger(),
                        work_shift = row["work_shift"].ToTypeString(),
                        id_work_time = row["id_work_time"].ToTypeInteger(),
                        cetegory = row["cetegory"].ToTypeString()

                    }); 
                }
            }

            return result;
        }

        public List<accumulateDaily_data> GetAccumulateDaily(Productivity_Shift shift, String para_product)
        {
            DataTable tmpTable = new DataTable();
            List<accumulateDaily_data> result = new List<accumulateDaily_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT prod_id
                                    ,product
                                    ,target_pcs_all
                                    ,sum(packed) as packed
                                FROM dbo.DashboardProductLive
                                WHERE work_shift = @shift AND product = @product
                                GROUP BY prod_id
                                    ,product
                                    ,target_pcs_all";
            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new accumulateDaily_data
                    {
                        product_id = row["prod_id"].ToTypeInteger(),
                        product = row["product"].ToTypeString(),
                        target_pcs_all = row["target_pcs_all"].ToTypeInteger(),
                        packed = row["packed"].ToTypeInteger()

                    }); 
                }
            }

            return result;
        }


        public double GetFirstPassYield(Productivity_Shift shift, String para_product)
        {
            double result = 0;
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT CONVERT(DECIMAL(6, 4), quality_percent)*100 AS yield
                                FROM dbo.DashboardProductLive
                                WHERE work_shift = @shift AND product = @product
                                GROUP BY prod_id
		                                ,product
		                                ,quality_percent";
            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));
            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeDouble();
                cmd.Connection.Close();
            }

            return result;
        }
        public double GetCFAYield(Productivity_Shift shift, String para_product)
        {
            double result = 0;
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT CONVERT(DECIMAL(6, 4), cfa_yield)*100 AS yield
                                FROM dbo.DashboardProductLive
                                WHERE work_shift = @shift AND product = @product
                                GROUP BY prod_id
		                                ,product
		                                ,cfa_yield";
            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));
            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeDouble();
                cmd.Connection.Close();
            }

            return result;
        }

        public int GetM2DTarget(String para_product)
        {
            int result = 0;
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT SUM(target_pcs_all)
                                FROM 
                                (SELECT  target_pcs_all
	                                FROM dbo.DashboardProductHistory 
                                WHERE transaction_date in (SELECT transaction_date 
                                                                FROM dbo.DashboardProductLive 
                                                            WHERE YEAR(transaction_date) = YEAR(GETDATE()) 
                                                                AND MONTH(transaction_date) = MONTH(GETDATE()))
	                                AND product = @product 
                                GROUP BY convert(varchar(10),transaction_date,102),target_pcs_all)v";
            queryParms.Add(new SqlParameter("@product", para_product));
            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeInteger();
                cmd.Connection.Close();
            }

            return result;
        }

        public int GetM2DPaked(String para_product)
        {
            int result = 0;
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT  sum(packed)
	                                FROM dbo.DashboardProductHistory 
                                WHERE transaction_date in (SELECT transaction_date 
                                                             FROM dbo.DashboardProductLive 
                                                            WHERE YEAR(transaction_date) = YEAR(GETDATE()) 
                                                              AND MONTH(transaction_date) = MONTH(GETDATE()))
	                                AND product = @product 
                                GROUP BY YEAR(transaction_date),MONTH(transaction_date) --convert(varchar(10),transaction_date,102)";
            queryParms.Add(new SqlParameter("@product", para_product));
            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeInteger();
                cmd.Connection.Close();
            }

            return result;
        }

        public int GetMaxValue(Productivity_Shift shift, String para_product)
        {
            int result = 0;
            DataTable tmpTable = new DataTable();
            //List<num_line_data> result = new List<num_line_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT (CASE WHEN packed <= 10 THEN 20
			                                WHEN packed > 10 AND packed <= 20 THEN 30
			                                WHEN packed > 20 AND packed <= 30 THEN 40
			                                WHEN packed > 30 AND packed <= 40 THEN 50
			                                WHEN packed > 40 AND packed <= 50 THEN 60
			                                WHEN packed > 50 AND packed <= 60 THEN 70
			                                WHEN packed > 60 AND packed <= 70 THEN 80
			                                WHEN packed > 70 AND packed <= 80 THEN 90
			                                WHEN packed > 80 AND packed <= 90 THEN 100
			                                WHEN packed > 90 AND packed <= 100 THEN 110
                                            ELSE 10
			                                END) AS MaxValue
                                  FROM
	                                (SELECT MAX(packed) as packed   
	                                  FROM dbo.DashboardProductLive
	                                 WHERE work_shift = @shift AND product = @product)v";

            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeInteger();
                cmd.Connection.Close();
            }

            return result;
        }

        public int GetNumLives(Productivity_Shift shift, String para_product)
        {
            int result = 0;
            DataTable tmpTable = new DataTable();
            //List<num_line_data> result = new List<num_line_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT    (CASE WHEN packed <= 10 THEN 2
				                                WHEN packed > 10 AND packed <= 20 THEN 3
				                                WHEN packed > 20 AND packed <= 30 THEN 4
				                                WHEN packed > 30 AND packed <= 40 THEN 5
				                                WHEN packed > 40 AND packed <= 50 THEN 6
				                                WHEN packed > 50 AND packed <= 60 THEN 7
				                                WHEN packed > 60 AND packed <= 70 THEN 8
				                                WHEN packed > 70 AND packed <= 80 THEN 9
				                                WHEN packed > 80 AND packed <= 90 THEN 10
				                                WHEN packed > 90 AND packed <= 100 THEN 11
                                                ELSE 1
				                                END) AS NumLines
                                  FROM
	                                (SELECT MAX(packed) as packed   
	                                  FROM dbo.DashboardProductLive
	                                 WHERE work_shift = @shift AND product = @product)v";

            queryParms.Add(new SqlParameter("@shift", shift == Productivity_Shift.Day ? "D" : "N"));
            queryParms.Add(new SqlParameter("@product", para_product));

            using (var cmd = new SqlCommand(queryStr, database.Connection))
            {
                cmd.Parameters.AddRange(queryParms.ToArray());
                cmd.Connection.Open();
                result = (cmd.ExecuteScalar() ?? 0.00).ToTypeInteger();
                cmd.Connection.Close();
            }

            return result;
        }

        public List<head_count_data> GetHeadCount_Data(String para_product)
        {
            DataTable tmpTable = new DataTable();
            List<head_count_data> result = new List<head_count_data>();
            List<SqlParameter> queryParms = new List<SqlParameter>();
            string queryStr = @"SELECT id
                                  ,product
                                  ,qty_emp
                                  ,qty_men
                                  ,qty_women
	                              ,CASE WHEN ISNULL(qty_men,0) > 0 AND ISNULL(qty_emp,0) > 0 THEN (CONVERT(float,qty_men)/CONVERT(float,qty_emp)) ELSE 0 END AS per_men 
	                              ,CASE WHEN ISNULL(qty_women,0) > 0 AND ISNULL(qty_emp,0) > 0 THEN (CONVERT(float,qty_women)/CONVERT(float,qty_emp)) ELSE 0 END AS per_women 
                              FROM dbo.DashboardHeadCount
                              WHERE product = @product";            
            queryParms.Add(new SqlParameter("@product", para_product));
            //queryParms.Add(new SqlParameter("@shift", "D"));
            //queryParms.Add(new SqlParameter("@product", "REFRIGERATOR"));

            using (var query = new SqlDataAdapter(queryStr, database.Connection))
            {
                query.SelectCommand.Parameters.AddRange(queryParms.ToArray());
                query.Fill(tmpTable);

                foreach (DataRow row in tmpTable.Rows)
                {
                    result.Add(new head_count_data
                    {
                        head_id = row["id"].ToTypeInteger(),
                        product = row["product"].ToTypeString(),
                        qty_emp = row["qty_emp"].ToTypeInteger(),
                        qty_men = row["qty_men"].ToTypeInteger(),
                        qty_women = row["qty_women"].ToTypeInteger(),
                        per_men = row["per_men"].ToTypeDouble(),
                        per_women = row["per_women"].ToTypeDouble(),
                    });
                }
            }

            return result;
        }

        //public List<product_data> GetData()
        //{
        //   // return GetData(null, "REFRIGERATOR");
        //}
    }
}