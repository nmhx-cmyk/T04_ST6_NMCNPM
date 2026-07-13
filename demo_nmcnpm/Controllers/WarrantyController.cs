using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class WarrantyController : Controller
    {
        private readonly WarrantyRepository _repo = new WarrantyRepository();

        public ActionResult Index()
        {
            return View(new WarrantyViewModel());
        }

        [HttpPost]
        public ActionResult Index(string searchedSerial)
        {
            if (string.IsNullOrWhiteSpace(searchedSerial))
            {
                ViewBag.Error = "Vui lòng nhập số serial.";
                return View(new WarrantyViewModel());
            }

            var result = _repo.CheckWarranty(searchedSerial.Trim());
            if (!result.IsFound)
                ViewBag.Error = "Không tìm thấy serial '" + searchedSerial + "' trong hệ thống.";

            return View(result);
        }
    }
}
