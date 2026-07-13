using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class Warranty2Controller : Controller
    {
        private readonly WarrantyRepository2 _repo = new WarrantyRepository2();

        [HttpGet]
        public ActionResult Create(string serialNumber = "")
        {
            var model = new CreateWarrantyViewModel { SerialNumber = serialNumber };
            return View("~/Views/Warranty/Create.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateWarrantyViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Warranty/Create.cshtml", model);

            var session = Session["UserSession"] as UserSession;
            model.UserId = session != null ? session.UserId : 1;

            bool ok = _repo.CreateWarrantyTicket(model);
            if (ok)
            {
                TempData["Success"] = "Lập phiếu bảo hành thành công!";
                return RedirectToAction("List");
            }

            ViewBag.Error = "Có lỗi xảy ra, vui lòng thử lại.";
            return View("~/Views/Warranty/Create.cshtml", model);
        }

        public ActionResult List()
        {
            var tickets = _repo.GetAllWarrantyTickets();
            return View("~/Views/Warranty/List.cshtml", tickets);
        }

        [HttpPost]
        public ActionResult UpdateStatus(int ticketId, string newStatus)
        {
            _repo.UpdateWarrantyStatus(ticketId, newStatus);
            return RedirectToAction("List");
        }
    }
}
