using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class Warranty2Controller : BaseController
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
            model.SerialNumber = NormalizeSerial(model.SerialNumber);
            model.CustomerPhone = model.CustomerPhone?.Trim();
            ModelState.Remove("SerialNumber");
            ModelState.Remove("CustomerPhone");
            TryValidateModel(model);

            if (!ModelState.IsValid)
                return View("~/Views/Warranty/Create.cshtml", model);

            var validationError = _repo.ValidateWarrantyRequest(model.SerialNumber, model.CustomerPhone);
            if (validationError != null)
            {
                ModelState.AddModelError("", validationError);
                return View("~/Views/Warranty/Create.cshtml", model);
            }

            model.UserId = CurrentUser.UserId;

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
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int ticketId, string newStatus)
        {
            var allowedStatuses = new[] { "Đang xử lý", "Đang sửa chữa", "Hoàn thành", "Đã trả máy", "Không sửa được" };
            if (!System.Linq.Enumerable.Contains(allowedStatuses, newStatus))
                return new HttpStatusCodeResult(400, "Trạng thái không hợp lệ.");
            _repo.UpdateWarrantyStatus(ticketId, newStatus);
            return RedirectToAction("List");
        }

        private static string NormalizeSerial(string serial)
        {
            return string.IsNullOrWhiteSpace(serial) ? null : serial.Trim().ToUpperInvariant();
        }
    }
}
