using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanMyPham.Models
{
    [Table("DanhGia")]
    public class DanhGia
    {
        [Key]
        public int MaDanhGia { get; set; }
        public int MaHang { get; set; }

        public string? TenNguoi { get; set; }

        public string? NoiDung { get; set; }

        // 1..5
        public int SoSao { get; set; }

        public DateTime? NgayTao { get; set; }
    }
}
