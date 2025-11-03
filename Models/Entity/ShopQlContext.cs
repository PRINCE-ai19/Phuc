using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace TMDT_NC.Models.Entity;

public partial class ShopQlContext : DbContext
{
    public ShopQlContext()
    {
    }

    public ShopQlContext(DbContextOptions<ShopQlContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<GiaoHang> GiaoHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<HinhAnhSanPham> HinhAnhSanPhams { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<LoaiTaiKhoan> LoaiTaiKhoans { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<SanPhamKhuyenMai> SanPhamKhuyenMais { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-NGC9U4DE;Database=Shop_QL;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietD__3214EC2734BF14C7");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs).HasConstraintName("FK__ChiTietDo__DonHa__3E52440B");

            entity.HasOne(d => d.SanPham).WithMany(p => p.ChiTietDonHangs).HasConstraintName("FK__ChiTietDo__SanPh__3F466844");
        });

        modelBuilder.Entity<ChiTietGioHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChiTietG__3214EC27356CB381");

            entity.HasOne(d => d.GioHang).WithMany(p => p.ChiTietGioHangs).HasConstraintName("FK__ChiTietGi__GioHa__403A8C7D");

            entity.HasOne(d => d.SanPham).WithMany(p => p.ChiTietGioHangs).HasConstraintName("FK__ChiTietGi__SanPh__412EB0B6");
        });

        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DanhGia__3214EC272E8B7299");

            entity.HasOne(d => d.SanPham).WithMany(p => p.DanhGia).HasConstraintName("FK__DanhGia__SanPham__4222D4EF");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DanhGia).HasConstraintName("FK__DanhGia__TaiKhoa__4316F928");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DanhMuc__3214EC273083EB02");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DonHang__3214EC27FC500E4E");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.DonHangs).HasConstraintName("FK__DonHang__TaiKhoa__440B1D61");
        });

        modelBuilder.Entity<GiaoHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GiaoHang__3214EC27A6B0417A");

            entity.HasOne(d => d.DonHang).WithMany(p => p.GiaoHangs).HasConstraintName("FK__GiaoHang__DonHan__44FF419A");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GioHang__3214EC27FA4C0EF5");

            entity.HasOne(d => d.TaiKhoan).WithMany(p => p.GioHangs).HasConstraintName("FK__GioHang__TaiKhoa__45F365D3");
        });

        modelBuilder.Entity<HinhAnhSanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HinhAnhS__3214EC27B5113FD8");

            entity.HasOne(d => d.SanPham).WithMany(p => p.HinhAnhSanPhams).HasConstraintName("FK_HinhAnhSanPham_SanPham");
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__KhuyenMa__3214EC27C1DECC61");
        });

        modelBuilder.Entity<LoaiTaiKhoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__LoaiTaiK__3214EC27313F8F02");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham__3214EC27F7ED148E");

            entity.HasOne(d => d.DanhMuc).WithMany(p => p.SanPhams).HasConstraintName("FK__SanPham__DanhMuc__47DBAE45");
        });

        modelBuilder.Entity<SanPhamKhuyenMai>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SanPham___3214EC27D5BB69A7");

            entity.HasOne(d => d.KhuyenMai).WithMany(p => p.SanPhamKhuyenMais).HasConstraintName("FK__SanPham_K__Khuye__48CFD27E");

            entity.HasOne(d => d.SanPham).WithMany(p => p.SanPhamKhuyenMais).HasConstraintName("FK__SanPham_K__SanPh__49C3F6B7");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TaiKhoan__3214EC274790CA88");

            entity.HasOne(d => d.IdLoaiTaiKhoanNavigation).WithMany(p => p.TaiKhoans).HasConstraintName("FK__TaiKhoan__IdLoai__4AB81AF0");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ThanhToa__3214EC27A41FC369");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ThanhToans).HasConstraintName("FK__ThanhToan__DonHa__4BAC3F29");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
