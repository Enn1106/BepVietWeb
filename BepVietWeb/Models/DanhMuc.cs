using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BepVietWeb.Models
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string TenDanhMuc { get; set; } = string.Empty;
        public ICollection<MonAn> MonAns { get; set; } = new List<MonAn>();
    }
    }

