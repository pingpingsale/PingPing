using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        public AdminController(AppDbContext context, IConfiguration config, IWebHostEnvironment env)
        {
            _context = context;
            _config = config;
            _env = env;
        }

        private bool DaDangNhap()
        {
            return HttpContext.Session.GetString("AdminDaDangNhap") == "true";
        }

        public IActionResult Index()
        {
            if (!DaDangNhap()) return View("DangNhap");

            ViewBag.DanhSachDeal = _context.Deals.OrderByDescending(d => d.Id).ToList();
            ViewBag.DanhSachSanPham = _context.SanPhams.OrderByDescending(s => s.Id).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult DangNhap(string matKhau)
        {
            string? matKhauDung = _config["AdminConfig:MatKhau"];
            if (!string.IsNullOrEmpty(matKhauDung) && matKhau == matKhauDung)
            {
                HttpContext.Session.SetString("AdminDaDangNhap", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Loi = "Sai mật khẩu rồi bạn ơi!";
            return View();
        }

        public IActionResult DangXuat()
        {
            HttpContext.Session.Remove("AdminDaDangNhap");
            return RedirectToAction("Index");
        }

        // Hàm phụ trợ lưu file ảnh từ máy tính vào wwwroot/uploads
        private async Task<string?> LuuFileAnh(IFormFile? fileAnh)
        {
            if (fileAnh == null || fileAnh.Length == 0) return null;

            string thuMucUploads = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(thuMucUploads)) Directory.CreateDirectory(thuMucUploads);

            string tenFileMoi = Guid.NewGuid().ToString() + Path.GetExtension(fileAnh.FileName);
            string duongDanDayDu = Path.Combine(thuMucUploads, tenFileMoi);

            using (var stream = new FileStream(duongDanDayDu, FileMode.Create))
            {
                await fileAnh.CopyToAsync(stream);
            }

            return "/uploads/" + tenFileMoi;
        }

        // ==================== QUẢN LÝ DEAL ====================
        [HttpPost]
        public IActionResult ThemDeal(Deal dealMoi)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            _context.Deals.Add(dealMoi);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult SuaDeal(int id)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            var deal = _context.Deals.Find(id);
            if (deal == null) return RedirectToAction("Index");
            return View(deal);
        }

        [HttpPost]
        public IActionResult SuaDeal(Deal dealDaSua)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            _context.Deals.Update(dealDaSua);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult XoaDeal(int id)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            var deal = _context.Deals.Find(id);
            if (deal != null)
            {
                _context.Deals.Remove(deal);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ==================== QUẢN LÝ SẢN PHẨM ====================
        [HttpPost]
        public async Task<IActionResult> ThemSanPham(SanPham spMoi, IFormFile? fileAnh)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");

            var duongDanUpload = await LuuFileAnh(fileAnh);
            if (duongDanUpload != null)
            {
                spMoi.HinhAnh = duongDanUpload;
            }

            _context.SanPhams.Add(spMoi);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult SuaSanPham(int id)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return RedirectToAction("Index");
            return View(sp);
        }

        [HttpPost]
        public async Task<IActionResult> SuaSanPham(SanPham spDaSua, IFormFile? fileAnh)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");

            var duongDanUpload = await LuuFileAnh(fileAnh);
            if (duongDanUpload != null)
            {
                spDaSua.HinhAnh = duongDanUpload;
            }

            _context.SanPhams.Update(spDaSua);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult XoaSanPham(int id)
        {
            if (!DaDangNhap()) return RedirectToAction("Index");
            var sp = _context.SanPhams.Find(id);
            if (sp != null)
            {
                _context.SanPhams.Remove(sp);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}