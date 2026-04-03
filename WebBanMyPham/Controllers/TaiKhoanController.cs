using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebBanMyPham.Models;
using System;
using System.Linq;
using BCrypt.Net;

namespace WebBanMyPham.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly WebMyPhamSimpleContext _context;

        public TaiKhoanController(WebMyPhamSimpleContext context)
        {
            _context = context;
        }

        //1. TRANG ĐĂNG KÝ (GET) 
        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        //  2. XỬ LÝ ĐĂNG KÝ (POST) 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangKy(string HoTen, string TenDangNhap, string Email, string DienThoai, string MatKhau, string XacNhanMatKhau)
        {
            try
            {
                if (MatKhau != XacNhanMatKhau)
                {
                    ViewBag.Loi = "Mật khẩu xác nhận không khớp!";
                    return View();
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword(MatKhau);

                var khach = new KhachHang
                {
                    HoTen = HoTen,
                    TenDangNhap = TenDangNhap,
                    Email = Email,
                    DienThoai = DienThoai,
                    MatKhau = passwordHash,
                    VaiTro = "User",
                    DiaChi = "Chưa cập nhật"
                };

                _context.KhachHangs.Add(khach);
                _context.SaveChanges();

                TempData["Message"] = "Đăng ký thành công!";
                return RedirectToAction("DangNhap");
            }
            catch (Exception ex)
            {
                // Lấy thông báo lỗi thật sự
                var realError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                ViewBag.Loi = "Lỗi hệ thống: " + realError;
                return View();
            } // <--- Chỗ này Kiet từng thiếu ngoặc } để đóng catch
        } // <--- Chỗ này Kiet từng thiếu ngoặc } để đóng hàm DangKy

        // ================= 3. TRANG ĐĂNG NHẬP (GET) =================
        [HttpGet]
        public IActionResult DangNhap()
        {
            return View();
        }

      //4. XỬ LÝ ĐĂNG NHẬP (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(string TenDangNhap, string MatKhau)
        {
            var taiKhoan = _context.KhachHangs.FirstOrDefault(k => k.TenDangNhap == TenDangNhap);

            if (taiKhoan != null)
            {
                bool isCorrect = BCrypt.Net.BCrypt.Verify(MatKhau, taiKhoan.MatKhau);
                if (isCorrect)
                {
                    HttpContext.Session.SetString("TenDangNhap", taiKhoan.TenDangNhap);
                    HttpContext.Session.SetString("HoTen", taiKhoan.HoTen ?? "");
                    HttpContext.Session.SetString("VaiTro", taiKhoan.VaiTro ?? "User");

                    if (taiKhoan.VaiTro == "Admin")
                    {
                        return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });
                    }
                    return RedirectToAction("Index", "TrangChu");
                }
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // ================= 5. ĐĂNG XUẤT =================
        [HttpGet]
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "TrangChu");
        }
    }
}