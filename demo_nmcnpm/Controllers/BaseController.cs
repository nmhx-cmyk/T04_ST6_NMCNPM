using System.Web.Mvc;
using System.Web.Routing;
using demo_nmcnpm.Models;

namespace demo_nmcnpm.Controllers
{
    public abstract class BaseController : Controller
    {
        protected UserSession CurrentUser => Session?["UserSession"] as UserSession;

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (CurrentUser == null)
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "Account",
                    action = "Login",
                    returnUrl = Request?.RawUrl
                }));
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
