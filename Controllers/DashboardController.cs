using DASHBOARD.Models;
using DASHBOARD.SqlManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace DASHBOARD.Controllers
{
    //[RoutePrefix("")]
    public class DashboardController : Controller
    {
        public sqlProductManagers _sqlProductManagers = new sqlProductManagers();
        public sqlDowntimeManagers _sqlDowntimeManagers = new sqlDowntimeManagers();
        public sqlDDQueueDoorManagers _sqlDDQueueDoorManagers = new sqlDDQueueDoorManagers();

        // GET: Dashboard

        public DashboardController() 
        {
            _sqlProductManagers = new sqlProductManagers();
            _sqlDowntimeManagers = new sqlDowntimeManagers();
            _sqlDDQueueDoorManagers = new sqlDDQueueDoorManagers();
        }

        //[Route("")]
        public ActionResult REFRIGERATOR()
        {
            product_monitor data = GET_PRODUCT_DATA("REFRIGERATOR");
            return View("PRODUCT", data);
        }

        public ActionResult COLUMN()
        {
            product_monitor data = GET_PRODUCT_DATA("COLUMN");
            return View("PRODUCT", data);
        }

        public ActionResult COOLDRAWER()
        {
            product_monitor data = GET_PRODUCT_DATA("COOL DRAWER");
            return View("PRODUCT", data);
        }

        public ActionResult DISHDRAWER()
        {
            product_monitor data = GET_PRODUCT_DATA("DISHDRAWER");
            return View("PRODUCT", data);
        }

        public ActionResult COOKTOP()
        {
            product_monitor data = GET_PRODUCT_DATA("COOKTOP");
            return View("PRODUCT", data);
        }

        public ActionResult RANGE()
        {
            product_monitor data = GET_PRODUCT_DATA("RANGE");
            return View("PRODUCT", data);
        }

        public ActionResult OBCOB100()
        {
            product_monitor data = GET_PRODUCT_DATA("OBC/OB100");
            return View("PRODUCT", data);
        }

        public ActionResult OB76OB90()
        {
            product_monitor data = GET_PRODUCT_DATA("OB76/OB90");
            return View("PRODUCT", data);
        }

        public ActionResult PRORANGE()
        {
            product_monitor data = GET_PRODUCT_DATA("PRO RANGE");
            return View("PRODUCT", data);
        }

        public ActionResult RANGEHOOD()
        {
            product_monitor data = GET_PRODUCT_DATA("RANGEHOOD");
            return View("PRODUCT", data);
        }

        public ActionResult OUTDOOR()
        {
            product_monitor data = GET_PRODUCT_DATA("OUTDOOR");
            return View("PRODUCT", data);
        }
        public ActionResult REFGROUP(int id)
        {            
            product_monitor data ;
            
            if (id ==2)
            {
                HttpContext.Response.Headers.Add("refresh", "120; url=" + Url.Action("REFGROUP", new { id = 3 }));
                data = GET_PRODUCT_DATA("COLUMN");
            }
            else if (id == 3)
            {
                HttpContext.Response.Headers.Add("refresh", "120; url=" + Url.Action("REFGROUP", new { id = 1 }));
                data = GET_PRODUCT_DATA("COOL DRAWER");
            }
            else
            {
                HttpContext.Response.Headers.Add("refresh", "120; url=" + Url.Action("REFGROUP", new { id = 2 }));
                data = GET_PRODUCT_DATA("REFRIGERATOR");
            }

            return View("REFGROUP", data);
        }

        public ActionResult OVERALL(int id)
        {
            product_monitor data;

            if (id == 12)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 13 }));
                data = GET_PRODUCT_DATA("COLUMN");
            }
            else if (id == 13)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 14 }));
                data = GET_PRODUCT_DATA("COOL DRAWER");
            }
            else if (id == 14)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 15 }));
                data = GET_PRODUCT_DATA("DISHDRAWER");
            }
            else if (id == 15)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 16 }));
                data = GET_PRODUCT_DATA("COOKTOP");
            }
            else if (id == 16)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 17 }));
                data = GET_PRODUCT_DATA("RANGE");
            }
            else if (id == 17)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 18 }));
                data = GET_PRODUCT_DATA("OBC/OB100");
            }
            else if (id == 18)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 19 }));
                data = GET_PRODUCT_DATA("OB76/OB90");
            }
            else if (id == 19)
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 11 }));
                data = GET_PRODUCT_DATA("PRO RANGE");
            }
            else
            {
                HttpContext.Response.Headers.Add("refresh", "40; url=" + Url.Action("OVERALL", new { id = 12 }));
                data = GET_PRODUCT_DATA("REFRIGERATOR");
            }

            return View("OVERALL", data);
        }

        private product_monitor GET_PRODUCT_DATA(string var_product)
        {
            var product = var_product;//"REFRIGERATOR";

            var data = new product_monitor();
            sqlProductManagers.Productivity_Shift currentShift = _sqlProductManagers.GetCurrentWorkShift();

            data.product_name = var_product;
            data.ProductData = new List<product_data>();
            data.AccumulateDailyData = new List<accumulateDaily_data>();
            data.DowntimeData.DowntimeM2DData = new List<downtimeM2D_data>();
            data.DataShift = currentShift.ToString();
            //Data Product
            data.ProductData = _sqlProductManagers.GetData(sqlProductManagers.Productivity_Shift.Day, product);
            //Data First Pass Yield
            data.FirstPassYield_Percentage = _sqlProductManagers.GetFirstPassYield(sqlProductManagers.Productivity_Shift.Day, product);
            //Data CFA Yield
            data.CFA_Percentage = _sqlProductManagers.GetCFAYield(sqlProductManagers.Productivity_Shift.Day, product);
            //Data Accumulate Daily
            data.AccumulateDailyData = _sqlProductManagers.GetAccumulateDaily(sqlProductManagers.Productivity_Shift.Day, product);

            if (data.AccumulateDailyData.Count > 0)
            {
                data.dailyTarget = data.AccumulateDailyData.Select(v => v.target_pcs_all).SingleOrDefault();
                data.dailyPacked = data.AccumulateDailyData.Select(p => p.packed).SingleOrDefault();
                data.dailyPSA = (double)data.dailyPacked / (double)(data.dailyTarget == 0 ? 1 : data.dailyTarget) * 100;
            }

            data.m2dTarget = _sqlProductManagers.GetM2DTarget(product);
            data.m2dPacked = _sqlProductManagers.GetM2DPaked(product);
            data.m2dPSA = (double)data.m2dPacked / (double)(data.m2dTarget == 0 ? 1 : data.m2dTarget) * 100;

            data.DowntimeData.DowntimeM2DData = _sqlDowntimeManagers.GetDataM2DDowntime(product);

            data.MaxValue = _sqlProductManagers.GetMaxValue(sqlProductManagers.Productivity_Shift.Day, product);

            data.NumvLines = _sqlProductManagers.GetNumLives(sqlProductManagers.Productivity_Shift.Day, product);

            data.HeadCount_Data = _sqlProductManagers.GetHeadCount_Data(product);
            if (data.HeadCount_Data.Count > 0)
            {
                data.head_count_qty_emp = data.HeadCount_Data.Select(v => v.qty_emp).SingleOrDefault();
                data.head_count_qty_men = (double)data.HeadCount_Data.Select(v => v.per_men).SingleOrDefault() * 100;
                data.head_count_qty_women = (double)data.HeadCount_Data.Select(v => v.per_women).SingleOrDefault() * 100;
            }

            ////var cData = data.ProductData.Select(p => new { label = p.cetegory }).ToList();        
            ////data.catJson = Newtonsoft.Json.JsonConvert.SerializeObject(cData);
            ////string regexPattern = "\"([^\"]+)\":"; // the "propertyName": pattern
            ////data.catJson = Regex.Replace(data.catJson, regexPattern, "$1:");

            //data.catJson = new JavaScriptSerializer().Serialize(cData);
            //data.catJson = data.catJson.Replace("&quot;", "\"");

            return data;
        }

        public ActionResult DD()
        {
            product_monitor data = GET_PRODUCT_DATA("DISHDRAWER");
            return View("DD", data);
        }

        public ActionResult DD_QUEUE_DOOR()
        {           
            List<queue_door_data> QueueDoorData = new List<queue_door_data>();

            QueueDoorData = _sqlDDQueueDoorManagers.GetDataQueueDoor();
            ViewBag.Title = "DD QUEUE DOOR";
            ViewBag.Selected = "DD QUEUE DOOR";
            return View("DD_QUEUE_DOOR", QueueDoorData);
        }

        public ActionResult DD_DOOR_QUEUE(int id_queue)
        {
            DD_queue_door_monitor data;

            if (id_queue != 1)
            {
                HttpContext.Response.Headers.Add("refresh", "120; url=" + Url.Action("DD_DOOR_QUEUE", new { id_queue = 1 }));
                bool result = _sqlDDQueueDoorManagers.update_door_pack(id_queue);
                data = GetDataDoorQueue();

            }
            else
            {
                HttpContext.Response.Headers.Add("refresh", "120; url=" + Url.Action("DD_DOOR_QUEUE", new { id_queue = 1 }));
                data = GetDataDoorQueue();
            }
                
            return View("DD_DOOR_QUEUE", data);
        }

        private DD_queue_door_monitor GetDataDoorQueue()
        {
            var data = new DD_queue_door_monitor();
            data.QueueDoorData = new List<queue_door_data>();
            data.irow = 1;

            data.QueueDoorData = _sqlDDQueueDoorManagers.GetDataQueueDoor();
            ViewBag.Title = "DD DOOR QUEUE";
            ViewBag.Selected = "DD DOOR QUEUE";
            return data;
        }
       
        public ActionResult Detail(int id_queue)       
        {
            item_queue_door items;
            bool result = _sqlDDQueueDoorManagers.update_door_pack(id_queue);
            items = _sqlDDQueueDoorManagers.GetItemQueueDoor(id_queue).FirstOrDefault();

            if (items == null)
            {
                return RedirectToAction("DD_DOOR_QUEUE", "DASHBAORD");
            }

            return View(items);
        }

        //public ActionResult REFRIGERATOR()
        //{
        //    var product = "REFRIGERATOR";
        //    var data = new product_monitor();
        //    sqlProductManagers.Productivity_Shift currentShift = _sqlProductManagers.GetCurrentWorkShift();

        //    data.ProductData = new List<product_data>();
        //    data.AccumulateDailyData = new List<accumulateDaily_data>();
        //    data.DowntimeData.DowntimeM2DData = new List<downtimeM2D_data>();
        //    data.DataShift = currentShift.ToString();
        //    //Data Product
        //    data.ProductData = _sqlProductManagers.GetData(sqlProductManagers.Productivity_Shift.Day, product);
        //    //Data First Pass Yield
        //    data.FirstPassYield_Percentage = _sqlProductManagers.GetFirstPassYield(sqlProductManagers.Productivity_Shift.Day, product);
        //    //Data CFA Yield
        //    data.CFA_Percentage = _sqlProductManagers.GetCFAYield(sqlProductManagers.Productivity_Shift.Day, product);
        //    //Data Accumulate Daily
        //    data.AccumulateDailyData = _sqlProductManagers.GetAccumulateDaily(sqlProductManagers.Productivity_Shift.Day, product);

        //    if (data.AccumulateDailyData.Count > 0)           
        //    {     
        //        data.dailyTarget = data.AccumulateDailyData.Select(v => v.target_pcs_all).SingleOrDefault();
        //        data.dailyPacked = data.AccumulateDailyData.Select(p => p.packed).SingleOrDefault();
        //        data.dailyPSA = (double)data.dailyPacked / (double)(data.dailyTarget == 0 ? 1 : data.dailyTarget)*100;
        //    }

        //    data.m2dTarget = _sqlProductManagers.GetM2DTarget(product);
        //    data.m2dPacked = _sqlProductManagers.GetM2DPaked(product);            
        //    data.m2dPSA = (double)data.m2dPacked / (double)(data.m2dTarget == 0 ? 1 : data.m2dTarget) * 100;

        //    data.DowntimeData.DowntimeM2DData = _sqlDowntimeManagers.GetDataM2DDowntime(product);

        //    ////var cData = data.ProductData.Select(p => new { label = p.cetegory }).ToList();        
        //    ////data.catJson = Newtonsoft.Json.JsonConvert.SerializeObject(cData);
        //    ////string regexPattern = "\"([^\"]+)\":"; // the "propertyName": pattern
        //    ////data.catJson = Regex.Replace(data.catJson, regexPattern, "$1:");

        //    //data.catJson = new JavaScriptSerializer().Serialize(cData);
        //    //data.catJson = data.catJson.Replace("&quot;", "\"");

        //    return View(data);
        //}
    }

}