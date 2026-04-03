using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using WebBanMyPham.Filters;
using WebBanMyPham.Models;

namespace WebBanMyPham.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AdminAuthorize]
    [Route("Admin/[controller]/[action]")]
    public class HomeAdminController : Controller
    {
        private readonly WebMyPhamSimpleContext _context;
        private readonly ILogger<HomeAdminController> _logger;

        public HomeAdminController(WebMyPhamSimpleContext context, ILogger<HomeAdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ================== 1. DASHBOARD ==================
        [Route("/Admin")]
        [Route("/Admin/Index")]
        public async Task<IActionResult> Index()
        {
            ViewBag.TongSanPham = await _context.Hangs.CountAsync();
            ViewBag.TongDonHang = await _context.DonHangs.CountAsync();
            ViewBag.DoanhThu = await _context.DonHangs.SumAsync(x => x.TongTien) ?? 0;

            return View();
        }

        // ================== 2. QUẢN LÝ SẢN PHẨM ==================
        [Route("/Admin/SanPham")]
        public async Task<IActionResult> QuanLySanPham()
        {
            var dsSanPham = await _context.Hangs
                .Include(h => h.MaLoaiNavigation)
                .OrderByDescending(h => h.MaHang)
                .ToListAsync();

            return View(dsSanPham);
        }

        // ================== 3. QUẢN LÝ ĐƠN HÀNG ==================
        [Route("/Admin/DonHang")]
        public async Task<IActionResult> QuanLyDonHang()
        {
            var dsDonHang = await _context.DonHangs
                .OrderByDescending(d => d.MaDon)
                .ToListAsync();

            return View(dsDonHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaDonHang(int id)
        {
            var dh = await _context.DonHangs.FindAsync(id);
            if (dh != null)
            {
                _context.DonHangs.Remove(dh);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Xóa đơn hàng thành công!";
            }

            return RedirectToAction("QuanLyDonHang");
        }

        // ================== 4. QUẢN LÝ KHÁCH HÀNG ==================
        [Route("/Admin/KhachHang")]
        public async Task<IActionResult> QuanLyKhachHang()
        {
            var dsKh = await _context.KhachHangs
                .OrderByDescending(k => k.MaKh)
                .ToListAsync();

            return View(dsKh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaKhachHang(int id)
        {
            var kh = await _context.KhachHangs.FindAsync(id);
            if (kh != null)
            {
                _context.KhachHangs.Remove(kh);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Xóa khách hàng thành công!";
            }

            return RedirectToAction("QuanLyKhachHang");
        }

        // 3. THÊM 
        [HttpGet]
        public IActionResult ThemSanPham()
        {
            ViewBag.MaLoai = new SelectList(_context.Loais, "MaLoai", "TenLoai");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThemSanPham(Hang sp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Hangs.Add(sp);
                    await _context.SaveChangesAsync();

                    TempData["Message"] = "Thêm sản phẩm thành công!";
                    return RedirectToAction("QuanLySanPham");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi: " + ex.Message;
                }
            }

            ViewBag.MaLoai = new SelectList(_context.Loais, "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> SuaSanPham(int id)
        {
            var sp = await _context.Hangs.FindAsync(id);
            if (sp == null) return NotFound();

            ViewBag.MaLoai = new SelectList(_context.Loais, "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }
        // 4. Sửa
        [HttpPost("{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuaSanPham(int id, Hang sp)
        {
            if (id != sp.MaHang) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Hangs.Update(sp);
                    await _context.SaveChangesAsync();

                    TempData["Message"] = "Cập nhật thành công!";
                    return RedirectToAction("QuanLySanPham");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi: " + ex.Message;
                }
            }

            ViewBag.MaLoai = new SelectList(_context.Loais, "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }

        //  5. XÓA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XoaSanPham(int id)
        {
            var sp = await _context.Hangs.FindAsync(id);

            if (sp != null)
            {
                _context.Hangs.Remove(sp);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Xóa thành công!";
            }

            return RedirectToAction("QuanLySanPham");
        }

        //6. IMPORT EXCEL 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            // Validate input
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "❌ Vui lòng chọn file Excel.";
                return RedirectToAction("QuanLySanPham");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".xlsx")
            {
                TempData["Error"] = "❌ Chỉ hỗ trợ file Excel (.xlsx).";
                return RedirectToAction("QuanLySanPham");
            }

            var imported = new List<Hang>();
            var errors = new List<string>();
            var logSbFinal = new StringBuilder();
            logSbFinal.AppendLine($"Import started: {DateTime.UtcNow:O}");
            logSbFinal.AppendLine($"File: {file.FileName}");

            string logsDirectory = null;
            string finalLogPath = null;

            try
            {
                // locate project root to write Logs under repository
                try
                {
                    var probe = AppContext.BaseDirectory;
                    var dirInfo = new DirectoryInfo(probe);
                    while (dirInfo != null)
                    {
                        if (dirInfo.GetFiles("WebBanMyPham.csproj").Any())
                        {
                            logsDirectory = Path.Combine(dirInfo.FullName, "Logs");
                            break;
                        }
                        dirInfo = dirInfo.Parent;
                    }
                }
                catch { }

                if (string.IsNullOrEmpty(logsDirectory)) logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
                if (!Directory.Exists(logsDirectory)) Directory.CreateDirectory(logsDirectory);

                // Temporary initial log
                // Add request diagnostics to help debug why file may not be bound
                try
                {
                    logSbFinal.AppendLine($"Request ContentType: {Request.ContentType}");
                    logSbFinal.AppendLine($"Request ContentLength: {Request.ContentLength}");
                    try { logSbFinal.AppendLine($"Form fields: {(Request.HasFormContentType ? Request.Form.Count : 0)}"); } catch { }
                    try { logSbFinal.AppendLine($"Files in form: {(Request?.Form?.Files?.Count)}"); } catch { }
                }
                catch { }

                var initialPath = Path.Combine(logsDirectory, $"import_initial_{DateTime.UtcNow:yyyyMMdd_HHmmss}.log");
                await System.IO.File.WriteAllTextAsync(initialPath, logSbFinal.ToString(), Encoding.UTF8);
                TempData["ImportLog"] = initialPath;
                // also expose initial content to view for immediate debugging
                try { TempData["ImportLogContent"] = logSbFinal.ToString(); } catch { }

                // EPPlus license context (if required by version) - skip setting to avoid compile issues in some environments

                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;
                using var package = new ExcelPackage(ms);
                var sheet = package.Workbook.Worksheets.FirstOrDefault();
                if (sheet == null || sheet.Dimension == null)
                {
                    TempData["Error"] = "❌ File Excel không có dữ liệu.";
                    return RedirectToAction("QuanLySanPham");
                }

                int rowCount = sheet.Dimension.End.Row;
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        var ten = sheet.Cells[row, 1].Value?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(ten)) continue;

                        var giaRaw = sheet.Cells[row, 2].Value;
                        var mota = sheet.Cells[row, 3].Value?.ToString()?.Trim();
                        var hinhanh = sheet.Cells[row, 4].Value?.ToString()?.Trim();
                        // Normalize image path: remove surrounding quotes and backslashes
                        if (!string.IsNullOrWhiteSpace(hinhanh))
                        {
                            hinhanh = hinhanh.Trim().Trim('"').Trim();
                            hinhanh = hinhanh.Replace("\\", "/");
                            // If the cell contains a file:// prefix, remove it
                            if (hinhanh.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                                hinhanh = hinhanh.Substring("file://".Length);
                        }
                        var maloaiRaw = sheet.Cells[row, 5].Value;

                        logSbFinal.AppendLine($"Row {row} raw -> Ten: '{ten}', Gia: '{giaRaw}', MoTa: '{mota}', HinhAnh: '{hinhanh}', MaLoai: '{maloaiRaw}'");

                        decimal? gia = null;
                        if (giaRaw != null)
                        {
                            var giaText = giaRaw.ToString().Trim();
                            if (decimal.TryParse(giaText, NumberStyles.Any, CultureInfo.InvariantCulture, out var g1)) gia = g1;
                            else if (decimal.TryParse(giaText, NumberStyles.Any, CultureInfo.CurrentCulture, out var g2)) gia = g2;
                            else
                            {
                                var cleaned = giaText.Replace(",", "").Replace("\u00A0", "");
                                if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var g3)) gia = g3;
                            }
                        }

                        int? maloai = null;
                        if (maloaiRaw != null && int.TryParse(maloaiRaw.ToString(), out var mval)) maloai = mval;

                        if (maloai.HasValue)
                        {
                            var exists = await _context.Loais.AnyAsync(l => l.MaLoai == maloai.Value);
                            if (!exists)
                            {
                                errors.Add($"❌ Dòng {row}: Mã loại {maloai.Value} không tồn tại.");
                                logSbFinal.AppendLine($"Row {row} skipped: MaLoai {maloai.Value} not found.");
                                continue;
                            }
                        }

                        string? finalImage = null;
                        if (!string.IsNullOrWhiteSpace(hinhanh))
                        {
                            // If value looks like an absolute Windows path (contains ':' after drive letter), do not attempt to serve it directly.
                            // Store only filename so you can later upload images to wwwroot/images/uploads and reference by filename.
                            if (hinhanh.Contains(":" ) || hinhanh.StartsWith("/"))
                            {
                                finalImage = Path.GetFileName(hinhanh);
                            }
                            else
                            {
                                finalImage = hinhanh;
                            }
                        }

                        imported.Add(new Hang
                        {
                            TenHang = ten,
                            Gia = gia,
                            MoTa = mota,
                            HinhAnh = finalImage,
                            MaLoai = maloai
                        });
                        logSbFinal.AppendLine($"Row {row} added -> Ten: '{ten}', Gia: '{gia}', MaLoai: '{maloai}', HinhAnh: '{finalImage}'");
                    }
                    catch (Exception exRow)
                    {
                        errors.Add($"❌ Lỗi dòng {row}: {exRow.Message}");
                        logSbFinal.AppendLine($"Row {row} exception: {exRow}");
                    }
                }

                if (imported.Count > 0)
                {
                    await _context.Hangs.AddRangeAsync(imported);
                    await _context.SaveChangesAsync();
                    TempData["Message"] = $"✅ Import thành công {imported.Count} sản phẩm.";
                    logSbFinal.AppendLine($"Saved {imported.Count} records to DB.");
                }

                if (errors.Any())
                {
                    TempData["Error"] = string.Join("<br/>", errors);
                    logSbFinal.AppendLine("Errors:");
                    foreach (var e in errors) logSbFinal.AppendLine(e);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi import Excel");
                TempData["Error"] = $"❌ Lỗi hệ thống: {ex.Message}";
                logSbFinal.AppendLine("Exception: " + ex.ToString());
            }
            finally
            {
                try
                {
                    if (string.IsNullOrEmpty(logsDirectory)) logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
                    if (!Directory.Exists(logsDirectory)) Directory.CreateDirectory(logsDirectory);
                    finalLogPath = Path.Combine(logsDirectory, $"import_{DateTime.UtcNow:yyyyMMdd_HHmmss}.log");
                    await System.IO.File.WriteAllTextAsync(finalLogPath, logSbFinal.ToString(), Encoding.UTF8);
                    _logger.LogInformation("Import log written to {LogPath}", finalLogPath);
                    TempData["ImportLog"] = finalLogPath;
                }
                catch (Exception exLog)
                {
                    _logger.LogError(exLog, "Failed to write import log");
                }
            }

            return RedirectToAction("QuanLySanPham");
        }
    }
}