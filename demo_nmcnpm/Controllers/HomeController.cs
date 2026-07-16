using System.Web.Mvc;

namespace demo_nmcnpm.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return Session["UserSession"] == null
                ? RedirectToAction("Login", "Account")
                : RedirectToAction("Home", "InventoryDashboard");
        }
    }
}
