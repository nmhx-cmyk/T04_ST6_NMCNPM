using System.Web.Mvc;

namespace demo_nmcnpm.Controllers
{
    public class InventoryDashboardController : Controller
    {
        public ActionResult Home()
        {
            // Kiểm tra đăng nhập
            if (Session["UserSession"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View(); // Trả về Views/Inventory/Home.cshtml
        }
    }
}