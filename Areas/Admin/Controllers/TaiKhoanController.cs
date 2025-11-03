using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMDT_NC.Areas.Admin.Models;
using TMDT_NC.Models.Entity;

namespace TMDT_NC.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Route("admin/[controller]/{action?}")]
    public class TaiKhoanController : Controller
    {
        private readonly ShopQlContext _context;

        public TaiKhoanController(ShopQlContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var list = _context.TaiKhoans
               .Include(t => t.IdLoaiTaiKhoanNavigation)
               .ToList();
            return View(list);
        }

       
        public IActionResult Edit(int id)
        {
            var tk = _context.TaiKhoans.Find(id);
            if (tk == null) return NotFound();

            ViewBag.LoaiTaiKhoan = _context.LoaiTaiKhoans.ToList();

            var model = new TaiKhoanRequest
            {
                Id = tk.Id,
                HoTen = tk.HoTen,
                Email = tk.Email,
                SoDienThoai = tk.SoDienThoai,
                DiaChi = tk.DiaChi,
                IdLoaiTaiKhoan = tk.IdLoaiTaiKhoan ?? 0
            };
            return View(model);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TaiKhoanRequest model)
        {
            if (ModelState.IsValid)
            {
                var tk = _context.TaiKhoans.Find(model.Id);
                if (tk == null) return NotFound();

                tk.HoTen = model.HoTen;
                tk.Email = model.Email;
                tk.SoDienThoai = model.SoDienThoai;
                tk.DiaChi = model.DiaChi;
                tk.IdLoaiTaiKhoan = model.IdLoaiTaiKhoan;

                _context.Update(tk);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.LoaiTaiKhoan = _context.LoaiTaiKhoans.ToList();
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var tk = _context.TaiKhoans.Find(id);
            if (tk == null) return Json(new { success = false });

            _context.Remove(tk);
            _context.SaveChanges();
            return Json(new { success = true });
        }
    }
}
