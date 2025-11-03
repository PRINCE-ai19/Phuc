using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TMDT_NC.Models.Entity;
using TMDT_NC.Models.Model;
using TMDT_NC.Service;

namespace TMDT_NC.Controllers
{
    public class DangNhapController : Controller
    {
        private readonly ShopQlContext _context;
        private readonly PublicService _publicService;

        public DangNhapController(ShopQlContext context , PublicService publicService)
        {
            _context = context;
            _publicService = publicService;
        }

        public IActionResult DangNhap() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult DangNhap(DangNhapRequest model)
        {
            if (model == null)
            {
                return View("Index");
            }

            var db = _context.TaiKhoans.FirstOrDefault(u => u.Email == model.TaiKhoan || u.SoDienThoai == model.TaiKhoan);
            if (db == null)
            {
                ViewBag.Form = "DangNhap";
                ViewBag.TB = "Tài khoản hoặc mật khẩu không chính xác!";
                return View("Index");
            }

            // Nếu là admin
            if (db.IdLoaiTaiKhoan == 1)
            {
                HttpContext.Session.SetInt32("UserID", db.Id);
                HttpContext.Session.SetString("UserName", db.HoTen);
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction("Index", "Home");

            }

            HttpContext.Session.SetInt32("UserID", db.Id);
            HttpContext.Session.SetString("UserName", db.HoTen);
            HttpContext.Session.SetString("UserRole", "User");

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult DangKy(DangKyRequest model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Form = "DangKy";
                return View("Index", model);
            }

            var checkEmail = _context.TaiKhoans.FirstOrDefault(u => u.Email == model.Email);
            if (checkEmail != null)
            {
                ViewBag.Form = "DangKy";
                ViewBag.TB = "Email này đã được sử dụng!";
                return View("Index", model);
            }

            var hashedPassword = _publicService.HashPassword(model.MatKhau);

            var taiKhoan = new TaiKhoan
            {
                HoTen = model.HoTen,
                Email = model.Email,
                MatKhau = hashedPassword,
                SoDienThoai = model.SoDienThoai,
                NgayDangKy = DateTime.Now,
                IdLoaiTaiKhoan = 2
            };

            _context.TaiKhoans.Add(taiKhoan);
            _context.SaveChanges();

            TempData["ThongBao"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("DangNhap", "DangNhap");
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("DangNhap", "DangNhap");
        }

    }
}
