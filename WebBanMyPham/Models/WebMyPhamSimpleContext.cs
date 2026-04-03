using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebBanMyPham.Models;

public partial class WebMyPhamSimpleContext : DbContext
{
    public WebMyPhamSimpleContext()
    {
    }

    public WebMyPhamSimpleContext(DbContextOptions<WebMyPhamSimpleContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDon> ChiTietDons { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<Hang> Hangs { get; set; }

    public virtual DbSet<Loai> Loais { get; set; }
    public virtual DbSet<KhachHang> KhachHangs { get; set; }
    public virtual DbSet<DanhGia> DanhGias { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=WebMyPhamSimple;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDon>(entity =>
        {
            entity.HasKey(e => e.MaChiTiet).HasName("PK__ChiTietD__CDF0A1141442DD17");

            entity.ToTable("ChiTietDon");

            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.MaDonNavigation).WithMany(p => p.ChiTietDons)
                .HasForeignKey(d => d.MaDon)
                .HasConstraintName("FK__ChiTietDo__MaDon__52593CB8");

            entity.HasOne(d => d.MaHangNavigation).WithMany(p => p.ChiTietDons)
                .HasForeignKey(d => d.MaHang)
                .HasConstraintName("FK__ChiTietDo__MaHan__534D60F1");
        });

        modelBuilder.Entity<DanhGia>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia).HasName("PK__DanhGia__..." );
            entity.ToTable("DanhGia");

            entity.Property(e => e.NgayTao).HasColumnType("datetime").HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NoiDung).HasMaxLength(1000);
            entity.Property(e => e.TenNguoi).HasMaxLength(200);
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDon).HasName("PK__DonHang__3D89F568A1A9CF9C");

            entity.ToTable("DonHang");

            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NguoiNhan).HasMaxLength(100);
            entity.Property(e => e.Sdt)
                .HasMaxLength(20)
                .HasColumnName("SDT");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Mới đặt");
        });

        modelBuilder.Entity<Hang>(entity =>
        {
            entity.HasKey(e => e.MaHang).HasName("PK__Hang__19C0DB1D8F92390E");

            entity.ToTable("Hang");

            entity.Property(e => e.Gia).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TenHang).HasMaxLength(200);

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.Hangs)
                .HasForeignKey(d => d.MaLoai)
                .HasConstraintName("FK__Hang__MaLoai__4BAC3F29");
        });

        modelBuilder.Entity<Loai>(entity =>
        {
            entity.HasKey(e => e.MaLoai).HasName("PK__Loai__730A57597318615E");

            entity.ToTable("Loai");

            entity.Property(e => e.TenLoai).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
