using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace PlacementPrep
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.IgnoreRoute("{*allaspx}", new { allaspx = @".*\.aspx(/.*)?" });

            // Ensure "/" resolves directly to WebForms Default.aspx instead of a missing MVC HomeController
            routes.MapPageRoute(
                routeName: "RootDefault",
                routeUrl: "",
                physicalFile: "~/Default.aspx"
            );
        }
    }
}
