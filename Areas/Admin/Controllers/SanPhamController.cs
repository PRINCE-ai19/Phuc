using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMDT_NC.Areas.Admin.Models;
using TMDT_NC.Models;
using TMDT_NC.Models.Entity;

namespace TMDT_NC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/[controller]/{action?}")]
    public class SanPhamController : Controller
    {
        private readonly ShopQlContext _context;
        private readonly IWebHostEnvironment _env;

        public SanPhamController(ShopQlContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [TempData]
        public string StatusMessage { get; set; }

        // ================== INDEX ==================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sp = await _context.SanPhams
                .Include(x => x.DanhMuc)
                .Include(x => x.HinhAnhSanPhams)
                .OrderByDescending(x => x.NgayThem)
                .ToListAsync();

            return View(sp);
        }

        // ================== CREATE ==================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPhamRequest model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
                return View(model);
            }

            var sp = new SanPham
            {
                TenSanPham = model.TenSanPham,
                DanhMucId = model.DanhMucId,
                ThuongHieu = model.ThuongHieu,
                Gia = model.Gia,
                SoLuongTon = model.SoLuongTon,
                MoTa = model.MoTa,
                NgayThem = DateTime.Now
            };

            _context.SanPhams.Add(sp);
            await _context.SaveChangesAsync();

            //  Lưu ảnh
            if (model.Hinhanh != null && model.Hinhanh.Any())
            {
                string folderPath = Path.Combine(_env.WebRootPath, "images", "products");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                foreach (var file in model.Hinhanh)
                {
                    string fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var img = new HinhAnhSanPham
                    {
                        SanPhamId = sp.Id,
                        HinhAnh = fileName // ✅ dùng đúng cột trong DB
                    };
                    _context.HinhAnhSanPhams.Add(img);
                }

                await _context.SaveChangesAsync();
            }

            StatusMessage = "Thêm sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ================== EDIT (GET) ==================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sp = await _context.SanPhams
                .Include(x => x.HinhAnhSanPhams)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sp == null) return NotFound();

            var model = new SanPhamRequest
            {
                Id = sp.Id,
                TenSanPham = sp.TenSanPham,
                DanhMucId = sp.DanhMucId,
                ThuongHieu = sp.ThuongHieu,
                Gia = sp.Gia,
                SoLuongTon = sp.SoLuongTon,
                MoTa = sp.MoTa,
                NgayThem = sp.NgayThem
            };

            ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
            ViewBag.HinhAnhs = sp.HinhAnhSanPhams.ToList();

            return View(model);
        }

        // ================== EDIT (POST) ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPhamRequest model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
                return View(model);
            }

            var sp = await _context.SanPhams.Include(x => x.HinhAnhSanPhams).FirstOrDefaultAsync(x => x.Id == id);
            if (sp == null) return NotFound();

            sp.TenSanPham = model.TenSanPham;
            sp.DanhMucId = model.DanhMucId;
            sp.ThuongHieu = model.ThuongHieu;
            sp.Gia = model.Gia;
            sp.SoLuongTon = model.SoLuongTon;
            sp.MoTa = model.MoTa;
            sp.NgayThem = DateTime.Now;

            _context.SanPhams.Update(sp);
            await _context.SaveChangesAsync();

            //  Upload ảnh mới nếu có
            if (model.Hinhanh != null && model.Hinhanh.Any())
            {
                string folderPath = Path.Combine(_env.WebRootPath, "images", "products");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                foreach (var file in model.Hinhanh)
                {
                    string fileName = $"{Guid.NewGuid()}_{file.FileName}";
                    string filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var img = new HinhAnhSanPham
                    {
                        SanPhamId = sp.Id,
                        HinhAnh = fileName // ✅ đồng bộ với DB
                    };
                    _context.HinhAnhSanPhams.Add(img);
                }

                await _context.SaveChangesAsync();
            }

            StatusMessage = "Cập nhật sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }

        // ================== DELETE IMAGE (AJAX) ==================
        [HttpPost]
        public async Task<IActionResult> DeleteImage(int id)
        {
            try
            {
                var img = await _context.HinhAnhSanPhams.FirstOrDefaultAsync(x => x.Id == id);
                if (img == null)
                    return Json(new { success = false, message = "Không tìm thấy ảnh." });

                var path = Path.Combine(_env.WebRootPath, "images", "products", img.HinhAnh ?? "");
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);

                _context.HinhAnhSanPhams.Remove(img);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ================== DELETE SẢN PHẨM ==================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var sp = await _context.SanPhams
                .Include(x => x.HinhAnhSanPhams)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sp == null)
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });

            // Xóa ảnh vật lý
            foreach (var img in sp.HinhAnhSanPhams)
            {
                var path = Path.Combine(_env.WebRootPath, "images", "products", img.HinhAnh ?? "");
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.HinhAnhSanPhams.RemoveRange(sp.HinhAnhSanPhams);
            _context.SanPhams.Remove(sp);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
