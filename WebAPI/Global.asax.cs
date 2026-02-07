using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using DatabaseContext;
using DatabaseContext.IniHelper;
using DatabaseContext.Migrations;

namespace WebAPI
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Without Below line the Migration will get applied when we run any endpoint of API but after enabling this the migration will get applied when the API Starts running.
            using (var db = new DBCon()) { 
                db.Database.CreateIfNotExists();                                                                                                                                                 
                db.Database.Initialize(true); 
            }   
                                                                                                              
        }
    }
}
