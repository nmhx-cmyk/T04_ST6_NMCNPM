using System.Web.Mvc;
using demo_nmcnpm.Models;
using demo_nmcnpm.Repositories;

namespace demo_nmcnpm.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserRepository _repository;

        public AccountController()
        {
            _repository = new UserRepository();
        }

        // ==================== ĐĂNG NHẬP ====================
        [HttpGet]
        public ActionResult Login(string returnUrl = null)
        {
            if (Session["UserSession"] != null)
                return RedirectToAction("Home", "InventoryDashboard");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var user = _repository.Login(model.Username, model.Password);
                if (user != null)
                {
                    // Lưu thông tin người dùng vào Session
                    Session["UserSession"] = user;

                    if (Url.IsLocalUrl(returnUrl))
                        return Redirect(returnUrl);
                    return RedirectToAction("Home", "InventoryDashboard");
                }
                else
                {
                    ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác!";
                }
            }
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        // ==================== ĐĂNG KÝ ====================
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isSuccess = _repository.Register(model);
                if (isSuccess)
                {
                    TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Tên đăng nhập đã tồn tại trong hệ thống!";
                }
            }
            return View(model);
        }

        // ==================== ĐĂNG XUẤT ====================
        public ActionResult Logout()
        {
            Session.Clear(); // Xóa toàn bộ dữ liệu phiên làm việc
            return RedirectToAction("Login");
        }
    }
}
