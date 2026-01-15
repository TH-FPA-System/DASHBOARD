using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DASHBOARD.Models
{

    public class downtimeM2D_data
    {
        public int prod_id { get; set; }
        public string product { get; set; }
        public string area { get; set; }
        public int lost_time { get; set; } = 0;
        public int lost_cab { get; set; } = 0;

    }

    public class downtime_monitor
    {
        public List<downtimeM2D_data> DowntimeM2DData { get; set; }
    }
}