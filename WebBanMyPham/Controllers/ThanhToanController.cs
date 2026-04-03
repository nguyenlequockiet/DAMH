using Microsoft.AspNetCore.Mvc;
using WebBanMyPham.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace WebBanMyPham.Controllers
{
    public class ThanhToanController : Controller
    {
        private readonly WebMyPhamSimpleContext _context;

        public ThanhToanController(WebMyPhamSimpleContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("TenDangNhap") == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }
            var session = HttpContext.Session;
            string jsoncart = session.GetString("GioHang");
            if (string.IsNullOrEmpty(jsoncart))
            {
                return RedirectToAction("Index", "TrangChu");
            }

            var gioHang = JsonSerializer.Deserialize<List<GioHangItem>>(jsoncart);
            decimal tongTienHang = gioHang.Sum(item => item.ThanhTien);

            ViewBag.TongTienHang = tongTienHang;
            ViewBag.PhiShip = 30000;
            ViewBag.TongThanhToan = tongTienHang + 30000;

            var username = HttpContext.Session.GetString("TenDangNhap");
            var khach = _context.KhachHangs.FirstOrDefault(k => k.TenDangNhap == username);
            if (khach != null)
            {
                ViewBag.KhachHang = khach;
            }

            return View();
        }
        [HttpPost]
        public IActionResult DatHang(string hoTen, string sdt, string diaChi, string ghiChu, string loaiThanhToan)
        {
            var username = HttpContext.Session.GetString("TenDangNhap");
            if (username == null) return RedirectToAction("DangNhap", "TaiKhoan");

            var session = HttpContext.Session;
            string jsoncart = session.GetString("GioHang");
            if (string.IsNullOrEmpty(jsoncart)) return RedirectToAction("Index", "TrangChu");

            var gioHang = JsonSerializer.Deserialize<List<GioHangItem>>(jsoncart);
            decimal tongTienHang = gioHang.Sum(x => x.ThanhTien);
            decimal tongThanhToan = tongTienHang + 30000;
            var donHang = new DonHang
            {
                NguoiNhan = hoTen,
                Sdt = sdt,
                DiaChi = diaChi,
                GhiChu = ghiChu,
                NgayDat = DateTime.Now,
                TongTien = tongThanhToan,
                TrangThai = loaiThanhToan == "VNPAY" ? "Chờ thanh toán VNPAY" : "Mới đặt (COD)",
                PTThanhToan = loaiThanhToan
            };

            _context.DonHangs.Add(donHang);
            _context.SaveChanges(); 
            foreach (var item in gioHang)
            {
                var chiTiet = new ChiTietDon
                {
                    MaDon = donHang.MaDon,
                    MaHang = item.MaHang,
                    SoLuong = item.SoLuong,
                    DonGia = item.DonGia
                };
                _context.ChiTietDons.Add(chiTiet);
            }
            _context.SaveChanges();
            HttpContext.Session.Remove("GioHang");
            if (loaiThanhToan == "VNPAY")
            {
                return RedirectToAction("VnPayDemo", new { maDon = donHang.MaDon, soTien = tongThanhToan });
            }
            return RedirectToAction("DatHangThanhCong");
        }
        [HttpGet]
        public IActionResult VnPayDemo(int maDon, decimal soTien)
        {
            ViewBag.MaDon = maDon;
            ViewBag.SoTien = soTien;
            return View();
        }
        public IActionResult XuLyVnPay(int maDon, bool thanhCong)
        {
            if (thanhCong)
            {
                var donHang = _context.DonHangs.FirstOrDefault(x => x.MaDon == maDon);
                if (donHang != null)
                {
                    donHang.TrangThai = "Đã thanh toán qua VNPAY";
                    _context.SaveChanges();
                }
                return RedirectToAction("DatHangThanhCong");
            }
            else
            {
                return RedirectToAction("Index", "TrangChu");
            }
        }
        public IActionResult DatHangThanhCong()
        {
            return View();
        }
    }
}