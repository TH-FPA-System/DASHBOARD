using DASHBOARD.SqlManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace DASHBOARD.Models
{
    public class queue_door_data
    {
        public int ID { get; set; } = 0;
        public string CA { get; set; }
        public string description { get; set; }
        public string product_type { get; set; } 
        public string model { get; set; }
        public int req_qty { get; set; } = 0;
        public int mat_qty { get; set; } = 0;
        public int remain_qty { get; set; } = 0;
        public string issue_date { get; set; }
        public string update_date { get; set; }
    }

    public class item_queue_door
    {
        public int ID { get; set; } = 0;
        public string CA { get; set; }
        public int req_qty { get; set; } = 0;
        public int WIP_qty { get; set; } = 0;
    }

    public class DD_queue_door_monitor
    {
        public int irow { get; set; } = 0;
        public List<queue_door_data> QueueDoorData { get; set; }
        public List<item_queue_door> item { get; set; }


        public DD_queue_door_monitor()
        {
            QueueDoorData = new List<queue_door_data>();
            item = new List<item_queue_door>();
        }

    }
}