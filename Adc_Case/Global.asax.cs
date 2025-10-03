using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace Adc_Case
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            ModelBinders.Binders.Add(typeof(decimal), new DecimalModelBinder());
            ModelBinders.Binders.Add(typeof(decimal?), new DecimalModelBinder());
        }

        /// <summary>
        /// Her request başladığında çalışır.
        /// Eğer AuthToken cookie’si varsa onu Authorization header’a ekler.
        /// Böylece controller’larda [Authorize] ile JWT doğrulama yapılabilir.
        /// </summary>
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var authCookie = HttpContext.Current.Request.Cookies["AuthToken"];
            if (authCookie != null && !string.IsNullOrEmpty(authCookie.Value))
            {
                // Header'a token ekleniyor
                HttpContext.Current.Request.Headers["Authorization"] = "Bearer " + authCookie.Value;
            }
        }
    }
}
