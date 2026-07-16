using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class PurchaseHistoryController : BaseController
    {
        private readonly PurchaseHistoryRepository _repo = new PurchaseHistoryRepository();

        public ActionResult Index()
        {
            return View(new PurchaseHistoryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string customerPhone)
        {
            if (string.IsNullOrWhiteSpace(customerPhone))
            {
                ViewBag.Error = "Vui lòng nhập số điện thoại.";
                return View(new PurchaseHistoryViewModel());
            }

            var result = _repo.GetByPhone(customerPhone.Trim());
            if (!result.IsFound)
                ViewBag.Error = "Không tìm thấy lịch sử mua hàng cho số điện thoại '" + customerPhone + "'.";

            return View(result);
        }
    }
}
