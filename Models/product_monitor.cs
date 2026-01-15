using DASHBOARD.SqlManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace DASHBOARD.Models
{
    public class product_data
    {
        public int prod_id { get; set; }
        public string product { get; set; }
        public int target_pcs_all { get; set; } = 0;
        public double takt_time { get; set; } = 0.00;
        public int target_actual { get; set; } = 0;
        public int packed { get; set; } = 0;
        public string work_shift { get; set; }        
        public int id_work_time { get; set; }
        public string cetegory { get; set; }

        public DateTime? asof_transaction_date { get; set; }
        public DateTime? endof_transaction_date { get; set; }

        public string shift_name
        {
            get
            {
                return string.IsNullOrEmpty(work_shift) ? "" :
                    work_shift == "D" ? "Day" :
                    work_shift == "N" ? "Night" : "";
            }
        }

    }

    

    public class accumulateDaily_data
    {
        public int product_id { get; set; }
        public string product { get; set; }
        public int target_pcs_all { get; set; } = 0;
        public int packed { get; set; } = 0;

    }


    //public class num_line_data
    //{
    //    public int MaxValue { get; set; }
    //    public int NumvLines { get; set; }
    //}
    public class head_count_data
    {
        public int head_id { get; set; }
        public string product { get; set; }
        public int qty_emp { get; set; }
        public int qty_men { get; set; }
        public int qty_women { get; set; }
        public double per_men { get; set; } = 0.00;
        public double per_women { get; set; } = 0.00;
    }

    public class product_monitor       
    {             

        public string product_name { get; set; }
        public DateTime CurrentTime { get { return DateTime.Now; } }
        public DateTime CurrentWorkDate { get; set; }
        public string DataShift { get; set; }         
        public List<product_data> ProductData { get; set; }    
        public double FirstPassYield_Percentage { get; set; } = 0.00;
        public double CFA_Percentage { get; set; } = 0.00;        
        public string catJson { get; set; }
        public List<accumulateDaily_data> AccumulateDailyData { get; set; }
        public double dailyPSA {  get; set; } = 0.00;
        public int dailyTarget {  get; set; } = 0;
        public int dailyPacked { get; set; } = 0;
        public double m2dPSA { get; set; } = 0.00;
        public int m2dTarget { get; set; } = 0;
        public int m2dPacked { get; set; } = 0;
        public int MaxValue { get; set; } = 0;
        public int NumvLines { get; set; } = 0;
        public downtime_monitor DowntimeData { get; set; }

        //public List<num_line_data> NumLineData { get; set; }

        public List<head_count_data> HeadCount_Data { get; set; }

        public int head_count_qty_emp { get; set; } = 0;
        public double head_count_qty_men { get; set; } = 0.00;
        public double head_count_qty_women { get; set; } = 0.00;

        public product_monitor()
        {            
            ProductData = new List<product_data>();
            AccumulateDailyData = new List<accumulateDaily_data>();
            //NumLineData = new List<num_line_data>();
            DowntimeData = new downtime_monitor();
            HeadCount_Data = new List<head_count_data>();
        }
    }
}