using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class ProductController : BaseController
    {
        private readonly ProductRepository _repo = new ProductRepository();

        // Hiển thị danh sách linh kiện hiện có
        public ActionResult Index()
        {
            var list = _repo.GetAllProducts();
            return View(list);
        }

        // Giao diện Thêm mới (STT 1)
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product p)
        {
            if (ModelState.IsValid)
            {
                if (_repo.InsertProduct(p)) return RedirectToAction("Index");
            }
            return View(p);
        }

        // Giao diện Cập nhật (STT 2)
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var p = _repo.GetProductById(id);
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product p)
        {
            if (ModelState.IsValid)
            {
                if (_repo.UpdateProduct(p)) return RedirectToAction("Index");
            }
            return View(p);
        }

        // Xử lý Xóa (STT 3)
        public ActionResult Delete(int id)
        {
            bool success = _repo.DeleteProduct(id);

            if (success)
            {
                TempData["Success"] = "✅ Đã xóa linh kiện thành công!";
            }
            else
            {
                TempData["Error"] = "❌ Không thể xóa linh kiện này vì đã có mã Serial nhập/xuất kho liên quan!";
            }

            return RedirectToAction("Index");
        }
    }
}
