using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanMyPham.Models; 

namespace WebBanMyPham.Controllers
{
    public class HangHoaController : Controller
    {
        private readonly WebMyPhamSimpleContext _context; 

        public HangHoaController(WebMyPhamSimpleContext context)
        {
            _context = context;
        }

        public IActionResult NuocHoa()
        {
            var data = _context.Hangs.Where(h => h.MaLoai == 1).ToList();
            return View(data);
        }
    }
}