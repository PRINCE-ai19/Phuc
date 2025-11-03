using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Shared;
using TMDT_NC.Models;
using TMDT_NC.Models.Entity;

namespace TMDT_NC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/[controller]/{action?}")]
    public class DanhMucController : Controller
    {
        private readonly ShopQlContext _context;

        public DanhMucController(ShopQlContext context)
        {
            _context = context;
        }

        [TempData]
        public string StatusMessage { get; set; }

        public IActionResult Index()
        {
            var item = _context.DanhMucs;
            return View(item);
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
        [HttpPost]

        [HttpPost]
        [ValidateAntiForgeryToken] // thêm để chống CSRF
        public IActionResult Create(DanhMuc model)
        {
            if (ModelState.IsValid)
            {
                _context.DanhMucs.Add(model);
                _context.SaveChanges();

                StatusMessage = "Danh mục của bạn đã được thêm";
                return RedirectToAction("Index");
            }

            // nếu có lỗi thì hiển thị lại form
            return View(model);
        }


        // GET: DanhMuc/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return BadRequest();

            var dm = await _context.DanhMucs.FindAsync(id.Value);
            if (dm == null) return NotFound();

            return View(dm);
        }

        // POST: DanhMuc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TenDanhMuc,MoTa")] DanhMuc model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

         
            var existing = await _context.DanhMucs.FindAsync(id);
            if (existing == null)
                return NotFound();

        
            existing.TenDanhMuc = model.TenDanhMuc;
            existing.MoTa = model.MoTa;

            try
            {
                await _context.SaveChangesAsync();
                TempData["StatusMessage"] = "Danh mục của bạn đã được cập nhật thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật danh mục: " + ex.Message);
                return View(model);
            }
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var item = _context.DanhMucs.Find(id);
            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy danh mục!" });
            }

            _context.DanhMucs.Remove(item);
            _context.SaveChanges();

            return Json(new { success = true, message = "Xóa danh mục thành công!" });
        }
    }
}
