using System;
using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class SalesController : Controller
    {
        private readonly SalesRepository _repo = new SalesRepository();

        [HttpGet]
        public ActionResult Create()
        {
            return View(BuildCreateModel(new CreateInvoiceViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateInvoiceViewModel model)
        {
            if (model.ProductItemIds == null || model.ProductItemIds.Count == 0)
                ModelState.AddModelError("ProductItemIds", "Vui lòng chọn ít nhất một linh kiện.");

            if (!ModelState.IsValid)
                return View(BuildCreateModel(model));

            try
            {
                var session = Session["UserSession"] as UserSession;
                int userId = session != null ? session.UserId : 1;
                int invoiceId = _repo.CreateInvoice(model, userId);
                TempData["Success"] = "Lập hóa đơn thành công.";
                return RedirectToAction("Details", new { id = invoiceId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(BuildCreateModel(model));
            }
        }

        public ActionResult Details(int id)
        {
            var model = _repo.GetInvoice(id);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        public ActionResult Print(int id)
        {
            var model = _repo.GetInvoice(id);
            if (model == null) return HttpNotFound();
            return View(model);
        }

        private CreateInvoiceViewModel BuildCreateModel(CreateInvoiceViewModel model)
        {
            model.AvailableItems = _repo.GetAvailableItems();
            return model;
        }
    }
}
