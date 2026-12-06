using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Http;
using PlacementPrep.Data;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Create the database/tables on first run, then subscribe the audit logger to repository + auth events.
            DatabaseInitializer.EnsureInitialized();
            AuditSubscriber.Attach();

            // Touch the repositories once so their tables are seeded (first run) and loaded from SQL Server.
            new UserRepository();
            new CompanyRepository();
            new QuestionRepository();
            new PlacementDriveRepository();
            new TestRepository();
            new CurriculumRepository();
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.Charset = "utf-8";
        }
    }
}