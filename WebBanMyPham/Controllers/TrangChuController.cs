using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanMyPham.Models;

namespace WebBanMyPham.Controllers
{
    public class TrangChuController : Controller
    {
        private readonly WebMyPhamSimpleContext _context;

        public TrangChuController(WebMyPhamSimpleContext context)
        {
            _context = context;
        }
        public IActionResult NuocHoa()
        {
            var data = _context.Hangs.Where(h => h.MaLoai == 1).ToList();
            ViewBag.TotalPages = 1;
            ViewBag.CurrentPage = 1;

            return View(data);
        }
        public IActionResult Index()
        {
            var danhSachHang = _context.Hangs.Include(h => h.MaLoaiNavigation).ToList();
            return View(danhSachHang);
        }
        public IActionResult ChiTiet(int id)
        {
            if (id == 0) return RedirectToAction("Index");

            var sanPham = _context.Hangs
                .Include(h => h.MaLoaiNavigation)
                .FirstOrDefault(p => p.MaHang == id);

            if (sanPham == null) return NotFound(); 

            // Load reviews for this product and expose to view
            // Wrap DB access in try/catch so product detail still shows if the DanhGia table is missing or query fails
            try
            {
                var reviews = _context.DanhGias.Where(d => d.MaHang == id).OrderByDescending(d => d.NgayTao).ToList();
                ViewBag.DanhGias = reviews;
            }
            catch
            {
                // If querying reviews fails (for example table doesn't exist yet), fall back to empty list
                ViewBag.DanhGias = new List<DanhGia>();
            }

            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemDanhGia(int maHang, string? tenNguoi, string? noiDung, int soSao)
        {
            if (maHang == 0 || soSao < 1 || soSao > 5)
            {
                TempData["Error"] = "Dữ liệu không hợp lệ.";
                return RedirectToAction("ChiTiet", new { id = maHang });
            }

            try
            {
                var dg = new DanhGia
                {
                    MaHang = maHang,
                    TenNguoi = string.IsNullOrWhiteSpace(tenNguoi) ? "Khách" : tenNguoi,
                    NoiDung = noiDung,
                    SoSao = soSao,
                    NgayTao = DateTime.Now
                };

                _context.DanhGias.Add(dg);
                await _context.SaveChangesAsync();

                TempData["Message"] = "Cảm ơn bạn đã đánh giá!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lưu đánh giá thất bại: " + ex.Message;
            }

            return RedirectToAction("ChiTiet", new { id = maHang });
        }
        public IActionResult SonMoi()
        {
            var data = _context.Hangs.Where(h => h.MaLoai == 2).ToList();
            return View(data);
        }
        public IActionResult SkinCare()
        {
            var data = _context.Hangs.Where(h => h.MaLoai == 3).ToList();
            return View(data);
        }
        public IActionResult LienHe()
        {
            return View();
        }
    }
}