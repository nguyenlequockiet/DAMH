using System;
using System.Collections.Generic;

namespace WebBanMyPham.Models;

public partial class ChiTietDon
{
    public int MaChiTiet { get; set; }

    public int? MaDon { get; set; }

    public int? MaHang { get; set; }

    public int? SoLuong { get; set; }

    public decimal? DonGia { get; set; }

    public virtual DonHang? MaDonNavigation { get; set; }

    public virtual Hang? MaHangNavigation { get; set; }
}
