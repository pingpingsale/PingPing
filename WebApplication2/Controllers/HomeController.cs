using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        // Nhận kết nối Database từ Program.cs
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Nạp dữ liệu mẫu tự động 1 lần duy nhất nếu bảng Deals đang trống
            if (!_context.Deals.Any())
            {
                _context.Deals.AddRange(
                    new Deal
                    {
                        San = "Shopee",
                        TieuDe = "Giảm 50% tối đa 100K đơn từ 0đ",
                        MoTa = "Áp dụng toàn sàn Shopee khung giờ vàng 0H - 12H - 21H",
                        MaGiamGia = "PINGPING50",
                        LinkAffiliate = "https://shopee.vn"
                    },
                    new Deal
                    {
                        San = "TikTok",
                        TieuDe = "Voucher giảm 40K đơn từ 150K",
                        MoTa = "Áp dụng cho ngành hàng Thời trang & Phụ kiện TikTok Shop",
                        MaGiamGia = "TIKTOK40K",
                        LinkAffiliate = "https://www.tiktok.com"
                    },
                    new Deal
                    {
                        San = "Lazada",
                        TieuDe = "Hoàn tiền 15% + Freeship Max",
                        MoTa = "Giảm thêm 30K khi thanh toán qua ví điện tử",
                        MaGiamGia = "LAZADA30",
                        LinkAffiliate = "https://www.lazada.vn"
                    }
                );
                _context.SaveChanges();
            }

            // Nạp dữ liệu mẫu tự động 1 lần duy nhất nếu bảng SanPhams đang trống
            if (!_context.SanPhams.Any())
            {
                _context.SanPhams.AddRange(
                    new SanPham
                    {
                        San = "Shopee",
                        TenSanPham = "Tai nghe Bluetooth Không Dây Chống Ồn",
                        HinhAnh = "https://placehold.co/300x300/1c1c1c/ffffff?text=Tai+Nghe",
                        PhanTramGiam = "-45%",
                        GiaMoi = "189.000đ",
                        GiaCu = "350.000đ",
                        LinkAffiliate = "https://shopee.vn"
                    },
                    new SanPham
                    {
                        San = "TikTok",
                        TenSanPham = "Áo Thun Nam Cotton Form Rộng Unisex",
                        HinhAnh = "https://placehold.co/300x300/1c1c1c/ffffff?text=Ao+Thun",
                        PhanTramGiam = "-50%",
                        GiaMoi = "99.000đ",
                        GiaCu = "199.000đ",
                        LinkAffiliate = "https://www.tiktok.com"
                    }
                );
                _context.SaveChanges();
            }

            // Lấy toàn bộ dữ liệu từ SQL Server đẩy ra View
            var danhSachDeal = _context.Deals.ToList();
            ViewBag.DanhSachSanPham = _context.SanPhams.ToList();

            return View(danhSachDeal);
        }

        // Đếm lượt click Deal và chuyển hướng sang link Affiliate
        public IActionResult BamDeal(int id)
        {
            var deal = _context.Deals.Find(id);
            if (deal == null || string.IsNullOrEmpty(deal.LinkAffiliate))
                return RedirectToAction("Index");

            deal.LuotClick += 1;
            _context.SaveChanges();

            return Redirect(deal.LinkAffiliate);
        }

        // Đếm lượt click Sản phẩm và chuyển hướng sang link Affiliate
        public IActionResult BamSanPham(int id)
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null || string.IsNullOrEmpty(sp.LinkAffiliate))
                return RedirectToAction("Index");

            sp.LuotClick += 1;
            _context.SaveChanges();

            return Redirect(sp.LinkAffiliate);
        }
    }
}