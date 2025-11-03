using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TMDT_NC.Models.Entity;

[Table("ThanhToan")]
public partial class ThanhToan
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("DonHangID")]
    public int? DonHangId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SoTien { get; set; }

    public bool? PhuongThuc { get; set; }

    [StringLength(50)]
    public string? TrangThai { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? NgayThanhToan { get; set; }

    [ForeignKey("DonHangId")]
    [InverseProperty("ThanhToans")]
    public virtual DonHang? DonHang { get; set; }
}
