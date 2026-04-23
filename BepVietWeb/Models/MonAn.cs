using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BepVietWeb.Models
{
    [Table("MonAn")]
    public class MonAn
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(200)]
        [Display(Name ="Món ăn")]
        public string TenMon { get; set; } = string.Empty;
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
        [Display(Name = "Nguyên liệu")]
        public string? NguyenLieu { get; set; }
        [Display(Name = "Cách làm")]
        public string? CachLam { get; set; }
        [MaxLength(500)]
        public string? HinhAnh { get; set; }
        public int DanhMucId { get; set; }
        [ForeignKey("DanhMucId")]
        public DanhMuc? DanhMuc {  get; set; }

    }
}
