using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using GeoTest.Helpers;

namespace GeoTest
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            if (context == null || context.Session == null)
            {
                return;
            }

            string path = context.Request.AppRelativeCurrentExecutionFilePath ?? string.Empty;
            if (path.Equals("~/", StringComparison.OrdinalIgnoreCase) ||
                path.Equals("~/Default.aspx", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Redirect("~/Pages/Guest/LandingPage.aspx", false);
                context.Response.SuppressContent = true;
                context.ApplicationInstance.CompleteRequest();
                return;
            }

            bool requiresAuth =
                path.StartsWith("~/Pages/Application/", StringComparison.OrdinalIgnoreCase) ||
                path.Equals("~/Pages/Application", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("~/DatabaseTest", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("~/Pages/Guest/AddMachine", StringComparison.OrdinalIgnoreCase);

            if (requiresAuth && !AuthHelper.IsAuthenticated)
            {
                AuthHelper.RequireAuthenticated(context.Response);
                return;
            }

            if (path.StartsWith("~/DatabaseTest", StringComparison.OrdinalIgnoreCase) && !AuthHelper.IsAdmin)
            {
                context.Response.StatusCode = 403;
                context.Response.TrySkipIisCustomErrors = true;
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.Write("Access denied: Administrator privileges are required.");
                context.Response.SuppressContent = false;
                context.ApplicationInstance.CompleteRequest();
            }
        }
    }
}